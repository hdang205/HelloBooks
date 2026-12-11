using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using Microsoft.Data.SqlClient;

namespace BookstoreManagementSystem.Data;

public sealed class PermissionRepository
{
    public SessionSyncState? GetLiveUserSyncState(int userId)
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string userSql = """
            SELECT u.IsActive, u.RoleId, r.RoleName
            FROM dbo.Users u
            INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId
            WHERE u.UserId = @UserId;
            """;
        bool isActive;
        int roleId;
        string roleName;
        using (var cmd = new SqlCommand(userSql, conn))
        {
            cmd.Parameters.AddWithValue("@UserId", userId);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            isActive = r.GetBoolean(0);
            roleId = r.GetInt32(1);
            roleName = r.GetString(2);
        }

        if (!isActive)
            return new SessionSyncState(false, roleId, roleName, new HashSet<string>(StringComparer.OrdinalIgnoreCase));

        var perms = GetEffectivePermissionKeys(userId, roleId, conn);
        return new SessionSyncState(true, roleId, roleName, perms);
    }

    public HashSet<string> GetEffectivePermissionKeys(int userId, int roleId, SqlConnection? existingConn = null)
    {
        bool ownsConn = existingConn == null;
        var conn = existingConn ?? DbConnectionFactory.CreateConnection();
        try
        {
            if (ownsConn) conn.Open();

            string roleName = string.Empty;
            using (var rCmd = new SqlCommand("SELECT RoleName FROM dbo.Roles WHERE RoleId = @RoleId;", conn))
            {
                rCmd.Parameters.AddWithValue("@RoleId", roleId);
                roleName = rCmd.ExecuteScalar()?.ToString() ?? string.Empty;
            }
            bool isAdminRole = string.Equals(AuthorizationService.NormalizeRoleName(roleName), RoleNames.Admin, StringComparison.OrdinalIgnoreCase);

            const string sql = """
                SELECT p.ModuleCode, p.ActionCode
                FROM dbo.Permissions p
                LEFT JOIN dbo.RolePermissions rp ON rp.PermissionId = p.PermissionId AND rp.RoleId = @RoleId
                LEFT JOIN dbo.UserPermissions up ON up.PermissionId = p.PermissionId AND up.UserId = @UserId
                WHERE COALESCE(up.IsAllowed, rp.IsGranted, 0) = 1;
                """;

            var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@RoleId", roleId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                string moduleCode = r.GetString(0);
                string actionCode = r.GetString(1);
                if (!isAdminRole && AuthorizationService.IsAdminRestrictedModule(moduleCode, actionCode))
                    continue;
                keys.Add(AuthorizationService.FormatKey(moduleCode, actionCode));
            }
            return keys;
        }
        finally
        {
            if (ownsConn) conn.Dispose();
        }
    }

    public List<RolePermissionMatrixItem> GetRoleMatrix(int roleId)
    {
        SessionContext.RequirePermission(ModuleCodes.Permissions, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT p.PermissionId, p.ModuleGroup, p.ModuleCode, p.ModuleName, p.ActionCode, p.ActionName,
                   ISNULL(rp.IsGranted, 0) AS IsGranted
            FROM dbo.Permissions p
            LEFT JOIN dbo.RolePermissions rp ON rp.PermissionId = p.PermissionId AND rp.RoleId = @RoleId
            ORDER BY p.ModuleGroup, p.ModuleName, p.PermissionId;
            """;

        var list = new List<RolePermissionMatrixItem>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@RoleId", roleId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new RolePermissionMatrixItem
            {
                PermissionId = r.GetInt32(0),
                ModuleGroup = r.GetString(1),
                ModuleCode = r.GetString(2),
                ModuleName = r.GetString(3),
                ActionCode = r.GetString(4),
                ActionName = r.GetString(5),
                IsGranted = r.GetBoolean(6)
            });
        }
        return list;
    }

    public void SaveRoleMatrix(int roleId, IEnumerable<(int PermissionId, bool IsGranted)> updates)
    {
        SessionContext.RequirePermission(ModuleCodes.Permissions, PermissionActions.Update);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            foreach (var (permId, isGranted) in updates)
            {
                const string sql = """
                    MERGE dbo.RolePermissions AS target
                    USING (SELECT @RoleId AS RoleId, @PermissionId AS PermissionId, @IsGranted AS IsGranted) AS src
                    ON target.RoleId = src.RoleId AND target.PermissionId = src.PermissionId
                    WHEN MATCHED THEN UPDATE SET IsGranted = src.IsGranted, UpdatedAt = SYSDATETIME()
                    WHEN NOT MATCHED THEN INSERT (RoleId, PermissionId, IsGranted) VALUES (src.RoleId, src.PermissionId, src.IsGranted);
                    """;
                using var cmd = new SqlCommand(sql, conn, tx);
                cmd.Parameters.AddWithValue("@RoleId", roleId);
                cmd.Parameters.AddWithValue("@PermissionId", permId);
                cmd.Parameters.AddWithValue("@IsGranted", isGranted);
                cmd.ExecuteNonQuery();
            }

            WriteAuditLog(conn, tx, ModuleCodes.Permissions, PermissionActions.Update, "Roles", roleId.ToString(), $"Cập nhật phân quyền mặc định cho vai trò #{roleId}");
            tx.Commit();

            if (SessionContext.CurrentUser?.RoleId == roleId)
            {
                SessionContext.SetPermissions(GetEffectivePermissionKeys(SessionContext.CurrentUser.UserId, roleId, conn));
            }
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public List<UserPermissionOverrideItem> GetUserOverrides(int userId, int roleId)
    {
        SessionContext.RequirePermission(ModuleCodes.Permissions, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT p.PermissionId, p.ModuleGroup, p.ModuleCode, p.ModuleName, p.ActionCode, p.ActionName,
                   ISNULL(rp.IsGranted, 0) AS RoleDefaultGranted,
                   up.IsAllowed AS UserOverride
            FROM dbo.Permissions p
            LEFT JOIN dbo.RolePermissions rp ON rp.PermissionId = p.PermissionId AND rp.RoleId = @RoleId
            LEFT JOIN dbo.UserPermissions up ON up.PermissionId = p.PermissionId AND up.UserId = @UserId
            ORDER BY p.ModuleGroup, p.ModuleName, p.PermissionId;
            """;

        var list = new List<UserPermissionOverrideItem>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserId", userId);
        cmd.Parameters.AddWithValue("@RoleId", roleId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new UserPermissionOverrideItem
            {
                PermissionId = r.GetInt32(0),
                ModuleGroup = r.GetString(1),
                ModuleCode = r.GetString(2),
                ModuleName = r.GetString(3),
                ActionCode = r.GetString(4),
                ActionName = r.GetString(5),
                RoleDefaultGranted = r.GetBoolean(6),
                UserOverride = r.IsDBNull(7) ? null : r.GetBoolean(7)
            });
        }
        return list;
    }

    public void SaveUserOverrides(int userId, int roleId, IEnumerable<(int PermissionId, bool? IsAllowed)> updates)
    {
        SessionContext.RequirePermission(ModuleCodes.Permissions, PermissionActions.Update);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            string roleName = string.Empty;
            using (var rCmd = new SqlCommand("SELECT RoleName FROM dbo.Roles WHERE RoleId = @RoleId;", conn, tx))
            {
                rCmd.Parameters.AddWithValue("@RoleId", roleId);
                roleName = rCmd.ExecuteScalar()?.ToString() ?? string.Empty;
            }
            bool isTargetAdmin = string.Equals(AuthorizationService.NormalizeRoleName(roleName), RoleNames.Admin, StringComparison.OrdinalIgnoreCase);

            var permLookup = new Dictionary<int, (string ModuleCode, string ActionCode)>();
            using (var pCmd = new SqlCommand("SELECT PermissionId, ModuleCode, ActionCode FROM dbo.Permissions;", conn, tx))
            using (var pr = pCmd.ExecuteReader())
            {
                while (pr.Read()) permLookup[pr.GetInt32(0)] = (pr.GetString(1), pr.GetString(2));
            }

            foreach (var (permId, isAllowed) in updates)
            {
                if (isAllowed == true && !isTargetAdmin &&
                    permLookup.TryGetValue(permId, out var pa) &&
                    AuthorizationService.IsAdminRestrictedModule(pa.ModuleCode, pa.ActionCode))
                {
                    throw new InvalidOperationException(
                        $"Không thể cấp quyền cá nhân vượt giới hạn bảo mật Admin cho phân hệ '{pa.ModuleCode}:{pa.ActionCode}' trên vai trò '{roleName}'.");
                }

                if (!isAllowed.HasValue)
                {
                    using var delCmd = new SqlCommand(
                        "DELETE FROM dbo.UserPermissions WHERE UserId = @UserId AND PermissionId = @PermId;",
                        conn, tx);
                    delCmd.Parameters.AddWithValue("@UserId", userId);
                    delCmd.Parameters.AddWithValue("@PermId", permId);
                    delCmd.ExecuteNonQuery();
                }
                else
                {
                    const string mergeSql = """
                        MERGE dbo.UserPermissions AS target
                        USING (SELECT @UserId AS UserId, @PermId AS PermissionId, @IsAllowed AS IsAllowed) AS src
                        ON target.UserId = src.UserId AND target.PermissionId = src.PermissionId
                        WHEN MATCHED THEN UPDATE SET IsAllowed = src.IsAllowed, UpdatedAt = SYSDATETIME()
                        WHEN NOT MATCHED THEN INSERT (UserId, PermissionId, IsAllowed) VALUES (src.UserId, src.PermissionId, src.IsAllowed);
                        """;
                    using var cmd = new SqlCommand(mergeSql, conn, tx);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@PermId", permId);
                    cmd.Parameters.AddWithValue("@IsAllowed", isAllowed.Value);
                    cmd.ExecuteNonQuery();
                }
            }

            WriteAuditLog(conn, tx, ModuleCodes.Permissions, PermissionActions.Update, "Users", userId.ToString(), $"Cập nhật phân quyền chi tiết cho tài khoản #{userId}");
            tx.Commit();

            if (SessionContext.CurrentUser?.UserId == userId)
            {
                SessionContext.SetPermissions(GetEffectivePermissionKeys(userId, roleId, conn));
            }
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public static void WriteAuditLog(
        SqlConnection conn,
        SqlTransaction? tx,
        string moduleCode,
        string actionCode,
        string entityName,
        string? entityId,
        string summary)
    {
        const string sql = """
            INSERT INTO dbo.AuditLogs (UserId, Username, ModuleCode, ActionCode, EntityName, EntityId, Summary)
            VALUES (@UserId, @Username, @ModuleCode, @ActionCode, @EntityName, @EntityId, @Summary);
            """;
        using var cmd = new SqlCommand(sql, conn, tx);
        cmd.Parameters.AddWithValue("@UserId", SessionContext.CurrentUser?.UserId ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("@Username", SessionContext.CurrentUser?.Username ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("@ModuleCode", moduleCode);
        cmd.Parameters.AddWithValue("@ActionCode", actionCode);
        cmd.Parameters.AddWithValue("@EntityName", entityName);
        cmd.Parameters.AddWithValue("@EntityId", string.IsNullOrWhiteSpace(entityId) ? DBNull.Value : entityId);
        cmd.Parameters.AddWithValue("@Summary", summary.Length > 500 ? summary[..500] : summary);
        cmd.ExecuteNonQuery();
    }

    public List<AuditLogEntry> GetAuditLogs(string? search = null, int maxRows = 250)
    {
        SessionContext.RequirePermission(ModuleCodes.AuditLogs, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        string sql = """
            SELECT TOP (@MaxRows) AuditLogId, ISNULL(Username, N'system'), ModuleCode, ActionCode, EntityName, EntityId, Summary, CreatedAt
            FROM dbo.AuditLogs
            WHERE (@Search IS NULL OR Username LIKE @Search OR ModuleCode LIKE @Search OR EntityName LIKE @Search OR Summary LIKE @Search)
            ORDER BY AuditLogId DESC;
            """;
        var list = new List<AuditLogEntry>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MaxRows", Math.Clamp(maxRows, 10, 1000));
        cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : $"%{search.Trim()}%");
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AuditLogEntry
            {
                AuditLogId = r.GetInt64(0),
                Username = r.GetString(1),
                ModuleCode = r.GetString(2),
                ActionCode = r.GetString(3),
                EntityName = r.GetString(4),
                EntityId = r.IsDBNull(5) ? null : r.GetString(5),
                Summary = r.GetString(6),
                CreatedAt = r.GetDateTime(7)
            });
        }
        return list;
    }
}

using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using Microsoft.Data.SqlClient;

namespace BookstoreManagementSystem.Data;

public sealed class StaffAccountRepository
{
    public List<RoleItem> GetRoles()
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        var list = new List<RoleItem>();
        using var cmd = new SqlCommand("SELECT RoleId, RoleName, Description FROM dbo.Roles ORDER BY RoleId", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new RoleItem
            {
                RoleId = r.GetInt32(0),
                RoleName = r.GetString(1),
                Description = r.IsDBNull(2) ? null : r.GetString(2)
            });
        }
        return list;
    }

    public List<StaffMember> GetStaff(string? search = null)
    {
        SessionContext.RequirePermission(ModuleCodes.Staff, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT StaffId, StaffCode, FullName, Gender, DateOfBirth, Phone, Email, Address, Position, HireDate, IsActive
            FROM dbo.Staff
            WHERE (@Search IS NULL OR StaffCode LIKE @Search OR FullName LIKE @Search OR Phone LIKE @Search OR Position LIKE @Search)
            ORDER BY StaffId DESC;
            """;
        var list = new List<StaffMember>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : $"%{search.Trim()}%");
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new StaffMember
            {
                StaffId = r.GetInt32(0),
                StaffCode = r.GetString(1),
                FullName = r.GetString(2),
                Gender = r.GetString(3),
                DateOfBirth = r.IsDBNull(4) ? null : r.GetDateTime(4),
                Phone = r.IsDBNull(5) ? null : r.GetString(5),
                Email = r.IsDBNull(6) ? null : r.GetString(6),
                Address = r.IsDBNull(7) ? null : r.GetString(7),
                Position = r.GetString(8),
                HireDate = r.GetDateTime(9),
                IsActive = r.GetBoolean(10)
            });
        }
        return list;
    }

    public List<StaffMember> GetStaffForAccountLinking(int? includeStaffId = null)
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT StaffId, StaffCode, FullName, Gender, DateOfBirth, Phone, Email, Address, Position, HireDate, IsActive
            FROM dbo.Staff
            WHERE IsActive = 1 OR (@IncludeStaffId IS NOT NULL AND StaffId = @IncludeStaffId)
            ORDER BY FullName ASC, StaffCode ASC;
            """;
        var list = new List<StaffMember>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@IncludeStaffId", includeStaffId.HasValue ? includeStaffId.Value : DBNull.Value);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new StaffMember
            {
                StaffId = r.GetInt32(0),
                StaffCode = r.GetString(1),
                FullName = r.GetString(2),
                Gender = r.GetString(3),
                DateOfBirth = r.IsDBNull(4) ? null : r.GetDateTime(4),
                Phone = r.IsDBNull(5) ? null : r.GetString(5),
                Email = r.IsDBNull(6) ? null : r.GetString(6),
                Address = r.IsDBNull(7) ? null : r.GetString(7),
                Position = r.GetString(8),
                HireDate = r.GetDateTime(9),
                IsActive = r.GetBoolean(10)
            });
        }
        return list;
    }

    public int GetOrCreateStaffIdByName(string fullName, string defaultPosition)
    {
        string cleanName = fullName.Trim();
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        // Reuse existing active staff if exact full name matches
        const string findSql = "SELECT TOP 1 StaffId FROM dbo.Staff WHERE FullName = @Name AND IsActive = 1 ORDER BY StaffId;";
        using (var findCmd = new SqlCommand(findSql, conn))
        {
            findCmd.Parameters.AddWithValue("@Name", cleanName);
            object? existingId = findCmd.ExecuteScalar();
            if (existingId != null && existingId != DBNull.Value)
                return Convert.ToInt32(existingId);
        }

        // Generate next unique StaffCode (NV###)
        int seq = 1;
        using (var maxCmd = new SqlCommand("SELECT ISNULL(MAX(StaffId), 0) + 1 FROM dbo.Staff", conn))
            seq = Convert.ToInt32(maxCmd.ExecuteScalar());

        string code = $"NV{seq:D3}";
        while (true)
        {
            using var chk = new SqlCommand("SELECT COUNT(*) FROM dbo.Staff WHERE StaffCode = @Code", conn);
            chk.Parameters.AddWithValue("@Code", code);
            if (Convert.ToInt32(chk.ExecuteScalar()) == 0) break;
            seq++;
            code = $"NV{seq:D3}";
        }

        string pos = string.IsNullOrWhiteSpace(defaultPosition) ? "Nhân viên" : defaultPosition.Trim();
        const string insertSql = """
            INSERT INTO dbo.Staff (StaffCode, FullName, Gender, Position, HireDate, IsActive)
            VALUES (@Code, @FullName, N'Nữ', @Position, CAST(GETDATE() AS DATE), 1);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        using var insCmd = new SqlCommand(insertSql, conn);
        insCmd.Parameters.AddWithValue("@Code", code);
        insCmd.Parameters.AddWithValue("@FullName", cleanName);
        insCmd.Parameters.AddWithValue("@Position", pos);
        return Convert.ToInt32(insCmd.ExecuteScalar());
    }

    public void SaveStaff(StaffMember staff)
    {
        SessionContext.RequirePermission(
            ModuleCodes.Staff,
            staff.StaffId == 0 ? PermissionActions.Create : PermissionActions.Update);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        string sql = staff.StaffId == 0
            ? """
              INSERT INTO dbo.Staff (StaffCode, FullName, Gender, DateOfBirth, Phone, Email, Address, Position, HireDate, IsActive)
              VALUES (@Code, @Name, @Gender, @Dob, @Phone, @Email, @Address, @Position, @HireDate, @IsActive);
              """
            : """
              UPDATE dbo.Staff
              SET StaffCode = @Code, FullName = @Name, Gender = @Gender, DateOfBirth = @Dob,
                  Phone = @Phone, Email = @Email, Address = @Address, Position = @Position,
                  HireDate = @HireDate, IsActive = @IsActive
              WHERE StaffId = @Id;
              """;
        using var cmd = new SqlCommand(sql, conn);
        if (staff.StaffId != 0) cmd.Parameters.AddWithValue("@Id", staff.StaffId);
        cmd.Parameters.AddWithValue("@Code", staff.StaffCode.Trim());
        cmd.Parameters.AddWithValue("@Name", staff.FullName.Trim());
        cmd.Parameters.AddWithValue("@Gender", staff.Gender);
        cmd.Parameters.AddWithValue("@Dob", staff.DateOfBirth.HasValue ? staff.DateOfBirth.Value.Date : DBNull.Value);
        cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(staff.Phone) ? DBNull.Value : staff.Phone.Trim());
        cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(staff.Email) ? DBNull.Value : staff.Email.Trim());
        cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(staff.Address) ? DBNull.Value : staff.Address.Trim());
        cmd.Parameters.AddWithValue("@Position", staff.Position.Trim());
        cmd.Parameters.AddWithValue("@HireDate", staff.HireDate.Date);
        cmd.Parameters.AddWithValue("@IsActive", staff.IsActive);
        cmd.ExecuteNonQuery();
    }

    public void DeleteStaff(int staffId)
    {
        SessionContext.RequirePermission(ModuleCodes.Staff, PermissionActions.Delete);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var chk = new SqlCommand("SELECT COUNT(*) FROM dbo.Users WHERE StaffId = @Id", conn);
        chk.Parameters.AddWithValue("@Id", staffId);
        if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
            throw new InvalidOperationException("Không thể xóa nhân viên đang được liên kết với tài khoản đăng nhập.");
        using var cmd = new SqlCommand("DELETE FROM dbo.Staff WHERE StaffId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", staffId);
        cmd.ExecuteNonQuery();
    }

    public List<UserAccount> GetUserAccounts(string? search = null)
    {
        SessionContext.RequirePermission(ModuleCodes.Accounts, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT u.UserId, u.Username, u.RoleId, r.RoleName, u.StaffId, s.FullName AS StaffName,
                   u.IsActive, u.LastLoginAt, u.CreatedAt
            FROM dbo.Users u
            INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId
            LEFT JOIN dbo.Staff s ON u.StaffId = s.StaffId
            WHERE (@Search IS NULL OR u.Username LIKE @Search OR r.RoleName LIKE @Search OR s.FullName LIKE @Search)
            ORDER BY u.UserId;
            """;
        var list = new List<UserAccount>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : $"%{search.Trim()}%");
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new UserAccount
            {
                UserId = rd.GetInt32(0),
                Username = rd.GetString(1),
                RoleId = rd.GetInt32(2),
                RoleName = rd.GetString(3),
                StaffId = rd.IsDBNull(4) ? null : rd.GetInt32(4),
                StaffName = rd.IsDBNull(5) ? null : rd.GetString(5),
                IsActive = rd.GetBoolean(6),
                LastLoginAt = rd.IsDBNull(7) ? null : rd.GetDateTime(7),
                CreatedAt = rd.GetDateTime(8)
            });
        }
        return list;
    }

    public void SaveUserAccount(UserAccount account, string? plainPassword)
    {
        SessionContext.RequirePermission(
            ModuleCodes.Accounts,
            account.UserId == 0 ? PermissionActions.Create : PermissionActions.Update);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        if (account.UserId == 0)
        {
            if (string.IsNullOrWhiteSpace(plainPassword))
                throw new InvalidOperationException("Vui lòng nhập mật khẩu cho tài khoản mới.");

            var (hash, salt) = SecurityHelper.HashPassword(plainPassword);
            const string sql = """
                INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, RoleId, StaffId, IsActive)
                VALUES (@Username, @Hash, @Salt, @RoleId, @StaffId, @IsActive);
                """;
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Username", account.Username.Trim());
            cmd.Parameters.AddWithValue("@Hash", hash);
            cmd.Parameters.AddWithValue("@Salt", salt);
            cmd.Parameters.AddWithValue("@RoleId", account.RoleId);
            cmd.Parameters.AddWithValue("@StaffId", account.StaffId.HasValue ? account.StaffId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@IsActive", account.IsActive);
            cmd.ExecuteNonQuery();
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(plainPassword))
            {
                var (hash, salt) = SecurityHelper.HashPassword(plainPassword);
                const string sql = """
                    UPDATE dbo.Users
                    SET Username = @Username, PasswordHash = @Hash, PasswordSalt = @Salt,
                        RoleId = @RoleId, StaffId = @StaffId, IsActive = @IsActive
                    WHERE UserId = @UserId;
                    """;
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@UserId", account.UserId);
                cmd.Parameters.AddWithValue("@Username", account.Username.Trim());
                cmd.Parameters.AddWithValue("@Hash", hash);
                cmd.Parameters.AddWithValue("@Salt", salt);
                cmd.Parameters.AddWithValue("@RoleId", account.RoleId);
                cmd.Parameters.AddWithValue("@StaffId", account.StaffId.HasValue ? account.StaffId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", account.IsActive);
                cmd.ExecuteNonQuery();
            }
            else
            {
                const string sql = """
                    UPDATE dbo.Users
                    SET Username = @Username, RoleId = @RoleId, StaffId = @StaffId, IsActive = @IsActive
                    WHERE UserId = @UserId;
                    """;
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@UserId", account.UserId);
                cmd.Parameters.AddWithValue("@Username", account.Username.Trim());
                cmd.Parameters.AddWithValue("@RoleId", account.RoleId);
                cmd.Parameters.AddWithValue("@StaffId", account.StaffId.HasValue ? account.StaffId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", account.IsActive);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public void SetUserActiveStatus(int userId, bool isActive)
    {
        SessionContext.RequirePermission(ModuleCodes.Accounts, PermissionActions.Update);
        if (!isActive && SessionContext.CurrentUser?.UserId == userId)
            throw new InvalidOperationException("Không thể khóa tài khoản đang đăng nhập.");

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var cmd = new SqlCommand("UPDATE dbo.Users SET IsActive = @IsActive WHERE UserId = @Id;", conn);
        cmd.Parameters.AddWithValue("@IsActive", isActive);
        cmd.Parameters.AddWithValue("@Id", userId);
        cmd.ExecuteNonQuery();

        PermissionRepository.WriteAuditLog(
            conn,
            null,
            ModuleCodes.Accounts,
            PermissionActions.Update,
            "Users",
            userId.ToString(),
            isActive ? $"Mở khóa tài khoản #{userId}" : $"Khóa tài khoản #{userId}");
    }

    public void DeleteUserAccount(int userId)
    {
        SessionContext.RequirePermission(ModuleCodes.Accounts, PermissionActions.Delete);
        if (SessionContext.CurrentUser?.UserId == userId)
            throw new InvalidOperationException("Không thể xóa tài khoản đang đăng nhập.");

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var chk = new SqlCommand("SELECT COUNT(*) FROM dbo.Orders WHERE StaffUserId = @Id", conn);
        chk.Parameters.AddWithValue("@Id", userId);
        if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
            throw new InvalidOperationException("Tài khoản đã lập đơn hàng. Hãy chọn 'Khóa tài khoản' thay vì xóa.");

        using var cmd = new SqlCommand("DELETE FROM dbo.Users WHERE UserId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", userId);
        cmd.ExecuteNonQuery();
    }
}

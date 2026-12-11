using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using Microsoft.Data.SqlClient;

namespace BookstoreManagementSystem.Data;

public sealed class AuthRepository
{
    public UserSession? Authenticate(string username, string password, out string errorMessage)
        => Authenticate(username, password, out errorMessage, out _);

    public UserSession? Authenticate(string username, string password, out string errorMessage, out HashSet<string> permissions)
    {
        errorMessage = string.Empty;
        permissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT u.UserId, u.Username, u.PasswordHash, u.PasswordSalt, u.RoleId, r.RoleName,
                   u.StaffId, ISNULL(s.FullName, u.Username) AS FullName, u.IsActive
            FROM dbo.Users u
            INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId
            LEFT JOIN dbo.Staff s ON u.StaffId = s.StaffId
            WHERE u.Username = @Username;
            """;

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Username", username.Trim());

        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
        {
            errorMessage = "Tên đăng nhập không tồn tại.";
            return null;
        }

        bool isActive = reader.GetBoolean(reader.GetOrdinal("IsActive"));
        if (!isActive)
        {
            errorMessage = "Tài khoản này đã bị khóa. Vui lòng liên hệ quản trị viên.";
            return null;
        }

        string hash = reader.GetString(reader.GetOrdinal("PasswordHash"));
        string salt = reader.GetString(reader.GetOrdinal("PasswordSalt"));
        if (!SecurityHelper.VerifyPassword(password, hash, salt))
        {
            errorMessage = "Mật khẩu không chính xác.";
            return null;
        }

        var session = new UserSession
        {
            UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
            Username = reader.GetString(reader.GetOrdinal("Username")),
            RoleId = reader.GetInt32(reader.GetOrdinal("RoleId")),
            RoleName = reader.GetString(reader.GetOrdinal("RoleName")),
            StaffId = reader.IsDBNull(reader.GetOrdinal("StaffId")) ? null : reader.GetInt32(reader.GetOrdinal("StaffId")),
            FullName = reader.GetString(reader.GetOrdinal("FullName"))
        };

        reader.Close();

        using var updateCmd = new SqlCommand("UPDATE dbo.Users SET LastLoginAt = SYSDATETIME() WHERE UserId = @UserId", conn);
        updateCmd.Parameters.AddWithValue("@UserId", session.UserId);
        updateCmd.ExecuteNonQuery();

        permissions = new PermissionRepository().GetEffectivePermissionKeys(session.UserId, session.RoleId, conn);

        return session;
    }
}

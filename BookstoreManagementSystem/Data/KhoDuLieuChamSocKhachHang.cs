using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using Microsoft.Data.SqlClient;

namespace BookstoreManagementSystem.Data;

public sealed class CustomerCareRepository
{
    public List<CustomerCareNote> GetByCustomer(int customerId)
    {
        SessionContext.RequirePermission(ModuleCodes.CustomerCare, PermissionActions.View);

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT n.CareNoteId, n.CustomerId, c.FullName, n.UserId,
                   ISNULL(s.FullName, u.Username), n.ContactType, n.Content, n.CreatedAt, n.UpdatedAt
            FROM dbo.CustomerCareNotes n
            INNER JOIN dbo.Customers c ON c.CustomerId = n.CustomerId
            INNER JOIN dbo.Users u ON u.UserId = n.UserId
            LEFT JOIN dbo.Staff s ON s.StaffId = u.StaffId
            WHERE n.CustomerId = @CustomerId
            ORDER BY n.CreatedAt DESC;
            """;
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@CustomerId", customerId);
        using var rd = cmd.ExecuteReader();

        var items = new List<CustomerCareNote>();
        while (rd.Read())
        {
            items.Add(new CustomerCareNote
            {
                CareNoteId = rd.GetInt32(0),
                CustomerId = rd.GetInt32(1),
                CustomerName = rd.GetString(2),
                UserId = rd.GetInt32(3),
                StaffName = rd.GetString(4),
                ContactType = rd.GetString(5),
                Content = rd.GetString(6),
                CreatedAt = rd.GetDateTime(7),
                UpdatedAt = rd.GetDateTime(8)
            });
        }
        return items;
    }

    public void Save(int customerId, string contactType, string content)
    {
        SessionContext.RequirePermission(ModuleCodes.CustomerCare, PermissionActions.Create);
        if (customerId <= 0)
            throw new InvalidOperationException("Vui lòng chọn khách hàng.");
        if (string.IsNullOrWhiteSpace(content))
            throw new InvalidOperationException("Nội dung ghi chú không được để trống.");

        int userId = SessionContext.CurrentUser?.UserId
            ?? throw new UnauthorizedAccessException("Phiên làm việc chưa được xác thực.");

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            INSERT INTO dbo.CustomerCareNotes (CustomerId, UserId, ContactType, Content)
            VALUES (@CustomerId, @UserId, @ContactType, @Content);
            """;
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@CustomerId", customerId);
        cmd.Parameters.AddWithValue("@UserId", userId);
        cmd.Parameters.AddWithValue("@ContactType", contactType.Trim());
        cmd.Parameters.AddWithValue("@Content", content.Trim());
        cmd.ExecuteNonQuery();
    }

    public (int CustomerCount, decimal TotalSpent, int ActiveCards) GetOverview()
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT
                (SELECT COUNT(*) FROM dbo.Customers),
                (SELECT ISNULL(SUM(TotalSpent), 0) FROM dbo.Customers),
                (SELECT COUNT(*) FROM dbo.Customers WHERE ISNULL(CardStatus, N'ACTIVE') = N'ACTIVE');
            """;
        using var cmd = new SqlCommand(sql, conn);
        using var rd = cmd.ExecuteReader();
        rd.Read();
        return (rd.GetInt32(0), rd.GetDecimal(1), rd.GetInt32(2));
    }
}

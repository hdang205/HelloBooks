using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using Microsoft.Data.SqlClient;

namespace BookstoreManagementSystem.Data;

public sealed class CustomerRepository
{
    public PagedResult<Customer> GetPaged(string? search, string? tier, int pageNumber, int pageSize, bool activeCustomersOnly = false)
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        string where = "WHERE 1=1";
        if (activeCustomersOnly)
            where += " AND c.Status = @ActiveStatus";
        if (!string.IsNullOrWhiteSpace(search))
            where += " AND (c.CustomerCode LIKE @Search OR c.FullName LIKE @Search OR c.Phone LIKE @Search OR c.Email LIKE @Search)";
        if (!string.IsNullOrWhiteSpace(tier) && tier != "Tất cả")
            where += " AND c.MembershipTier = @Tier";

        int totalCount;
        using (var countCmd = new SqlCommand($"SELECT COUNT(*) FROM dbo.Customers c {where};", conn))
        {
            if (activeCustomersOnly) countCmd.Parameters.AddWithValue("@ActiveStatus", CustomerValidationAndTierService.CustomerStatusActive);
            if (!string.IsNullOrWhiteSpace(search)) countCmd.Parameters.AddWithValue("@Search", $"%{search.Trim()}%");
            if (!string.IsNullOrWhiteSpace(tier) && tier != "Tất cả") countCmd.Parameters.AddWithValue("@Tier", tier);
            totalCount = Convert.ToInt32(countCmd.ExecuteScalar());
        }

        string sql = $"""
            SELECT c.CustomerId, c.CustomerCode, c.FullName, c.Gender, c.DateOfBirth, c.Phone, c.Email, c.Address,
                   c.Points, c.TotalSpent, c.MembershipTier, c.JoinDate, c.Status, c.Notes,
                   (SELECT COUNT(*) FROM dbo.Orders o WHERE o.CustomerId = c.CustomerId) AS OrderCount,
                   ISNULL(c.CardStatus, N'ACTIVE') AS CardStatus,
                   c.CardIssuedAt
            FROM dbo.Customers c
            {where}
            ORDER BY c.CustomerId DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

        var items = new List<Customer>();
        using (var cmd = new SqlCommand(sql, conn))
        {
            if (activeCustomersOnly) cmd.Parameters.AddWithValue("@ActiveStatus", CustomerValidationAndTierService.CustomerStatusActive);
            if (!string.IsNullOrWhiteSpace(search)) cmd.Parameters.AddWithValue("@Search", $"%{search.Trim()}%");
            if (!string.IsNullOrWhiteSpace(tier) && tier != "Tất cả") cmd.Parameters.AddWithValue("@Tier", tier);
            cmd.Parameters.AddWithValue("@Offset", Math.Max(0, (pageNumber - 1) * pageSize));
            cmd.Parameters.AddWithValue("@PageSize", pageSize);

            using var rd = cmd.ExecuteReader();
            while (rd.Read()) items.Add(MapCustomer(rd));
        }

        return new PagedResult<Customer>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public List<Customer> GetAllActive()
    {
        return GetPaged(null, "Tất cả", 1, 1000, activeCustomersOnly: true).Items;
    }

    public Customer? GetById(int customerId)
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT c.CustomerId, c.CustomerCode, c.FullName, c.Gender, c.DateOfBirth, c.Phone, c.Email, c.Address,
                   c.Points, c.TotalSpent, c.MembershipTier, c.JoinDate, c.Status, c.Notes,
                   (SELECT COUNT(*) FROM dbo.Orders o WHERE o.CustomerId = c.CustomerId) AS OrderCount,
                   ISNULL(c.CardStatus, N'ACTIVE') AS CardStatus,
                   c.CardIssuedAt
            FROM dbo.Customers c
            WHERE c.CustomerId = @Id;
            """;
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", customerId);
        using var rd = cmd.ExecuteReader();
        return rd.Read() ? MapCustomer(rd) : null;
    }

    public string GenerateNextCode()
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var maxCmd = new SqlCommand("SELECT ISNULL(MAX(CustomerId), 0) + 1 FROM dbo.Customers;", conn);
        int seq = Math.Max(1, Convert.ToInt32(maxCmd.ExecuteScalar()));

        for (int attempt = 0; attempt < 500; attempt++)
        {
            string candidate = $"KH{seq + attempt:D3}";
            using var existsCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Customers WHERE CustomerCode = @Code;", conn);
            existsCmd.Parameters.AddWithValue("@Code", candidate);
            if (Convert.ToInt32(existsCmd.ExecuteScalar()) == 0)
                return candidate;
        }

        return $"KH{DateTime.Now:yyMMddHHmmss}";
    }

    public bool IsPhoneExists(string rawPhone, int excludeCustomerId = 0)
    {
        string normalized = CustomerValidationAndTierService.NormalizeVietnamPhone(rawPhone);
        if (string.IsNullOrWhiteSpace(normalized)) return false;
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Customers WHERE Phone = @Phone AND CustomerId <> @ExcludeId;", conn);
        cmd.Parameters.AddWithValue("@Phone", normalized);
        cmd.Parameters.AddWithValue("@ExcludeId", excludeCustomerId);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public void Save(Customer customer)
    {
        bool isNew = customer.CustomerId == 0;
        SessionContext.RequirePermission(
            ModuleCodes.Customers,
            isNew ? PermissionActions.Create : PermissionActions.Update);

        if (!CustomerValidationAndTierService.TryValidateRequiredText(customer.CustomerCode, "Mã khách hàng", out string cleanedCode, out string codeErr))
            throw new InvalidOperationException(codeErr);
        if (!CustomerValidationAndTierService.TryValidateRequiredText(customer.FullName, "Họ và tên", out string cleanedName, out string nameErr))
            throw new InvalidOperationException(nameErr);
        if (!CustomerValidationAndTierService.TryValidatePhone(customer.Phone, out string normalizedPhone, out string phoneErr))
            throw new InvalidOperationException(phoneErr);
        if (!CustomerValidationAndTierService.TryValidateEmail(customer.Email, out string? normalizedEmail, out string emailErr))
            throw new InvalidOperationException(emailErr);
        if (customer.Address != null && customer.Address.Length > 0 && string.IsNullOrWhiteSpace(customer.Address))
            throw new InvalidOperationException("Địa chỉ không được chỉ chứa khoảng trắng.");
        if (customer.Points < 0)
            throw new InvalidOperationException("Điểm tích lũy không được âm.");

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        using (var dupCode = new SqlCommand("SELECT COUNT(*) FROM dbo.Customers WHERE CustomerCode = @Code AND CustomerId <> @Id;", conn))
        {
            dupCode.Parameters.AddWithValue("@Code", cleanedCode);
            dupCode.Parameters.AddWithValue("@Id", customer.CustomerId);
            if (Convert.ToInt32(dupCode.ExecuteScalar()) > 0)
                throw new InvalidOperationException($"Mã khách hàng '{cleanedCode}' đã tồn tại.");
        }

        using (var dupPhone = new SqlCommand("SELECT COUNT(*) FROM dbo.Customers WHERE Phone = @Phone AND CustomerId <> @Id;", conn))
        {
            dupPhone.Parameters.AddWithValue("@Phone", normalizedPhone);
            dupPhone.Parameters.AddWithValue("@Id", customer.CustomerId);
            if (Convert.ToInt32(dupPhone.ExecuteScalar()) > 0)
                throw new InvalidOperationException($"Số điện thoại '{normalizedPhone}' đã được sử dụng cho khách hàng khác.");
        }

        var settings = new ReportSettingsRepository().GetSettings(conn, null);
        customer.CustomerCode = cleanedCode;
        customer.FullName = cleanedName;
        customer.Phone = normalizedPhone;
        customer.Email = normalizedEmail;
        customer.Address = string.IsNullOrWhiteSpace(customer.Address) ? null : customer.Address.Trim();
        customer.Status = string.IsNullOrWhiteSpace(customer.Status)
            ? CustomerValidationAndTierService.CustomerStatusActive
            : customer.Status.Trim();
        customer.MembershipTier = CustomerValidationAndTierService.ResolveMembershipTier(customer.Points, settings);

        if (isNew)
        {
            // Newly registered cards ALWAYS initialize as ACTIVE (never auto-locked).
            customer.CardStatus = CustomerValidationAndTierService.CardStatusActive;
            customer.CardIssuedAt ??= DateTime.Now;
            if (customer.JoinDate == default) customer.JoinDate = DateTime.Today;

            const string sql = """
                INSERT INTO dbo.Customers
                (CustomerCode, FullName, Gender, DateOfBirth, Phone, Email, Address, Points, TotalSpent, MembershipTier, JoinDate, Status, Notes, CardStatus, CardIssuedAt)
                VALUES
                (@CustomerCode, @FullName, @Gender, @DateOfBirth, @Phone, @Email, @Address, @Points, @TotalSpent, @MembershipTier, @JoinDate, @Status, @Notes, @CardStatus, @CardIssuedAt);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """;
            using var cmd = new SqlCommand(sql, conn);
            BindParams(cmd, customer);
            customer.CustomerId = Convert.ToInt32(cmd.ExecuteScalar());
            PermissionRepository.WriteAuditLog(conn, null, ModuleCodes.Customers, PermissionActions.Create, "Customers", customer.CustomerCode,
                $"Mở thẻ khách hàng {customer.CustomerCode} ({customer.FullName}), SĐT={customer.Phone}, Điểm={customer.Points}, Hạng={customer.MembershipTier}, CardStatus={customer.CardStatus}");
        }
        else
        {
            string existingCardStatus = CustomerValidationAndTierService.CardStatusActive;
            using (var curCmd = new SqlCommand("SELECT ISNULL(CardStatus, N'ACTIVE') FROM dbo.Customers WHERE CustomerId = @Id;", conn))
            {
                curCmd.Parameters.AddWithValue("@Id", customer.CustomerId);
                existingCardStatus = curCmd.ExecuteScalar()?.ToString() ?? CustomerValidationAndTierService.CardStatusActive;
            }

            string targetCardStatus = string.Equals(customer.CardStatus, CustomerValidationAndTierService.CardStatusLocked, StringComparison.OrdinalIgnoreCase)
                ? CustomerValidationAndTierService.CardStatusLocked
                : CustomerValidationAndTierService.CardStatusActive;

            if (!string.Equals(existingCardStatus, targetCardStatus, StringComparison.OrdinalIgnoreCase))
            {
                SessionContext.RequirePermission(ModuleCodes.Customers, PermissionActions.Approve);
            }
            customer.CardStatus = targetCardStatus;

            const string sql = """
                UPDATE dbo.Customers
                SET CustomerCode = @CustomerCode,
                    FullName = @FullName,
                    Gender = @Gender,
                    DateOfBirth = @DateOfBirth,
                    Phone = @Phone,
                    Email = @Email,
                    Address = @Address,
                    Points = @Points,
                    TotalSpent = @TotalSpent,
                    MembershipTier = @MembershipTier,
                    Status = @Status,
                    Notes = @Notes,
                    CardStatus = @CardStatus
                WHERE CustomerId = @CustomerId;
                """;
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CustomerId", customer.CustomerId);
            BindParams(cmd, customer);
            cmd.ExecuteNonQuery();
            PermissionRepository.WriteAuditLog(conn, null, ModuleCodes.Customers, PermissionActions.Update, "Customers", customer.CustomerCode,
                $"Cập nhật KH {customer.CustomerCode} ({customer.FullName}), Điểm={customer.Points}, Hạng={customer.MembershipTier}, Trạng thái KH={customer.Status}, CardStatus={customer.CardStatus}");
        }
    }

    public void SetCardStatus(int customerId, string cardStatus)
    {
        SessionContext.RequirePermission(ModuleCodes.Customers, PermissionActions.Approve);
        string normalized = string.Equals(cardStatus, CustomerValidationAndTierService.CardStatusLocked, StringComparison.OrdinalIgnoreCase)
            ? CustomerValidationAndTierService.CardStatusLocked
            : CustomerValidationAndTierService.CardStatusActive;

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var cmd = new SqlCommand("UPDATE dbo.Customers SET CardStatus = @CardStatus WHERE CustomerId = @Id;", conn);
        cmd.Parameters.AddWithValue("@CardStatus", normalized);
        cmd.Parameters.AddWithValue("@Id", customerId);
        int rows = cmd.ExecuteNonQuery();
        if (rows == 0)
            throw new InvalidOperationException("Không tìm thấy khách hàng để cập nhật trạng thái thẻ.");

        PermissionRepository.WriteAuditLog(conn, null, ModuleCodes.Customers, PermissionActions.Approve, "Customers", customerId.ToString(),
            $"Đổi trạng thái thẻ thành {normalized}");
    }

    public static void SyncAllMembershipTiers(SqlConnection conn, SqlTransaction? tx, SystemSettingsModel settings)
    {
        const string sql = """
            UPDATE dbo.Customers
            SET MembershipTier = CASE
                WHEN Points >= @Diamond THEN N'Kim cương'
                WHEN Points >= @Gold THEN N'Vàng'
                WHEN Points >= @Silver THEN N'Bạc'
                ELSE N'Đồng'
            END;
            """;
        using var cmd = new SqlCommand(sql, conn, tx);
        cmd.Parameters.AddWithValue("@Diamond", settings.TierDiamondMinPoints);
        cmd.Parameters.AddWithValue("@Gold", settings.TierGoldMinPoints);
        cmd.Parameters.AddWithValue("@Silver", settings.TierSilverMinPoints);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int customerId)
    {
        SessionContext.RequirePermission(ModuleCodes.Customers, PermissionActions.Delete);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var chk = new SqlCommand("SELECT COUNT(*) FROM dbo.Orders WHERE CustomerId = @Id", conn);
        chk.Parameters.AddWithValue("@Id", customerId);
        if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
            throw new InvalidOperationException("Không thể xóa khách hàng đã có lịch sử mua hàng.");
        using var cmd = new SqlCommand("DELETE FROM dbo.Customers WHERE CustomerId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", customerId);
        cmd.ExecuteNonQuery();
    }

    private static void BindParams(SqlCommand cmd, Customer c)
    {
        cmd.Parameters.AddWithValue("@CustomerCode", c.CustomerCode.Trim());
        cmd.Parameters.AddWithValue("@FullName", c.FullName.Trim());
        cmd.Parameters.AddWithValue("@Gender", c.Gender);
        cmd.Parameters.AddWithValue("@DateOfBirth", c.DateOfBirth.HasValue ? c.DateOfBirth.Value.Date : DBNull.Value);
        cmd.Parameters.AddWithValue("@Phone", c.Phone.Trim());
        cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(c.Email) ? DBNull.Value : c.Email.Trim());
        cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(c.Address) ? DBNull.Value : c.Address.Trim());
        cmd.Parameters.AddWithValue("@Points", c.Points);
        cmd.Parameters.AddWithValue("@TotalSpent", c.TotalSpent);
        cmd.Parameters.AddWithValue("@MembershipTier", c.MembershipTier);
        cmd.Parameters.AddWithValue("@JoinDate", c.JoinDate.Date);
        cmd.Parameters.AddWithValue("@Status", c.Status);
        cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(c.Notes) ? DBNull.Value : c.Notes.Trim());
        cmd.Parameters.AddWithValue("@CardStatus", c.CardStatus);
        cmd.Parameters.AddWithValue("@CardIssuedAt", c.CardIssuedAt ?? DateTime.Now);
    }

    private static Customer MapCustomer(SqlDataReader rd) => new()
    {
        CustomerId = rd.GetInt32(0),
        CustomerCode = rd.GetString(1),
        FullName = rd.GetString(2),
        Gender = rd.GetString(3),
        DateOfBirth = rd.IsDBNull(4) ? null : rd.GetDateTime(4),
        Phone = rd.GetString(5),
        Email = rd.IsDBNull(6) ? null : rd.GetString(6),
        Address = rd.IsDBNull(7) ? null : rd.GetString(7),
        Points = rd.GetInt32(8),
        TotalSpent = rd.GetDecimal(9),
        MembershipTier = rd.GetString(10),
        JoinDate = rd.GetDateTime(11),
        Status = rd.GetString(12),
        Notes = rd.IsDBNull(13) ? null : rd.GetString(13),
        OrderCount = rd.GetInt32(14),
        CardStatus = rd.IsDBNull(15) ? CustomerValidationAndTierService.CardStatusActive : rd.GetString(15),
        CardIssuedAt = rd.IsDBNull(16) ? null : rd.GetDateTime(16)
    };
}

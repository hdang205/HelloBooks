using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BookstoreManagementSystem.Data;

public sealed class ReportSettingsRepository
{
    public static event Action<SystemSettingsModel>? SettingsUpdated;

    public static void NotifySettingsUpdated(SystemSettingsModel settings)
    {
        SettingsUpdated?.Invoke(settings);
    }

    public SystemSettingsModel GetSettings()
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        return GetSettings(conn, null);
    }

    public SystemSettingsModel GetSettings(SqlConnection conn, SqlTransaction? tx)
    {
        var model = new SystemSettingsModel();
        using var cmd = new SqlCommand("SELECT SettingKey, SettingValue FROM dbo.SystemSettings", conn, tx);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            string key = r.GetString(0);
            string val = r.GetString(1);
            switch (key)
            {
                case "StoreName": if (!string.IsNullOrWhiteSpace(val)) model.StoreName = val; break;
                case "StoreAddress": model.StoreAddress = val; break;
                case "StorePhone": model.StorePhone = val; break;
                case "StoreEmail": model.StoreEmail = val; break;
                case "PointEarnRate": if (decimal.TryParse(val, out decimal per)) model.PointEarnRate = per; break;
                case "PointRedeemValue": if (decimal.TryParse(val, out decimal val2)) model.PointRedeemValue = val2; break;
                case "TierBronzeMinPoints": if (int.TryParse(val, out int tb)) model.TierBronzeMinPoints = tb; break;
                case "TierSilverMinPoints": if (int.TryParse(val, out int ts)) model.TierSilverMinPoints = ts; break;
                case "TierGoldMinPoints": if (int.TryParse(val, out int tg)) model.TierGoldMinPoints = tg; break;
                case "TierDiamondMinPoints": if (int.TryParse(val, out int td)) model.TierDiamondMinPoints = td; break;
                case "BankName": model.BankName = val; break;
                case "BankBin": model.BankBin = val; break;
                case "BankAccountNumber": model.BankAccountNumber = val; break;
                case "BankAccountHolder": model.BankAccountHolder = val; break;
                case "BankTransferTemplate": if (!string.IsNullOrWhiteSpace(val)) model.BankTransferTemplate = val; break;
            }
        }
        return model;
    }

    public void SaveSettings(SystemSettingsModel model)
    {
        SessionContext.RequirePermission(ModuleCodes.Settings, PermissionActions.Update);
        if (model.TierBronzeMinPoints < 0 ||
            model.TierSilverMinPoints <= model.TierBronzeMinPoints ||
            model.TierGoldMinPoints <= model.TierSilverMinPoints ||
            model.TierDiamondMinPoints <= model.TierGoldMinPoints)
        {
            throw new InvalidOperationException("Ngưỡng điểm hạng thẻ phải tăng dần: Đồng < Bạc < Vàng < Kim cương.");
        }

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        var pairs = new Dictionary<string, string>
        {
            ["StoreName"] = model.StoreName.Trim(),
            ["StoreAddress"] = model.StoreAddress.Trim(),
            ["StorePhone"] = model.StorePhone.Trim(),
            ["StoreEmail"] = model.StoreEmail.Trim(),
            ["PointEarnRate"] = model.PointEarnRate.ToString("0"),
            ["PointRedeemValue"] = model.PointRedeemValue.ToString("0"),
            ["TierBronzeMinPoints"] = model.TierBronzeMinPoints.ToString(),
            ["TierSilverMinPoints"] = model.TierSilverMinPoints.ToString(),
            ["TierGoldMinPoints"] = model.TierGoldMinPoints.ToString(),
            ["TierDiamondMinPoints"] = model.TierDiamondMinPoints.ToString(),
            ["BankName"] = model.BankName.Trim(),
            ["BankBin"] = model.BankBin.Trim(),
            ["BankAccountNumber"] = model.BankAccountNumber.Trim(),
            ["BankAccountHolder"] = model.BankAccountHolder.Trim(),
            ["BankTransferTemplate"] = string.IsNullOrWhiteSpace(model.BankTransferTemplate)
                ? "THANHTOAN {OrderCode}"
                : model.BankTransferTemplate.Trim()
        };

        foreach (var kv in pairs)
        {
            const string sql = """
                MERGE dbo.SystemSettings AS target
                USING (SELECT @Key AS SettingKey, @Val AS SettingValue) AS src
                ON target.SettingKey = src.SettingKey
                WHEN MATCHED THEN UPDATE SET SettingValue = src.SettingValue, UpdatedAt = SYSDATETIME()
                WHEN NOT MATCHED THEN INSERT (SettingKey, SettingValue) VALUES (src.SettingKey, src.SettingValue);
                """;
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Key", kv.Key);
            cmd.Parameters.AddWithValue("@Val", kv.Value);
            cmd.ExecuteNonQuery();
        }

        var refreshed = GetSettings(conn, null);
        CustomerRepository.SyncAllMembershipTiers(conn, null, refreshed);
        NotifySettingsUpdated(refreshed);
    }

    public DataTable GetReportTable(string reportType, DateTime fromDate, DateTime toDate)
    {
        DateTime start = fromDate.Date;
        DateTime endExclusive = toDate.Date.AddDays(1);
        if (start >= endExclusive)
            throw new ArgumentException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        string sql = reportType switch
        {
            "Top sách bán chạy" => """
                SELECT TOP 25 b.BookCode AS [Mã sách], b.Title AS [Tên sách],
                       c.CategoryName AS [Thể loại],
                       ISNULL(SUM(CASE WHEN o.OrderId IS NOT NULL THEN od.Quantity ELSE 0 END), 0) AS [Tổng SL bán],
                       ISNULL(SUM(CASE WHEN o.OrderId IS NOT NULL THEN od.TotalPrice ELSE 0 END), 0) AS [Tổng doanh thu],
                       b.AvailableCopies AS [Tồn kho]
                FROM dbo.Books b
                INNER JOIN dbo.Categories c ON b.CategoryId = c.CategoryId
                LEFT JOIN dbo.OrderDetails od ON b.BookId = od.BookId
                LEFT JOIN dbo.Orders o ON od.OrderId = o.OrderId
                    AND o.Status = N'Đã thanh toán'
                    AND o.OrderDate >= @FromDate AND o.OrderDate < @ToDateExclusive
                GROUP BY b.BookCode, b.Title, c.CategoryName, b.AvailableCopies
                ORDER BY [Tổng SL bán] DESC, b.Title ASC;
                """,
            "Thống kê khách hàng VIP" => """
                SELECT TOP 25 c.CustomerCode AS [Mã KH], c.FullName AS [Họ tên], c.Phone AS [Điện thoại],
                       c.MembershipTier AS [Hạng thẻ], c.Points AS [Điểm tích lũy],
                       COUNT(o.OrderId) AS [Số đơn hàng], ISNULL(SUM(o.FinalAmount), 0) AS [Tổng chi tiêu]
                FROM dbo.Customers c
                LEFT JOIN dbo.Orders o ON c.CustomerId = o.CustomerId
                    AND o.Status = N'Đã thanh toán'
                    AND o.OrderDate >= @FromDate AND o.OrderDate < @ToDateExclusive
                GROUP BY c.CustomerCode, c.FullName, c.Phone, c.MembershipTier, c.Points
                ORDER BY [Tổng chi tiêu] DESC;
                """,
            _ => """
                SELECT o.OrderCode AS [Mã hóa đơn],
                       ISNULL(c.CustomerCode, N'KHLE') AS [Mã KH],
                       ISNULL(c.FullName, N'Khách lẻ') AS [Khách hàng],
                       ISNULL(c.Phone, N'') AS [Số điện thoại],
                       o.OrderDate AS [Thời gian],
                       o.TotalAmount AS [Tiền hàng], o.DiscountAmount AS [Giảm giá], o.FinalAmount AS [Thanh toán],
                       o.PointsEarned AS [Điểm cộng], o.PointsUsed AS [Điểm dùng]
                FROM dbo.Orders o
                LEFT JOIN dbo.Customers c ON o.CustomerId = c.CustomerId
                WHERE o.Status = N'Đã thanh toán'
                  AND o.OrderDate >= @FromDate AND o.OrderDate < @ToDateExclusive
                ORDER BY o.OrderDate DESC;
                """
        };

        var dt = new DataTable();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@FromDate", start);
        cmd.Parameters.AddWithValue("@ToDateExclusive", endExclusive);
        using var adapter = new SqlDataAdapter(cmd);
        adapter.Fill(dt);
        return dt;
    }
}

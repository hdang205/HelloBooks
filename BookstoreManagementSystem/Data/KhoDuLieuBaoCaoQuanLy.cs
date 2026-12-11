using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BookstoreManagementSystem.Data;

public sealed class ManagerReportRepository
{
    public ManagerComprehensiveStats GetComprehensiveStats(DateTime fromDate, DateTime toDate)
    {
        SessionContext.RequirePermission(ModuleCodes.ManagerDashboard, PermissionActions.View);
        DateTime start = fromDate.Date;
        DateTime endExcl = toDate.Date.AddDays(1);

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT
                -- Sales
                (SELECT ISNULL(SUM(FinalAmount), 0) FROM dbo.Orders WHERE Status = N'Đã thanh toán' AND CAST(OrderDate AS DATE) = CAST(GETDATE() AS DATE)) AS RevenueToday,
                (SELECT ISNULL(SUM(FinalAmount), 0) FROM dbo.Orders WHERE Status = N'Đã thanh toán' AND OrderDate >= @From AND OrderDate < @To) AS GrossRevenuePeriod,
                (SELECT COUNT(*) FROM dbo.Orders WHERE OrderDate >= @From AND OrderDate < @To) AS TotalOrdersPeriod,
                (SELECT ISNULL(SUM(od.Quantity), 0) FROM dbo.OrderDetails od INNER JOIN dbo.Orders o ON od.OrderId = o.OrderId WHERE o.Status = N'Đã thanh toán' AND o.OrderDate >= @From AND o.OrderDate < @To) AS BooksSoldPeriod,
                (SELECT ISNULL(SUM(FinalAmount), 0) FROM dbo.Orders WHERE Status = N'Đã thanh toán' AND ISNULL(PaymentMethod, N'CASH') = N'CASH' AND OrderDate >= @From AND OrderDate < @To) AS CashPeriod,
                (SELECT ISNULL(SUM(FinalAmount), 0) FROM dbo.Orders WHERE Status = N'Đã thanh toán' AND PaymentMethod IN (N'BANK_TRANSFER_QR', N'BANK_TRANSFER') AND OrderDate >= @From AND OrderDate < @To) AS TransferPeriod,
                (SELECT COUNT(*) FROM dbo.Orders WHERE Status = N'Đã thanh toán' AND OrderDate >= @From AND OrderDate < @To) AS PaidOrdersPeriod,

                -- Warehouse
                (SELECT COUNT(*) FROM dbo.Books) AS TotalTitles,
                (SELECT ISNULL(SUM(AvailableCopies), 0) FROM dbo.Books) AS TotalStock,
                (SELECT COUNT(*) FROM dbo.Books WHERE AvailableCopies > 0 AND AvailableCopies <= 5) AS LowStock,
                (SELECT COUNT(*) FROM dbo.Books WHERE AvailableCopies <= 0) AS OutOfStock,
                (SELECT ISNULL(SUM(AvailableCopies * ISNULL(CostPrice, 0)), 0) FROM dbo.Books) AS InventoryCostVal,
                (SELECT ISNULL(SUM(AvailableCopies * Price), 0) FROM dbo.Books) AS InventoryRetailVal,
                (SELECT COUNT(*) FROM dbo.PurchaseImports WHERE Status = N'COMPLETED' AND ImportDate >= @From AND ImportDate < @To) AS ImportsPeriod,
                (SELECT COUNT(*) FROM dbo.StockExports WHERE Status = N'COMPLETED' AND ExportDate >= @From AND ExportDate < @To) AS ExportsPeriod,
                (SELECT COUNT(*) FROM dbo.StockAudits WHERE AuditDate >= @From AND AuditDate < @To) AS AuditsPeriod,

                -- Accounting
                (SELECT ISNULL(SUM(Amount), 0) FROM dbo.CashReceipts WHERE Status = N'COMPLETED' AND ReceiptDate >= @From AND ReceiptDate < @To) AS TotalReceiptsPeriod,
                (SELECT ISNULL(SUM(Amount), 0) FROM dbo.CashPayments WHERE Status = N'COMPLETED' AND PaymentDate >= @From AND PaymentDate < @To) AS TotalPaymentsPeriod,
                (SELECT ISNULL(SUM(RemainingAmount), 0) FROM dbo.DebtRecords WHERE DebtType = N'PAYABLE' AND Status IN (N'UNPAID', N'PARTIAL', N'OVERDUE')) AS TotalAP,
                (SELECT ISNULL(SUM(RemainingAmount), 0) FROM dbo.DebtRecords WHERE DebtType = N'RECEIVABLE' AND Status IN (N'UNPAID', N'PARTIAL', N'OVERDUE')) AS TotalAR,
                (SELECT ISNULL(SUM(cp.Amount), 0) FROM dbo.CashPayments cp INNER JOIN dbo.AccountingCategories ac ON cp.AccountingCategoryId = ac.CategoryId
                 WHERE cp.Status = N'COMPLETED' AND ac.CategoryCode <> N'CHI_NHAPHANG' AND cp.PaymentDate >= @From AND cp.PaymentDate < @To) AS OperatingExpensesPeriod,
                (SELECT ISNULL(SUM(AdjustmentAmount), 0) FROM dbo.OrderAdjustments WHERE Status = N'COMPLETED' AND CreatedAt >= @From AND CreatedAt < @To) AS AdjustmentsPeriod,
                (SELECT ISNULL(SUM(od.Quantity * ISNULL(b.CostPrice, 0)), 0)
                 FROM dbo.OrderDetails od INNER JOIN dbo.Orders o ON od.OrderId = o.OrderId INNER JOIN dbo.Books b ON od.BookId = b.BookId
                 WHERE o.Status = N'Đã thanh toán' AND o.OrderDate >= @From AND o.OrderDate < @To) AS EstCogsPeriod,
                (SELECT COUNT(*)
                 FROM dbo.OrderDetails od INNER JOIN dbo.Orders o ON od.OrderId = o.OrderId INNER JOIN dbo.Books b ON od.BookId = b.BookId
                 WHERE o.Status = N'Đã thanh toán' AND o.OrderDate >= @From AND o.OrderDate < @To AND (b.CostPrice IS NULL OR b.CostPrice <= 0)) AS MissingCostCount,

                -- Staff & Accounts
                (SELECT COUNT(*) FROM dbo.Staff WHERE IsActive = 1) AS ActiveStaffCount,
                (SELECT COUNT(*) FROM dbo.Users WHERE IsActive = 1) AS ActiveAccountCount,
                (SELECT COUNT(*) FROM dbo.Users u INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId WHERE u.IsActive = 1 AND r.RoleName IN (N'Nhân viên bán hàng', N'Nhân viên')) AS SalesAccCount,
                (SELECT COUNT(*) FROM dbo.Users u INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId WHERE u.IsActive = 1 AND r.RoleName = N'Nhân viên kho') AS WarehouseAccCount,
                (SELECT COUNT(*) FROM dbo.Users u INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId WHERE u.IsActive = 1 AND r.RoleName = N'Kế toán') AS AccountantAccCount;
            """;

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", start);
        cmd.Parameters.AddWithValue("@To", endExcl);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return new ManagerComprehensiveStats();

        decimal grossRev = r.GetDecimal(1);
        decimal adjustments = r.GetDecimal(21);
        decimal netRev = Math.Max(0, grossRev - adjustments);
        decimal operatingExp = r.GetDecimal(20);
        decimal estCogs = r.GetDecimal(22);

        return new ManagerComprehensiveStats
        {
            RevenueToday = r.GetDecimal(0),
            RevenuePeriod = netRev,
            TotalOrdersCount = r.GetInt32(2),
            TotalBooksSold = r.GetInt32(3),
            CashCollected = r.GetDecimal(4),
            TransferCollected = r.GetDecimal(5),
            PaidOrdersCount = r.GetInt32(6),

            TotalBookTitles = r.GetInt32(7),
            TotalStockCopies = r.GetInt32(8),
            LowStockCount = r.GetInt32(9),
            OutOfStockCount = r.GetInt32(10),
            InventoryCostValue = r.GetDecimal(11),
            InventoryRetailValue = r.GetDecimal(12),
            ImportsCountPeriod = r.GetInt32(13),
            ExportsCountPeriod = r.GetInt32(14),
            AuditsCountPeriod = r.GetInt32(15),

            TotalReceiptsPeriod = r.GetDecimal(16),
            TotalPaymentsPeriod = r.GetDecimal(17),
            AccountsPayableTotal = r.GetDecimal(18),
            AccountsReceivableTotal = r.GetDecimal(19),
            OperatingExpensesPeriod = operatingExp,
            EstimatedProfitPeriod = netRev - estCogs - operatingExp,
            HasCostBasisForAllSoldItems = r.GetInt32(23) == 0,

            TotalStaffCount = r.GetInt32(24),
            ActiveAccountsCount = r.GetInt32(25),
            SalesStaffAccountsCount = r.GetInt32(26),
            WarehouseStaffAccountsCount = r.GetInt32(27),
            AccountantAccountsCount = r.GetInt32(28)
        };
    }

    public DataTable GetSalesTrackingOrders(DateTime from, DateTime to, string? search = null)
    {
        SessionContext.RequirePermission(ModuleCodes.ManagerTrackSales, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT o.OrderCode AS [Mã hóa đơn],
                   o.OrderDate AS [Thời gian],
                   ISNULL(st.FullName, u.Username) AS [Nhân viên bán],
                   ISNULL(c.FullName, N'Khách lẻ') AS [Khách hàng],
                   CASE WHEN o.PaymentMethod = N'BANK_TRANSFER_QR' THEN N'Chuyển khoản QR' ELSE N'Tiền mặt' END AS [Phương thức],
                   o.TotalAmount AS [Tiền hàng],
                   o.DiscountAmount AS [Giảm giá],
                   o.FinalAmount AS [Thanh toán],
                   o.Status AS [Trạng thái]
            FROM dbo.Orders o
            INNER JOIN dbo.Users u ON o.StaffUserId = u.UserId
            LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
            LEFT JOIN dbo.Customers c ON o.CustomerId = c.CustomerId
            WHERE o.OrderDate >= @From AND o.OrderDate < @To
              AND (@Search IS NULL OR o.OrderCode LIKE @Search OR c.FullName LIKE @Search OR st.FullName LIKE @Search)
            ORDER BY o.OrderDate DESC;
            """;
        var dt = new DataTable();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", from.Date);
        cmd.Parameters.AddWithValue("@To", to.Date.AddDays(1));
        cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : $"%{search.Trim()}%");
        using var adapter = new SqlDataAdapter(cmd);
        adapter.Fill(dt);
        return dt;
    }

    public DataTable GetWarehouseTrackingMovements(DateTime from, DateTime to, string? typeFilter = null)
    {
        SessionContext.RequirePermission(ModuleCodes.ManagerTrackWarehouse, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT MovementDate AS [Thời gian], MovementType AS [Nghiệp vụ], DocumentCode AS [Chứng từ],
                   BookCode AS [Mã sách], BookTitle AS [Tên sách], QuantityDelta AS [Biến động], ActorName AS [Người thực hiện], Note AS [Ghi chú]
            FROM (
                SELECT pi.ImportDate AS MovementDate, N'Nhập kho' AS MovementType, pi.ImportCode AS DocumentCode,
                       b.BookCode, b.Title AS BookTitle, pid.Quantity AS QuantityDelta, ISNULL(st.FullName, u.Username) AS ActorName, pi.Notes AS Note
                FROM dbo.PurchaseImportDetails pid
                INNER JOIN dbo.PurchaseImports pi ON pid.ImportId = pi.ImportId
                INNER JOIN dbo.Books b ON pid.BookId = b.BookId
                INNER JOIN dbo.Users u ON pi.CreatedByUserId = u.UserId
                LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
                WHERE pi.Status = N'COMPLETED'
                UNION ALL
                SELECT se.ExportDate, N'Xuất kho', se.ExportCode, b.BookCode, b.Title, -sed.Quantity, ISNULL(st.FullName, u.Username), se.ExportType
                FROM dbo.StockExportDetails sed
                INNER JOIN dbo.StockExports se ON sed.ExportId = se.ExportId
                INNER JOIN dbo.Books b ON sed.BookId = b.BookId
                INNER JOIN dbo.Users u ON se.CreatedByUserId = u.UserId
                LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
                WHERE se.Status = N'COMPLETED'
                UNION ALL
                SELECT o.OrderDate, N'Bán POS', o.OrderCode, b.BookCode, b.Title, -od.Quantity, ISNULL(st.FullName, u.Username), o.Notes
                FROM dbo.OrderDetails od
                INNER JOIN dbo.Orders o ON od.OrderId = o.OrderId
                INNER JOIN dbo.Books b ON od.BookId = b.BookId
                INNER JOIN dbo.Users u ON o.StaffUserId = u.UserId
                LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
                WHERE o.Status = N'Đã thanh toán'
                UNION ALL
                SELECT sa.AuditDate, N'Kiểm kê', sa.AuditCode, b.BookCode, b.Title, sad.DiscrepancyQty, ISNULL(st.FullName, u.Username), sad.Note
                FROM dbo.StockAuditDetails sad
                INNER JOIN dbo.StockAudits sa ON sad.AuditId = sa.AuditId
                INNER JOIN dbo.Books b ON sad.BookId = b.BookId
                INNER JOIN dbo.Users u ON sa.CreatedByUserId = u.UserId
                LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
                WHERE sa.ApplyStockAdjustment = 1 AND sad.DiscrepancyQty <> 0
            ) t
            WHERE t.MovementDate >= @From AND t.MovementDate < @To
              AND (@Type IS NULL OR t.MovementType = @Type)
            ORDER BY t.MovementDate DESC;
            """;
        var dt = new DataTable();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", from.Date);
        cmd.Parameters.AddWithValue("@To", to.Date.AddDays(1));
        cmd.Parameters.AddWithValue("@Type", string.IsNullOrWhiteSpace(typeFilter) || typeFilter == "Tất cả" ? DBNull.Value : typeFilter);
        using var adapter = new SqlDataAdapter(cmd);
        adapter.Fill(dt);
        return dt;
    }

    public DataTable GetAccountingTrackingLedger(DateTime from, DateTime to, string kind)
    {
        SessionContext.RequirePermission(ModuleCodes.ManagerTrackAccounting, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        string sql = kind switch
        {
            "Công nợ hiện hành" => """
                SELECT d.DebtCode AS [Mã công nợ],
                       CASE WHEN d.DebtType = N'PAYABLE' THEN N'Phải trả NCC' ELSE N'Phải thu KH' END AS [Loại],
                       COALESCE(s.SupplierName, c.FullName, N'-') AS [Đối tác],
                       d.ReferenceCode AS [Chứng từ],
                       d.OriginalAmount AS [Tổng nợ], d.PaidAmount AS [Đã trả], d.RemainingAmount AS [Còn lại],
                       d.DueDate AS [Hạn thanh toán], d.Status AS [Trạng thái]
                FROM dbo.DebtRecords d
                LEFT JOIN dbo.Suppliers s ON d.SupplierId = s.SupplierId
                LEFT JOIN dbo.Customers c ON d.CustomerId = c.CustomerId
                ORDER BY d.DebtId DESC;
                """,
            "Phiếu chi tiền" => """
                SELECT cp.PaymentCode AS [Mã phiếu chi], cp.PaymentDate AS [Ngày chi],
                       ac.CategoryName AS [Khoản mục], cp.ReceiverName AS [Đơn vị nhận],
                       cp.Amount AS [Số tiền], cp.PaymentMethod AS [Phương thức], cp.Status AS [Trạng thái], cp.Notes AS [Ghi chú]
                FROM dbo.CashPayments cp
                INNER JOIN dbo.AccountingCategories ac ON cp.AccountingCategoryId = ac.CategoryId
                WHERE cp.PaymentDate >= @From AND cp.PaymentDate < @To
                ORDER BY cp.PaymentDate DESC;
                """,
            _ => """
                SELECT cr.ReceiptCode AS [Mã phiếu thu], cr.ReceiptDate AS [Ngày thu],
                       ac.CategoryName AS [Khoản mục], cr.PayerName AS [Người nộp],
                       cr.Amount AS [Số tiền], cr.PaymentMethod AS [Phương thức],
                       CASE WHEN cr.IsAutoGenerated = 1 THEN N'POS tự động' ELSE N'Thủ công' END AS [Nguồn],
                       cr.Status AS [Trạng thái]
                FROM dbo.CashReceipts cr
                INNER JOIN dbo.AccountingCategories ac ON cr.AccountingCategoryId = ac.CategoryId
                WHERE cr.ReceiptDate >= @From AND cr.ReceiptDate < @To
                ORDER BY cr.ReceiptDate DESC;
                """
        };

        var dt = new DataTable();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", from.Date);
        cmd.Parameters.AddWithValue("@To", to.Date.AddDays(1));
        using var adapter = new SqlDataAdapter(cmd);
        adapter.Fill(dt);
        return dt;
    }

    public DataTable GetInventoryReport()
    {
        SessionContext.RequirePermission(ModuleCodes.InventoryReports, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT b.BookCode AS [Mã sách],
                   b.Title AS [Tên sách],
                   c.CategoryName AS [Danh mục],
                   b.AvailableCopies AS [Tồn hiện tại],
                   ISNULL(b.CostPrice, 0) AS [Giá vốn ĐV],
                   b.Price AS [Giá bán],
                   (b.AvailableCopies * ISNULL(b.CostPrice, 0)) AS [Giá trị tồn theo vốn],
                   (b.AvailableCopies * b.Price) AS [Giá trị tồn theo bán],
                   b.Status AS [Trạng thái]
            FROM dbo.Books b
            INNER JOIN dbo.Categories c ON b.CategoryId = c.CategoryId
            ORDER BY b.AvailableCopies ASC, b.Title ASC;
            """;

        var dt = new DataTable();
        using var cmd = new SqlCommand(sql, conn);
        using var adapter = new SqlDataAdapter(cmd);
        adapter.Fill(dt);
        return dt;
    }

    public DataTable GetSalesActivityReport(DateTime from, DateTime to)
    {
        if (!SessionContext.HasPermission(ModuleCodes.SalesReports, PermissionActions.View) &&
            !SessionContext.HasPermission(ModuleCodes.ManagerTrackSales, PermissionActions.View))
        {
            SessionContext.RequirePermission(ModuleCodes.SalesReports, PermissionActions.View);
        }

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT u.Username AS [Tài khoản],
                   ISNULL(st.FullName, u.Username) AS [Nhân viên bán],
                   COUNT(o.OrderId) AS [Số đơn hàng],
                   ISNULL(SUM(o.TotalAmount), 0) AS [Tổng tiền hàng],
                   ISNULL(SUM(o.DiscountAmount), 0) AS [Tổng giảm giá],
                   ISNULL(SUM(o.FinalAmount), 0) AS [Doanh thu thực],
                   ISNULL(SUM(CASE WHEN ISNULL(o.PaymentMethod, N'CASH') = N'CASH' THEN o.FinalAmount ELSE 0 END), 0) AS [Thu tiền mặt],
                   ISNULL(SUM(CASE WHEN o.PaymentMethod IN (N'BANK_TRANSFER_QR', N'BANK_TRANSFER') THEN o.FinalAmount ELSE 0 END), 0) AS [Thu QR]
            FROM dbo.Orders o
            INNER JOIN dbo.Users u ON o.StaffUserId = u.UserId
            LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
            WHERE o.Status = N'Đã thanh toán'
              AND o.OrderDate >= @From AND o.OrderDate < @To
            GROUP BY u.Username, st.FullName
            ORDER BY [Doanh thu thực] DESC;
            """;

        var dt = new DataTable();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", from.Date);
        cmd.Parameters.AddWithValue("@To", to.Date.AddDays(1));
        using var adapter = new SqlDataAdapter(cmd);
        adapter.Fill(dt);
        return dt;
    }

    public DataTable GetBusinessEfficiencyByCategoryReport(DateTime from, DateTime to)
    {
        SessionContext.RequirePermission(ModuleCodes.BusinessReports, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT c.CategoryName AS [Danh mục sách],
                   ISNULL(SUM(od.Quantity), 0) AS [Số lượng bán],
                   ISNULL(SUM(od.TotalPrice), 0) AS [Doanh thu theo đầu sách],
                   ISNULL(SUM(od.Quantity * ISNULL(b.CostPrice, 0)), 0) AS [Giá vốn ước tính],
                   ISNULL(SUM(od.TotalPrice) - SUM(od.Quantity * ISNULL(b.CostPrice, 0)), 0) AS [Lãi gộp ước tính*]
            FROM dbo.OrderDetails od
            INNER JOIN dbo.Orders o ON od.OrderId = o.OrderId
            INNER JOIN dbo.Books b ON od.BookId = b.BookId
            INNER JOIN dbo.Categories c ON b.CategoryId = c.CategoryId
            WHERE o.Status = N'Đã thanh toán'
              AND o.OrderDate >= @From AND o.OrderDate < @To
            GROUP BY c.CategoryName
            ORDER BY [Doanh thu theo đầu sách] DESC;
            """;

        var dt = new DataTable();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", from.Date);
        cmd.Parameters.AddWithValue("@To", to.Date.AddDays(1));
        using var adapter = new SqlDataAdapter(cmd);
        adapter.Fill(dt);
        return dt;
    }
}

using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BookstoreManagementSystem.Data;

public sealed class AccountingRepository
{
    public AccountingDashboardStats GetDashboardStats(DateTime fromDate, DateTime toDate)
    {
        SessionContext.RequirePermission(ModuleCodes.AccDashboard, PermissionActions.View);
        DateTime start = fromDate.Date;
        DateTime endExcl = toDate.Date.AddDays(1);

        bool canRevenue = SessionContext.HasPermission(ModuleCodes.AccInvoices, PermissionActions.View) ||
                          SessionContext.HasPermission(ModuleCodes.AccReportRevenue, PermissionActions.View);
        bool canReceipts = SessionContext.HasPermission(ModuleCodes.AccReceipts, PermissionActions.View) ||
                           SessionContext.HasPermission(ModuleCodes.AccCashbook, PermissionActions.View);
        bool canExpenses = SessionContext.HasPermission(ModuleCodes.AccPayments, PermissionActions.View) ||
                           SessionContext.HasPermission(ModuleCodes.AccCashbook, PermissionActions.View) ||
                           SessionContext.HasPermission(ModuleCodes.AccReportExpense, PermissionActions.View);
        bool canProfit = canRevenue && canExpenses;
        bool canDebts = SessionContext.HasPermission(ModuleCodes.AccDebts, PermissionActions.View);
        bool canReconciliation = SessionContext.HasPermission(ModuleCodes.AccReconciliation, PermissionActions.View);

        var stats = new AccountingDashboardStats
        {
            CanViewRevenue = canRevenue,
            CanViewReceipts = canReceipts,
            CanViewExpenses = canExpenses,
            CanViewProfit = canProfit,
            CanViewDebts = canDebts,
            CanViewReconciliation = canReconciliation,
            HasCostBasisForAllSoldItems = true
        };

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        if (canRevenue)
        {
            const string revSql = """
                SELECT
                    (SELECT ISNULL(SUM(FinalAmount), 0) FROM dbo.Orders WHERE Status = N'Đã thanh toán' AND ISNULL(PaymentStatus, N'PAID') = N'PAID' AND CAST(OrderDate AS DATE) = CAST(GETDATE() AS DATE)),
                    (SELECT ISNULL(SUM(FinalAmount), 0) FROM dbo.Orders WHERE Status = N'Đã thanh toán' AND ISNULL(PaymentStatus, N'PAID') = N'PAID' AND OrderDate >= @From AND OrderDate < @To),
                    (SELECT ISNULL(SUM(AdjustmentAmount), 0) FROM dbo.OrderAdjustments WHERE Status = N'COMPLETED' AND CreatedAt >= @From AND CreatedAt < @To);
                """;
            using var cmd = new SqlCommand(revSql, conn);
            cmd.Parameters.AddWithValue("@From", start);
            cmd.Parameters.AddWithValue("@To", endExcl);
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                stats.RevenueToday = r.GetDecimal(0);
                stats.RevenuePeriod = Math.Max(0, r.GetDecimal(1) - r.GetDecimal(2));
            }
        }

        if (canReceipts)
        {
            const string recSql = """
                SELECT
                    (SELECT ISNULL(SUM(Amount), 0) FROM dbo.CashReceipts WHERE Status = N'COMPLETED' AND PaymentMethod = N'CASH' AND ReceiptDate >= @From AND ReceiptDate < @To),
                    (SELECT ISNULL(SUM(Amount), 0) FROM dbo.CashReceipts WHERE Status = N'COMPLETED' AND PaymentMethod IN (N'BANK_TRANSFER_QR', N'BANK_TRANSFER') AND ReceiptDate >= @From AND ReceiptDate < @To);
                """;
            using var cmd = new SqlCommand(recSql, conn);
            cmd.Parameters.AddWithValue("@From", start);
            cmd.Parameters.AddWithValue("@To", endExcl);
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                stats.CashCollectedPeriod = r.GetDecimal(0);
                stats.QrCollectedPeriod = r.GetDecimal(1);
            }
        }

        if (canExpenses)
        {
            const string expSql = """
                SELECT
                    (SELECT ISNULL(SUM(cp.Amount), 0)
                     FROM dbo.CashPayments cp
                     INNER JOIN dbo.AccountingCategories ac ON cp.AccountingCategoryId = ac.CategoryId
                     WHERE cp.Status = N'COMPLETED'
                       AND ac.CategoryCode <> N'CHI_NHAPHANG'
                       AND cp.PaymentDate >= @From AND cp.PaymentDate < @To),
                    (SELECT ISNULL(SUM(cp.Amount), 0)
                     FROM dbo.CashPayments cp
                     INNER JOIN dbo.AccountingCategories ac ON cp.AccountingCategoryId = ac.CategoryId
                     WHERE cp.Status = N'COMPLETED'
                       AND ac.CategoryCode = N'CHI_NHAPHANG'
                       AND cp.PaymentDate >= @From AND cp.PaymentDate < @To);
                """;
            using var cmd = new SqlCommand(expSql, conn);
            cmd.Parameters.AddWithValue("@From", start);
            cmd.Parameters.AddWithValue("@To", endExcl);
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                stats.OperatingExpensesPeriod = r.GetDecimal(0);
                stats.SupplierImportPaidPeriod = r.GetDecimal(1);
            }
        }

        if (canProfit)
        {
            const string cogsSql = """
                SELECT
                    (SELECT ISNULL(SUM(od.Quantity * ISNULL(b.CostPrice, 0)), 0)
                     FROM dbo.OrderDetails od
                     INNER JOIN dbo.Orders o ON od.OrderId = o.OrderId
                     INNER JOIN dbo.Books b ON od.BookId = b.BookId
                     WHERE o.Status = N'Đã thanh toán' AND o.OrderDate >= @From AND o.OrderDate < @To),
                    (SELECT COUNT(*)
                     FROM dbo.OrderDetails od
                     INNER JOIN dbo.Orders o ON od.OrderId = o.OrderId
                     INNER JOIN dbo.Books b ON od.BookId = b.BookId
                     WHERE o.Status = N'Đã thanh toán' AND o.OrderDate >= @From AND o.OrderDate < @To AND (b.CostPrice IS NULL OR b.CostPrice <= 0));
                """;
            using var cmd = new SqlCommand(cogsSql, conn);
            cmd.Parameters.AddWithValue("@From", start);
            cmd.Parameters.AddWithValue("@To", endExcl);
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                stats.EstimatedCogsPeriod = r.GetDecimal(0);
                stats.HasCostBasisForAllSoldItems = r.GetInt32(1) == 0;
                stats.EstimatedProfitPeriod = stats.RevenuePeriod - stats.EstimatedCogsPeriod - stats.OperatingExpensesPeriod;
            }
        }

        if (canDebts)
        {
            const string debtSql = """
                SELECT
                    (SELECT ISNULL(SUM(RemainingAmount), 0) FROM dbo.DebtRecords WHERE DebtType = N'RECEIVABLE' AND Status IN (N'UNPAID', N'PARTIAL', N'OVERDUE')),
                    (SELECT ISNULL(SUM(RemainingAmount), 0) FROM dbo.DebtRecords WHERE DebtType = N'PAYABLE' AND Status IN (N'UNPAID', N'PARTIAL', N'OVERDUE'));
                """;
            using var cmd = new SqlCommand(debtSql, conn);
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                stats.AccountsReceivableTotal = r.GetDecimal(0);
                stats.AccountsPayableTotal = r.GetDecimal(1);
            }
        }

        if (canReconciliation)
        {
            const string recSql = """
                SELECT
                    (SELECT COUNT(*) FROM dbo.Orders o LEFT JOIN dbo.ReconciliationRecords rr ON o.OrderId = rr.OrderId
                     WHERE o.Status = N'Đã thanh toán' AND ISNULL(rr.Status, N'PENDING') = N'PENDING'),
                    (SELECT ISNULL(SUM(o.FinalAmount), 0) FROM dbo.Orders o LEFT JOIN dbo.ReconciliationRecords rr ON o.OrderId = rr.OrderId
                     WHERE o.Status = N'Đã thanh toán' AND ISNULL(rr.Status, N'PENDING') = N'PENDING');
                """;
            using var cmd = new SqlCommand(recSql, conn);
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                stats.UnreconciledCount = r.GetInt32(0);
                stats.UnreconciledAmount = r.GetDecimal(1);
            }
        }

        return stats;
    }

    public List<ChartPoint> GetDailyRevenueChart(DateTime fromDate, DateTime toDate)
    {
        SessionContext.RequirePermission(ModuleCodes.AccDashboard, PermissionActions.View);
        if (!SessionContext.HasPermission(ModuleCodes.AccInvoices, PermissionActions.View) &&
            !SessionContext.HasPermission(ModuleCodes.AccReportRevenue, PermissionActions.View))
            return new();
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT TOP 14 FORMAT(CAST(OrderDate AS DATE), 'dd/MM') AS Label, SUM(FinalAmount) AS Val
            FROM dbo.Orders
            WHERE Status = N'Đã thanh toán' AND ISNULL(PaymentStatus, N'PAID') = N'PAID' AND OrderDate >= @From AND OrderDate < @To
            GROUP BY CAST(OrderDate AS DATE)
            ORDER BY CAST(OrderDate AS DATE) ASC;
            """;
        var list = new List<ChartPoint>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", fromDate.Date);
        cmd.Parameters.AddWithValue("@To", toDate.Date.AddDays(1));
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new ChartPoint { Label = r.GetString(0), Value = r.GetDecimal(1) });
        return list;
    }

    public List<ChartPoint> GetMonthlyCashflowChart(int months = 6)
    {
        SessionContext.RequirePermission(ModuleCodes.AccDashboard, PermissionActions.View);
        bool canReceipts = SessionContext.HasPermission(ModuleCodes.AccReceipts, PermissionActions.View) ||
                           SessionContext.HasPermission(ModuleCodes.AccCashbook, PermissionActions.View);
        bool canExpenses = SessionContext.HasPermission(ModuleCodes.AccPayments, PermissionActions.View) ||
                           SessionContext.HasPermission(ModuleCodes.AccCashbook, PermissionActions.View) ||
                           SessionContext.HasPermission(ModuleCodes.AccReportExpense, PermissionActions.View);
        if (!canReceipts || !canExpenses) return new();
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            WITH M AS (SELECT 0 AS O UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5),
            RM AS (
                SELECT YEAR(DATEADD(MONTH, -O, GETDATE())) AS Y,
                       MONTH(DATEADD(MONTH, -O, GETDATE())) AS Mo,
                       FORMAT(DATEADD(MONTH, -O, GETDATE()), 'MM/yyyy') AS Label
                FROM M WHERE O < @Months
            )
            SELECT RM.Label,
                   ISNULL((SELECT SUM(Amount) FROM dbo.CashReceipts cr WHERE cr.Status = N'COMPLETED' AND YEAR(cr.ReceiptDate) = RM.Y AND MONTH(cr.ReceiptDate) = RM.Mo), 0) AS CashIn,
                   ISNULL((SELECT SUM(Amount) FROM dbo.CashPayments cp WHERE cp.Status = N'COMPLETED' AND YEAR(cp.PaymentDate) = RM.Y AND MONTH(cp.PaymentDate) = RM.Mo), 0) AS CashOut
            FROM RM
            ORDER BY RM.Y, RM.Mo;
            """;
        var list = new List<ChartPoint>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Months", months);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            string label = r.GetString(0);
            decimal cashIn = r.GetDecimal(1);
            decimal cashOut = r.GetDecimal(2);
            list.Add(new ChartPoint { Label = label, Value = cashIn - cashOut });
        }
        return list;
    }

    public List<ChartPoint> GetPaymentMethodDistribution(DateTime fromDate, DateTime toDate)
    {
        SessionContext.RequirePermission(ModuleCodes.AccDashboard, PermissionActions.View);
        if (!SessionContext.HasPermission(ModuleCodes.AccInvoices, PermissionActions.View) &&
            !SessionContext.HasPermission(ModuleCodes.AccReportRevenue, PermissionActions.View))
            return new();
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT CASE WHEN ISNULL(PaymentMethod, N'CASH') = N'BANK_TRANSFER_QR' THEN N'Chuyển khoản QR' ELSE N'Tiền mặt' END AS MethodLabel,
                   ISNULL(SUM(FinalAmount), 0) AS Val
            FROM dbo.Orders
            WHERE Status = N'Đã thanh toán' AND ISNULL(PaymentStatus, N'PAID') = N'PAID' AND OrderDate >= @From AND OrderDate < @To
            GROUP BY CASE WHEN ISNULL(PaymentMethod, N'CASH') = N'BANK_TRANSFER_QR' THEN N'Chuyển khoản QR' ELSE N'Tiền mặt' END;
            """;
        var list = new List<ChartPoint>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", fromDate.Date);
        cmd.Parameters.AddWithValue("@To", toDate.Date.AddDays(1));
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new ChartPoint { Label = r.GetString(0), Value = r.GetDecimal(1) });
        return list;
    }

    public List<ChartPoint> GetExpenseByCategoryChart(DateTime fromDate, DateTime toDate)
    {
        SessionContext.RequirePermission(ModuleCodes.AccDashboard, PermissionActions.View);
        if (!SessionContext.HasPermission(ModuleCodes.AccPayments, PermissionActions.View) &&
            !SessionContext.HasPermission(ModuleCodes.AccCashbook, PermissionActions.View) &&
            !SessionContext.HasPermission(ModuleCodes.AccReportExpense, PermissionActions.View))
            return new();
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT TOP 6 ac.CategoryName, ISNULL(SUM(cp.Amount), 0) AS Val
            FROM dbo.CashPayments cp
            INNER JOIN dbo.AccountingCategories ac ON cp.AccountingCategoryId = ac.CategoryId
            WHERE cp.Status = N'COMPLETED' AND cp.PaymentDate >= @From AND cp.PaymentDate < @To
            GROUP BY ac.CategoryName
            ORDER BY Val DESC;
            """;
        var list = new List<ChartPoint>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", fromDate.Date);
        cmd.Parameters.AddWithValue("@To", toDate.Date.AddDays(1));
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new ChartPoint { Label = r.GetString(0), Value = r.GetDecimal(1) });
        return list;
    }

    public List<ChartPoint> GetDebtOverviewChart()
    {
        SessionContext.RequirePermission(ModuleCodes.AccDashboard, PermissionActions.View);
        if (!SessionContext.HasPermission(ModuleCodes.AccDebts, PermissionActions.View))
            return new();
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT
                (SELECT ISNULL(SUM(RemainingAmount), 0) FROM dbo.DebtRecords WHERE DebtType = N'PAYABLE' AND Status IN (N'UNPAID', N'PARTIAL', N'OVERDUE')) AS AP,
                (SELECT ISNULL(SUM(RemainingAmount), 0) FROM dbo.DebtRecords WHERE DebtType = N'RECEIVABLE' AND Status IN (N'UNPAID', N'PARTIAL', N'OVERDUE')) AS AR,
                (SELECT ISNULL(SUM(PaidAmount), 0) FROM dbo.DebtRecords WHERE Status <> N'CANCELLED') AS PaidTotal;
            """;
        using var cmd = new SqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return new();
        return new List<ChartPoint>
        {
            new() { Label = "Phải trả NCC", Value = r.GetDecimal(0) },
            new() { Label = "Phải thu KH", Value = r.GetDecimal(1) },
            new() { Label = "Đã thanh toán", Value = r.GetDecimal(2) }
        };
    }

    // --- 1. HÓA ĐƠN BÁN HÀNG (READ-ONLY + LOGGED ADJUSTMENT) ---
    public List<OrderStaffFilterOption> GetOrderStaffFilterOptions()
    {
        SessionContext.RequirePermission(ModuleCodes.AccInvoices, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT DISTINCT u.UserId, ISNULL(st.FullName, u.Username) AS DisplayName
            FROM dbo.Orders o
            INNER JOIN dbo.Users u ON o.StaffUserId = u.UserId
            LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
            ORDER BY DisplayName;
            """;
        var list = new List<OrderStaffFilterOption>();
        using var cmd = new SqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new OrderStaffFilterOption
            {
                UserId = r.GetInt32(0),
                DisplayName = r.GetString(1)
            });
        }
        return list;
    }

    public List<OrderSummary> GetAccountingOrders(string? search, DateTime from, DateTime to, int? staffUserId, string? paymentMethod)
    {
        SessionContext.RequirePermission(ModuleCodes.AccInvoices, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT o.OrderId, o.OrderCode, o.CustomerId,
                   ISNULL(c.CustomerCode, N'KHLE') AS CustomerCode,
                   ISNULL(c.FullName, N'Khách lẻ') AS CustomerName,
                   ISNULL(c.Phone, N'') AS CustomerPhone,
                   o.OrderDate, o.TotalAmount, o.DiscountAmount, o.FinalAmount,
                   o.PointsEarned, o.PointsUsed, o.Status,
                   ISNULL(o.Notes, N'') + ISNULL(N' [NV: ' + ISNULL(st.FullName, u.Username) + N']', N'') AS Notes,
                   o.PaymentMethod, o.PaymentStatus, o.AmountReceived, o.ChangeAmount,
                   o.TransactionReference, o.PaymentDate,
                   (SELECT ISNULL(SUM(od.Quantity), 0) FROM dbo.OrderDetails od WHERE od.OrderId = o.OrderId) AS TotalItems
            FROM dbo.Orders o
            LEFT JOIN dbo.Customers c ON o.CustomerId = c.CustomerId
            INNER JOIN dbo.Users u ON o.StaffUserId = u.UserId
            LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
            WHERE o.OrderDate >= @From AND o.OrderDate < @To
              AND (@StaffId IS NULL OR o.StaffUserId = @StaffId)
              AND (@Method IS NULL OR ISNULL(o.PaymentMethod, N'CASH') = @Method)
              AND (@Search IS NULL OR o.OrderCode LIKE @Search OR c.FullName LIKE @Search OR c.Phone LIKE @Search OR st.FullName LIKE @Search)
            ORDER BY o.OrderDate DESC;
            """;
        var list = new List<OrderSummary>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", from.Date);
        cmd.Parameters.AddWithValue("@To", to.Date.AddDays(1));
        cmd.Parameters.AddWithValue("@StaffId", staffUserId.HasValue && staffUserId.Value > 0 ? staffUserId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@Method", string.IsNullOrWhiteSpace(paymentMethod) || paymentMethod == "Tất cả" ? DBNull.Value : paymentMethod);
        cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : $"%{search.Trim()}%");
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new OrderSummary
            {
                OrderId = r.GetInt32(0),
                OrderCode = r.GetString(1),
                CustomerId = r.IsDBNull(2) ? null : r.GetInt32(2),
                CustomerCode = r.GetString(3),
                CustomerName = r.GetString(4),
                CustomerPhone = r.GetString(5),
                OrderDate = r.GetDateTime(6),
                TotalAmount = r.GetDecimal(7),
                DiscountAmount = r.GetDecimal(8),
                FinalAmount = r.GetDecimal(9),
                PointsEarned = r.GetInt32(10),
                PointsUsed = r.GetInt32(11),
                Status = r.GetString(12),
                Notes = r.IsDBNull(13) ? null : r.GetString(13),
                PaymentMethod = r.IsDBNull(14) ? null : r.GetString(14),
                PaymentStatus = r.IsDBNull(15) ? "PAID" : r.GetString(15),
                AmountReceived = r.IsDBNull(16) ? 0 : r.GetDecimal(16),
                ChangeAmount = r.IsDBNull(17) ? 0 : r.GetDecimal(17),
                TransactionReference = r.IsDBNull(18) ? null : r.GetString(18),
                PaymentDate = r.IsDBNull(19) ? null : r.GetDateTime(19),
                TotalItems = r.GetInt32(20)
            });
        }
        return list;
    }

    public List<OrderAdjustmentItem> GetOrderAdjustments(int orderId)
    {
        SessionContext.RequirePermission(ModuleCodes.AccInvoices, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT oa.AdjustmentId, oa.AdjustmentCode, oa.OrderId, o.OrderCode, oa.AdjustmentType,
                   oa.AdjustmentAmount, oa.Reason, ISNULL(st.FullName, u.Username), oa.CreatedAt
            FROM dbo.OrderAdjustments oa
            INNER JOIN dbo.Orders o ON oa.OrderId = o.OrderId
            INNER JOIN dbo.Users u ON oa.CreatedByUserId = u.UserId
            LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
            WHERE oa.OrderId = @OrderId
            ORDER BY oa.AdjustmentId DESC;
            """;
        var list = new List<OrderAdjustmentItem>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@OrderId", orderId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new OrderAdjustmentItem
            {
                AdjustmentId = r.GetInt32(0),
                AdjustmentCode = r.GetString(1),
                OrderId = r.GetInt32(2),
                OrderCode = r.GetString(3),
                AdjustmentType = r.GetString(4),
                AdjustmentAmount = r.GetDecimal(5),
                Reason = r.GetString(6),
                CreatedByName = r.GetString(7),
                CreatedAt = r.GetDateTime(8)
            });
        }
        return list;
    }

    public string CreateOrderAdjustment(int orderId, string adjustmentType, decimal amount, string paymentMethod, string reason)
    {
        SessionContext.RequirePermission(ModuleCodes.AccInvoices, PermissionActions.Create);
        SessionContext.RequirePermission(ModuleCodes.AccInvoices, PermissionActions.Approve);
        if (amount <= 0) throw new InvalidOperationException("Số tiền điều chỉnh/hoàn trả phải lớn hơn 0.");
        if (string.IsNullOrWhiteSpace(reason)) throw new InvalidOperationException("Vui lòng nhập lý do điều chỉnh.");

        int userId = SessionContext.CurrentUser!.UserId;
        string adjCode = $"DC{DateTime.Now:yyMMddHHmmss}{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";
        string payCode = $"PC-{adjCode}";

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            decimal finalAmt;
            string orderCode;
            string payerName;
            using (var oCmd = new SqlCommand(
                "SELECT o.OrderCode, o.FinalAmount, ISNULL(c.FullName, N'Khách lẻ') FROM dbo.Orders o LEFT JOIN dbo.Customers c ON o.CustomerId = c.CustomerId WHERE o.OrderId = @Id;",
                conn, tx))
            {
                oCmd.Parameters.AddWithValue("@Id", orderId);
                using var r = oCmd.ExecuteReader();
                if (!r.Read()) throw new InvalidOperationException("Không tìm thấy hóa đơn.");
                orderCode = r.GetString(0);
                finalAmt = r.GetDecimal(1);
                payerName = r.GetString(2);
            }

            if (amount > finalAmt)
                throw new InvalidOperationException("Số tiền hoàn trả vượt quá giá trị hóa đơn gốc.");

            const string insertPaySql = """
                DECLARE @CatId INT = (SELECT TOP 1 CategoryId FROM dbo.AccountingCategories WHERE CategoryCode = N'CHI_HOANTIEN');
                INSERT INTO dbo.CashPayments
                    (PaymentCode, PaymentDate, AccountingCategoryId, ReceiverName, Amount, PaymentMethod, RelatedOrderId, ReferenceDoc, Status, CreatedByUserId, Notes)
                VALUES
                    (@PayCode, SYSDATETIME(), @CatId, @Receiver, @Amt, @Method, @OrderId, @OrderCode, N'COMPLETED', @UserId, @Notes);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """;
            int cashPaymentId;
            using (var pCmd = new SqlCommand(insertPaySql, conn, tx))
            {
                pCmd.Parameters.AddWithValue("@PayCode", payCode);
                pCmd.Parameters.AddWithValue("@Receiver", payerName);
                pCmd.Parameters.AddWithValue("@Amt", amount);
                pCmd.Parameters.AddWithValue("@Method", paymentMethod);
                pCmd.Parameters.AddWithValue("@OrderId", orderId);
                pCmd.Parameters.AddWithValue("@OrderCode", orderCode);
                pCmd.Parameters.AddWithValue("@UserId", userId);
                pCmd.Parameters.AddWithValue("@Notes", $"{adjustmentType} cho hóa đơn {orderCode}: {reason.Trim()}");
                cashPaymentId = Convert.ToInt32(pCmd.ExecuteScalar());
            }

            const string adjSql = """
                INSERT INTO dbo.OrderAdjustments (AdjustmentCode, OrderId, AdjustmentType, AdjustmentAmount, Reason, CreatedByUserId, ApprovedByUserId, CashPaymentId, Status)
                VALUES (@Code, @OrderId, @Type, @Amt, @Reason, @UserId, @UserId, @PayId, N'COMPLETED');
                """;
            using (var aCmd = new SqlCommand(adjSql, conn, tx))
            {
                aCmd.Parameters.AddWithValue("@Code", adjCode);
                aCmd.Parameters.AddWithValue("@OrderId", orderId);
                aCmd.Parameters.AddWithValue("@Type", adjustmentType);
                aCmd.Parameters.AddWithValue("@Amt", amount);
                aCmd.Parameters.AddWithValue("@Reason", reason.Trim());
                aCmd.Parameters.AddWithValue("@UserId", userId);
                aCmd.Parameters.AddWithValue("@PayId", cashPaymentId);
                aCmd.ExecuteNonQuery();
            }

            PermissionRepository.WriteAuditLog(conn, tx, ModuleCodes.AccInvoices, PermissionActions.Approve, "Orders", orderCode, $"Lập điều chỉnh/hoàn tiền {adjCode} cho HĐ {orderCode}: -{amount:N0} đ");
            tx.Commit();
            return adjCode;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    // --- 2. DANH MỤC & SỔ THU TIỀN ---
    public List<AccountingCategory> GetAccountingCategories(string flowType)
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = "SELECT CategoryId, CategoryCode, CategoryName, FlowType, Description FROM dbo.AccountingCategories WHERE FlowType = @Flow AND IsActive = 1 ORDER BY CategoryId;";
        var list = new List<AccountingCategory>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Flow", flowType);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AccountingCategory
            {
                CategoryId = r.GetInt32(0),
                CategoryCode = r.GetString(1),
                CategoryName = r.GetString(2),
                FlowType = r.GetString(3),
                Description = r.IsDBNull(4) ? null : r.GetString(4)
            });
        }
        return list;
    }

    public List<CashReceiptItem> GetCashReceipts(string? search, DateTime from, DateTime to, string? paymentMethod = null)
    {
        SessionContext.RequirePermission(ModuleCodes.AccReceipts, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT cr.ReceiptId, cr.ReceiptCode, cr.ReceiptDate, cr.AccountingCategoryId, ac.CategoryName,
                   cr.SourceType, cr.RelatedOrderId, o.OrderCode, cr.RelatedDebtId, cr.PayerName,
                   cr.Amount, cr.PaymentMethod, cr.TransactionReference, cr.Status, cr.IsAutoGenerated,
                   cr.CreatedByUserId, ISNULL(st.FullName, u.Username), cr.Notes
            FROM dbo.CashReceipts cr
            INNER JOIN dbo.AccountingCategories ac ON cr.AccountingCategoryId = ac.CategoryId
            LEFT JOIN dbo.Orders o ON cr.RelatedOrderId = o.OrderId
            INNER JOIN dbo.Users u ON cr.CreatedByUserId = u.UserId
            LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
            WHERE cr.ReceiptDate >= @From AND cr.ReceiptDate < @To
              AND (@Method IS NULL OR cr.PaymentMethod = @Method)
              AND (@Search IS NULL OR cr.ReceiptCode LIKE @Search OR cr.PayerName LIKE @Search OR o.OrderCode LIKE @Search OR cr.Notes LIKE @Search)
            ORDER BY cr.ReceiptDate DESC, cr.ReceiptId DESC;
            """;

        var list = new List<CashReceiptItem>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", from.Date);
        cmd.Parameters.AddWithValue("@To", to.Date.AddDays(1));
        cmd.Parameters.AddWithValue("@Method", string.IsNullOrWhiteSpace(paymentMethod) || paymentMethod == "Tất cả" ? DBNull.Value : paymentMethod);
        cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : $"%{search.Trim()}%");
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new CashReceiptItem
            {
                ReceiptId = r.GetInt32(0),
                ReceiptCode = r.GetString(1),
                ReceiptDate = r.GetDateTime(2),
                AccountingCategoryId = r.GetInt32(3),
                CategoryName = r.GetString(4),
                SourceType = r.GetString(5),
                RelatedOrderId = r.IsDBNull(6) ? null : r.GetInt32(6),
                RelatedOrderCode = r.IsDBNull(7) ? null : r.GetString(7),
                RelatedDebtId = r.IsDBNull(8) ? null : r.GetInt32(8),
                PayerName = r.GetString(9),
                Amount = r.GetDecimal(10),
                PaymentMethod = r.GetString(11),
                TransactionReference = r.IsDBNull(12) ? null : r.GetString(12),
                Status = r.GetString(13),
                IsAutoGenerated = r.GetBoolean(14),
                CreatedByUserId = r.GetInt32(15),
                CreatedByName = r.GetString(16),
                Notes = r.IsDBNull(17) ? null : r.GetString(17)
            });
        }
        return list;
    }

    public string CreateCashReceipt(DateTime receiptDate, int categoryId, string payerName, decimal amount, string paymentMethod, string? txRef, string? notes)
    {
        SessionContext.RequirePermission(ModuleCodes.AccReceipts, PermissionActions.Create);
        if (amount <= 0) throw new InvalidOperationException("Số tiền thu phải lớn hơn 0.");
        if (string.IsNullOrWhiteSpace(payerName)) throw new InvalidOperationException("Vui lòng nhập người nộp tiền.");

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            // Prevent manual creation under THU_BANHANG which is auto-generated from POS orders
            using (var chk = new SqlCommand("SELECT CategoryCode FROM dbo.AccountingCategories WHERE CategoryId = @Id", conn, tx))
            {
                chk.Parameters.AddWithValue("@Id", categoryId);
                string? catCode = chk.ExecuteScalar()?.ToString();
                if (string.Equals(catCode, "THU_BANHANG", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Thu tiền bán hàng POS được tự động đồng bộ từ hóa đơn để tránh trùng lặp. Vui lòng chọn khoản thu khác (Thu công nợ / Thu hoàn trả / Thu khác).");
            }

            string code = $"PT{DateTime.Now:yyMMddHHmmss}{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";
            const string sql = """
                INSERT INTO dbo.CashReceipts
                    (ReceiptCode, ReceiptDate, AccountingCategoryId, SourceType, PayerName, Amount, PaymentMethod, TransactionReference, Status, IsAutoGenerated, CreatedByUserId, Notes)
                VALUES
                    (@Code, @Date, @CatId, N'OTHER', @Payer, @Amt, @Method, @Ref, N'COMPLETED', 0, @UserId, @Notes);
                """;
            using var cmd = new SqlCommand(sql, conn, tx);
            cmd.Parameters.AddWithValue("@Code", code);
            cmd.Parameters.AddWithValue("@Date", receiptDate);
            cmd.Parameters.AddWithValue("@CatId", categoryId);
            cmd.Parameters.AddWithValue("@Payer", payerName.Trim());
            cmd.Parameters.AddWithValue("@Amt", amount);
            cmd.Parameters.AddWithValue("@Method", paymentMethod);
            cmd.Parameters.AddWithValue("@Ref", string.IsNullOrWhiteSpace(txRef) ? DBNull.Value : txRef.Trim());
            cmd.Parameters.AddWithValue("@UserId", SessionContext.CurrentUser!.UserId);
            cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(notes) ? DBNull.Value : notes.Trim());
            cmd.ExecuteNonQuery();

            PermissionRepository.WriteAuditLog(conn, tx, ModuleCodes.AccReceipts, PermissionActions.Create, "CashReceipts", code, $"Lập phiếu thu {code}: {amount:N0} đ ({payerName})");
            tx.Commit();
            return code;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    // --- 3. SỔ CHI TIỀN ---
    public List<CashPaymentItem> GetCashPayments(string? search, DateTime from, DateTime to, int? categoryId = null)
    {
        SessionContext.RequirePermission(ModuleCodes.AccPayments, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT cp.PaymentId, cp.PaymentCode, cp.PaymentDate, cp.AccountingCategoryId, ac.CategoryName,
                   cp.ReceiverName, cp.Amount, cp.PaymentMethod, cp.RelatedImportId, pi.ImportCode,
                   cp.RelatedDebtId, cp.RelatedOrderId, cp.ReferenceDoc, cp.Status, cp.IsPeriodClosed,
                   cp.CreatedByUserId, ISNULL(st.FullName, u.Username), cp.CancelReason, cp.Notes
            FROM dbo.CashPayments cp
            INNER JOIN dbo.AccountingCategories ac ON cp.AccountingCategoryId = ac.CategoryId
            LEFT JOIN dbo.PurchaseImports pi ON cp.RelatedImportId = pi.ImportId
            INNER JOIN dbo.Users u ON cp.CreatedByUserId = u.UserId
            LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
            WHERE cp.PaymentDate >= @From AND cp.PaymentDate < @To
              AND (@CatId IS NULL OR cp.AccountingCategoryId = @CatId)
              AND (@Search IS NULL OR cp.PaymentCode LIKE @Search OR cp.ReceiverName LIKE @Search OR cp.ReferenceDoc LIKE @Search OR cp.Notes LIKE @Search)
            ORDER BY cp.PaymentDate DESC, cp.PaymentId DESC;
            """;

        var list = new List<CashPaymentItem>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", from.Date);
        cmd.Parameters.AddWithValue("@To", to.Date.AddDays(1));
        cmd.Parameters.AddWithValue("@CatId", categoryId.HasValue && categoryId.Value > 0 ? categoryId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : $"%{search.Trim()}%");
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new CashPaymentItem
            {
                PaymentId = r.GetInt32(0),
                PaymentCode = r.GetString(1),
                PaymentDate = r.GetDateTime(2),
                AccountingCategoryId = r.GetInt32(3),
                CategoryName = r.GetString(4),
                ReceiverName = r.GetString(5),
                Amount = r.GetDecimal(6),
                PaymentMethod = r.GetString(7),
                RelatedImportId = r.IsDBNull(8) ? null : r.GetInt32(8),
                RelatedImportCode = r.IsDBNull(9) ? null : r.GetString(9),
                RelatedDebtId = r.IsDBNull(10) ? null : r.GetInt32(10),
                RelatedOrderId = r.IsDBNull(11) ? null : r.GetInt32(11),
                ReferenceDoc = r.IsDBNull(12) ? null : r.GetString(12),
                Status = r.GetString(13),
                IsPeriodClosed = r.GetBoolean(14),
                CreatedByUserId = r.GetInt32(15),
                CreatedByName = r.GetString(16),
                CancelReason = r.IsDBNull(17) ? null : r.GetString(17),
                Notes = r.IsDBNull(18) ? null : r.GetString(18)
            });
        }
        return list;
    }

    public string SaveCashPayment(CashPaymentItem item)
    {
        SessionContext.RequirePermission(
            ModuleCodes.AccPayments,
            item.PaymentId == 0 ? PermissionActions.Create : PermissionActions.Update);

        if (item.Amount <= 0) throw new InvalidOperationException("Số tiền chi phải lớn hơn 0.");
        if (string.IsNullOrWhiteSpace(item.ReceiverName)) throw new InvalidOperationException("Vui lòng nhập người nhận / đơn vị nhận tiền.");

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            if (item.PaymentId == 0)
            {
                string code = $"PC{DateTime.Now:yyMMddHHmmss}{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";
                const string insSql = """
                    INSERT INTO dbo.CashPayments
                        (PaymentCode, PaymentDate, AccountingCategoryId, ReceiverName, Amount, PaymentMethod, ReferenceDoc, Status, CreatedByUserId, Notes)
                    VALUES
                        (@Code, @Date, @CatId, @Receiver, @Amt, @Method, @RefDoc, N'COMPLETED', @UserId, @Notes);
                    """;
                using var cmd = new SqlCommand(insSql, conn, tx);
                cmd.Parameters.AddWithValue("@Code", code);
                cmd.Parameters.AddWithValue("@Date", item.PaymentDate);
                cmd.Parameters.AddWithValue("@CatId", item.AccountingCategoryId);
                cmd.Parameters.AddWithValue("@Receiver", item.ReceiverName.Trim());
                cmd.Parameters.AddWithValue("@Amt", item.Amount);
                cmd.Parameters.AddWithValue("@Method", item.PaymentMethod);
                cmd.Parameters.AddWithValue("@RefDoc", string.IsNullOrWhiteSpace(item.ReferenceDoc) ? DBNull.Value : item.ReferenceDoc.Trim());
                cmd.Parameters.AddWithValue("@UserId", SessionContext.CurrentUser!.UserId);
                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(item.Notes) ? DBNull.Value : item.Notes.Trim());
                cmd.ExecuteNonQuery();

                PermissionRepository.WriteAuditLog(conn, tx, ModuleCodes.AccPayments, PermissionActions.Create, "CashPayments", code, $"Lập phiếu chi {code}: {item.Amount:N0} đ ({item.ReceiverName})");
                tx.Commit();
                return code;
            }
            else
            {
                using var chk = new SqlCommand("SELECT PaymentCode, Status, IsPeriodClosed, RelatedDebtId FROM dbo.CashPayments WHERE PaymentId = @Id", conn, tx);
                chk.Parameters.AddWithValue("@Id", item.PaymentId);
                using var r = chk.ExecuteReader();
                if (!r.Read()) throw new InvalidOperationException("Không tìm thấy phiếu chi.");
                string existingCode = r.GetString(0);
                string status = r.GetString(1);
                bool closed = r.GetBoolean(2);
                bool hasDebt = !r.IsDBNull(3);
                r.Close();

                if (status == "CANCELLED") throw new InvalidOperationException("Không thể sửa phiếu chi đã hủy.");
                if (closed) throw new InvalidOperationException("Phiếu chi đã chốt kỳ kế toán, không thể sửa.");
                if (hasDebt) throw new InvalidOperationException("Phiếu chi gắn công nợ NCC không được chỉnh sửa trực tiếp.");

                const string updSql = """
                    UPDATE dbo.CashPayments
                    SET PaymentDate = @Date, AccountingCategoryId = @CatId, ReceiverName = @Receiver,
                        Amount = @Amt, PaymentMethod = @Method, ReferenceDoc = @RefDoc, Notes = @Notes
                    WHERE PaymentId = @Id;
                    """;
                using var cmd = new SqlCommand(updSql, conn, tx);
                cmd.Parameters.AddWithValue("@Id", item.PaymentId);
                cmd.Parameters.AddWithValue("@Date", item.PaymentDate);
                cmd.Parameters.AddWithValue("@CatId", item.AccountingCategoryId);
                cmd.Parameters.AddWithValue("@Receiver", item.ReceiverName.Trim());
                cmd.Parameters.AddWithValue("@Amt", item.Amount);
                cmd.Parameters.AddWithValue("@Method", item.PaymentMethod);
                cmd.Parameters.AddWithValue("@RefDoc", string.IsNullOrWhiteSpace(item.ReferenceDoc) ? DBNull.Value : item.ReferenceDoc.Trim());
                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(item.Notes) ? DBNull.Value : item.Notes.Trim());
                cmd.ExecuteNonQuery();

                PermissionRepository.WriteAuditLog(conn, tx, ModuleCodes.AccPayments, PermissionActions.Update, "CashPayments", existingCode, $"Cập nhật phiếu chi {existingCode}");
                tx.Commit();
                return existingCode;
            }
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public void CancelCashPayment(int paymentId, string reason)
    {
        SessionContext.RequirePermission(ModuleCodes.AccPayments, PermissionActions.Delete);
        if (string.IsNullOrWhiteSpace(reason))
            throw new InvalidOperationException("Vui lòng nhập lý do hủy phiếu chi để lưu lịch sử kiểm soát.");

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            using var chk = new SqlCommand("SELECT PaymentCode, Status, IsPeriodClosed, RelatedDebtId FROM dbo.CashPayments WHERE PaymentId = @Id", conn, tx);
            chk.Parameters.AddWithValue("@Id", paymentId);
            using var r = chk.ExecuteReader();
            if (!r.Read()) throw new InvalidOperationException("Không tìm thấy phiếu chi.");
            string code = r.GetString(0);
            string status = r.GetString(1);
            bool closed = r.GetBoolean(2);
            bool hasDebt = !r.IsDBNull(3);
            r.Close();

            if (status == "CANCELLED") throw new InvalidOperationException("Phiếu chi đã được hủy trước đó.");
            if (closed) throw new InvalidOperationException("Phiếu chi thuộc kỳ đã khóa sổ, không thể hủy.");
            if (hasDebt) throw new InvalidOperationException("Phiếu chi thanh toán công nợ NCC không được hủy trực tiếp.");

            const string sql = """
                UPDATE dbo.CashPayments
                SET Status = N'CANCELLED', CancelledByUserId = @UserId, CancelReason = @Reason
                WHERE PaymentId = @Id;
                """;
            using var cmd = new SqlCommand(sql, conn, tx);
            cmd.Parameters.AddWithValue("@Id", paymentId);
            cmd.Parameters.AddWithValue("@UserId", SessionContext.CurrentUser!.UserId);
            cmd.Parameters.AddWithValue("@Reason", reason.Trim());
            cmd.ExecuteNonQuery();

            PermissionRepository.WriteAuditLog(conn, tx, ModuleCodes.AccPayments, PermissionActions.Delete, "CashPayments", code, $"Hủy phiếu chi {code}: {reason.Trim()}");
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    // --- 4. SỔ QUỸ THU CHI (CASHBOOK) ---
    public (decimal OpeningBalance, List<CashbookEntry> Entries) GetCashbook(DateTime from, DateTime to, string? methodFilter = null)
    {
        SessionContext.RequirePermission(ModuleCodes.AccCashbook, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string openingSql = """
            SELECT
                ISNULL((SELECT SUM(Amount) FROM dbo.CashReceipts WHERE Status = N'COMPLETED' AND ReceiptDate < @From AND (@Method IS NULL OR PaymentMethod = @Method)), 0)
              - ISNULL((SELECT SUM(Amount) FROM dbo.CashPayments WHERE Status = N'COMPLETED' AND PaymentDate < @From AND (@Method IS NULL OR PaymentMethod = @Method)), 0);
            """;
        decimal opening;
        using (var oCmd = new SqlCommand(openingSql, conn))
        {
            oCmd.Parameters.AddWithValue("@From", from.Date);
            oCmd.Parameters.AddWithValue("@Method", string.IsNullOrWhiteSpace(methodFilter) || methodFilter == "Tất cả" ? DBNull.Value : methodFilter);
            opening = Convert.ToDecimal(oCmd.ExecuteScalar());
        }

        const string sql = """
            SELECT TransactionDate, DocumentCode, VoucherType, CategoryName, Counterparty, PaymentMethod, CashIn, CashOut, Notes
            FROM (
                SELECT cr.ReceiptDate AS TransactionDate, cr.ReceiptCode AS DocumentCode, N'Phiếu thu' AS VoucherType,
                       ac.CategoryName, cr.PayerName AS Counterparty, cr.PaymentMethod, cr.Amount AS CashIn, CAST(0 AS DECIMAL(18,2)) AS CashOut, cr.Notes
                FROM dbo.CashReceipts cr
                INNER JOIN dbo.AccountingCategories ac ON cr.AccountingCategoryId = ac.CategoryId
                WHERE cr.Status = N'COMPLETED'

                UNION ALL

                SELECT cp.PaymentDate AS TransactionDate, cp.PaymentCode AS DocumentCode, N'Phiếu chi' AS VoucherType,
                       ac.CategoryName, cp.ReceiverName AS Counterparty, cp.PaymentMethod, CAST(0 AS DECIMAL(18,2)) AS CashIn, cp.Amount AS CashOut, cp.Notes
                FROM dbo.CashPayments cp
                INNER JOIN dbo.AccountingCategories ac ON cp.AccountingCategoryId = ac.CategoryId
                WHERE cp.Status = N'COMPLETED'
            ) cb
            WHERE cb.TransactionDate >= @From AND cb.TransactionDate < @To
              AND (@Method IS NULL OR cb.PaymentMethod = @Method)
            ORDER BY cb.TransactionDate ASC, cb.DocumentCode ASC;
            """;

        var list = new List<CashbookEntry>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", from.Date);
        cmd.Parameters.AddWithValue("@To", to.Date.AddDays(1));
        cmd.Parameters.AddWithValue("@Method", string.IsNullOrWhiteSpace(methodFilter) || methodFilter == "Tất cả" ? DBNull.Value : methodFilter);
        decimal running = opening;
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            decimal cashIn = r.GetDecimal(6);
            decimal cashOut = r.GetDecimal(7);
            running += cashIn - cashOut;
            list.Add(new CashbookEntry
            {
                TransactionDate = r.GetDateTime(0),
                DocumentCode = r.GetString(1),
                VoucherType = r.GetString(2),
                CategoryName = r.GetString(3),
                Counterparty = r.GetString(4),
                PaymentMethod = r.GetString(5),
                CashIn = cashIn,
                CashOut = cashOut,
                RunningBalance = running,
                Notes = r.IsDBNull(8) ? null : r.GetString(8)
            });
        }
        return (opening, list);
    }

    // --- 5. CÔNG NỢ (AP / AR) ---
    public List<DebtRecordItem> GetDebts(string? debtType = null, string? search = null, bool overdueOnly = false)
    {
        SessionContext.RequirePermission(ModuleCodes.AccDebts, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT d.DebtId, d.DebtCode, d.DebtType, d.SupplierId, d.CustomerId,
                   COALESCE(s.SupplierCode, c.CustomerCode, N'-') AS PartnerCode,
                   COALESCE(s.SupplierName, c.FullName, N'Đối tác khác') AS PartnerName,
                   d.ReferenceType, d.ReferenceId, d.ReferenceCode,
                   d.OriginalAmount, d.PaidAmount, d.RemainingAmount, d.DueDate,
                   CASE WHEN d.RemainingAmount > 0 AND d.DueDate IS NOT NULL AND d.DueDate < CAST(GETDATE() AS DATE) AND d.Status <> N'CANCELLED'
                        THEN N'OVERDUE' ELSE d.Status END AS EffectiveStatus,
                   d.Notes, d.CreatedAt
            FROM dbo.DebtRecords d
            LEFT JOIN dbo.Suppliers s ON d.SupplierId = s.SupplierId
            LEFT JOIN dbo.Customers c ON d.CustomerId = c.CustomerId
            WHERE (@DebtType IS NULL OR d.DebtType = @DebtType)
              AND (@OverdueOnly = 0 OR (d.RemainingAmount > 0 AND d.DueDate IS NOT NULL AND d.DueDate < CAST(GETDATE() AS DATE) AND d.Status <> N'CANCELLED'))
              AND (@Search IS NULL OR d.DebtCode LIKE @Search OR d.ReferenceCode LIKE @Search OR s.SupplierName LIKE @Search OR c.FullName LIKE @Search)
            ORDER BY d.DebtId DESC;
            """;

        var list = new List<DebtRecordItem>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@DebtType", string.IsNullOrWhiteSpace(debtType) || debtType == "Tất cả" ? DBNull.Value : debtType);
        cmd.Parameters.AddWithValue("@OverdueOnly", overdueOnly ? 1 : 0);
        cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : $"%{search.Trim()}%");
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new DebtRecordItem
            {
                DebtId = r.GetInt32(0),
                DebtCode = r.GetString(1),
                DebtType = r.GetString(2),
                SupplierId = r.IsDBNull(3) ? null : r.GetInt32(3),
                CustomerId = r.IsDBNull(4) ? null : r.GetInt32(4),
                PartnerCode = r.GetString(5),
                PartnerName = r.GetString(6),
                ReferenceType = r.GetString(7),
                ReferenceId = r.IsDBNull(8) ? null : r.GetInt32(8),
                ReferenceCode = r.IsDBNull(9) ? null : r.GetString(9),
                OriginalAmount = r.GetDecimal(10),
                PaidAmount = r.GetDecimal(11),
                RemainingAmount = r.GetDecimal(12),
                DueDate = r.IsDBNull(13) ? null : r.GetDateTime(13),
                Status = r.GetString(14),
                Notes = r.IsDBNull(15) ? null : r.GetString(15),
                CreatedAt = r.GetDateTime(16)
            });
        }
        return list;
    }

    public List<DebtPaymentHistoryItem> GetDebtPayments(int? debtId = null)
    {
        SessionContext.RequirePermission(ModuleCodes.AccDebts, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT sp.SupplierPaymentId, sp.DebtId, d.DebtCode, sp.PaymentDate, sp.Amount, sp.PaymentMethod,
                   ISNULL(st.FullName, u.Username) AS PaidByName,
                   COALESCE(cp.PaymentCode, cr.ReceiptCode) AS VoucherCode,
                   sp.Notes
            FROM dbo.SupplierPayments sp
            INNER JOIN dbo.DebtRecords d ON sp.DebtId = d.DebtId
            INNER JOIN dbo.Users u ON sp.PaidByUserId = u.UserId
            LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
            LEFT JOIN dbo.CashPayments cp ON sp.CashPaymentId = cp.PaymentId
            LEFT JOIN dbo.CashReceipts cr ON sp.CashReceiptId = cr.ReceiptId
            WHERE (@DebtId IS NULL OR sp.DebtId = @DebtId)
            ORDER BY sp.SupplierPaymentId DESC;
            """;

        var list = new List<DebtPaymentHistoryItem>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@DebtId", debtId.HasValue ? debtId.Value : DBNull.Value);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new DebtPaymentHistoryItem
            {
                SupplierPaymentId = r.GetInt32(0),
                DebtId = r.GetInt32(1),
                DebtCode = r.GetString(2),
                PaymentDate = r.GetDateTime(3),
                Amount = r.GetDecimal(4),
                PaymentMethod = r.GetString(5),
                PaidByName = r.GetString(6),
                VoucherCode = r.IsDBNull(7) ? null : r.GetString(7),
                Notes = r.IsDBNull(8) ? null : r.GetString(8)
            });
        }
        return list;
    }

    public List<Customer> GetCustomersForReceivable()
    {
        SessionContext.RequirePermission(ModuleCodes.AccDebts, PermissionActions.Create);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT CustomerId, CustomerCode, FullName, Phone
            FROM dbo.Customers
            WHERE Status = N'Đang hoạt động'
            ORDER BY FullName, CustomerCode;
            """;
        var list = new List<Customer>();
        using var cmd = new SqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Customer
            {
                CustomerId = r.GetInt32(0),
                CustomerCode = r.GetString(1),
                FullName = r.GetString(2),
                Phone = r.IsDBNull(3) ? string.Empty : r.GetString(3)
            });
        }
        return list;
    }

    public string CreateReceivableDebt(int customerId, decimal amount, DateTime dueDate, string? referenceCode, string? notes)
    {
        SessionContext.RequirePermission(ModuleCodes.AccDebts, PermissionActions.Create);
        if (customerId <= 0) throw new InvalidOperationException("Vui lòng chọn khách hàng ghi nợ.");
        if (amount <= 0) throw new InvalidOperationException("Số tiền công nợ phải lớn hơn 0.");
        if (dueDate.Date < DateTime.Today) throw new InvalidOperationException("Hạn thanh toán không được ở quá khứ.");

        string debtCode = $"CNPT-{DateTime.Now:yyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";
        string refCode = string.IsNullOrWhiteSpace(referenceCode) ? debtCode : referenceCode.Trim();

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            string customerName;
            using (var checkCmd = new SqlCommand(
                "SELECT FullName FROM dbo.Customers WHERE CustomerId = @Id AND Status = N'Đang hoạt động';", conn, tx))
            {
                checkCmd.Parameters.AddWithValue("@Id", customerId);
                object? result = checkCmd.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    throw new InvalidOperationException("Khách hàng không tồn tại hoặc đã ngừng hoạt động.");
                customerName = Convert.ToString(result) ?? string.Empty;
            }

            const string sql = """
                INSERT INTO dbo.DebtRecords
                    (DebtCode, DebtType, CustomerId, ReferenceType, ReferenceCode, OriginalAmount, PaidAmount, DueDate, Status, Notes)
                VALUES
                    (@DebtCode, N'RECEIVABLE', @CustomerId, N'CUSTOMER_CREDIT', @RefCode, @Amount, 0, @DueDate, N'UNPAID', @Notes);
                """;
            using (var cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@DebtCode", debtCode);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@RefCode", refCode);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@DueDate", dueDate.Date);
                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(notes)
                    ? $"Công nợ phải thu khách hàng {customerName}"
                    : notes.Trim());
                cmd.ExecuteNonQuery();
            }

            PermissionRepository.WriteAuditLog(conn, tx, ModuleCodes.AccDebts, PermissionActions.Create,
                "DebtRecords", debtCode,
                $"Ghi công nợ phải thu {debtCode}: khách {customerName}, số tiền {amount:N0} đ, hạn {dueDate:dd/MM/yyyy}, chứng từ {refCode}");
            tx.Commit();
            return debtCode;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public string RecordDebtPayment(int debtId, decimal amount, string paymentMethod, string? notes)
    {
        SessionContext.RequirePermission(ModuleCodes.AccDebts, PermissionActions.Create);
        if (amount <= 0) throw new InvalidOperationException("Số tiền thanh toán phải lớn hơn 0.");

        int userId = SessionContext.CurrentUser!.UserId;
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            const string debtSql = """
                SELECT d.DebtCode, d.DebtType, d.ReferenceType, d.ReferenceId, d.ReferenceCode, d.OriginalAmount, d.PaidAmount, d.RemainingAmount,
                       COALESCE(s.SupplierName, c.FullName, N'Đối tác') AS PartnerName
                FROM dbo.DebtRecords d
                LEFT JOIN dbo.Suppliers s ON d.SupplierId = s.SupplierId
                LEFT JOIN dbo.Customers c ON d.CustomerId = c.CustomerId
                WHERE d.DebtId = @Id;
                """;
            string debtCode, debtType, refType, partnerName;
            int? refId;
            string? refCode;
            decimal orig, paid, remaining;
            using (var dCmd = new SqlCommand(debtSql, conn, tx))
            {
                dCmd.Parameters.AddWithValue("@Id", debtId);
                using var r = dCmd.ExecuteReader();
                if (!r.Read()) throw new InvalidOperationException("Không tìm thấy khoản công nợ.");
                debtCode = r.GetString(0);
                debtType = r.GetString(1);
                refType = r.GetString(2);
                refId = r.IsDBNull(3) ? null : r.GetInt32(3);
                refCode = r.IsDBNull(4) ? null : r.GetString(4);
                orig = r.GetDecimal(5);
                paid = r.GetDecimal(6);
                remaining = r.GetDecimal(7);
                partnerName = r.GetString(8);
            }

            if (remaining <= 0)
                throw new InvalidOperationException("Khoản công nợ này đã được thanh toán đủ.");
            if (amount > remaining)
                throw new InvalidOperationException($"Số tiền thanh toán ({amount:N0} đ) vượt quá công nợ còn lại ({remaining:N0} đ).");

            int? cashPaymentId = null;
            int? cashReceiptId = null;
            string voucherCode;

            if (debtType == "PAYABLE")
            {
                voucherCode = $"PC{DateTime.Now:yyMMddHHmmss}{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";
                const string insPaySql = """
                    DECLARE @CatId INT = (SELECT TOP 1 CategoryId FROM dbo.AccountingCategories WHERE CategoryCode = N'CHI_NHAPHANG');
                    INSERT INTO dbo.CashPayments
                        (PaymentCode, PaymentDate, AccountingCategoryId, ReceiverName, Amount, PaymentMethod, RelatedImportId, RelatedDebtId, ReferenceDoc, Status, CreatedByUserId, Notes)
                    VALUES
                        (@Code, SYSDATETIME(), @CatId, @Receiver, @Amt, @Method, @ImportId, @DebtId, @RefDoc, N'COMPLETED', @UserId, @Notes);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);
                    """;
                using var pCmd = new SqlCommand(insPaySql, conn, tx);
                pCmd.Parameters.AddWithValue("@Code", voucherCode);
                pCmd.Parameters.AddWithValue("@Receiver", partnerName);
                pCmd.Parameters.AddWithValue("@Amt", amount);
                pCmd.Parameters.AddWithValue("@Method", paymentMethod);
                pCmd.Parameters.AddWithValue("@ImportId", refType == "PURCHASE_IMPORT" && refId.HasValue ? refId.Value : DBNull.Value);
                pCmd.Parameters.AddWithValue("@DebtId", debtId);
                pCmd.Parameters.AddWithValue("@RefDoc", (object?)refCode ?? debtCode);
                pCmd.Parameters.AddWithValue("@UserId", userId);
                pCmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(notes) ? $"Thanh toán công nợ {debtCode}" : notes.Trim());
                cashPaymentId = Convert.ToInt32(pCmd.ExecuteScalar());
            }
            else
            {
                voucherCode = $"PT{DateTime.Now:yyMMddHHmmss}{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";
                const string insRecSql = """
                    DECLARE @CatId INT = (SELECT TOP 1 CategoryId FROM dbo.AccountingCategories WHERE CategoryCode = N'THU_CONGNO');
                    INSERT INTO dbo.CashReceipts
                        (ReceiptCode, ReceiptDate, AccountingCategoryId, SourceType, RelatedDebtId, PayerName, Amount, PaymentMethod, TransactionReference, Status, IsAutoGenerated, CreatedByUserId, Notes)
                    VALUES
                        (@Code, SYSDATETIME(), @CatId, N'DEBT_COLLECTION', @DebtId, @Payer, @Amt, @Method, @RefDoc, N'COMPLETED', 0, @UserId, @Notes);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);
                    """;
                using var rCmd = new SqlCommand(insRecSql, conn, tx);
                rCmd.Parameters.AddWithValue("@Code", voucherCode);
                rCmd.Parameters.AddWithValue("@DebtId", debtId);
                rCmd.Parameters.AddWithValue("@Payer", partnerName);
                rCmd.Parameters.AddWithValue("@Amt", amount);
                rCmd.Parameters.AddWithValue("@Method", paymentMethod);
                rCmd.Parameters.AddWithValue("@RefDoc", (object?)refCode ?? debtCode);
                rCmd.Parameters.AddWithValue("@UserId", userId);
                rCmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(notes) ? $"Thu hồi công nợ {debtCode}" : notes.Trim());
                cashReceiptId = Convert.ToInt32(rCmd.ExecuteScalar());
            }

            const string spSql = """
                INSERT INTO dbo.SupplierPayments (DebtId, ImportId, CashPaymentId, CashReceiptId, PaymentDate, Amount, PaymentMethod, PaidByUserId, Notes)
                VALUES (@DebtId, @ImportId, @CashPayId, @CashRecId, SYSDATETIME(), @Amt, @Method, @UserId, @Notes);
                """;
            using (var spCmd = new SqlCommand(spSql, conn, tx))
            {
                spCmd.Parameters.AddWithValue("@DebtId", debtId);
                spCmd.Parameters.AddWithValue("@ImportId", refType == "PURCHASE_IMPORT" && refId.HasValue ? refId.Value : DBNull.Value);
                spCmd.Parameters.AddWithValue("@CashPayId", cashPaymentId.HasValue ? cashPaymentId.Value : DBNull.Value);
                spCmd.Parameters.AddWithValue("@CashRecId", cashReceiptId.HasValue ? cashReceiptId.Value : DBNull.Value);
                spCmd.Parameters.AddWithValue("@Amt", amount);
                spCmd.Parameters.AddWithValue("@Method", paymentMethod);
                spCmd.Parameters.AddWithValue("@UserId", userId);
                spCmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(notes) ? DBNull.Value : notes.Trim());
                spCmd.ExecuteNonQuery();
            }

            decimal newPaid = paid + amount;
            string newStatus = newPaid >= orig ? "PAID" : "PARTIAL";
            const string updDebtSql = "UPDATE dbo.DebtRecords SET PaidAmount = @Paid, Status = @Status WHERE DebtId = @Id;";
            using (var uCmd = new SqlCommand(updDebtSql, conn, tx))
            {
                uCmd.Parameters.AddWithValue("@Paid", newPaid);
                uCmd.Parameters.AddWithValue("@Status", newStatus);
                uCmd.Parameters.AddWithValue("@Id", debtId);
                uCmd.ExecuteNonQuery();
            }

            if (refType == "PURCHASE_IMPORT" && refId.HasValue)
            {
                const string updImportSql = """
                    UPDATE dbo.PurchaseImports
                    SET PaidAmount = PaidAmount + @Amt,
                        PaymentStatus = CASE WHEN PaidAmount + @Amt >= TotalAmount THEN N'PAID' ELSE N'PARTIAL' END
                    WHERE ImportId = @ImportId;
                    """;
                using var impCmd = new SqlCommand(updImportSql, conn, tx);
                impCmd.Parameters.AddWithValue("@Amt", amount);
                impCmd.Parameters.AddWithValue("@ImportId", refId.Value);
                impCmd.ExecuteNonQuery();
            }

            PermissionRepository.WriteAuditLog(conn, tx, ModuleCodes.AccDebts, PermissionActions.Create, "DebtRecords", debtCode, $"Ghi nhận thanh toán công nợ {debtCode}: {amount:N0} đ (Chứng từ {voucherCode})");
            tx.Commit();
            return voucherCode;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    // --- 6. ĐỐI SOÁT THANH TOÁN ---
    public List<ReconciliationItem> GetReconciliationItems(DateTime from, DateTime to, string? methodFilter, string? statusFilter)
    {
        SessionContext.RequirePermission(ModuleCodes.AccReconciliation, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT rr.ReconciliationId, rr.ReconciliationCode, o.OrderId, o.OrderCode, o.OrderDate,
                   ISNULL(st.FullName, u.Username) AS StaffName,
                   ISNULL(c.FullName, N'Khách lẻ') AS CustomerName,
                   ISNULL(o.PaymentMethod, N'CASH') AS PaymentMethod,
                   o.FinalAmount AS ExpectedAmount,
                   ISNULL(rr.ActualAmount, o.AmountReceived) AS ActualAmount,
                   ISNULL(rr.Status, N'PENDING') AS Status,
                   COALESCE(rr.BankReference, o.TransactionReference) AS BankRef,
                   rr.Notes,
                   ISNULL(rst.FullName, ru.Username) AS ReconciledByName,
                   rr.ReconciledAt
            FROM dbo.Orders o
            LEFT JOIN dbo.Customers c ON o.CustomerId = c.CustomerId
            INNER JOIN dbo.Users u ON o.StaffUserId = u.UserId
            LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
            LEFT JOIN dbo.ReconciliationRecords rr ON o.OrderId = rr.OrderId
            LEFT JOIN dbo.Users ru ON rr.ReconciledByUserId = ru.UserId
            LEFT JOIN dbo.Staff rst ON ru.StaffId = rst.StaffId
            WHERE o.Status = N'Đã thanh toán'
              AND o.OrderDate >= @From AND o.OrderDate < @To
              AND (@Method IS NULL OR ISNULL(o.PaymentMethod, N'CASH') = @Method)
              AND (@Status IS NULL OR ISNULL(rr.Status, N'PENDING') = @Status)
            ORDER BY o.OrderDate DESC;
            """;

        var list = new List<ReconciliationItem>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", from.Date);
        cmd.Parameters.AddWithValue("@To", to.Date.AddDays(1));
        cmd.Parameters.AddWithValue("@Method", string.IsNullOrWhiteSpace(methodFilter) || methodFilter == "Tất cả" ? DBNull.Value : methodFilter);
        cmd.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(statusFilter) || statusFilter == "Tất cả" ? DBNull.Value : statusFilter);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new ReconciliationItem
            {
                ReconciliationId = r.IsDBNull(0) ? null : r.GetInt32(0),
                ReconciliationCode = r.IsDBNull(1) ? null : r.GetString(1),
                OrderId = r.GetInt32(2),
                OrderCode = r.GetString(3),
                OrderDate = r.GetDateTime(4),
                StaffName = r.GetString(5),
                CustomerName = r.GetString(6),
                PaymentMethod = r.GetString(7),
                ExpectedAmount = r.GetDecimal(8),
                ActualAmount = r.GetDecimal(9),
                Status = r.GetString(10),
                BankReference = r.IsDBNull(11) ? null : r.GetString(11),
                Notes = r.IsDBNull(12) ? null : r.GetString(12),
                ReconciledByName = r.IsDBNull(13) ? null : r.GetString(13),
                ReconciledAt = r.IsDBNull(14) ? null : r.GetDateTime(14)
            });
        }
        return list;
    }

    public void SaveReconciliation(int orderId, decimal actualAmount, string? bankReference, string? notes)
    {
        SessionContext.RequirePermission(ModuleCodes.AccReconciliation, PermissionActions.Approve);
        if (actualAmount < 0) throw new InvalidOperationException("Số tiền thực nhận không được âm.");

        int userId = SessionContext.CurrentUser!.UserId;
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            string orderCode, method;
            DateTime orderDate;
            decimal expected;
            using (var oCmd = new SqlCommand("SELECT OrderCode, CAST(OrderDate AS DATE), ISNULL(PaymentMethod, N'CASH'), FinalAmount FROM dbo.Orders WHERE OrderId = @Id", conn, tx))
            {
                oCmd.Parameters.AddWithValue("@Id", orderId);
                using var r = oCmd.ExecuteReader();
                if (!r.Read()) throw new InvalidOperationException("Không tìm thấy hóa đơn.");
                orderCode = r.GetString(0);
                orderDate = r.GetDateTime(1);
                method = r.GetString(2);
                expected = r.GetDecimal(3);
            }

            string status = actualAmount == expected ? "MATCHED" : "DISCREPANCY";
            string recCode = $"DS-{orderCode}";
            const string mergeSql = """
                MERGE dbo.ReconciliationRecords AS target
                USING (SELECT @OrderId AS OrderId) AS src
                ON target.OrderId = src.OrderId
                WHEN MATCHED THEN
                    UPDATE SET ActualAmount = @Actual, Status = @Status, BankReference = @BankRef,
                               Notes = @Notes, ReconciledByUserId = @UserId, ReconciledAt = SYSDATETIME()
                WHEN NOT MATCHED THEN
                    INSERT (ReconciliationCode, OrderId, OrderDate, PaymentMethod, ExpectedAmount, ActualAmount, Status, BankReference, Notes, ReconciledByUserId, ReconciledAt)
                    VALUES (@RecCode, @OrderId, @OrderDate, @Method, @Expected, @Actual, @Status, @BankRef, @Notes, @UserId, SYSDATETIME());
                """;
            using (var cmd = new SqlCommand(mergeSql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@RecCode", recCode);
                cmd.Parameters.AddWithValue("@OrderId", orderId);
                cmd.Parameters.AddWithValue("@OrderDate", orderDate);
                cmd.Parameters.AddWithValue("@Method", method);
                cmd.Parameters.AddWithValue("@Expected", expected);
                cmd.Parameters.AddWithValue("@Actual", actualAmount);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@BankRef", string.IsNullOrWhiteSpace(bankReference) ? DBNull.Value : bankReference.Trim());
                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(notes) ? DBNull.Value : notes.Trim());
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.ExecuteNonQuery();
            }

            PermissionRepository.WriteAuditLog(conn, tx, ModuleCodes.AccReconciliation, PermissionActions.Approve, "ReconciliationRecords", orderCode, $"Đối soát HĐ {orderCode} ({method}): {status}, thực nhận {actualAmount:N0} đ / kỳ vọng {expected:N0} đ");
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    // --- 7. BÁO CÁO KẾ TOÁN ---
    public DataTable GetAccountingReportTable(string reportKind, DateTime from, DateTime to)
    {
        string requiredModule = reportKind switch
        {
            "Doanh thu theo ngày" or "Doanh thu theo tháng" or "Doanh thu theo phương thức" => ModuleCodes.AccReportRevenue,
            "Chi phí theo khoản mục" => ModuleCodes.AccReportExpense,
            _ => ModuleCodes.AccReportFinancial
        };
        SessionContext.RequirePermission(requiredModule, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        string sql = reportKind switch
        {
            "Doanh thu theo ngày" => """
                SELECT CAST(OrderDate AS DATE) AS [Ngày],
                       COUNT(*) AS [Số hóa đơn],
                       ISNULL(SUM(TotalAmount), 0) AS [Tiền hàng],
                       ISNULL(SUM(DiscountAmount), 0) AS [Giảm giá],
                       ISNULL(SUM(FinalAmount), 0) AS [Doanh thu thực],
                       ISNULL(SUM(CASE WHEN ISNULL(PaymentMethod, N'CASH') = N'CASH' THEN FinalAmount ELSE 0 END), 0) AS [Thu tiền mặt],
                       ISNULL(SUM(CASE WHEN PaymentMethod IN (N'BANK_TRANSFER_QR', N'BANK_TRANSFER') THEN FinalAmount ELSE 0 END), 0) AS [Thu QR]
                FROM dbo.Orders
                WHERE Status = N'Đã thanh toán' AND ISNULL(PaymentStatus, N'PAID') = N'PAID' AND OrderDate >= @From AND OrderDate < @To
                GROUP BY CAST(OrderDate AS DATE)
                ORDER BY [Ngày] DESC;
                """,
            "Doanh thu theo tháng" => """
                SELECT FORMAT(OrderDate, 'MM/yyyy') AS [Tháng],
                       YEAR(OrderDate) AS [Năm],
                       MONTH(OrderDate) AS [Tháng số],
                       COUNT(*) AS [Số hóa đơn],
                       ISNULL(SUM(FinalAmount), 0) AS [Tổng doanh thu]
                FROM dbo.Orders
                WHERE Status = N'Đã thanh toán' AND ISNULL(PaymentStatus, N'PAID') = N'PAID' AND OrderDate >= @From AND OrderDate < @To
                GROUP BY FORMAT(OrderDate, 'MM/yyyy'), YEAR(OrderDate), MONTH(OrderDate)
                ORDER BY [Năm] DESC, [Tháng số] DESC;
                """,
            "Doanh thu theo phương thức" => """
                SELECT CASE WHEN ISNULL(PaymentMethod, N'CASH') IN (N'BANK_TRANSFER_QR', N'BANK_TRANSFER') THEN N'Chuyển khoản QR' ELSE N'Tiền mặt' END AS [Phương thức],
                       COUNT(*) AS [Số hóa đơn],
                       ISNULL(SUM(FinalAmount), 0) AS [Tổng doanh thu]
                FROM dbo.Orders
                WHERE Status = N'Đã thanh toán' AND ISNULL(PaymentStatus, N'PAID') = N'PAID' AND OrderDate >= @From AND OrderDate < @To
                GROUP BY CASE WHEN ISNULL(PaymentMethod, N'CASH') IN (N'BANK_TRANSFER_QR', N'BANK_TRANSFER') THEN N'Chuyển khoản QR' ELSE N'Tiền mặt' END;
                """,
            "Chi phí theo khoản mục" => """
                SELECT ac.CategoryName AS [Khoản mục chi],
                       COUNT(cp.PaymentId) AS [Số phiếu chi],
                       ISNULL(SUM(cp.Amount), 0) AS [Tổng chi]
                FROM dbo.CashPayments cp
                INNER JOIN dbo.AccountingCategories ac ON cp.AccountingCategoryId = ac.CategoryId
                WHERE cp.Status = N'COMPLETED' AND cp.PaymentDate >= @From AND cp.PaymentDate < @To
                GROUP BY ac.CategoryName
                ORDER BY [Tổng chi] DESC;
                """,
            "Công nợ nhà cung cấp" => """
                SELECT s.SupplierCode AS [Mã NCC], s.SupplierName AS [Nhà cung cấp],
                       COUNT(d.DebtId) AS [Số khoản nợ],
                       ISNULL(SUM(d.OriginalAmount), 0) AS [Tổng giá trị nhập],
                       ISNULL(SUM(d.PaidAmount), 0) AS [Đã thanh toán],
                       ISNULL(SUM(d.RemainingAmount), 0) AS [Còn phải trả]
                FROM dbo.DebtRecords d
                INNER JOIN dbo.Suppliers s ON d.SupplierId = s.SupplierId
                WHERE d.DebtType = N'PAYABLE' AND d.Status <> N'CANCELLED'
                GROUP BY s.SupplierCode, s.SupplierName
                ORDER BY [Còn phải trả] DESC;
                """,
            "Nhập hàng & Thanh toán NCC" => """
                SELECT pi.ImportCode AS [Mã phiếu nhập], pi.ImportDate AS [Ngày nhập],
                       s.SupplierName AS [Nhà cung cấp], pi.TotalAmount AS [Giá trị nhập],
                       pi.PaidAmount AS [Đã trả], (pi.TotalAmount - pi.PaidAmount) AS [Còn nợ],
                       pi.PaymentStatus AS [Trạng thái TT], pi.DueDate AS [Hạn thanh toán]
                FROM dbo.PurchaseImports pi
                INNER JOIN dbo.Suppliers s ON pi.SupplierId = s.SupplierId
                WHERE pi.ImportDate >= @From AND pi.ImportDate < @To
                ORDER BY pi.ImportDate DESC;
                """,
            _ => """
                SELECT ac.CategoryName AS [Khoản mục],
                       SUM(CASE WHEN t.Flow = N'THU' THEN t.Amount ELSE 0 END) AS [Tổng thu],
                       SUM(CASE WHEN t.Flow = N'CHI' THEN t.Amount ELSE 0 END) AS [Tổng chi],
                       SUM(CASE WHEN t.Flow = N'THU' THEN t.Amount ELSE -t.Amount END) AS [Chênh lệch]
                FROM (
                    SELECT AccountingCategoryId, Amount, N'THU' AS Flow FROM dbo.CashReceipts WHERE Status = N'COMPLETED' AND ReceiptDate >= @From AND ReceiptDate < @To
                    UNION ALL
                    SELECT AccountingCategoryId, Amount, N'CHI' AS Flow FROM dbo.CashPayments WHERE Status = N'COMPLETED' AND PaymentDate >= @From AND PaymentDate < @To
                ) t
                INNER JOIN dbo.AccountingCategories ac ON t.AccountingCategoryId = ac.CategoryId
                GROUP BY ac.CategoryName
                ORDER BY [Tổng thu] DESC, [Tổng chi] DESC;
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
}

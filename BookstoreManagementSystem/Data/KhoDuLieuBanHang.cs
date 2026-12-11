using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using Microsoft.Data.SqlClient;

namespace BookstoreManagementSystem.Data;

public sealed class SalesRepository
{
    public List<Book> GetBooksForSales(string? keyword)
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        string sql = """
            SELECT b.BookId, b.BookCode, b.Title, b.ISBN,
                   b.CategoryId, ISNULL(c.CategoryName, N'Khác'),
                   b.PublishYear, b.Language, b.Price, b.TotalCopies, b.AvailableCopies, b.ShelfLocation, b.Description, b.ImagePath, b.Status
            FROM dbo.Books b
            LEFT JOIN dbo.Categories c ON b.CategoryId = c.CategoryId
            WHERE b.AvailableCopies > 0
            """;

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            sql += " AND (b.BookCode LIKE @Kw OR b.Title LIKE @Kw OR b.ISBN LIKE @Kw)";
        }
        sql += " ORDER BY b.Title ASC;";

        var list = new List<Book>();
        using var cmd = new SqlCommand(sql, conn);
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            cmd.Parameters.AddWithValue("@Kw", $"%{keyword.Trim()}%");
        }

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Book
            {
                BookId = r.GetInt32(0),
                BookCode = r.GetString(1),
                Title = r.GetString(2),
                ISBN = r.IsDBNull(3) ? null : r.GetString(3),
                CategoryId = r.GetInt32(4),
                CategoryName = r.GetString(5),
                PublishYear = r.GetInt32(6),
                Language = r.GetString(7),
                Price = r.GetDecimal(8),
                TotalCopies = r.GetInt32(9),
                AvailableCopies = r.GetInt32(10),
                ShelfLocation = r.IsDBNull(11) ? null : r.GetString(11),
                Description = r.IsDBNull(12) ? null : r.GetString(12),
                ImagePath = r.IsDBNull(13) ? null : r.GetString(13),
                Status = r.GetString(14)
            });
        }
        return list;
    }

    public string CreateOrder(
        string orderCode,
        int? customerId,
        int staffUserId,
        decimal totalAmount,
        decimal discountAmount,
        decimal finalAmount,
        int pointsEarned,
        int pointsUsed,
        string notes,
        string paymentMethod,
        decimal amountReceived,
        string? transactionReference,
        List<SalesCartItem> items)
    {
        SessionContext.RequirePermission(ModuleCodes.Pos, PermissionActions.Create);
        if (items.Count == 0)
            throw new InvalidOperationException("Giỏ hàng đang trống.");
        if (items.Any(i => i.Quantity <= 0 || i.UnitPrice < 0))
            throw new InvalidOperationException("Số lượng và đơn giá sách trong giỏ hàng phải hợp lệ.");
        if (totalAmount < 0 || discountAmount < 0 || finalAmount < 0 || discountAmount > totalAmount || finalAmount != totalAmount - discountAmount)
            throw new InvalidOperationException("Tổng tiền hoặc giảm giá hóa đơn không hợp lệ.");
        if (paymentMethod is not ("CASH" or "BANK_TRANSFER_QR"))
            throw new ArgumentException("Phương thức thanh toán không hợp lệ.", nameof(paymentMethod));
        if (amountReceived < finalAmount || (paymentMethod == "BANK_TRANSFER_QR" && amountReceived != finalAmount))
            throw new InvalidOperationException("Số tiền nhận không hợp lệ.");
        if (!customerId.HasValue && (pointsEarned != 0 || pointsUsed != 0))
            throw new InvalidOperationException("Đơn khách lẻ không thể sử dụng hoặc tích điểm.");

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            var settings = new ReportSettingsRepository().GetSettings(conn, tx);

            if (customerId.HasValue)
            {
                const string chkCustSql = """
                    SELECT Status, ISNULL(CardStatus, N'ACTIVE'), Points
                    FROM dbo.Customers WITH (UPDLOCK)
                    WHERE CustomerId = @CustomerId;
                    """;
                using var chkCmd = new SqlCommand(chkCustSql, conn, tx);
                chkCmd.Parameters.AddWithValue("@CustomerId", customerId.Value);
                using var rd = chkCmd.ExecuteReader();
                if (!rd.Read())
                    throw new InvalidOperationException("Không tìm thấy khách hàng đã chọn.");

                string custStatus = rd.GetString(0);
                string cardStatus = rd.GetString(1);
                int currentPoints = rd.GetInt32(2);

                if (!string.Equals(custStatus, CustomerValidationAndTierService.CustomerStatusActive, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Khách hàng đã ngừng giao dịch, không thể áp dụng vào hóa đơn này.");
                if (!CustomerValidationAndTierService.IsCardActive(cardStatus) && (pointsEarned != 0 || pointsUsed != 0))
                    throw new InvalidOperationException("Thẻ thành viên đang bị khóa (LOCKED), không thể sử dụng hoặc tích điểm.");
                if (pointsUsed > currentPoints)
                    throw new InvalidOperationException("Điểm tích lũy của khách hàng không đủ để sử dụng.");
            }

            // Decrement stock first inside the transaction so out-of-stock fails cleanly before order/receipt writes.
            foreach (var item in items)
            {
                const string stockSql = """
                    UPDATE dbo.Books
                    SET AvailableCopies = AvailableCopies - @Qty,
                        Status = CASE WHEN AvailableCopies - @Qty <= 0 THEN N'Hết hàng' ELSE N'Còn sách' END,
                        UpdatedAt = SYSDATETIME()
                    WHERE BookId = @BookId AND AvailableCopies >= @Qty;
                    """;
                using var stockCmd = new SqlCommand(stockSql, conn, tx);
                stockCmd.Parameters.AddWithValue("@Qty", item.Quantity);
                stockCmd.Parameters.AddWithValue("@BookId", item.BookId);
                if (stockCmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException($"Sách '{item.Title}' không đủ tồn kho để thanh toán.");
            }

            decimal changeAmount = amountReceived - finalAmount;
            const string orderSql = """
                INSERT INTO dbo.Orders
                    (OrderCode, CustomerId, StaffUserId, TotalAmount, DiscountAmount, FinalAmount,
                     PointsEarned, PointsUsed, Status, Notes, PaymentMethod, PaymentStatus,
                     AmountReceived, ChangeAmount, TransactionReference, PaymentDate)
                VALUES
                    (@Code, @CustomerId, @StaffUserId, @Total, @Discount, @Final,
                     @Earned, @Used, N'Đã thanh toán', @Notes, @PaymentMethod, N'PAID',
                     @AmountReceived, @ChangeAmount, @TransactionReference, SYSDATETIME());
                SELECT SCOPE_IDENTITY();
                """;
            int orderId;
            using (var cmd = new SqlCommand(orderSql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@Code", orderCode);
                cmd.Parameters.Add("@CustomerId", System.Data.SqlDbType.Int).Value =
                    customerId.HasValue ? customerId.Value : DBNull.Value;
                cmd.Parameters.AddWithValue("@StaffUserId", staffUserId);
                cmd.Parameters.AddWithValue("@Total", totalAmount);
                cmd.Parameters.AddWithValue("@Discount", discountAmount);
                cmd.Parameters.AddWithValue("@Final", finalAmount);
                cmd.Parameters.AddWithValue("@Earned", pointsEarned);
                cmd.Parameters.AddWithValue("@Used", pointsUsed);
                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(notes) ? DBNull.Value : notes.Trim());
                cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                cmd.Parameters.AddWithValue("@AmountReceived", amountReceived);
                cmd.Parameters.AddWithValue("@ChangeAmount", changeAmount);
                cmd.Parameters.AddWithValue("@TransactionReference", string.IsNullOrWhiteSpace(transactionReference) ? DBNull.Value : transactionReference);
                orderId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            foreach (var item in items)
            {
                const string detailSql = """
                    INSERT INTO dbo.OrderDetails (OrderId, BookId, Quantity, UnitPrice, TotalPrice)
                    VALUES (@OrderId, @BookId, @Qty, @Price, @Total);
                    """;
                using var dCmd = new SqlCommand(detailSql, conn, tx);
                dCmd.Parameters.AddWithValue("@OrderId", orderId);
                dCmd.Parameters.AddWithValue("@BookId", item.BookId);
                dCmd.Parameters.AddWithValue("@Qty", item.Quantity);
                dCmd.Parameters.AddWithValue("@Price", item.UnitPrice);
                dCmd.Parameters.AddWithValue("@Total", item.TotalPrice);
                dCmd.ExecuteNonQuery();
            }

            if (customerId.HasValue)
            {
                const string custSql = """
                    UPDATE dbo.Customers
                    SET Points = Points + @Earned - @Used,
                        TotalSpent = TotalSpent + @Final,
                        MembershipTier = CASE
                            WHEN Points + @Earned - @Used >= @DiamondMin THEN N'Kim cương'
                            WHEN Points + @Earned - @Used >= @GoldMin THEN N'Vàng'
                            WHEN Points + @Earned - @Used >= @SilverMin THEN N'Bạc'
                            ELSE N'Đồng'
                        END
                    WHERE CustomerId = @CustomerId AND Points >= @Used;
                    """;
                using var cCmd = new SqlCommand(custSql, conn, tx);
                cCmd.Parameters.AddWithValue("@Earned", pointsEarned);
                cCmd.Parameters.AddWithValue("@Used", pointsUsed);
                cCmd.Parameters.AddWithValue("@Final", finalAmount);
                cCmd.Parameters.AddWithValue("@DiamondMin", settings.TierDiamondMinPoints);
                cCmd.Parameters.AddWithValue("@GoldMin", settings.TierGoldMinPoints);
                cCmd.Parameters.AddWithValue("@SilverMin", settings.TierSilverMinPoints);
                cCmd.Parameters.AddWithValue("@CustomerId", customerId.Value);
                if (cCmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Điểm tích lũy của khách hàng đã thay đổi hoặc không đủ để sử dụng.");
            }

            if (finalAmount > 0)
            {
                const string receiptSql = """
                    DECLARE @PosCatId INT = (SELECT TOP 1 CategoryId FROM dbo.AccountingCategories WHERE CategoryCode = N'THU_BANHANG');
                    DECLARE @Payer NVARCHAR(150) = N'Khách lẻ';
                    IF @CustomerId IS NOT NULL
                        SELECT TOP 1 @Payer = FullName FROM dbo.Customers WHERE CustomerId = @CustomerId;

                    IF @PosCatId IS NOT NULL
                       AND NOT EXISTS (SELECT 1 FROM dbo.CashReceipts WHERE RelatedOrderId = @OrderId AND Status <> N'CANCELLED')
                    BEGIN
                        INSERT INTO dbo.CashReceipts
                            (ReceiptCode, ReceiptDate, AccountingCategoryId, SourceType, RelatedOrderId, PayerName,
                             Amount, PaymentMethod, TransactionReference, Status, IsAutoGenerated, CreatedByUserId, Notes)
                        VALUES
                            (N'PT-' + @OrderCode, SYSDATETIME(), @PosCatId, N'POS_ORDER', @OrderId, @Payer,
                             @Amount, @PaymentMethod, @TxRef, N'COMPLETED', 1, @StaffUserId,
                             N'Tự động ghi nhận từ hóa đơn bán hàng ' + @OrderCode);
                    END
                    """;
                using var rCmd = new SqlCommand(receiptSql, conn, tx);
                rCmd.Parameters.AddWithValue("@OrderId", orderId);
                rCmd.Parameters.AddWithValue("@OrderCode", orderCode);
                rCmd.Parameters.Add("@CustomerId", System.Data.SqlDbType.Int).Value =
                    customerId.HasValue ? customerId.Value : DBNull.Value;
                rCmd.Parameters.AddWithValue("@Amount", finalAmount);
                rCmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                rCmd.Parameters.AddWithValue("@TxRef", string.IsNullOrWhiteSpace(transactionReference) ? DBNull.Value : transactionReference.Trim());
                rCmd.Parameters.AddWithValue("@StaffUserId", staffUserId);
                rCmd.ExecuteNonQuery();
            }

            tx.Commit();
            return orderCode;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public List<OrderSummary> GetOrders(string? search = null)
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        string sql = """
            SELECT o.OrderId, o.OrderCode, o.CustomerId,
                   ISNULL(c.CustomerCode, N'KHLE'),
                   ISNULL(c.FullName, N'Khách lẻ'),
                   ISNULL(c.Phone, N''),
                   o.OrderDate, o.TotalAmount, o.DiscountAmount, o.FinalAmount, o.PointsEarned, o.PointsUsed,
                   o.Status, o.Notes, o.PaymentMethod, o.PaymentStatus,
                   o.AmountReceived, o.ChangeAmount, o.TransactionReference, o.PaymentDate,
                   (SELECT ISNULL(SUM(od.Quantity), 0) FROM dbo.OrderDetails od WHERE od.OrderId = o.OrderId) AS TotalItems
            FROM dbo.Orders o
            LEFT JOIN dbo.Customers c ON o.CustomerId = c.CustomerId
            """;

        if (!string.IsNullOrWhiteSpace(search))
        {
            sql += " WHERE o.OrderCode LIKE @Kw OR c.CustomerCode LIKE @Kw OR c.FullName LIKE @Kw OR c.Phone LIKE @Kw";
        }
        sql += " ORDER BY o.OrderId DESC;";

        var list = new List<OrderSummary>();
        using var cmd = new SqlCommand(sql, conn);
        if (!string.IsNullOrWhiteSpace(search))
        {
            cmd.Parameters.AddWithValue("@Kw", $"%{search.Trim()}%");
        }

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
                PaymentStatus = r.GetString(15),
                AmountReceived = r.GetDecimal(16),
                ChangeAmount = r.GetDecimal(17),
                TransactionReference = r.IsDBNull(18) ? null : r.GetString(18),
                PaymentDate = r.IsDBNull(19) ? null : r.GetDateTime(19),
                TotalItems = r.GetInt32(20)
            });
        }
        return list;
    }

    public List<OrderSummary> GetOrdersByCustomer(int customerId)
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT o.OrderId, o.OrderCode, o.CustomerId,
                   ISNULL(c.CustomerCode, N'KHLE'), ISNULL(c.FullName, N'Khách lẻ'), ISNULL(c.Phone, N''),
                   o.OrderDate, o.TotalAmount, o.DiscountAmount, o.FinalAmount, o.PointsEarned, o.PointsUsed,
                   o.Status, o.Notes, o.PaymentMethod, o.PaymentStatus,
                   o.AmountReceived, o.ChangeAmount, o.TransactionReference, o.PaymentDate,
                   (SELECT ISNULL(SUM(od.Quantity), 0) FROM dbo.OrderDetails od WHERE od.OrderId = o.OrderId)
            FROM dbo.Orders o
            INNER JOIN dbo.Customers c ON c.CustomerId = o.CustomerId
            WHERE o.CustomerId = @CustomerId
            ORDER BY o.OrderDate DESC;
            """;
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@CustomerId", customerId);
        using var rd = cmd.ExecuteReader();
        var list = new List<OrderSummary>();
        while (rd.Read())
        {
            list.Add(new OrderSummary
            {
                OrderId = rd.GetInt32(0),
                OrderCode = rd.GetString(1),
                CustomerId = rd.IsDBNull(2) ? null : rd.GetInt32(2),
                CustomerCode = rd.GetString(3),
                CustomerName = rd.GetString(4),
                CustomerPhone = rd.GetString(5),
                OrderDate = rd.GetDateTime(6),
                TotalAmount = rd.GetDecimal(7),
                DiscountAmount = rd.GetDecimal(8),
                FinalAmount = rd.GetDecimal(9),
                PointsEarned = rd.GetInt32(10),
                PointsUsed = rd.GetInt32(11),
                Status = rd.GetString(12),
                Notes = rd.IsDBNull(13) ? null : rd.GetString(13),
                PaymentMethod = rd.IsDBNull(14) ? null : rd.GetString(14),
                PaymentStatus = rd.GetString(15),
                AmountReceived = rd.GetDecimal(16),
                ChangeAmount = rd.GetDecimal(17),
                TransactionReference = rd.IsDBNull(18) ? null : rd.GetString(18),
                PaymentDate = rd.IsDBNull(19) ? null : rd.GetDateTime(19),
                TotalItems = rd.GetInt32(20)
            });
        }
        return list;
    }

    public List<OrderDetailItem> GetOrderDetails(int orderId)
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT od.OrderDetailId, od.OrderId, od.BookId, b.BookCode, b.Title, od.UnitPrice, od.Quantity, od.TotalPrice
            FROM dbo.OrderDetails od
            INNER JOIN dbo.Books b ON od.BookId = b.BookId
            WHERE od.OrderId = @OrderId;
            """;

        var list = new List<OrderDetailItem>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@OrderId", orderId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new OrderDetailItem
            {
                OrderDetailId = r.GetInt32(0),
                OrderId = r.GetInt32(1),
                BookId = r.GetInt32(2),
                BookCode = r.GetString(3),
                BookTitle = r.GetString(4),
                UnitPrice = r.GetDecimal(5),
                Quantity = r.GetInt32(6),
                TotalPrice = r.GetDecimal(7)
            });
        }
        return list;
    }
}

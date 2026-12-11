using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using Microsoft.Data.SqlClient;

namespace BookstoreManagementSystem.Data;

public sealed class WarehouseRepository
{
    public WarehouseDashboardStats GetDashboardStats()
    {
        SessionContext.RequirePermission(ModuleCodes.WarehouseDashboard, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT
                (SELECT COUNT(*) FROM dbo.Books) AS TotalTitles,
                (SELECT ISNULL(SUM(AvailableCopies), 0) FROM dbo.Books) AS TotalStockCopies,
                (SELECT COUNT(*) FROM dbo.Books WHERE AvailableCopies > 0 AND AvailableCopies <= 5) AS LowStockCount,
                (SELECT COUNT(*) FROM dbo.Books WHERE AvailableCopies <= 0) AS OutOfStockCount,
                (SELECT COUNT(*) FROM dbo.PurchaseImports WHERE Status = N'COMPLETED' AND CAST(ImportDate AS DATE) = CAST(GETDATE() AS DATE)) AS ImportsTodayCount,
                (SELECT COUNT(*) FROM dbo.StockExports WHERE Status = N'COMPLETED' AND CAST(ExportDate AS DATE) = CAST(GETDATE() AS DATE)) AS ExportsTodayCount,
                (SELECT ISNULL(SUM(AvailableCopies * Price), 0) FROM dbo.Books) AS TotalStockValue,
                (SELECT COUNT(*) FROM dbo.PurchaseImports WHERE Status = N'COMPLETED' AND MONTH(ImportDate) = MONTH(GETDATE()) AND YEAR(ImportDate) = YEAR(GETDATE())) AS ImportsMonthCount,
                (SELECT ISNULL(SUM(TotalAmount), 0) FROM dbo.PurchaseImports WHERE Status = N'COMPLETED' AND MONTH(ImportDate) = MONTH(GETDATE()) AND YEAR(ImportDate) = YEAR(GETDATE())) AS ImportValueMonth,
                (SELECT COUNT(*) FROM dbo.StockExports WHERE Status = N'COMPLETED' AND MONTH(ExportDate) = MONTH(GETDATE()) AND YEAR(ExportDate) = YEAR(GETDATE())) AS ExportsMonthCount,
                (SELECT COUNT(*) FROM dbo.StockAudits WHERE MONTH(AuditDate) = MONTH(GETDATE()) AND YEAR(AuditDate) = YEAR(GETDATE())) AS AuditsMonthCount;
            """;

        using var cmd = new SqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return new WarehouseDashboardStats();

        return new WarehouseDashboardStats
        {
            TotalTitles = r.GetInt32(0),
            TotalStockCopies = r.GetInt32(1),
            LowStockCount = r.GetInt32(2),
            OutOfStockCount = r.GetInt32(3),
            ImportsTodayCount = r.GetInt32(4),
            ExportsTodayCount = r.GetInt32(5),
            TotalStockValue = r.GetDecimal(6),
            ImportsThisMonthCount = r.GetInt32(7),
            ImportValueThisMonth = r.GetDecimal(8),
            ExportsThisMonthCount = r.GetInt32(9),
            AuditsThisMonthCount = r.GetInt32(10)
        };
    }

    public List<ChartPoint> GetStockMovementChart(int days = 14)
    {
        SessionContext.RequirePermission(ModuleCodes.WarehouseDashboard, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            WITH Days AS (
                SELECT 0 AS Offset
                UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4
                UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9
                UNION ALL SELECT 10 UNION ALL SELECT 11 UNION ALL SELECT 12 UNION ALL SELECT 13
            ),
            D AS (
                SELECT CAST(DATEADD(DAY, -Offset, CAST(GETDATE() AS DATE)) AS DATE) AS Dt
                FROM Days WHERE Offset < @Days
            )
            SELECT FORMAT(d.Dt, 'dd/MM') AS Label,
                   ISNULL((SELECT SUM(pid.Quantity) FROM dbo.PurchaseImportDetails pid INNER JOIN dbo.PurchaseImports pi ON pid.ImportId = pi.ImportId WHERE pi.Status = N'COMPLETED' AND CAST(pi.ImportDate AS DATE) = d.Dt), 0)
                 + ISNULL((SELECT SUM(sed.Quantity) FROM dbo.StockExportDetails sed INNER JOIN dbo.StockExports se ON sed.ExportId = se.ExportId WHERE se.Status = N'COMPLETED' AND CAST(se.ExportDate AS DATE) = d.Dt), 0)
                 + ISNULL((SELECT SUM(od.Quantity) FROM dbo.OrderDetails od INNER JOIN dbo.Orders o ON od.OrderId = o.OrderId WHERE o.Status = N'Đã thanh toán' AND CAST(o.OrderDate AS DATE) = d.Dt), 0) AS TotalVolume
            FROM D d
            ORDER BY d.Dt ASC;
            """;

        var list = new List<ChartPoint>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Days", Math.Clamp(days, 7, 14));
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new ChartPoint { Label = r.GetString(0), Value = r.GetInt32(1) });
        return list;
    }

    public List<Book> GetLowStockBooks(int threshold = 5)
    {
        SessionContext.RequirePermission(ModuleCodes.WarehouseDashboard, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT b.BookId, b.BookCode, b.Title, b.ISBN,
                   b.CategoryId, c.CategoryName,
                   b.PublishYear, b.Language, b.Price, b.TotalCopies, b.AvailableCopies,
                   b.ShelfLocation, b.Description, b.ImagePath, b.Status
            FROM dbo.Books b
            INNER JOIN dbo.Categories c ON b.CategoryId = c.CategoryId
            WHERE b.AvailableCopies <= @Threshold
            ORDER BY b.AvailableCopies ASC, b.Title ASC;
            """;
        var list = new List<Book>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Threshold", threshold);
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

    public List<Book> GetAllBooksSnapshot()
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT b.BookId, b.BookCode, b.Title, b.ISBN,
                   b.CategoryId, c.CategoryName,
                   b.PublishYear, b.Language, b.Price, b.TotalCopies, b.AvailableCopies,
                   b.ShelfLocation, b.Description, b.ImagePath, b.Status
            FROM dbo.Books b
            INNER JOIN dbo.Categories c ON b.CategoryId = c.CategoryId
            ORDER BY b.Title ASC;
            """;
        var list = new List<Book>();
        using var cmd = new SqlCommand(sql, conn);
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

    public List<Supplier> GetSuppliers(string? search = null, bool activeOnly = false)
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT SupplierId, SupplierCode, SupplierName, Phone, Email, Address, TaxCode, Notes, IsActive
            FROM dbo.Suppliers
            WHERE (@ActiveOnly = 0 OR IsActive = 1)
              AND (@Search IS NULL OR SupplierCode LIKE @Search OR SupplierName LIKE @Search OR Phone LIKE @Search)
            ORDER BY SupplierName;
            """;
        var list = new List<Supplier>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ActiveOnly", activeOnly ? 1 : 0);
        cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : $"%{search.Trim()}%");
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Supplier
            {
                SupplierId = r.GetInt32(0),
                SupplierCode = r.GetString(1),
                SupplierName = r.GetString(2),
                Phone = r.IsDBNull(3) ? null : r.GetString(3),
                Email = r.IsDBNull(4) ? null : r.GetString(4),
                Address = r.IsDBNull(5) ? null : r.GetString(5),
                TaxCode = r.IsDBNull(6) ? null : r.GetString(6),
                Notes = r.IsDBNull(7) ? null : r.GetString(7),
                IsActive = r.GetBoolean(8)
            });
        }
        return list;
    }

    public void SaveSupplier(Supplier supplier)
    {
        SessionContext.RequirePermission(
            ModuleCodes.WarehouseSuppliers,
            supplier.SupplierId == 0 ? PermissionActions.Create : PermissionActions.Update);

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        string sql = supplier.SupplierId == 0
            ? """
              INSERT INTO dbo.Suppliers (SupplierCode, SupplierName, Phone, Email, Address, TaxCode, Notes, IsActive)
              VALUES (@Code, @Name, @Phone, @Email, @Address, @TaxCode, @Notes, @IsActive);
              """
            : """
              UPDATE dbo.Suppliers
              SET SupplierCode = @Code, SupplierName = @Name, Phone = @Phone, Email = @Email,
                  Address = @Address, TaxCode = @TaxCode, Notes = @Notes, IsActive = @IsActive
              WHERE SupplierId = @Id;
              """;
        using var cmd = new SqlCommand(sql, conn);
        if (supplier.SupplierId != 0) cmd.Parameters.AddWithValue("@Id", supplier.SupplierId);
        cmd.Parameters.AddWithValue("@Code", supplier.SupplierCode.Trim());
        cmd.Parameters.AddWithValue("@Name", supplier.SupplierName.Trim());
        cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(supplier.Phone) ? DBNull.Value : supplier.Phone.Trim());
        cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(supplier.Email) ? DBNull.Value : supplier.Email.Trim());
        cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(supplier.Address) ? DBNull.Value : supplier.Address.Trim());
        cmd.Parameters.AddWithValue("@TaxCode", string.IsNullOrWhiteSpace(supplier.TaxCode) ? DBNull.Value : supplier.TaxCode.Trim());
        cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(supplier.Notes) ? DBNull.Value : supplier.Notes.Trim());
        cmd.Parameters.AddWithValue("@IsActive", supplier.IsActive);
        cmd.ExecuteNonQuery();
    }

    public List<PurchaseImportSummary> GetImports(string? search = null, DateTime? from = null, DateTime? to = null, string? paymentStatus = null)
    {
        if (!SessionContext.HasPermission(ModuleCodes.WarehouseImports, PermissionActions.View) &&
            !SessionContext.HasPermission(ModuleCodes.AccImports, PermissionActions.View))
        {
            SessionContext.RequirePermission(ModuleCodes.WarehouseImports, PermissionActions.View);
        }

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT pi.ImportId, pi.ImportCode, pi.SupplierId, s.SupplierCode, s.SupplierName,
                   pi.ImportDate, pi.CreatedByUserId, ISNULL(st.FullName, u.Username) AS StaffName,
                   pi.TotalAmount, pi.PaidAmount, pi.PaymentStatus, pi.DueDate, pi.Status, pi.Notes
            FROM dbo.PurchaseImports pi
            INNER JOIN dbo.Suppliers s ON pi.SupplierId = s.SupplierId
            INNER JOIN dbo.Users u ON pi.CreatedByUserId = u.UserId
            LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
            WHERE (@From IS NULL OR pi.ImportDate >= @From)
              AND (@To IS NULL OR pi.ImportDate < @To)
              AND (@PayStatus IS NULL OR pi.PaymentStatus = @PayStatus)
              AND (@Search IS NULL OR pi.ImportCode LIKE @Search OR s.SupplierName LIKE @Search OR s.SupplierCode LIKE @Search)
            ORDER BY pi.ImportId DESC;
            """;

        var list = new List<PurchaseImportSummary>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", from.HasValue ? from.Value.Date : DBNull.Value);
        cmd.Parameters.AddWithValue("@To", to.HasValue ? to.Value.Date.AddDays(1) : DBNull.Value);
        cmd.Parameters.AddWithValue("@PayStatus", string.IsNullOrWhiteSpace(paymentStatus) || paymentStatus == "Tất cả" ? DBNull.Value : paymentStatus);
        cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : $"%{search.Trim()}%");
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new PurchaseImportSummary
            {
                ImportId = r.GetInt32(0),
                ImportCode = r.GetString(1),
                SupplierId = r.GetInt32(2),
                SupplierCode = r.GetString(3),
                SupplierName = r.GetString(4),
                ImportDate = r.GetDateTime(5),
                CreatedByUserId = r.GetInt32(6),
                StaffName = r.GetString(7),
                TotalAmount = r.GetDecimal(8),
                PaidAmount = r.GetDecimal(9),
                PaymentStatus = r.GetString(10),
                DueDate = r.IsDBNull(11) ? null : r.GetDateTime(11),
                Status = r.GetString(12),
                Notes = r.IsDBNull(13) ? null : r.GetString(13)
            });
        }
        return list;
    }

    public List<PurchaseImportDetailItem> GetImportDetails(int importId)
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT d.ImportDetailId, d.ImportId, d.BookId, b.BookCode, b.Title, d.Quantity, d.UnitCost, d.TotalCost
            FROM dbo.PurchaseImportDetails d
            INNER JOIN dbo.Books b ON d.BookId = b.BookId
            WHERE d.ImportId = @Id
            ORDER BY d.ImportDetailId;
            """;
        var list = new List<PurchaseImportDetailItem>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", importId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new PurchaseImportDetailItem
            {
                ImportDetailId = r.GetInt32(0),
                ImportId = r.GetInt32(1),
                BookId = r.GetInt32(2),
                BookCode = r.GetString(3),
                BookTitle = r.GetString(4),
                Quantity = r.GetInt32(5),
                UnitCost = r.GetDecimal(6),
                TotalCost = r.GetDecimal(7)
            });
        }
        return list;
    }

    public string CreatePurchaseImport(
        int supplierId,
        DateTime importDate,
        DateTime? dueDate,
        string? notes,
        List<PurchaseImportDetailItem> items)
    {
        SessionContext.RequirePermission(ModuleCodes.WarehouseImports, PermissionActions.Create);
        if (items.Count == 0)
            throw new InvalidOperationException("Vui lòng chọn ít nhất một đầu sách để nhập kho.");

        int userId = SessionContext.CurrentUser!.UserId;
        decimal totalAmount = items.Sum(x => x.Quantity * x.UnitCost);
        if (totalAmount <= 0)
            throw new InvalidOperationException("Tổng tiền phiếu nhập phải lớn hơn 0.");

        string importCode = $"PN{DateTime.Now:yyMMddHHmmss}{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            const string insertImportSql = """
                INSERT INTO dbo.PurchaseImports
                    (ImportCode, SupplierId, ImportDate, CreatedByUserId, TotalAmount, PaidAmount, PaymentStatus, DueDate, Status, Notes)
                VALUES
                    (@Code, @SupplierId, @ImportDate, @UserId, @Total, 0, N'UNPAID', @DueDate, N'COMPLETED', @Notes);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """;
            int importId;
            using (var cmd = new SqlCommand(insertImportSql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@Code", importCode);
                cmd.Parameters.AddWithValue("@SupplierId", supplierId);
                cmd.Parameters.AddWithValue("@ImportDate", importDate);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Total", totalAmount);
                cmd.Parameters.AddWithValue("@DueDate", dueDate.HasValue ? dueDate.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(notes) ? DBNull.Value : notes.Trim());
                importId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            foreach (var item in items)
            {
                decimal lineTotal = item.Quantity * item.UnitCost;
                const string detailSql = """
                    INSERT INTO dbo.PurchaseImportDetails (ImportId, BookId, Quantity, UnitCost, TotalCost)
                    VALUES (@ImportId, @BookId, @Qty, @UnitCost, @TotalCost);
                    """;
                using (var dCmd = new SqlCommand(detailSql, conn, tx))
                {
                    dCmd.Parameters.AddWithValue("@ImportId", importId);
                    dCmd.Parameters.AddWithValue("@BookId", item.BookId);
                    dCmd.Parameters.AddWithValue("@Qty", item.Quantity);
                    dCmd.Parameters.AddWithValue("@UnitCost", item.UnitCost);
                    dCmd.Parameters.AddWithValue("@TotalCost", lineTotal);
                    dCmd.ExecuteNonQuery();
                }

                // Update stock and weighted average CostPrice
                const string bookUpdateSql = """
                    UPDATE dbo.Books
                    SET CostPrice = CASE
                            WHEN AvailableCopies + @Qty <= 0 THEN @UnitCost
                            WHEN CostPrice IS NULL OR CostPrice <= 0 THEN @UnitCost
                            ELSE ROUND(((ISNULL(CostPrice, @UnitCost) * AvailableCopies) + (@UnitCost * @Qty)) / NULLIF(AvailableCopies + @Qty, 0), 0)
                        END,
                        TotalCopies = TotalCopies + @Qty,
                        AvailableCopies = AvailableCopies + @Qty,
                        Status = N'Còn sách',
                        UpdatedAt = SYSDATETIME()
                    WHERE BookId = @BookId;
                    """;
                using var bCmd = new SqlCommand(bookUpdateSql, conn, tx);
                bCmd.Parameters.AddWithValue("@Qty", item.Quantity);
                bCmd.Parameters.AddWithValue("@UnitCost", item.UnitCost);
                bCmd.Parameters.AddWithValue("@BookId", item.BookId);
                bCmd.ExecuteNonQuery();
            }

            string debtCode = $"CN-{importCode}";
            const string debtSql = """
                INSERT INTO dbo.DebtRecords
                    (DebtCode, DebtType, SupplierId, ReferenceType, ReferenceId, ReferenceCode, OriginalAmount, PaidAmount, DueDate, Status, Notes)
                VALUES
                    (@DebtCode, N'PAYABLE', @SupplierId, N'PURCHASE_IMPORT', @ImportId, @ImportCode, @Amount, 0, @DueDate, N'UNPAID', @Notes);
                """;
            using (var debtCmd = new SqlCommand(debtSql, conn, tx))
            {
                debtCmd.Parameters.AddWithValue("@DebtCode", debtCode);
                debtCmd.Parameters.AddWithValue("@SupplierId", supplierId);
                debtCmd.Parameters.AddWithValue("@ImportId", importId);
                debtCmd.Parameters.AddWithValue("@ImportCode", importCode);
                debtCmd.Parameters.AddWithValue("@Amount", totalAmount);
                debtCmd.Parameters.AddWithValue("@DueDate", dueDate.HasValue ? dueDate.Value.Date : DateTime.Today.AddDays(30));
                debtCmd.Parameters.AddWithValue("@Notes", $"Công nợ nhập hàng từ phiếu {importCode}");
                debtCmd.ExecuteNonQuery();
            }

            PermissionRepository.WriteAuditLog(conn, tx, ModuleCodes.WarehouseImports, PermissionActions.Create, "PurchaseImports", importCode, $"Lập phiếu nhập kho {importCode}, tổng tiền {totalAmount:N0} đ");
            tx.Commit();
            return importCode;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public List<StockExportSummary> GetExports(string? search = null, DateTime? from = null, DateTime? to = null)
    {
        SessionContext.RequirePermission(ModuleCodes.WarehouseExports, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT se.ExportId, se.ExportCode, se.ExportDate, se.ExportType, se.CreatedByUserId,
                   ISNULL(st.FullName, u.Username) AS StaffName, se.TotalQuantity, se.EstimatedValue, se.Status, se.Reason
            FROM dbo.StockExports se
            INNER JOIN dbo.Users u ON se.CreatedByUserId = u.UserId
            LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
            WHERE (@From IS NULL OR se.ExportDate >= @From)
              AND (@To IS NULL OR se.ExportDate < @To)
              AND (@Search IS NULL OR se.ExportCode LIKE @Search OR se.ExportType LIKE @Search OR se.Reason LIKE @Search)
            ORDER BY se.ExportId DESC;
            """;
        var list = new List<StockExportSummary>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", from.HasValue ? from.Value.Date : DBNull.Value);
        cmd.Parameters.AddWithValue("@To", to.HasValue ? to.Value.Date.AddDays(1) : DBNull.Value);
        cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : $"%{search.Trim()}%");
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new StockExportSummary
            {
                ExportId = r.GetInt32(0),
                ExportCode = r.GetString(1),
                ExportDate = r.GetDateTime(2),
                ExportType = r.GetString(3),
                CreatedByUserId = r.GetInt32(4),
                StaffName = r.GetString(5),
                TotalQuantity = r.GetInt32(6),
                EstimatedValue = r.GetDecimal(7),
                Status = r.GetString(8),
                Reason = r.IsDBNull(9) ? null : r.GetString(9)
            });
        }
        return list;
    }

    public List<StockExportDetailItem> GetExportDetails(int exportId)
    {
        SessionContext.RequirePermission(ModuleCodes.WarehouseExports, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT d.ExportDetailId, d.ExportId, d.BookId, b.BookCode, b.Title, d.Quantity, d.UnitValue, d.TotalValue
            FROM dbo.StockExportDetails d
            INNER JOIN dbo.Books b ON d.BookId = b.BookId
            WHERE d.ExportId = @Id
            ORDER BY d.ExportDetailId;
            """;
        var list = new List<StockExportDetailItem>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", exportId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new StockExportDetailItem
            {
                ExportDetailId = r.GetInt32(0),
                ExportId = r.GetInt32(1),
                BookId = r.GetInt32(2),
                BookCode = r.GetString(3),
                BookTitle = r.GetString(4),
                Quantity = r.GetInt32(5),
                UnitValue = r.GetDecimal(6),
                TotalValue = r.GetDecimal(7)
            });
        }
        return list;
    }

    public string CreateStockExport(string exportType, DateTime exportDate, string? reason, List<StockExportDetailItem> items)
    {
        SessionContext.RequirePermission(ModuleCodes.WarehouseExports, PermissionActions.Create);
        if (items.Count == 0)
            throw new InvalidOperationException("Vui lòng chọn ít nhất một đầu sách để xuất kho.");

        int userId = SessionContext.CurrentUser!.UserId;
        int totalQty = items.Sum(x => x.Quantity);
        decimal estValue = items.Sum(x => x.Quantity * x.UnitValue);
        string exportCode = $"PX{DateTime.Now:yyMMddHHmmss}{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            const string insertSql = """
                INSERT INTO dbo.StockExports (ExportCode, ExportDate, ExportType, CreatedByUserId, TotalQuantity, EstimatedValue, Status, Reason)
                VALUES (@Code, @Date, @Type, @UserId, @TotalQty, @EstVal, N'COMPLETED', @Reason);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """;
            int exportId;
            using (var cmd = new SqlCommand(insertSql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@Code", exportCode);
                cmd.Parameters.AddWithValue("@Date", exportDate);
                cmd.Parameters.AddWithValue("@Type", exportType);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@TotalQty", totalQty);
                cmd.Parameters.AddWithValue("@EstVal", estValue);
                cmd.Parameters.AddWithValue("@Reason", string.IsNullOrWhiteSpace(reason) ? DBNull.Value : reason.Trim());
                exportId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            foreach (var item in items)
            {
                const string detailSql = """
                    INSERT INTO dbo.StockExportDetails (ExportId, BookId, Quantity, UnitValue, TotalValue)
                    VALUES (@ExportId, @BookId, @Qty, @UnitVal, @TotalVal);
                    """;
                using (var dCmd = new SqlCommand(detailSql, conn, tx))
                {
                    dCmd.Parameters.AddWithValue("@ExportId", exportId);
                    dCmd.Parameters.AddWithValue("@BookId", item.BookId);
                    dCmd.Parameters.AddWithValue("@Qty", item.Quantity);
                    dCmd.Parameters.AddWithValue("@UnitVal", item.UnitValue);
                    dCmd.Parameters.AddWithValue("@TotalVal", item.Quantity * item.UnitValue);
                    dCmd.ExecuteNonQuery();
                }

                const string stockSql = """
                    UPDATE dbo.Books
                    SET AvailableCopies = AvailableCopies - @Qty,
                        Status = CASE WHEN AvailableCopies - @Qty <= 0 THEN N'Hết hàng' ELSE N'Còn sách' END,
                        UpdatedAt = SYSDATETIME()
                    WHERE BookId = @BookId AND AvailableCopies >= @Qty;
                    """;
                using var sCmd = new SqlCommand(stockSql, conn, tx);
                sCmd.Parameters.AddWithValue("@Qty", item.Quantity);
                sCmd.Parameters.AddWithValue("@BookId", item.BookId);
                if (sCmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException($"Sách '{item.BookTitle}' không đủ tồn kho để xuất.");
            }

            PermissionRepository.WriteAuditLog(conn, tx, ModuleCodes.WarehouseExports, PermissionActions.Create, "StockExports", exportCode, $"Lập phiếu xuất kho {exportCode} ({exportType}), tổng SL {totalQty}");
            tx.Commit();
            return exportCode;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public List<StockAuditSummary> GetAudits(string? search = null)
    {
        SessionContext.RequirePermission(ModuleCodes.WarehouseAudits, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT a.AuditId, a.AuditCode, a.AuditDate, a.CreatedByUserId, ISNULL(st.FullName, u.Username) AS StaffName,
                   a.Status, a.TotalCheckedBooks, a.TotalDiscrepancyQty, a.ApplyStockAdjustment, a.Notes
            FROM dbo.StockAudits a
            INNER JOIN dbo.Users u ON a.CreatedByUserId = u.UserId
            LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
            WHERE (@Search IS NULL OR a.AuditCode LIKE @Search OR a.Notes LIKE @Search)
            ORDER BY a.AuditId DESC;
            """;
        var list = new List<StockAuditSummary>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : $"%{search.Trim()}%");
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new StockAuditSummary
            {
                AuditId = r.GetInt32(0),
                AuditCode = r.GetString(1),
                AuditDate = r.GetDateTime(2),
                CreatedByUserId = r.GetInt32(3),
                StaffName = r.GetString(4),
                Status = r.GetString(5),
                TotalCheckedBooks = r.GetInt32(6),
                TotalDiscrepancyQty = r.GetInt32(7),
                ApplyStockAdjustment = r.GetBoolean(8),
                Notes = r.IsDBNull(9) ? null : r.GetString(9)
            });
        }
        return list;
    }

    public List<StockAuditDetailItem> GetAuditDetails(int auditId)
    {
        SessionContext.RequirePermission(ModuleCodes.WarehouseAudits, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT d.AuditDetailId, d.AuditId, d.BookId, b.BookCode, b.Title, d.SystemQuantity, d.ActualQuantity, d.Note
            FROM dbo.StockAuditDetails d
            INNER JOIN dbo.Books b ON d.BookId = b.BookId
            WHERE d.AuditId = @Id
            ORDER BY b.Title;
            """;
        var list = new List<StockAuditDetailItem>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", auditId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new StockAuditDetailItem
            {
                AuditDetailId = r.GetInt32(0),
                AuditId = r.GetInt32(1),
                BookId = r.GetInt32(2),
                BookCode = r.GetString(3),
                BookTitle = r.GetString(4),
                SystemQuantity = r.GetInt32(5),
                ActualQuantity = r.GetInt32(6),
                Note = r.IsDBNull(7) ? null : r.GetString(7)
            });
        }
        return list;
    }

    public string CreateStockAudit(DateTime auditDate, bool applyAdjustment, string? notes, List<StockAuditDetailItem> items)
    {
        SessionContext.RequirePermission(ModuleCodes.WarehouseAudits, PermissionActions.Create);
        if (applyAdjustment)
            SessionContext.RequirePermission(ModuleCodes.WarehouseAudits, PermissionActions.Approve, "Tài khoản không có quyền duyệt điều chỉnh tồn kho khi kiểm kê.");
        if (items.Count == 0)
            throw new InvalidOperationException("Danh sách kiểm kê đang trống.");

        int userId = SessionContext.CurrentUser!.UserId;
        int totalDiff = items.Sum(x => x.ActualQuantity - x.SystemQuantity);
        string auditCode = $"KK{DateTime.Now:yyMMddHHmmss}{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";

        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            const string sql = """
                INSERT INTO dbo.StockAudits (AuditCode, AuditDate, CreatedByUserId, Status, TotalCheckedBooks, TotalDiscrepancyQty, ApplyStockAdjustment, Notes)
                VALUES (@Code, @Date, @UserId, @Status, @TotalBooks, @TotalDiff, @Apply, @Notes);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """;
            int auditId;
            using (var cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@Code", auditCode);
                cmd.Parameters.AddWithValue("@Date", auditDate);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Status", applyAdjustment ? "APPLIED" : "COMPLETED");
                cmd.Parameters.AddWithValue("@TotalBooks", items.Count);
                cmd.Parameters.AddWithValue("@TotalDiff", totalDiff);
                cmd.Parameters.AddWithValue("@Apply", applyAdjustment);
                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(notes) ? DBNull.Value : notes.Trim());
                auditId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            foreach (var item in items)
            {
                const string detailSql = """
                    INSERT INTO dbo.StockAuditDetails (AuditId, BookId, SystemQuantity, ActualQuantity, DiscrepancyQty, Note)
                    VALUES (@AuditId, @BookId, @SysQty, @ActQty, @DiffQty, @Note);
                    """;
                using (var dCmd = new SqlCommand(detailSql, conn, tx))
                {
                    dCmd.Parameters.AddWithValue("@AuditId", auditId);
                    dCmd.Parameters.AddWithValue("@BookId", item.BookId);
                    dCmd.Parameters.AddWithValue("@SysQty", item.SystemQuantity);
                    dCmd.Parameters.AddWithValue("@ActQty", item.ActualQuantity);
                    dCmd.Parameters.AddWithValue("@DiffQty", item.ActualQuantity - item.SystemQuantity);
                    dCmd.Parameters.AddWithValue("@Note", string.IsNullOrWhiteSpace(item.Note) ? DBNull.Value : item.Note.Trim());
                    dCmd.ExecuteNonQuery();
                }

                if (applyAdjustment && item.ActualQuantity != item.SystemQuantity)
                {
                    const string adjustSql = """
                        UPDATE dbo.Books
                        SET TotalCopies = CASE WHEN TotalCopies < @ActQty THEN @ActQty ELSE TotalCopies END,
                            AvailableCopies = @ActQty,
                            Status = CASE WHEN @ActQty <= 0 THEN N'Hết hàng' ELSE N'Còn sách' END,
                            UpdatedAt = SYSDATETIME()
                        WHERE BookId = @BookId;
                        """;
                    using var aCmd = new SqlCommand(adjustSql, conn, tx);
                    aCmd.Parameters.AddWithValue("@ActQty", item.ActualQuantity);
                    aCmd.Parameters.AddWithValue("@BookId", item.BookId);
                    aCmd.ExecuteNonQuery();
                }
            }

            PermissionRepository.WriteAuditLog(conn, tx, ModuleCodes.WarehouseAudits, PermissionActions.Create, "StockAudits", auditCode, $"Lập phiếu kiểm kê {auditCode}, lệch {totalDiff:+0;-0;0}");
            tx.Commit();
            return auditCode;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public List<StockMovementHistoryItem> GetMovementHistory(string? search, DateTime fromDate, DateTime toDate, string? typeFilter = null)
    {
        SessionContext.RequirePermission(ModuleCodes.WarehouseHistory, PermissionActions.View);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT MovementDate, MovementType, DocumentCode, BookCode, BookTitle, QuantityDelta, ActorName, Note
            FROM (
                SELECT pi.ImportDate AS MovementDate, N'Nhập kho' AS MovementType, pi.ImportCode AS DocumentCode,
                       b.BookCode, b.Title AS BookTitle, pid.Quantity AS QuantityDelta,
                       ISNULL(st.FullName, u.Username) AS ActorName, pi.Notes AS Note
                FROM dbo.PurchaseImportDetails pid
                INNER JOIN dbo.PurchaseImports pi ON pid.ImportId = pi.ImportId
                INNER JOIN dbo.Books b ON pid.BookId = b.BookId
                INNER JOIN dbo.Users u ON pi.CreatedByUserId = u.UserId
                LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
                WHERE pi.Status = N'COMPLETED'

                UNION ALL

                SELECT se.ExportDate AS MovementDate, N'Xuất kho' AS MovementType, se.ExportCode AS DocumentCode,
                       b.BookCode, b.Title AS BookTitle, -sed.Quantity AS QuantityDelta,
                       ISNULL(st.FullName, u.Username) AS ActorName, se.ExportType + ISNULL(N' - ' + se.Reason, N'') AS Note
                FROM dbo.StockExportDetails sed
                INNER JOIN dbo.StockExports se ON sed.ExportId = se.ExportId
                INNER JOIN dbo.Books b ON sed.BookId = b.BookId
                INNER JOIN dbo.Users u ON se.CreatedByUserId = u.UserId
                LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
                WHERE se.Status = N'COMPLETED'

                UNION ALL

                SELECT o.OrderDate AS MovementDate, N'Bán POS' AS MovementType, o.OrderCode AS DocumentCode,
                       b.BookCode, b.Title AS BookTitle, -od.Quantity AS QuantityDelta,
                       ISNULL(st.FullName, u.Username) AS ActorName, o.Notes AS Note
                FROM dbo.OrderDetails od
                INNER JOIN dbo.Orders o ON od.OrderId = o.OrderId
                INNER JOIN dbo.Books b ON od.BookId = b.BookId
                INNER JOIN dbo.Users u ON o.StaffUserId = u.UserId
                LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
                WHERE o.Status = N'Đã thanh toán'

                UNION ALL

                SELECT sa.AuditDate AS MovementDate, N'Kiểm kê' AS MovementType, sa.AuditCode AS DocumentCode,
                       b.BookCode, b.Title AS BookTitle, sad.DiscrepancyQty AS QuantityDelta,
                       ISNULL(st.FullName, u.Username) AS ActorName, sad.Note
                FROM dbo.StockAuditDetails sad
                INNER JOIN dbo.StockAudits sa ON sad.AuditId = sa.AuditId
                INNER JOIN dbo.Books b ON sad.BookId = b.BookId
                INNER JOIN dbo.Users u ON sa.CreatedByUserId = u.UserId
                LEFT JOIN dbo.Staff st ON u.StaffId = st.StaffId
                WHERE sa.ApplyStockAdjustment = 1 AND sad.DiscrepancyQty <> 0
            ) m
            WHERE m.MovementDate >= @From AND m.MovementDate < @To
              AND (@Type IS NULL OR m.MovementType = @Type)
              AND (@Search IS NULL OR m.DocumentCode LIKE @Search OR m.BookCode LIKE @Search OR m.BookTitle LIKE @Search)
            ORDER BY m.MovementDate DESC;
            """;

        var list = new List<StockMovementHistoryItem>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", fromDate.Date);
        cmd.Parameters.AddWithValue("@To", toDate.Date.AddDays(1));
        cmd.Parameters.AddWithValue("@Type", string.IsNullOrWhiteSpace(typeFilter) || typeFilter == "Tất cả" ? DBNull.Value : typeFilter);
        cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : $"%{search.Trim()}%");
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new StockMovementHistoryItem
            {
                MovementDate = r.GetDateTime(0),
                MovementType = r.GetString(1),
                DocumentCode = r.GetString(2),
                BookCode = r.GetString(3),
                BookTitle = r.GetString(4),
                QuantityDelta = r.GetInt32(5),
                ActorName = r.GetString(6),
                Note = r.IsDBNull(7) ? null : r.GetString(7)
            });
        }
        return list;
    }
}

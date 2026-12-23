/* =====================================================================================
   DỰ ÁN: HELLO BOOKS (NHÀ SÁCH D&D) - C# WINFORMS .NET 8 & SQL SERVER EXPRESS
   TỆP:   Database/Seed_HelloBooks_Demo_2026.sql
   MỤC TIÊU: Bổ sung dữ liệu demo chuẩn hóa phục vụ buổi thi ngày 25/12/2026
   NGUYÊN TẮC AN TOÀN:
     - KHÔNG DROP / TRUNCATE / DELETE dữ liệu hiện có.
     - KHÔNG tạo bảng/cột mới, KHÔNG sửa appsettings.json, KHÔNG sửa tài khoản/mật khẩu.
     - CHỈ UPDATE CostPrice của 5 đầu sách hiện có (S0001..S0005) khi CostPrice IS NULL/<=0.
     - KHÔNG sửa điểm/TotalSpent của 3 khách hàng cũ (KH001..KH003).
     - Chạy an toàn trong 1 transaction (SET XACT_ABORT ON + TRY...CATCH + ROLLBACK/COMMIT).
     - Chống trùng dữ liệu khi chạy lại (idempotent) theo mã chứng từ / mã sách / SĐT.
   LƯU Ý TRƯỚC KHI CHẠY: Luôn tạo bản sao lưu BookstoreDB (.bak) và xác minh trước!
   ===================================================================================== */

USE [BookstoreDB];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

-- Kiểm tra các bảng bắt buộc phải tồn tại trước khi nạp dữ liệu
IF OBJECT_ID(N'dbo.Books', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Categories', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Customers', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Suppliers', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Orders', N'U') IS NULL
   OR OBJECT_ID(N'dbo.OrderDetails', N'U') IS NULL
   OR OBJECT_ID(N'dbo.PurchaseImports', N'U') IS NULL
   OR OBJECT_ID(N'dbo.PurchaseImportDetails', N'U') IS NULL
   OR OBJECT_ID(N'dbo.StockExports', N'U') IS NULL
   OR OBJECT_ID(N'dbo.StockExportDetails', N'U') IS NULL
   OR OBJECT_ID(N'dbo.StockAudits', N'U') IS NULL
   OR OBJECT_ID(N'dbo.StockAuditDetails', N'U') IS NULL
   OR OBJECT_ID(N'dbo.AccountingCategories', N'U') IS NULL
   OR OBJECT_ID(N'dbo.CashReceipts', N'U') IS NULL
   OR OBJECT_ID(N'dbo.CashPayments', N'U') IS NULL
   OR OBJECT_ID(N'dbo.DebtRecords', N'U') IS NULL
   OR OBJECT_ID(N'dbo.SupplierPayments', N'U') IS NULL
   OR COL_LENGTH(N'dbo.Books', N'CostPrice') IS NULL
BEGIN
    RAISERROR(N'Schema BookstoreDB chưa đầy đủ để chạy script demo.', 16, 1);
    RETURN;
END

BEGIN TRY
    BEGIN TRANSACTION;

    -- Lấy ID tài khoản nghiệp vụ hiện có (không tạo hay sửa tài khoản)
    DECLARE @SalesUserId INT = ISNULL((SELECT TOP 1 UserId FROM dbo.Users WHERE Username = N'nhanvien'), (SELECT TOP 1 UserId FROM dbo.Users ORDER BY UserId));
    DECLARE @KhoUserId   INT = ISNULL((SELECT TOP 1 UserId FROM dbo.Users WHERE Username = N'kho'), @SalesUserId);
    DECLARE @KtUserId    INT = ISNULL((SELECT TOP 1 UserId FROM dbo.Users WHERE Username = N'ketoan'), @SalesUserId);

    DECLARE @Sup1Id INT = (SELECT TOP 1 SupplierId FROM dbo.Suppliers WHERE SupplierCode = N'NCC001');
    DECLARE @Sup2Id INT = (SELECT TOP 1 SupplierId FROM dbo.Suppliers WHERE SupplierCode = N'NCC002');

    DECLARE @CatThuBanHang  INT = (SELECT TOP 1 CategoryId FROM dbo.AccountingCategories WHERE CategoryCode = N'THU_BANHANG');
    DECLARE @CatThuCongNo   INT = (SELECT TOP 1 CategoryId FROM dbo.AccountingCategories WHERE CategoryCode = N'THU_CONGNO');
    DECLARE @CatChiMatBang  INT = (SELECT TOP 1 CategoryId FROM dbo.AccountingCategories WHERE CategoryCode = N'CHI_MATBANG');
    DECLARE @CatChiDien     INT = (SELECT TOP 1 CategoryId FROM dbo.AccountingCategories WHERE CategoryCode = N'CHI_DIEN');
    DECLARE @CatChiNuoc     INT = (SELECT TOP 1 CategoryId FROM dbo.AccountingCategories WHERE CategoryCode = N'CHI_NUOC');
    DECLARE @CatChiVpp      INT = (SELECT TOP 1 CategoryId FROM dbo.AccountingCategories WHERE CategoryCode = N'CHI_VPP');
    DECLARE @CatChiNhapHang INT = (SELECT TOP 1 CategoryId FROM dbo.AccountingCategories WHERE CategoryCode = N'CHI_NHAPHANG');
    DECLARE @CatChiKhac     INT = (SELECT TOP 1 CategoryId FROM dbo.AccountingCategories WHERE CategoryCode = N'CHI_KHAC');

    IF @Sup1Id IS NULL OR @Sup2Id IS NULL OR @CatThuBanHang IS NULL OR @CatChiNhapHang IS NULL
        RAISERROR(N'Thiếu nhà cung cấp hoặc danh mục hạch toán nền tảng.', 16, 1);

    -- Đọc ngưỡng hạng thẻ từ SystemSettings (đúng nghiệp vụ hiện tại)
    DECLARE @SilverMin  INT = ISNULL(TRY_CAST((SELECT SettingValue FROM dbo.SystemSettings WHERE SettingKey = N'TierSilverMinPoints') AS INT), 500);
    DECLARE @GoldMin    INT = ISNULL(TRY_CAST((SELECT SettingValue FROM dbo.SystemSettings WHERE SettingKey = N'TierGoldMinPoints') AS INT), 1000);
    DECLARE @DiamondMin INT = ISNULL(TRY_CAST((SELECT SettingValue FROM dbo.SystemSettings WHERE SettingKey = N'TierDiamondMinPoints') AS INT), 2000);
    DECLARE @EarnRate   DECIMAL(18,2) = ISNULL(TRY_CAST((SELECT SettingValue FROM dbo.SystemSettings WHERE SettingKey = N'PointEarnRate') AS DECIMAL(18,2)), 10000);

    /* =========================================================================
       PHẦN 1: CẬP NHẬT GIÁ VỐN (CostPrice) CHO 5 ĐẦU SÁCH HIỆN CÓ (S0001..S0005)
       Công thức: CostPrice = ROUND(Price * 0.6 / 1000.0, 0) * 1000
       Chỉ cập nhật khi CostPrice đang NULL hoặc <= 0; không đụng giá bán/tồn kho.
       ========================================================================= */
    UPDATE dbo.Books
    SET CostPrice = ROUND(Price * 0.6 / 1000.0, 0) * 1000,
        UpdatedAt = SYSDATETIME()
    WHERE BookCode IN (N'S0001', N'S0002', N'S0003', N'S0004', N'S0005')
      AND (CostPrice IS NULL OR CostPrice <= 0);

    /* =========================================================================
       PHẦN 2: BỔ SUNG 9 ĐẦU SÁCH TIẾNG VIỆT MỚI (S0006..S0014) -> TỔNG 14 ĐẦU SÁCH
       ========================================================================= */
    DECLARE @NewBooks TABLE (
        BookCode NVARCHAR(25), Title NVARCHAR(250), ISBN NVARCHAR(30), CategoryId INT,
        PublishYear INT, Language NVARCHAR(50), Price DECIMAL(18,2), CostPrice DECIMAL(18,2),
        InitCopies INT, ShelfLocation NVARCHAR(50), Description NVARCHAR(1000)
    );
    INSERT INTO @NewBooks VALUES
        (N'S0006', N'Nhà Giả Kim',                         N'978-6043001012', 1, 2020, N'Tiếng Việt',  79000,  47000, 25, N'Kệ A1-03', N'Tác giả: Paulo Coelho. Tiểu thuyết truyền cảm hứng nổi tiếng thế giới.'),
        (N'S0007', N'Tuổi Trẻ Đáng Giá Bao Nhiêu',         N'978-6043001029', 3, 2021, N'Tiếng Việt',  95000,  57000, 24, N'Kệ B2-02', N'Tác giả: Rosie Nguyễn. Kỹ năng học tập, trải nghiệm và phát triển bản thân.'),
        (N'S0008', N'Dế Mèn Phiêu Lưu Ký',                 N'978-6043001036', 4, 2022, N'Tiếng Việt',  68000,  41000, 28, N'Kệ E1-01', N'Tác giả: Tô Hoài. Tác phẩm văn học thiếu nhi kinh điển Việt Nam.'),
        (N'S0009', N'Cho Tôi Xin Một Vé Đi Tuổi Thơ',      N'978-6043001043', 1, 2019, N'Tiếng Việt',  85000,  51000, 22, N'Kệ A1-04', N'Tác giả: Nguyễn Nhật Ánh. Câu chuyện nhẹ nhàng gợi nhớ tuổi thơ.'),
        (N'S0010', N'Cà Phê Cùng Tony',                    N'978-6043001050', 3, 2021, N'Tiếng Việt', 105000,  63000, 20, N'Kệ B2-03', N'Tác giả: Tony Buổi Sáng. Những câu chuyện gần gũi dành cho người trẻ.'),
        (N'S0011', N'Không Gia Đình',                      N'978-6043001067', 4, 2020, N'Tiếng Việt', 145000,  87000, 18, N'Kệ E1-02', N'Tác giả: Hector Malot. Tiểu thuyết cảm động về hành trình của Remi.'),
        (N'S0012', N'Tư Duy Nhanh Và Chậm',                N'978-6043001074', 2, 2022, N'Tiếng Việt', 245000, 147000, 16, N'Kệ B1-01', N'Tác giả: Daniel Kahneman. Phân tích sâu sắc hai hệ thống tư duy con người.'),
        (N'S0013', N'Khởi Nghiệp Tinh Gọn',                N'978-6043001081', 2, 2021, N'Tiếng Việt', 198000, 119000, 15, N'Kệ B1-02', N'Tác giả: Eric Ries. Phương pháp xây dựng doanh nghiệp hiệu quả.'),
        (N'S0014', N'Lược Sử Thời Gian',                   N'978-6043001098', 5, 2020, N'Tiếng Việt', 165000,  99000, 14, N'Kệ D3-02', N'Tác giả: Stephen Hawking. Khám phá vũ trụ, không gian và thời gian.');

    INSERT INTO dbo.Books
        (BookCode, Title, ISBN, CategoryId, PublishYear, Language, Price, TotalCopies, AvailableCopies, ShelfLocation, Description, Status, CostPrice)
    SELECT nb.BookCode, nb.Title, nb.ISBN, nb.CategoryId, nb.PublishYear, nb.Language,
           nb.Price, nb.InitCopies, nb.InitCopies, nb.ShelfLocation, nb.Description, N'Còn sách', nb.CostPrice
    FROM @NewBooks nb
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Books b WHERE b.BookCode = nb.BookCode);

    /* =========================================================================
       PHẦN 3: BỔ SUNG 4 KHÁCH HÀNG MỚI (KH004..KH007) ĐỂ ĐỦ 4 HẠNG THÀNH VIÊN
       Không chỉnh sửa khách hàng cũ (KH001..KH003).
       Điểm & TotalSpent đầu kỳ được ghi chú rõ; đơn mới bên dưới cộng thêm chính xác.
       ========================================================================= */
    DECLARE @NewCustomers TABLE (
        CustomerCode NVARCHAR(20), FullName NVARCHAR(120), Gender NVARCHAR(10),
        DateOfBirth DATE, Phone NVARCHAR(20), Email NVARCHAR(120), Address NVARCHAR(255),
        BasePoints INT, BaseSpent DECIMAL(18,2), BaseTier NVARCHAR(40), JoinDate DATE, Notes NVARCHAR(500)
    );
    INSERT INTO @NewCustomers VALUES
        (N'KH004', N'Nguyễn Minh Anh', N'Nữ',  '2002-05-14', N'0904222333', N'minhanh.nguyen@gmail.com', N'18 Xuân Thủy, Cầu Giấy, Hà Nội',     0,        0.00, N'Đồng',      '2026-07-01', N'Khách hàng đăng ký mới tháng 07/2026.'),
        (N'KH005', N'Trần Quốc Bảo',   N'Nam', '1997-09-20', N'0915333444', N'quocbao.tran@gmail.com',   N'42 Nguyễn Chí Thanh, Đống Đa, HN', 480,  4800000.00, N'Đồng',      '2026-06-15', N'Điểm/chi tiêu đầu kỳ (480 điểm / 4.800.000đ) chuyển đổi từ sổ khách hàng cũ.'),
        (N'KH006', N'Lê Thu Hà',       N'Nữ',  '1993-11-03', N'0986444555', N'thuha.le@gmail.com',       N'95 Láng Hạ, Ba Đình, Hà Nội',     1020, 10200000.00, N'Vàng',      '2026-05-10', N'Điểm/chi tiêu đầu kỳ (1.020 điểm / 10.200.000đ) chuyển đổi từ sổ khách hàng cũ.'),
        (N'KH007', N'Phạm Gia Huy',    N'Nam', '1990-02-28', N'0977555666', N'giahuy.pham@gmail.com',    N'120 Hoàng Quốc Việt, Cầu Giấy',   2050, 20500000.00, N'Kim cương', '2026-04-01', N'Điểm/chi tiêu đầu kỳ (2.050 điểm / 20.500.000đ) chuyển đổi từ sổ khách hàng cũ.');

    INSERT INTO dbo.Customers
        (CustomerCode, FullName, Gender, DateOfBirth, Phone, Email, Address, Points, TotalSpent, MembershipTier, JoinDate, Status, Notes, CardStatus, CardIssuedAt)
    SELECT nc.CustomerCode, nc.FullName, nc.Gender, nc.DateOfBirth, nc.Phone, nc.Email, nc.Address,
           nc.BasePoints, nc.BaseSpent, nc.BaseTier, nc.JoinDate, N'Đang hoạt động', nc.Notes, N'ACTIVE', CAST(nc.JoinDate AS DATETIME2)
    FROM @NewCustomers nc
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Customers c WHERE c.CustomerCode = nc.CustomerCode OR c.Phone = nc.Phone);

    /* =========================================================================
       PHẦN 4: DỮ LIỆU KHO - 3 PHIẾU NHẬP (11-12/2026), 2 PHIẾU XUẤT, 1 KIỂM KÊ
       - Phiếu nhập 1 (PN-20261110-01): ĐÃ THANH TOÁN (có CashPayment + SupplierPayment)
       - Phiếu nhập 2 (PN-20261204-01): THANH TOÁN 1 PHẦN (còn nợ NCC -> DebtRecords PAYABLE)
       - Phiếu nhập 3 (PN-20261215-01): CHƯA THANH TOÁN (nợ toàn bộ -> DebtRecords PAYABLE)
       ========================================================================= */

    -- --- Phiếu nhập 1: PN-20261110-01 (NCC001, PAID, 1.370.000đ) ---
    IF NOT EXISTS (SELECT 1 FROM dbo.PurchaseImports WHERE ImportCode = N'PN-20261110-01')
    BEGIN
        DECLARE @Imp1Id INT, @Imp1Total DECIMAL(18,2), @CpImp1Id INT, @DebtImp1Id INT;
        DECLARE @Imp1Lines TABLE (BookCode NVARCHAR(25), Qty INT, UnitCost DECIMAL(18,2));
        INSERT INTO @Imp1Lines VALUES
            (N'S0006', 10, 47000),  -- 470,000
            (N'S0009',  8, 51000),  -- 408,000
            (N'S0008', 12, 41000);  -- 492,000
        -- Tổng = 1.370.000đ
        SELECT @Imp1Total = SUM(Qty * UnitCost) FROM @Imp1Lines;

        INSERT INTO dbo.PurchaseImports
            (ImportCode, SupplierId, ImportDate, CreatedByUserId, TotalAmount, PaidAmount, PaymentStatus, DueDate, Status, Notes)
        VALUES
            (N'PN-20261110-01', @Sup1Id, '2026-11-10 09:30:00', @KhoUserId, @Imp1Total, @Imp1Total, N'PAID', '2026-11-25', N'COMPLETED', N'Nhập bổ sung sách văn học & thiếu nhi tháng 11/2026');
        SET @Imp1Id = SCOPE_IDENTITY();

        INSERT INTO dbo.PurchaseImportDetails (ImportId, BookId, Quantity, UnitCost, TotalCost)
        SELECT @Imp1Id, b.BookId, l.Qty, l.UnitCost, l.Qty * l.UnitCost
        FROM @Imp1Lines l INNER JOIN dbo.Books b ON b.BookCode = l.BookCode;

        UPDATE b
        SET b.TotalCopies = b.TotalCopies + l.Qty,
            b.AvailableCopies = b.AvailableCopies + l.Qty,
            b.Status = N'Còn sách',
            b.UpdatedAt = SYSDATETIME()
        FROM dbo.Books b INNER JOIN @Imp1Lines l ON b.BookCode = l.BookCode;

        INSERT INTO dbo.DebtRecords
            (DebtCode, DebtType, SupplierId, ReferenceType, ReferenceId, ReferenceCode, OriginalAmount, PaidAmount, DueDate, Status, Notes)
        VALUES
            (N'CNNCC-20261110-01', N'PAYABLE', @Sup1Id, N'IMPORT', @Imp1Id, N'PN-20261110-01', @Imp1Total, @Imp1Total, '2026-11-25', N'PAID', N'Đã tất toán phiếu nhập PN-20261110-01');
        SET @DebtImp1Id = SCOPE_IDENTITY();

        INSERT INTO dbo.CashPayments
            (PaymentCode, PaymentDate, AccountingCategoryId, ReceiverName, Amount, PaymentMethod, RelatedImportId, RelatedDebtId, ReferenceDoc, Status, IsPeriodClosed, CreatedByUserId, Notes)
        VALUES
            (N'PC-NH-20261110-01', '2026-11-15 10:00:00', @CatChiNhapHang, N'Nhà Xuất Bản Trẻ', @Imp1Total, N'BANK_TRANSFER', @Imp1Id, @DebtImp1Id, N'PN-20261110-01', N'COMPLETED', 0, @KtUserId, N'Thanh toán đủ phiếu nhập PN-20261110-01');
        SET @CpImp1Id = SCOPE_IDENTITY();

        INSERT INTO dbo.SupplierPayments (DebtId, ImportId, CashPaymentId, PaymentDate, Amount, PaymentMethod, PaidByUserId, Notes)
        VALUES (@DebtImp1Id, @Imp1Id, @CpImp1Id, '2026-11-15 10:00:00', @Imp1Total, N'BANK_TRANSFER', @KtUserId, N'Thanh toán đủ PN-20261110-01');
    END

    -- --- Phiếu nhập 2: PN-20261204-01 (NCC002, PARTIAL - trả 500.000đ, còn nợ 1.355.000đ) ---
    IF NOT EXISTS (SELECT 1 FROM dbo.PurchaseImports WHERE ImportCode = N'PN-20261204-01')
    BEGIN
        DECLARE @Imp2Id INT, @Imp2Total DECIMAL(18,2), @Imp2Paid DECIMAL(18,2) = 500000, @CpImp2Id INT, @DebtImp2Id INT;
        DECLARE @Imp2Lines TABLE (BookCode NVARCHAR(25), Qty INT, UnitCost DECIMAL(18,2));
        INSERT INTO @Imp2Lines VALUES
            (N'S0012', 6, 147000),  -- 882,000
            (N'S0013', 5, 119000),  -- 595,000
            (N'S0010', 6,  63000);  -- 378,000
        -- Tổng = 1.855.000đ, đã trả 500.000đ, còn nợ 1.355.000đ
        SELECT @Imp2Total = SUM(Qty * UnitCost) FROM @Imp2Lines;

        INSERT INTO dbo.PurchaseImports
            (ImportCode, SupplierId, ImportDate, CreatedByUserId, TotalAmount, PaidAmount, PaymentStatus, DueDate, Status, Notes)
        VALUES
            (N'PN-20261204-01', @Sup2Id, '2026-12-04 10:15:00', @KhoUserId, @Imp2Total, @Imp2Paid, N'PARTIAL', '2026-12-31', N'COMPLETED', N'Nhập sách kinh tế & kỹ năng tháng 12/2026 (thanh toán trước 500.000đ)');
        SET @Imp2Id = SCOPE_IDENTITY();

        INSERT INTO dbo.PurchaseImportDetails (ImportId, BookId, Quantity, UnitCost, TotalCost)
        SELECT @Imp2Id, b.BookId, l.Qty, l.UnitCost, l.Qty * l.UnitCost
        FROM @Imp2Lines l INNER JOIN dbo.Books b ON b.BookCode = l.BookCode;

        UPDATE b
        SET b.TotalCopies = b.TotalCopies + l.Qty,
            b.AvailableCopies = b.AvailableCopies + l.Qty,
            b.Status = N'Còn sách',
            b.UpdatedAt = SYSDATETIME()
        FROM dbo.Books b INNER JOIN @Imp2Lines l ON b.BookCode = l.BookCode;

        INSERT INTO dbo.DebtRecords
            (DebtCode, DebtType, SupplierId, ReferenceType, ReferenceId, ReferenceCode, OriginalAmount, PaidAmount, DueDate, Status, Notes)
        VALUES
            (N'CNNCC-20261204-01', N'PAYABLE', @Sup2Id, N'IMPORT', @Imp2Id, N'PN-20261204-01', @Imp2Total, @Imp2Paid, '2026-12-31', N'PARTIAL', N'Còn nợ Công ty Cổ phần Sách Alpha theo PN-20261204-01');
        SET @DebtImp2Id = SCOPE_IDENTITY();

        INSERT INTO dbo.CashPayments
            (PaymentCode, PaymentDate, AccountingCategoryId, ReceiverName, Amount, PaymentMethod, RelatedImportId, RelatedDebtId, ReferenceDoc, Status, IsPeriodClosed, CreatedByUserId, Notes)
        VALUES
            (N'PC-NH-20261204-01', '2026-12-04 14:00:00', @CatChiNhapHang, N'Công ty Cổ phần Sách Alpha', @Imp2Paid, N'BANK_TRANSFER', @Imp2Id, @DebtImp2Id, N'PN-20261204-01', N'COMPLETED', 0, @KtUserId, N'Đặt cọc một phần phiếu nhập PN-20261204-01');
        SET @CpImp2Id = SCOPE_IDENTITY();

        INSERT INTO dbo.SupplierPayments (DebtId, ImportId, CashPaymentId, PaymentDate, Amount, PaymentMethod, PaidByUserId, Notes)
        VALUES (@DebtImp2Id, @Imp2Id, @CpImp2Id, '2026-12-04 14:00:00', @Imp2Paid, N'BANK_TRANSFER', @KtUserId, N'Thanh toán đợt 1 PN-20261204-01');
    END

    -- --- Phiếu nhập 3: PN-20261215-01 (NCC001, UNPAID - nợ toàn bộ 1.413.000đ) ---
    IF NOT EXISTS (SELECT 1 FROM dbo.PurchaseImports WHERE ImportCode = N'PN-20261215-01')
    BEGIN
        DECLARE @Imp3Id INT, @Imp3Total DECIMAL(18,2);
        DECLARE @Imp3Lines TABLE (BookCode NVARCHAR(25), Qty INT, UnitCost DECIMAL(18,2));
        INSERT INTO @Imp3Lines VALUES
            (N'S0007', 10, 57000),  -- 570,000
            (N'S0011',  4, 87000),  -- 348,000
            (N'S0014',  5, 99000);  -- 495,000
        -- Tổng = 1.413.000đ (chưa thanh toán)
        SELECT @Imp3Total = SUM(Qty * UnitCost) FROM @Imp3Lines;

        INSERT INTO dbo.PurchaseImports
            (ImportCode, SupplierId, ImportDate, CreatedByUserId, TotalAmount, PaidAmount, PaymentStatus, DueDate, Status, Notes)
        VALUES
            (N'PN-20261215-01', @Sup1Id, '2026-12-15 11:00:00', @KhoUserId, @Imp3Total, 0, N'UNPAID', '2027-01-10', N'COMPLETED', N'Nhập sách cuối năm (ghi công nợ NCC hạn 10/01/2027)');
        SET @Imp3Id = SCOPE_IDENTITY();

        INSERT INTO dbo.PurchaseImportDetails (ImportId, BookId, Quantity, UnitCost, TotalCost)
        SELECT @Imp3Id, b.BookId, l.Qty, l.UnitCost, l.Qty * l.UnitCost
        FROM @Imp3Lines l INNER JOIN dbo.Books b ON b.BookCode = l.BookCode;

        UPDATE b
        SET b.TotalCopies = b.TotalCopies + l.Qty,
            b.AvailableCopies = b.AvailableCopies + l.Qty,
            b.Status = N'Còn sách',
            b.UpdatedAt = SYSDATETIME()
        FROM dbo.Books b INNER JOIN @Imp3Lines l ON b.BookCode = l.BookCode;

        INSERT INTO dbo.DebtRecords
            (DebtCode, DebtType, SupplierId, ReferenceType, ReferenceId, ReferenceCode, OriginalAmount, PaidAmount, DueDate, Status, Notes)
        VALUES
            (N'CNNCC-20261215-01', N'PAYABLE', @Sup1Id, N'IMPORT', @Imp3Id, N'PN-20261215-01', @Imp3Total, 0, '2027-01-10', N'UNPAID', N'Công nợ chưa thanh toán phiếu nhập PN-20261215-01');
    END

    -- --- 2 Phiếu xuất kho (chỉ giảm AvailableCopies, giữ AvailableCopies <= TotalCopies) ---
    IF NOT EXISTS (SELECT 1 FROM dbo.StockExports WHERE ExportCode = N'PX-20261125-01')
    BEGIN
        DECLARE @Exp1Id INT, @Exp1Qty INT, @Exp1Val DECIMAL(18,2);
        DECLARE @Exp1Lines TABLE (BookCode NVARCHAR(25), Qty INT);
        INSERT INTO @Exp1Lines VALUES (N'S0008', 2), (N'S0006', 1);

        SELECT @Exp1Qty = SUM(l.Qty), @Exp1Val = SUM(l.Qty * ISNULL(b.CostPrice, b.Price * 0.6))
        FROM @Exp1Lines l INNER JOIN dbo.Books b ON b.BookCode = l.BookCode;

        INSERT INTO dbo.StockExports (ExportCode, ExportDate, ExportType, CreatedByUserId, TotalQuantity, EstimatedValue, Status, Reason)
        VALUES (N'PX-20261125-01', '2026-11-25 15:00:00', N'Xuất trưng bày / mẫu đọc thử', @KhoUserId, @Exp1Qty, @Exp1Val, N'COMPLETED', N'Chuyển sách mẫu ra quầy đọc thử khu thiếu nhi & văn học');
        SET @Exp1Id = SCOPE_IDENTITY();

        INSERT INTO dbo.StockExportDetails (ExportId, BookId, Quantity, UnitValue, TotalValue)
        SELECT @Exp1Id, b.BookId, l.Qty, ISNULL(b.CostPrice, b.Price * 0.6), l.Qty * ISNULL(b.CostPrice, b.Price * 0.6)
        FROM @Exp1Lines l INNER JOIN dbo.Books b ON b.BookCode = l.BookCode;

        UPDATE b
        SET b.AvailableCopies = b.AvailableCopies - l.Qty,
            b.Status = CASE WHEN b.AvailableCopies - l.Qty <= 0 THEN N'Hết hàng' ELSE N'Còn sách' END,
            b.UpdatedAt = SYSDATETIME()
        FROM dbo.Books b INNER JOIN @Exp1Lines l ON b.BookCode = l.BookCode;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.StockExports WHERE ExportCode = N'PX-20261218-01')
    BEGIN
        DECLARE @Exp2Id INT, @Exp2Qty INT, @Exp2Val DECIMAL(18,2);
        DECLARE @Exp2Lines TABLE (BookCode NVARCHAR(25), Qty INT);
        INSERT INTO @Exp2Lines VALUES (N'S0010', 1), (N'S0007', 1);

        SELECT @Exp2Qty = SUM(l.Qty), @Exp2Val = SUM(l.Qty * ISNULL(b.CostPrice, b.Price * 0.6))
        FROM @Exp2Lines l INNER JOIN dbo.Books b ON b.BookCode = l.BookCode;

        INSERT INTO dbo.StockExports (ExportCode, ExportDate, ExportType, CreatedByUserId, TotalQuantity, EstimatedValue, Status, Reason)
        VALUES (N'PX-20261218-01', '2026-12-18 16:20:00', N'Xuất hủy hư hỏng', @KhoUserId, @Exp2Qty, @Exp2Val, N'COMPLETED', N'Rách bìa nhẹ trong quá trình sắp kệ tháng 12');
        SET @Exp2Id = SCOPE_IDENTITY();

        INSERT INTO dbo.StockExportDetails (ExportId, BookId, Quantity, UnitValue, TotalValue)
        SELECT @Exp2Id, b.BookId, l.Qty, ISNULL(b.CostPrice, b.Price * 0.6), l.Qty * ISNULL(b.CostPrice, b.Price * 0.6)
        FROM @Exp2Lines l INNER JOIN dbo.Books b ON b.BookCode = l.BookCode;

        UPDATE b
        SET b.AvailableCopies = b.AvailableCopies - l.Qty,
            b.Status = CASE WHEN b.AvailableCopies - l.Qty <= 0 THEN N'Hết hàng' ELSE N'Còn sách' END,
            b.UpdatedAt = SYSDATETIME()
        FROM dbo.Books b INNER JOIN @Exp2Lines l ON b.BookCode = l.BookCode;
    END

    /* =========================================================================
       PHẦN 5: 22 ĐƠN BÁN HÀNG ĐÃ THANH TOÁN (THÁNG 07 -> 12/2026, <= 23/12/2026)
       - 07/2026: 4 đơn | 08/2026: 4 đơn | 09/2026: 4 đơn
       - 10/2026: 3 đơn (+ 2 cũ = 5) | 11/2026: 3 đơn (+ 2 cũ = 5) | 12/2026: 4 đơn
       - 8 đơn BANK_TRANSFER_QR, 14 đơn CASH
       - Chỉ gắn KH004..KH007 hoặc Khách lẻ (NULL) để không sửa KH001..KH003
       ========================================================================= */
    DECLARE @DemoOrders TABLE (
        Seq INT IDENTITY(1,1),
        OrderCode NVARCHAR(25),
        CustomerCode NVARCHAR(20) NULL,
        OrderDate DATETIME2,
        PaymentMethod NVARCHAR(30),
        DiscountAmount DECIMAL(18,2),
        Notes NVARCHAR(300)
    );
    INSERT INTO @DemoOrders (OrderCode, CustomerCode, OrderDate, PaymentMethod, DiscountAmount, Notes) VALUES
        -- Tháng 07/2026 (4 đơn)
        (N'HD2026070501', N'KH004', '2026-07-05 10:15:00', N'CASH',             0,     N'Đơn bán lẻ tháng 07'),
        (N'HD2026071201', N'KH005', '2026-07-12 14:30:00', N'BANK_TRANSFER_QR', 0,     N'Thanh toán QR VietinBank'),
        (N'HD2026071901', NULL,     '2026-07-19 16:45:00', N'CASH',             0,     N'Khách vãng lai'),
        (N'HD2026072601', N'KH006', '2026-07-26 11:20:00', N'BANK_TRANSFER_QR', 20000, N'Dùng 20 điểm đổi giảm giá'),
        -- Tháng 08/2026 (4 đơn)
        (N'HD2026080301', N'KH007', '2026-08-03 09:40:00', N'BANK_TRANSFER_QR', 0,     N'Khách Kim cương mua đầu tháng'),
        (N'HD2026081101', NULL,     '2026-08-11 15:10:00', N'CASH',             0,     N'Khách vãng lai'),
        (N'HD2026081801', N'KH004', '2026-08-18 17:05:00', N'CASH',             0,     N'Đơn sách kỹ năng'),
        (N'HD2026082501', N'KH005', '2026-08-25 13:25:00', N'CASH',             0,     N'Đơn sách văn học'),
        -- Tháng 09/2026 (4 đơn)
        (N'HD2026090401', N'KH006', '2026-09-04 10:50:00', N'CASH',             0,     N'Khai giảng năm học mới'),
        (N'HD2026091201', N'KH007', '2026-09-12 16:15:00', N'BANK_TRANSFER_QR', 30000, N'Dùng 30 điểm đổi giảm giá'),
        (N'HD2026092001', NULL,     '2026-09-20 11:45:00', N'CASH',             0,     N'Khách vãng lai'),
        (N'HD2026092801', N'KH004', '2026-09-28 18:00:00', N'BANK_TRANSFER_QR', 0,     N'Đơn cuối tháng 09'),
        -- Tháng 10/2026 (3 đơn mới + 2 cũ)
        (N'HD2026100901', N'KH005', '2026-10-09 09:55:00', N'CASH',             0,     N'Khách mua tặng bạn'),
        (N'HD2026101501', N'KH006', '2026-10-15 15:40:00', N'BANK_TRANSFER_QR', 0,     N'Thanh toán QR'),
        (N'HD2026102701', NULL,     '2026-10-27 14:20:00', N'CASH',             0,     N'Khách vãng lai'),
        -- Tháng 11/2026 (3 đơn mới + 2 cũ)
        (N'HD2026110401', N'KH007', '2026-11-04 10:30:00', N'CASH',             0,     N'Đơn sách kinh tế'),
        (N'HD2026111401', N'KH004', '2026-11-14 16:00:00', N'BANK_TRANSFER_QR', 0,     N'Quà tặng 20/11'),
        (N'HD2026112601', N'KH005', '2026-11-26 17:35:00', N'CASH',             0,     N'Khách mua cuối tháng 11'),
        -- Tháng 12/2026 (4 đơn mới, <= 23/12/2026)
        (N'HD2026120901', N'KH006', '2026-12-09 10:20:00', N'CASH',             0,     N'Mua sách tháng 12'),
        (N'HD2026121201', N'KH007', '2026-12-12 14:50:00', N'BANK_TRANSFER_QR', 0,     N'Thanh toán QR tháng 12'),
        (N'HD2026121701', NULL,     '2026-12-17 16:30:00', N'CASH',             0,     N'Khách vãng lai tháng 12'),
        (N'HD2026122201', N'KH005', '2026-12-22 11:10:00', N'CASH',             0,     N'Đơn bán gần ngày thi');

    DECLARE @DemoOrderLines TABLE (OrderCode NVARCHAR(25), BookCode NVARCHAR(25), Qty INT);
    INSERT INTO @DemoOrderLines VALUES
        -- Tháng 07
        (N'HD2026070501', N'S0006', 2), (N'HD2026070501', N'S0008', 1),
        (N'HD2026071201', N'S0012', 1), (N'HD2026071201', N'S0007', 1),
        (N'HD2026071901', N'S0009', 2),
        (N'HD2026072601', N'S0013', 1), (N'HD2026072601', N'S0010', 1),
        -- Tháng 08
        (N'HD2026080301', N'S0014', 1), (N'HD2026080301', N'S0011', 1),
        (N'HD2026081101', N'S0008', 2), (N'HD2026081101', N'S0006', 1),
        (N'HD2026081801', N'S0007', 1), (N'HD2026081801', N'S0009', 1),
        (N'HD2026082501', N'S0006', 1), (N'HD2026082501', N'S0010', 1),
        -- Tháng 09
        (N'HD2026090401', N'S0012', 1), (N'HD2026090401', N'S0008', 1),
        (N'HD2026091201', N'S0011', 1), (N'HD2026091201', N'S0013', 1),
        (N'HD2026092001', N'S0009', 1), (N'HD2026092001', N'S0007', 1),
        (N'HD2026092801', N'S0014', 1),
        -- Tháng 10
        (N'HD2026100901', N'S0006', 1), (N'HD2026100901', N'S0008', 2),
        (N'HD2026101501', N'S0010', 1), (N'HD2026101501', N'S0014', 1),
        (N'HD2026102701', N'S0011', 1),
        -- Tháng 11
        (N'HD2026110401', N'S0012', 1), (N'HD2026110401', N'S0013', 1),
        (N'HD2026111401', N'S0009', 1), (N'HD2026111401', N'S0006', 1),
        (N'HD2026112601', N'S0007', 2),
        -- Tháng 12
        (N'HD2026120901', N'S0010', 1), (N'HD2026120901', N'S0011', 1),
        (N'HD2026121201', N'S0014', 1), (N'HD2026121201', N'S0006', 2),
        (N'HD2026121701', N'S0008', 2), (N'HD2026121701', N'S0009', 1),
        (N'HD2026122201', N'S0012', 1), (N'HD2026122201', N'S0007', 1);

    DECLARE @i INT = 1, @maxOrd INT = (SELECT MAX(Seq) FROM @DemoOrders);
    WHILE @i <= @maxOrd
    BEGIN
        DECLARE @oCode NVARCHAR(25), @oCustCode NVARCHAR(20), @oDate DATETIME2, @oPm NVARCHAR(30), @oDisc DECIMAL(18,2), @oNotes NVARCHAR(300);
        SELECT @oCode = OrderCode, @oCustCode = CustomerCode, @oDate = OrderDate,
               @oPm = PaymentMethod, @oDisc = DiscountAmount, @oNotes = Notes
        FROM @DemoOrders WHERE Seq = @i;

        IF NOT EXISTS (SELECT 1 FROM dbo.Orders WHERE OrderCode = @oCode)
        BEGIN
            DECLARE @oCustId INT = NULL, @oPayer NVARCHAR(150) = N'Khách lẻ';
            IF @oCustCode IS NOT NULL
                SELECT @oCustId = CustomerId, @oPayer = FullName FROM dbo.Customers WHERE CustomerCode = @oCustCode;

            DECLARE @oTotal DECIMAL(18,2), @oFinal DECIMAL(18,2), @oPtsUsed INT = 0, @oPtsEarned INT = 0, @newOrderId INT;
            SELECT @oTotal = SUM(l.Qty * b.Price)
            FROM @DemoOrderLines l INNER JOIN dbo.Books b ON b.BookCode = l.BookCode
            WHERE l.OrderCode = @oCode;

            SET @oFinal = @oTotal - @oDisc;
            IF @oFinal < 0 RAISERROR(N'Giá trị đơn %s không hợp lệ.', 16, 1, @oCode);

            IF @oCustId IS NOT NULL
            BEGIN
                SET @oPtsUsed = CAST(FLOOR(@oDisc / 1000.0) AS INT);
                SET @oPtsEarned = CAST(FLOOR(@oFinal / @EarnRate) AS INT);
            END

            -- Kiểm tra tồn kho đủ trước khi trừ
            IF EXISTS (
                SELECT 1 FROM @DemoOrderLines l
                INNER JOIN dbo.Books b ON b.BookCode = l.BookCode
                WHERE l.OrderCode = @oCode AND b.AvailableCopies < l.Qty
            )
            BEGIN
                RAISERROR(N'Không đủ tồn kho cho đơn hàng %s.', 16, 1, @oCode);
            END

            -- Trừ tồn kho
            UPDATE b
            SET b.AvailableCopies = b.AvailableCopies - l.Qty,
                b.Status = CASE WHEN b.AvailableCopies - l.Qty <= 0 THEN N'Hết hàng' ELSE N'Còn sách' END,
                b.UpdatedAt = SYSDATETIME()
            FROM dbo.Books b
            INNER JOIN @DemoOrderLines l ON b.BookCode = l.BookCode
            WHERE l.OrderCode = @oCode;

            -- Tạo hóa đơn đã thanh toán
            INSERT INTO dbo.Orders
                (OrderCode, CustomerId, StaffUserId, OrderDate, TotalAmount, DiscountAmount, FinalAmount,
                 PointsEarned, PointsUsed, Status, Notes, PaymentMethod, PaymentStatus,
                 AmountReceived, ChangeAmount, TransactionReference, PaymentDate)
            VALUES
                (@oCode, @oCustId, @SalesUserId, @oDate, @oTotal, @oDisc, @oFinal,
                 @oPtsEarned, @oPtsUsed, N'Đã thanh toán', @oNotes, @oPm, N'PAID',
                 @oFinal, 0, CASE WHEN @oPm = N'BANK_TRANSFER_QR' THEN N'VQR-' + @oCode ELSE NULL END, @oDate);
            SET @newOrderId = SCOPE_IDENTITY();

            -- Tạo chi tiết hóa đơn
            INSERT INTO dbo.OrderDetails (OrderId, BookId, Quantity, UnitPrice, TotalPrice)
            SELECT @newOrderId, b.BookId, l.Qty, b.Price, l.Qty * b.Price
            FROM @DemoOrderLines l
            INNER JOIN dbo.Books b ON b.BookCode = l.BookCode
            WHERE l.OrderCode = @oCode;

            -- Cộng điểm / TotalSpent / cập nhật hạng thẻ cho khách hàng mới
            IF @oCustId IS NOT NULL
            BEGIN
                UPDATE dbo.Customers
                SET Points = Points + @oPtsEarned - @oPtsUsed,
                    TotalSpent = TotalSpent + @oFinal,
                    MembershipTier = CASE
                        WHEN Points + @oPtsEarned - @oPtsUsed >= @DiamondMin THEN N'Kim cương'
                        WHEN Points + @oPtsEarned - @oPtsUsed >= @GoldMin    THEN N'Vàng'
                        WHEN Points + @oPtsEarned - @oPtsUsed >= @SilverMin  THEN N'Bạc'
                        ELSE N'Đồng'
                    END
                WHERE CustomerId = @oCustId AND Points >= @oPtsUsed;
            END

            -- Tự động tạo 1 phiếu thu POS duy nhất tương ứng
            INSERT INTO dbo.CashReceipts
                (ReceiptCode, ReceiptDate, AccountingCategoryId, SourceType, RelatedOrderId, PayerName,
                 Amount, PaymentMethod, TransactionReference, Status, IsAutoGenerated, CreatedByUserId, Notes)
            VALUES
                (N'PT-' + @oCode, @oDate, @CatThuBanHang, N'POS_ORDER', @newOrderId, @oPayer,
                 @oFinal, @oPm, CASE WHEN @oPm = N'BANK_TRANSFER_QR' THEN N'VQR-' + @oCode ELSE NULL END,
                 N'COMPLETED', 1, @SalesUserId, N'Tự động ghi nhận từ hóa đơn bán hàng ' + @oCode);
        END

        SET @i += 1;
    END

    /* =========================================================================
       PHẦN 6: KIỂM KÊ KHO THÁNG 12/2026 (1 LẦN, KHÔNG LÀM LỆCH TỒN KHO)
       ========================================================================= */
    IF NOT EXISTS (SELECT 1 FROM dbo.StockAudits WHERE AuditCode = N'KK-20261220-01')
    BEGIN
        DECLARE @AudId INT;
        INSERT INTO dbo.StockAudits
            (AuditCode, AuditDate, CreatedByUserId, Status, TotalCheckedBooks, TotalDiscrepancyQty, ApplyStockAdjustment, Notes)
        VALUES
            (N'KK-20261220-01', '2026-12-20 17:30:00', @KhoUserId, N'COMPLETED', 5, 0, 0, N'Kiểm kê định kỳ trước kỳ thi cuối năm – số thực tế khớp sổ sách');
        SET @AudId = SCOPE_IDENTITY();

        INSERT INTO dbo.StockAuditDetails (AuditId, BookId, SystemQuantity, ActualQuantity, DiscrepancyQty, Note)
        SELECT @AudId, b.BookId, b.AvailableCopies, b.AvailableCopies, 0, N'Khớp tồn kho'
        FROM dbo.Books b
        WHERE b.BookCode IN (N'S0001', N'S0006', N'S0008', N'S0012', N'S0014');
    END

    /* =========================================================================
       PHẦN 7: CHI PHÍ HOẠT ĐỘNG THÁNG 12/2026 (KHÔNG GỒM CHI_NHAPHANG)
       Tổng = 2.880.000đ (nằm trong mục tiêu 2–4 triệu đồng)
       ========================================================================= */
    DECLARE @OpExp TABLE (
        PaymentCode NVARCHAR(35), PaymentDate DATETIME2, CategoryId INT,
        ReceiverName NVARCHAR(150), Amount DECIMAL(18,2), PaymentMethod NVARCHAR(30), Notes NVARCHAR(300)
    );
    INSERT INTO @OpExp VALUES
        (N'PC-20261202-01', '2026-12-02 09:00:00', @CatChiMatBang, N'Chủ mặt bằng 45 Cầu Giấy', 1500000, N'BANK_TRANSFER', N'Tiền thuê mặt bằng cửa hàng tháng 12/2026'),
        (N'PC-20261205-01', '2026-12-05 10:30:00', @CatChiDien,    N'EVN Hà Nội',                450000, N'BANK_TRANSFER', N'Tiền điện sinh hoạt cửa hàng tháng 12/2026'),
        (N'PC-20261205-02', '2026-12-05 11:00:00', @CatChiNuoc,    N'Công ty Nước sạch Hà Nội',  180000, N'CASH',          N'Tiền nước tháng 12/2026'),
        (N'PC-20261211-01', '2026-12-11 14:15:00', @CatChiVpp,     N'VPP Hồng Hà',               300000, N'CASH',          N'Giấy in hóa đơn, túi giấy và văn phòng phẩm'),
        (N'PC-20261216-01', '2026-12-16 15:45:00', @CatChiKhac,    N'Dịch vụ vệ sinh Sạch Xanh', 250000, N'CASH',          N'Chi phí vệ sinh cửa hàng tháng 12/2026'),
        (N'PC-20261221-01', '2026-12-21 16:00:00', @CatChiKhac,    N'Chi phí phát sinh nhỏ',     200000, N'CASH',          N'Chi phí khác phục vụ cửa hàng tháng 12/2026');

    INSERT INTO dbo.CashPayments
        (PaymentCode, PaymentDate, AccountingCategoryId, ReceiverName, Amount, PaymentMethod, ReferenceDoc, Status, IsPeriodClosed, CreatedByUserId, Notes)
    SELECT e.PaymentCode, e.PaymentDate, e.CategoryId, e.ReceiverName, e.Amount, e.PaymentMethod, e.PaymentCode, N'COMPLETED', 0, @KtUserId, e.Notes
    FROM @OpExp e
    WHERE NOT EXISTS (SELECT 1 FROM dbo.CashPayments cp WHERE cp.PaymentCode = e.PaymentCode);

    /* =========================================================================
       PHẦN 8: 2 CÔNG NỢ PHẢI THU (RECEIVABLE) GẮN VỚI HÓA ĐƠN THỰC TẾ
       - Hóa đơn ghi công nợ dùng Status = N'Chờ thanh toán', PaymentStatus = N'PENDING'
         để không tính trùng vào doanh thu thực thu.
       - CNPT-20261219-01 (KH006 Lê Thu Hà): UNPAID, hạn 30/12/2026, nợ 330.000đ
       - CNPT-20261221-01 (KH007 Phạm Gia Huy): PARTIAL, gốc 443.000đ, đã thu 143.000đ,
         còn nợ 300.000đ, hạn 05/01/2027 (có CashReceipt THU_CONGNO cho 143.000đ).
       ========================================================================= */
    IF NOT EXISTS (SELECT 1 FROM dbo.DebtRecords WHERE DebtCode = N'CNPT-20261219-01')
    BEGIN
        DECLARE @Cust6Id INT = (SELECT CustomerId FROM dbo.Customers WHERE CustomerCode = N'KH006');
        DECLARE @BookS12 INT = (SELECT BookId FROM dbo.Books WHERE BookCode = N'S0012');
        DECLARE @BookS09 INT = (SELECT BookId FROM dbo.Books WHERE BookCode = N'S0009');
        DECLARE @P12 DECIMAL(18,2) = (SELECT Price FROM dbo.Books WHERE BookId = @BookS12);
        DECLARE @P09 DECIMAL(18,2) = (SELECT Price FROM dbo.Books WHERE BookId = @BookS09);
        DECLARE @Ar1Total DECIMAL(18,2) = @P12 + @P09; -- 245,000 + 85,000 = 330,000
        DECLARE @Ar1OrdId INT;

        IF NOT EXISTS (SELECT 1 FROM dbo.Orders WHERE OrderCode = N'HD20261219CN01')
        BEGIN
            UPDATE dbo.Books SET AvailableCopies = AvailableCopies - 1, UpdatedAt = SYSDATETIME() WHERE BookId IN (@BookS12, @BookS09) AND AvailableCopies >= 1;
            INSERT INTO dbo.Orders
                (OrderCode, CustomerId, StaffUserId, OrderDate, TotalAmount, DiscountAmount, FinalAmount,
                 PointsEarned, PointsUsed, Status, Notes, PaymentMethod, PaymentStatus, AmountReceived, ChangeAmount)
            VALUES
                (N'HD20261219CN01', @Cust6Id, @SalesUserId, '2026-12-19 15:00:00', @Ar1Total, 0, @Ar1Total,
                 0, 0, N'Chờ thanh toán', N'Đơn bán công nợ – hạn thanh toán 30/12/2026', N'BANK_TRANSFER_QR', N'PENDING', 0, 0);
            SET @Ar1OrdId = SCOPE_IDENTITY();
            INSERT INTO dbo.OrderDetails (OrderId, BookId, Quantity, UnitPrice, TotalPrice)
            VALUES (@Ar1OrdId, @BookS12, 1, @P12, @P12), (@Ar1OrdId, @BookS09, 1, @P09, @P09);
        END
        ELSE
            SET @Ar1OrdId = (SELECT OrderId FROM dbo.Orders WHERE OrderCode = N'HD20261219CN01');

        INSERT INTO dbo.DebtRecords
            (DebtCode, DebtType, CustomerId, ReferenceType, ReferenceId, ReferenceCode, OriginalAmount, PaidAmount, DueDate, Status, Notes)
        VALUES
            (N'CNPT-20261219-01', N'RECEIVABLE', @Cust6Id, N'ORDER', @Ar1OrdId, N'HD20261219CN01', @Ar1Total, 0, '2026-12-30', N'UNPAID', N'Khách hàng Lê Thu Hà hẹn thanh toán trước 30/12/2026');
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.DebtRecords WHERE DebtCode = N'CNPT-20261221-01')
    BEGIN
        DECLARE @Cust7Id INT = (SELECT CustomerId FROM dbo.Customers WHERE CustomerCode = N'KH007');
        DECLARE @BookS12b INT = (SELECT BookId FROM dbo.Books WHERE BookCode = N'S0012');
        DECLARE @BookS13  INT = (SELECT BookId FROM dbo.Books WHERE BookCode = N'S0013');
        DECLARE @P12b DECIMAL(18,2) = (SELECT Price FROM dbo.Books WHERE BookId = @BookS12b);
        DECLARE @P13  DECIMAL(18,2) = (SELECT Price FROM dbo.Books WHERE BookId = @BookS13);
        DECLARE @Ar2Total DECIMAL(18,2) = @P12b + @P13; -- 245,000 + 198,000 = 443,000
        DECLARE @Ar2Paid  DECIMAL(18,2) = 143000;
        DECLARE @Ar2OrdId INT, @Ar2DebtId INT, @Ar2RecId INT;

        IF NOT EXISTS (SELECT 1 FROM dbo.Orders WHERE OrderCode = N'HD20261221CN01')
        BEGIN
            UPDATE dbo.Books SET AvailableCopies = AvailableCopies - 1, UpdatedAt = SYSDATETIME() WHERE BookId IN (@BookS12b, @BookS13) AND AvailableCopies >= 1;
            INSERT INTO dbo.Orders
                (OrderCode, CustomerId, StaffUserId, OrderDate, TotalAmount, DiscountAmount, FinalAmount,
                 PointsEarned, PointsUsed, Status, Notes, PaymentMethod, PaymentStatus, AmountReceived, ChangeAmount)
            VALUES
                (N'HD20261221CN01', @Cust7Id, @SalesUserId, '2026-12-21 16:40:00', @Ar2Total, 0, @Ar2Total,
                 0, 0, N'Chờ thanh toán', N'Đơn bán công nợ – đã trả trước 143.000đ, hạn 05/01/2027', N'CASH', N'PENDING', @Ar2Paid, 0);
            SET @Ar2OrdId = SCOPE_IDENTITY();
            INSERT INTO dbo.OrderDetails (OrderId, BookId, Quantity, UnitPrice, TotalPrice)
            VALUES (@Ar2OrdId, @BookS12b, 1, @P12b, @P12b), (@Ar2OrdId, @BookS13, 1, @P13, @P13);
        END
        ELSE
            SET @Ar2OrdId = (SELECT OrderId FROM dbo.Orders WHERE OrderCode = N'HD20261221CN01');

        INSERT INTO dbo.DebtRecords
            (DebtCode, DebtType, CustomerId, ReferenceType, ReferenceId, ReferenceCode, OriginalAmount, PaidAmount, DueDate, Status, Notes)
        VALUES
            (N'CNPT-20261221-01', N'RECEIVABLE', @Cust7Id, N'ORDER', @Ar2OrdId, N'HD20261221CN01', @Ar2Total, @Ar2Paid, '2027-01-05', N'PARTIAL', N'Khách hàng Phạm Gia Huy đã đặt cọc 143.000đ, còn lại 300.000đ hạn 05/01/2027');
        SET @Ar2DebtId = SCOPE_IDENTITY();

        INSERT INTO dbo.CashReceipts
            (ReceiptCode, ReceiptDate, AccountingCategoryId, SourceType, RelatedDebtId, PayerName,
             Amount, PaymentMethod, Status, IsAutoGenerated, CreatedByUserId, Notes)
        VALUES
            (N'PT-CNPT-20261221-01', '2026-12-21 16:45:00', @CatThuCongNo, N'DEBT_COLLECTION', @Ar2DebtId, N'Phạm Gia Huy',
             @Ar2Paid, N'CASH', N'COMPLETED', 0, @KtUserId, N'Thu một phần công nợ đơn HD20261221CN01');
        SET @Ar2RecId = SCOPE_IDENTITY();

        INSERT INTO dbo.SupplierPayments (DebtId, CashReceiptId, PaymentDate, Amount, PaymentMethod, PaidByUserId, Notes)
        VALUES (@Ar2DebtId, @Ar2RecId, '2026-12-21 16:45:00', @Ar2Paid, N'CASH', @KtUserId, N'Khách trả trước một phần công nợ HD20261221CN01');
    END

    COMMIT TRANSACTION;
    PRINT N'[OK] Nạp dữ liệu demo Hello Books 2026 thành công!';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
    DECLARE @ErrLine INT = ERROR_LINE();
    PRINT N'[ROLLBACK] Lỗi tại dòng ' + CAST(@ErrLine AS NVARCHAR(20)) + N': ' + @ErrMsg;
    THROW;
END CATCH;
GO

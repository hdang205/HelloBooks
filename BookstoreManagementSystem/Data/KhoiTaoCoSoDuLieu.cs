using BookstoreManagementSystem.Services;
using Microsoft.Data.SqlClient;

namespace BookstoreManagementSystem.Data;

public static class DatabaseInitializer
{
    public static void EnsureInitialized()
    {
        EnsureDatabaseExists();

        using var conn = DbConnectionFactory.CreateConnection();
        StartupPerformance.Measure("SQL Server connection (application database)", conn.Open);

        StartupPerformance.Measure("Database schema and seed initialization", () =>
        {
            EnsureSchemaAndIndexes(conn);
            AccountingWarehouseSchemaSeeder.EnsureExtendedSchema(conn);
            EnsureReferenceSeedData(conn);
            EnsureDefaultUsers(conn);
            EnsureSampleOrders(conn);
            AccountingWarehouseSchemaSeeder.EnsureRolesAndPermissions(conn);
        });
    }

    private static void EnsureDatabaseExists()
    {
        string dbName = DbConnectionFactory.GetDatabaseName();
        using var masterConn = DbConnectionFactory.CreateMasterConnection();
        StartupPerformance.Measure("SQL Server connection (master database)", masterConn.Open);

        const string createDbSql = """
            IF DB_ID(@DbName) IS NULL
            BEGIN
                DECLARE @Sql NVARCHAR(MAX) = N'CREATE DATABASE ' + QUOTENAME(@DbName) + N';';
                EXEC sp_executesql @Sql;
            END
            """;

        using var cmd = new SqlCommand(createDbSql, masterConn);
        cmd.Parameters.AddWithValue("@DbName", dbName);
        cmd.ExecuteNonQuery();
    }

    private static void EnsureSchemaAndIndexes(SqlConnection conn)
    {
        const string schemaSql = """
            IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Roles (
                    RoleId INT IDENTITY(1,1) PRIMARY KEY,
                    RoleName NVARCHAR(50) NOT NULL UNIQUE,
                    Description NVARCHAR(255) NULL
                );
            END

            IF OBJECT_ID(N'dbo.Staff', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Staff (
                    StaffId INT IDENTITY(1,1) PRIMARY KEY,
                    StaffCode NVARCHAR(20) NOT NULL UNIQUE,
                    FullName NVARCHAR(120) NOT NULL,
                    Gender NVARCHAR(10) NOT NULL DEFAULT N'Nữ',
                    DateOfBirth DATE NULL,
                    Phone NVARCHAR(20) NULL,
                    Email NVARCHAR(120) NULL,
                    Address NVARCHAR(255) NULL,
                    Position NVARCHAR(80) NOT NULL,
                    HireDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
                    IsActive BIT NOT NULL DEFAULT 1,
                    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
                );
            END

            IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Users (
                    UserId INT IDENTITY(1,1) PRIMARY KEY,
                    Username NVARCHAR(50) NOT NULL UNIQUE,
                    PasswordHash NVARCHAR(256) NOT NULL,
                    PasswordSalt NVARCHAR(128) NOT NULL,
                    RoleId INT NOT NULL,
                    StaffId INT NULL,
                    IsActive BIT NOT NULL DEFAULT 1,
                    LastLoginAt DATETIME2 NULL,
                    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(RoleId),
                    CONSTRAINT FK_Users_Staff FOREIGN KEY (StaffId) REFERENCES dbo.Staff(StaffId)
                );
            END

            IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Categories (
                    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
                    CategoryCode NVARCHAR(20) NOT NULL UNIQUE,
                    CategoryName NVARCHAR(120) NOT NULL UNIQUE,
                    Description NVARCHAR(500) NULL,
                    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
                );
            END

            IF OBJECT_ID(N'dbo.Books', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Books (
                    BookId INT IDENTITY(1,1) PRIMARY KEY,
                    BookCode NVARCHAR(25) NOT NULL UNIQUE,
                    Title NVARCHAR(250) NOT NULL,
                    ISBN NVARCHAR(30) NULL,
                    CategoryId INT NOT NULL,
                    PublishYear INT NOT NULL,
                    Language NVARCHAR(50) NOT NULL DEFAULT N'Tiếng Việt',
                    Price DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (Price >= 0),
                    TotalCopies INT NOT NULL DEFAULT 1 CHECK (TotalCopies >= 0),
                    AvailableCopies INT NOT NULL DEFAULT 1 CHECK (AvailableCopies >= 0),
                    ShelfLocation NVARCHAR(50) NULL,
                    Description NVARCHAR(1000) NULL,
                    ImagePath NVARCHAR(300) NULL,
                    Status NVARCHAR(30) NOT NULL DEFAULT N'Còn sách',
                    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    CONSTRAINT CK_Books_Copies CHECK (AvailableCopies <= TotalCopies),
                    CONSTRAINT FK_Books_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(CategoryId)
                );
            END

            IF COL_LENGTH(N'dbo.Books', N'ImagePath') IS NULL
            BEGIN
                ALTER TABLE dbo.Books ADD ImagePath NVARCHAR(300) NULL;
            END

            IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Customers (
                    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
                    CustomerCode NVARCHAR(20) NOT NULL UNIQUE,
                    FullName NVARCHAR(120) NOT NULL,
                    Gender NVARCHAR(10) NOT NULL DEFAULT N'Nam',
                    DateOfBirth DATE NULL,
                    Phone NVARCHAR(20) NOT NULL,
                    Email NVARCHAR(120) NULL,
                    Address NVARCHAR(255) NULL,
                    Points INT NOT NULL DEFAULT 0 CHECK (Points >= 0),
                    TotalSpent DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TotalSpent >= 0),
                    MembershipTier NVARCHAR(40) NOT NULL DEFAULT N'Thân thiết',
                    JoinDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
                    Status NVARCHAR(30) NOT NULL DEFAULT N'Đang hoạt động',
                    Notes NVARCHAR(500) NULL,
                    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
                );
            END

            IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Orders (
                    OrderId INT IDENTITY(1,1) PRIMARY KEY,
                    OrderCode NVARCHAR(25) NOT NULL UNIQUE,
                    CustomerId INT NULL,
                    StaffUserId INT NOT NULL,
                    OrderDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TotalAmount >= 0),
                    DiscountAmount DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (DiscountAmount >= 0),
                    FinalAmount DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (FinalAmount >= 0),
                    PointsEarned INT NOT NULL DEFAULT 0,
                    PointsUsed INT NOT NULL DEFAULT 0,
                    Status NVARCHAR(30) NOT NULL DEFAULT N'Đã thanh toán',
                    Notes NVARCHAR(500) NULL,
                    CONSTRAINT FK_Orders_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId),
                    CONSTRAINT FK_Orders_Users FOREIGN KEY (StaffUserId) REFERENCES dbo.Users(UserId)
                );
            END

            IF OBJECT_ID(N'dbo.OrderDetails', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.OrderDetails (
                    OrderDetailId INT IDENTITY(1,1) PRIMARY KEY,
                    OrderId INT NOT NULL,
                    BookId INT NOT NULL,
                    Quantity INT NOT NULL DEFAULT 1 CHECK (Quantity > 0),
                    UnitPrice DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (UnitPrice >= 0),
                    TotalPrice DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TotalPrice >= 0),
                    CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders(OrderId) ON DELETE CASCADE,
                    CONSTRAINT FK_OrderDetails_Books FOREIGN KEY (BookId) REFERENCES dbo.Books(BookId)
                );
            END

            IF OBJECT_ID(N'dbo.CustomerCareNotes', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.CustomerCareNotes (
                    CareNoteId INT IDENTITY(1,1) PRIMARY KEY,
                    CustomerId INT NOT NULL,
                    UserId INT NOT NULL,
                    ContactType NVARCHAR(30) NOT NULL DEFAULT N'Ghi chú',
                    Content NVARCHAR(1000) NOT NULL,
                    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    CONSTRAINT FK_CustomerCareNotes_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId),
                    CONSTRAINT FK_CustomerCareNotes_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId)
                );
                CREATE INDEX IX_CustomerCareNotes_Customer ON dbo.CustomerCareNotes(CustomerId, CreatedAt DESC);
            END

            IF OBJECT_ID(N'dbo.SystemSettings', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.SystemSettings (
                    SettingKey NVARCHAR(80) PRIMARY KEY,
                    SettingValue NVARCHAR(500) NOT NULL,
                    Description NVARCHAR(255) NULL,
                    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
                );
            END

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Books_Title' AND object_id = OBJECT_ID(N'dbo.Books'))
                CREATE INDEX IX_Books_Title ON dbo.Books(Title);
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Customers_FullName' AND object_id = OBJECT_ID(N'dbo.Customers'))
                CREATE INDEX IX_Customers_FullName ON dbo.Customers(FullName);
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Orders_OrderDate' AND object_id = OBJECT_ID(N'dbo.Orders'))
                CREATE INDEX IX_Orders_OrderDate ON dbo.Orders(OrderDate);
            """;

        using var cmd = new SqlCommand(schemaSql, conn);
        cmd.ExecuteNonQuery();
        EnsurePaymentSchema(conn);
        EnsureGuestOrderSchema(conn);
    }

    private static void EnsurePaymentSchema(SqlConnection conn)
    {
        const string addColumnsSql = """
            IF COL_LENGTH(N'dbo.Orders', N'PaymentMethod') IS NULL
                ALTER TABLE dbo.Orders ADD PaymentMethod NVARCHAR(30) NULL;
            IF COL_LENGTH(N'dbo.Orders', N'PaymentStatus') IS NULL
                ALTER TABLE dbo.Orders ADD PaymentStatus NVARCHAR(20) NOT NULL
                    CONSTRAINT DF_Orders_PaymentStatus DEFAULT N'PAID' WITH VALUES;
            IF COL_LENGTH(N'dbo.Orders', N'AmountReceived') IS NULL
                ALTER TABLE dbo.Orders ADD AmountReceived DECIMAL(18,2) NOT NULL
                    CONSTRAINT DF_Orders_AmountReceived DEFAULT 0 WITH VALUES;
            IF COL_LENGTH(N'dbo.Orders', N'ChangeAmount') IS NULL
                ALTER TABLE dbo.Orders ADD ChangeAmount DECIMAL(18,2) NOT NULL
                    CONSTRAINT DF_Orders_ChangeAmount DEFAULT 0 WITH VALUES;
            IF COL_LENGTH(N'dbo.Orders', N'TransactionReference') IS NULL
                ALTER TABLE dbo.Orders ADD TransactionReference NVARCHAR(100) NULL;
            IF COL_LENGTH(N'dbo.Orders', N'PaymentDate') IS NULL
                ALTER TABLE dbo.Orders ADD PaymentDate DATETIME2 NULL;
            """;
        using (var addColumnsCmd = new SqlCommand(addColumnsSql, conn))
            addColumnsCmd.ExecuteNonQuery();

        const string backfillAndConstraintsSql = """
            UPDATE dbo.Orders
            SET AmountReceived = FinalAmount
            WHERE AmountReceived = 0 AND FinalAmount > 0;
            UPDATE dbo.Orders
            SET PaymentDate = OrderDate
            WHERE PaymentDate IS NULL AND PaymentStatus = N'PAID';

            IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Orders_PaymentMethod')
                ALTER TABLE dbo.Orders ADD CONSTRAINT CK_Orders_PaymentMethod
                    CHECK (PaymentMethod IS NULL OR PaymentMethod IN (N'CASH', N'BANK_TRANSFER_QR'));
            IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Orders_PaymentStatus')
                ALTER TABLE dbo.Orders ADD CONSTRAINT CK_Orders_PaymentStatus
                    CHECK (PaymentStatus IN (N'PENDING', N'PAID', N'FAILED', N'CANCELLED'));
            """;
        using var backfillCmd = new SqlCommand(backfillAndConstraintsSql, conn);
        backfillCmd.ExecuteNonQuery();
    }

    private static void EnsureGuestOrderSchema(SqlConnection conn)
    {
        const string sql = """
            IF EXISTS (
                SELECT 1
                FROM sys.columns
                WHERE object_id = OBJECT_ID(N'dbo.Orders')
                  AND name = N'CustomerId'
                  AND is_nullable = 0)
                ALTER TABLE dbo.Orders ALTER COLUMN CustomerId INT NULL;
            """;
        using var cmd = new SqlCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }

    private static void EnsureReferenceSeedData(SqlConnection conn)
    {
        const string seedSql = """
            IF NOT EXISTS (SELECT 1 FROM dbo.Roles)
            BEGIN
                INSERT INTO dbo.Roles (RoleName, Description) VALUES
                (N'Admin', N'Quản trị viên toàn quyền hệ thống'),
                (N'Quản lý cửa hàng', N'Quản lý kho sách và bán hàng'),
                (N'Nhân viên', N'Nhân viên bán hàng tại quầy');
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings)
            BEGIN
                INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description) VALUES
                (N'StoreName', N'Nhà sách Pastel Books', N'Tên cửa hàng sách'),
                (N'StoreAddress', N'45 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh', N'Địa chỉ cửa hàng'),
                (N'StorePhone', N'(028) 3899 9999', N'Số điện thoại'),
                (N'StoreEmail', N'contact@pastelbooks.vn', N'Email cửa hàng'),
                (N'PointEarnRate', N'10000', N'Số tiền chi tiêu để tích 1 điểm (VNĐ)'),
                (N'PointRedeemValue', N'1000', N'Giá trị quy đổi 1 điểm khi thanh toán (VNĐ)'),
                (N'BankName', N'', N'Tên ngân hàng nhận chuyển khoản QR'),
                (N'BankBin', N'', N'Mã BIN ngân hàng dùng cho VietQR'),
                (N'BankAccountNumber', N'', N'Số tài khoản nhận chuyển khoản QR'),
                (N'BankAccountHolder', N'', N'Tên chủ tài khoản nhận chuyển khoản QR'),
                (N'BankTransferTemplate', N'THANHTOAN {OrderCode}', N'Mẫu nội dung chuyển khoản, hỗ trợ {OrderCode}');
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.Staff)
            BEGIN
                INSERT INTO dbo.Staff (StaffCode, FullName, Gender, DateOfBirth, Phone, Email, Address, Position, HireDate) VALUES
                (N'NV001', N'Lê Duyên', N'Nữ', '2003-04-12', '0901234567', 'duyen.le@pastelbooks.vn', N'Quận 1, TP.HCM', N'Quản trị hệ thống', '2023-01-15'),
                (N'NV002', N'Dung', N'Nữ', '2003-09-25', '0912345678', 'dung@pastelbooks.vn', N'Quận 3, TP.HCM', N'Quản lý bán hàng', '2023-05-10'),
                (N'NV003', N'Ngọc Hải', N'Nam', '2003-11-03', '0987654321', 'hai.ngoc@pastelbooks.vn', N'Bình Thạnh, TP.HCM', N'Nhân viên thu ngân', '2024-03-01');
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.Categories)
            BEGIN
                INSERT INTO dbo.Categories (CategoryCode, CategoryName, Description) VALUES
                (N'DM01', N'Văn học hiện đại', N'Tiểu thuyết, tản văn và truyện ngắn đương đại'),
                (N'DM02', N'Kinh tế & Khởi nghiệp', N'Sách quản trị, tài chính và phát triển kinh doanh'),
                (N'DM03', N'Kỹ năng sống & Tâm lý', N'Phát triển bản thân, trí tuệ cảm xúc'),
                (N'DM04', N'Sách thiếu nhi & Truyện tranh', N'Truyện tranh, sách tô màu, thiếu nhi'),
                (N'DM05', N'Khoa học & Công nghệ', N'Lập trình, công nghệ, khoa học phổ thông');
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.Books)
            BEGIN
                INSERT INTO dbo.Books (BookCode, Title, ISBN, CategoryId, PublishYear, Language, Price, TotalCopies, AvailableCopies, ShelfLocation, ImagePath, Status) VALUES
                (N'S0001', N'Mắt Biếc', N'978-6041145023', 1, 2019, N'Tiếng Việt', 110000, 25, 22, N'Kệ A1-01', N'Assets\Books\S0001.jpg', N'Còn sách'),
                (N'S0002', N'Tôi thấy hoa vàng trên cỏ xanh', N'978-6041051362', 1, 2020, N'Tiếng Việt', 125000, 20, 18, N'Kệ A1-02', N'Assets\Books\S0002.jpg', N'Còn sách'),
                (N'S0003', N'Đắc Nhân Tâm (Bìa cứng)', N'978-6043451029', 3, 2022, N'Tiếng Việt', 148000, 30, 27, N'Kệ B2-01', N'Assets\Books\S0003.jpg', N'Còn sách'),
                (N'S0004', N'Phía sau nghi ván X', N'978-6042189912', 1, 2021, N'Tiếng Việt', 135000, 15, 14, N'Kệ C1-04', N'Assets\Books\S0004.jpg', N'Còn sách'),
                (N'S0005', N'Clean Code: Mã nguồn sạch', N'978-0132350884', 5, 2021, N'Tiếng Anh', 480000, 10, 8, N'Kệ D3-01', N'Assets\Books\S0005.jpg', N'Còn sách');
            END
            ELSE
            BEGIN
                UPDATE dbo.Books SET ImagePath = N'Assets\Books\' + BookCode + N'.jpg'
                WHERE ImagePath IS NULL AND BookCode IN (N'S0001', N'S0002', N'S0003', N'S0004', N'S0005');
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.Customers)
            BEGIN
                INSERT INTO dbo.Customers (CustomerCode, FullName, Gender, DateOfBirth, Phone, Email, Address, Points, TotalSpent, MembershipTier) VALUES
                (N'KH001', N'Hải Đăng', N'Nam', '2003-05-14', '0903111222', 'haidang@gmail.com', N'12 Lê Lợi, Q.1, TP.HCM', 120, 1250000, N'Thân thiết'),
                (N'KH002', N'Thành Long', N'Nam', '2003-08-22', '0908333444', 'thanhlong@gmail.com', N'45 Võ Văn Tần, Q.3, TP.HCM', 350, 3800000, N'Vàng'),
                (N'KH003', N'Thanh Phong', N'Nam', '2003-12-09', '0918555666', 'thanhphong@gmail.com', N'88 Phan Xích Long, Phú Nhuận', 890, 9500000, N'Kim cương');
            END
            """;

        using var cmd = new SqlCommand(seedSql, conn);
        cmd.ExecuteNonQuery();
    }

    private static void EnsureDefaultUsers(SqlConnection conn)
    {
        using var checkCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Users", conn);
        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
        if (count > 0) return;

        var defaultAccounts = new[]
        {
            ("admin", "Admin@123", "Admin", "NV001"),
            ("quanly", "ThuThu@123", "Quản lý cửa hàng", "NV002"),
            ("nhanvien", "NhanVien@123", "Nhân viên", "NV003")
        };

        foreach (var (username, password, roleName, staffCode) in defaultAccounts)
        {
            var (hash, salt) = SecurityHelper.HashPassword(password);
            const string sql = """
                INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, RoleId, StaffId, IsActive)
                SELECT
                    @Username,
                    @Hash,
                    @Salt,
                    (SELECT TOP 1 RoleId FROM dbo.Roles WHERE RoleName = @RoleName),
                    (SELECT TOP 1 StaffId FROM dbo.Staff WHERE StaffCode = @StaffCode),
                    1
                WHERE NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = @Username);
                """;
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Hash", hash);
            cmd.Parameters.AddWithValue("@Salt", salt);
            cmd.Parameters.AddWithValue("@RoleName", roleName);
            cmd.Parameters.AddWithValue("@StaffCode", staffCode);
            cmd.ExecuteNonQuery();
        }
    }

    private static void EnsureSampleOrders(SqlConnection conn)
    {
        const string sql = """
            IF NOT EXISTS (SELECT 1 FROM dbo.Orders)
               AND EXISTS (SELECT 1 FROM dbo.Customers)
               AND EXISTS (SELECT 1 FROM dbo.Books)
               AND EXISTS (SELECT 1 FROM dbo.Users)
            BEGIN
                DECLARE @c1 INT = (SELECT TOP 1 CustomerId FROM dbo.Customers WHERE CustomerCode = N'KH001');
                DECLARE @c2 INT = (SELECT TOP 1 CustomerId FROM dbo.Customers WHERE CustomerCode = N'KH002');
                DECLARE @c3 INT = (SELECT TOP 1 CustomerId FROM dbo.Customers WHERE CustomerCode = N'KH003');
                DECLARE @u1 INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Username = N'admin');
                DECLARE @u2 INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Username = N'quanly');
                DECLARE @u3 INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Username = N'nhanvien');
                DECLARE @b1 INT = (SELECT TOP 1 BookId FROM dbo.Books WHERE BookCode = N'S0001');
                DECLARE @b2 INT = (SELECT TOP 1 BookId FROM dbo.Books WHERE BookCode = N'S0002');
                DECLARE @b3 INT = (SELECT TOP 1 BookId FROM dbo.Books WHERE BookCode = N'S0003');
                DECLARE @b4 INT = (SELECT TOP 1 BookId FROM dbo.Books WHERE BookCode = N'S0004');
                DECLARE @b5 INT = (SELECT TOP 1 BookId FROM dbo.Books WHERE BookCode = N'S0005');

                IF @c1 IS NOT NULL AND @c2 IS NOT NULL AND @c3 IS NOT NULL
                   AND @u1 IS NOT NULL AND @u2 IS NOT NULL AND @u3 IS NOT NULL
                   AND @b1 IS NOT NULL AND @b2 IS NOT NULL AND @b3 IS NOT NULL AND @b4 IS NOT NULL AND @b5 IS NOT NULL
                BEGIN
                    DECLARE @oid INT;

                    INSERT INTO dbo.Orders (OrderCode, CustomerId, StaffUserId, OrderDate, TotalAmount, DiscountAmount, FinalAmount, PointsEarned, PointsUsed, Status, Notes)
                    VALUES (N'HD2026100501', @c1, @u3, DATEADD(DAY, -62, GETDATE()), 355000, 0, 355000, 35, 0, N'Đã thanh toán', N'Khách mua tại quầy');
                    SET @oid = SCOPE_IDENTITY();
                    INSERT INTO dbo.OrderDetails (OrderId, BookId, Quantity, UnitPrice, TotalPrice) VALUES (@oid, @b1, 2, 110000, 220000), (@oid, @b4, 1, 135000, 135000);

                    INSERT INTO dbo.Orders (OrderCode, CustomerId, StaffUserId, OrderDate, TotalAmount, DiscountAmount, FinalAmount, PointsEarned, PointsUsed, Status, Notes)
                    VALUES (N'HD2026102201', @c2, @u2, DATEADD(DAY, -45, GETDATE()), 296000, 20000, 276000, 27, 20, N'Đã thanh toán', N'Đổi 20 điểm giảm giá');
                    SET @oid = SCOPE_IDENTITY();
                    INSERT INTO dbo.OrderDetails (OrderId, BookId, Quantity, UnitPrice, TotalPrice) VALUES (@oid, @b3, 2, 148000, 296000);

                    INSERT INTO dbo.Orders (OrderCode, CustomerId, StaffUserId, OrderDate, TotalAmount, DiscountAmount, FinalAmount, PointsEarned, PointsUsed, Status, Notes)
                    VALUES (N'HD2026110801', @c3, @u1, DATEADD(DAY, -28, GETDATE()), 605000, 50000, 555000, 55, 50, N'Đã thanh toán', N'Khách VIP đổi 50 điểm');
                    SET @oid = SCOPE_IDENTITY();
                    INSERT INTO dbo.OrderDetails (OrderId, BookId, Quantity, UnitPrice, TotalPrice) VALUES (@oid, @b5, 1, 480000, 480000), (@oid, @b2, 1, 125000, 125000);

                    INSERT INTO dbo.Orders (OrderCode, CustomerId, StaffUserId, OrderDate, TotalAmount, DiscountAmount, FinalAmount, PointsEarned, PointsUsed, Status, Notes)
                    VALUES (N'HD2026112101', @c1, @u3, DATEADD(DAY, -15, GETDATE()), 273000, 0, 273000, 27, 0, N'Đã thanh toán', NULL);
                    SET @oid = SCOPE_IDENTITY();
                    INSERT INTO dbo.OrderDetails (OrderId, BookId, Quantity, UnitPrice, TotalPrice) VALUES (@oid, @b2, 1, 125000, 125000), (@oid, @b3, 1, 148000, 148000);

                    INSERT INTO dbo.Orders (OrderCode, CustomerId, StaffUserId, OrderDate, TotalAmount, DiscountAmount, FinalAmount, PointsEarned, PointsUsed, Status, Notes)
                    VALUES (N'HD2026120101', @c2, @u2, DATEADD(DAY, -5, GETDATE()), 590000, 40000, 550000, 55, 40, N'Đã thanh toán', N'Đổi 40 điểm');
                    SET @oid = SCOPE_IDENTITY();
                    INSERT INTO dbo.OrderDetails (OrderId, BookId, Quantity, UnitPrice, TotalPrice) VALUES (@oid, @b1, 1, 110000, 110000), (@oid, @b5, 1, 480000, 480000);

                    INSERT INTO dbo.Orders (OrderCode, CustomerId, StaffUserId, OrderDate, TotalAmount, DiscountAmount, FinalAmount, PointsEarned, PointsUsed, Status, Notes)
                    VALUES (N'HD2026120601', @c3, @u3, DATEADD(HOUR, -3, GETDATE()), 406000, 30000, 376000, 37, 30, N'Đã thanh toán', N'Mua sách kỹ năng & văn học');
                    SET @oid = SCOPE_IDENTITY();
                    INSERT INTO dbo.OrderDetails (OrderId, BookId, Quantity, UnitPrice, TotalPrice) VALUES (@oid, @b3, 2, 148000, 296000), (@oid, @b1, 1, 110000, 110000);

                    INSERT INTO dbo.Orders (OrderCode, CustomerId, StaffUserId, OrderDate, TotalAmount, DiscountAmount, FinalAmount, PointsEarned, PointsUsed, Status, Notes)
                    VALUES (N'HD2026120602', @c1, @u2, DATEADD(MINUTE, -30, GETDATE()), 270000, 10000, 260000, 26, 10, N'Đã thanh toán', N'Đổi 10 điểm');
                    SET @oid = SCOPE_IDENTITY();
                    INSERT INTO dbo.OrderDetails (OrderId, BookId, Quantity, UnitPrice, TotalPrice) VALUES (@oid, @b4, 2, 135000, 270000);

                    UPDATE dbo.Books SET AvailableCopies = AvailableCopies - 4 WHERE BookId = @b1 AND AvailableCopies >= 4;
                    UPDATE dbo.Books SET AvailableCopies = AvailableCopies - 2 WHERE BookId = @b2 AND AvailableCopies >= 2;
                    UPDATE dbo.Books SET AvailableCopies = AvailableCopies - 5 WHERE BookId = @b3 AND AvailableCopies >= 5;
                    UPDATE dbo.Books SET AvailableCopies = AvailableCopies - 3 WHERE BookId = @b4 AND AvailableCopies >= 3;
                    UPDATE dbo.Books SET AvailableCopies = AvailableCopies - 2 WHERE BookId = @b5 AND AvailableCopies >= 2;

                    UPDATE dbo.Customers SET Points = Points + 78, TotalSpent = TotalSpent + 888000 WHERE CustomerId = @c1;
                    UPDATE dbo.Customers SET Points = Points + 22, TotalSpent = TotalSpent + 826000 WHERE CustomerId = @c2;
                    UPDATE dbo.Customers SET Points = Points + 12, TotalSpent = TotalSpent + 931000 WHERE CustomerId = @c3;

                    UPDATE dbo.Orders
                    SET PaymentMethod = N'CASH', AmountReceived = FinalAmount, PaymentDate = OrderDate
                    WHERE PaymentMethod IS NULL AND PaymentStatus = N'PAID' AND AmountReceived = 0;
                END
            END
            """;
        using var cmd = new SqlCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }
}

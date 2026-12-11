using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using Microsoft.Data.SqlClient;

namespace BookstoreManagementSystem.Data;

internal static class AccountingWarehouseSchemaSeeder
{
    public static void EnsureExtendedSchema(SqlConnection conn)
    {
        const string sql = """
            IF COL_LENGTH(N'dbo.Books', N'CostPrice') IS NULL
                ALTER TABLE dbo.Books ADD CostPrice DECIMAL(18,2) NULL;

            IF COL_LENGTH(N'dbo.Customers', N'CardStatus') IS NULL
                ALTER TABLE dbo.Customers ADD CardStatus NVARCHAR(20) NOT NULL
                    CONSTRAINT DF_Customers_CardStatus DEFAULT N'ACTIVE' WITH VALUES;

            IF COL_LENGTH(N'dbo.Customers', N'CardIssuedAt') IS NULL
                ALTER TABLE dbo.Customers ADD CardIssuedAt DATETIME2 NULL;

            IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Customers_CardStatus')
                EXEC(N'ALTER TABLE dbo.Customers ADD CONSTRAINT CK_Customers_CardStatus CHECK (CardStatus IN (N''ACTIVE'', N''LOCKED''));');

            EXEC(N'UPDATE dbo.Customers SET CardIssuedAt = CreatedAt WHERE CardIssuedAt IS NULL;');

            IF OBJECT_ID(N'dbo.Permissions', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Permissions (
                    PermissionId INT IDENTITY(1,1) PRIMARY KEY,
                    ModuleCode NVARCHAR(60) NOT NULL,
                    ModuleName NVARCHAR(120) NOT NULL,
                    ModuleGroup NVARCHAR(80) NOT NULL,
                    ActionCode NVARCHAR(30) NOT NULL,
                    ActionName NVARCHAR(60) NOT NULL,
                    Description NVARCHAR(255) NULL,
                    CONSTRAINT UQ_Permissions_ModuleAction UNIQUE (ModuleCode, ActionCode)
                );
            END

            IF OBJECT_ID(N'dbo.RolePermissions', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.RolePermissions (
                    RoleId INT NOT NULL,
                    PermissionId INT NOT NULL,
                    IsGranted BIT NOT NULL DEFAULT 1,
                    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    CONSTRAINT PK_RolePermissions PRIMARY KEY (RoleId, PermissionId),
                    CONSTRAINT FK_RolePermissions_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(RoleId) ON DELETE CASCADE,
                    CONSTRAINT FK_RolePermissions_Permissions FOREIGN KEY (PermissionId) REFERENCES dbo.Permissions(PermissionId) ON DELETE CASCADE
                );
            END

            IF OBJECT_ID(N'dbo.UserPermissions', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.UserPermissions (
                    UserId INT NOT NULL,
                    PermissionId INT NOT NULL,
                    IsAllowed BIT NOT NULL,
                    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    CONSTRAINT PK_UserPermissions PRIMARY KEY (UserId, PermissionId),
                    CONSTRAINT FK_UserPermissions_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId) ON DELETE CASCADE,
                    CONSTRAINT FK_UserPermissions_Permissions FOREIGN KEY (PermissionId) REFERENCES dbo.Permissions(PermissionId) ON DELETE CASCADE
                );
            END

            IF OBJECT_ID(N'dbo.AuditLogs', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.AuditLogs (
                    AuditLogId BIGINT IDENTITY(1,1) PRIMARY KEY,
                    UserId INT NULL,
                    Username NVARCHAR(50) NULL,
                    ModuleCode NVARCHAR(60) NOT NULL,
                    ActionCode NVARCHAR(30) NOT NULL,
                    EntityName NVARCHAR(80) NOT NULL,
                    EntityId NVARCHAR(50) NULL,
                    Summary NVARCHAR(500) NOT NULL,
                    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
                );
            END

            IF OBJECT_ID(N'dbo.Suppliers', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Suppliers (
                    SupplierId INT IDENTITY(1,1) PRIMARY KEY,
                    SupplierCode NVARCHAR(25) NOT NULL UNIQUE,
                    SupplierName NVARCHAR(180) NOT NULL,
                    Phone NVARCHAR(30) NULL,
                    Email NVARCHAR(120) NULL,
                    Address NVARCHAR(255) NULL,
                    TaxCode NVARCHAR(40) NULL,
                    Notes NVARCHAR(500) NULL,
                    IsActive BIT NOT NULL DEFAULT 1,
                    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
                );
            END

            IF OBJECT_ID(N'dbo.PurchaseImports', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.PurchaseImports (
                    ImportId INT IDENTITY(1,1) PRIMARY KEY,
                    ImportCode NVARCHAR(30) NOT NULL UNIQUE,
                    SupplierId INT NOT NULL,
                    ImportDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    CreatedByUserId INT NOT NULL,
                    TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TotalAmount >= 0),
                    PaidAmount DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (PaidAmount >= 0),
                    PaymentStatus NVARCHAR(20) NOT NULL DEFAULT N'UNPAID' CHECK (PaymentStatus IN (N'UNPAID', N'PARTIAL', N'PAID')),
                    DueDate DATE NULL,
                    Status NVARCHAR(30) NOT NULL DEFAULT N'COMPLETED' CHECK (Status IN (N'DRAFT', N'COMPLETED', N'CANCELLED')),
                    Notes NVARCHAR(500) NULL,
                    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    CONSTRAINT FK_PurchaseImports_Suppliers FOREIGN KEY (SupplierId) REFERENCES dbo.Suppliers(SupplierId),
                    CONSTRAINT FK_PurchaseImports_Users FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId)
                );
            END

            IF OBJECT_ID(N'dbo.PurchaseImportDetails', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.PurchaseImportDetails (
                    ImportDetailId INT IDENTITY(1,1) PRIMARY KEY,
                    ImportId INT NOT NULL,
                    BookId INT NOT NULL,
                    Quantity INT NOT NULL CHECK (Quantity > 0),
                    UnitCost DECIMAL(18,2) NOT NULL CHECK (UnitCost >= 0),
                    TotalCost DECIMAL(18,2) NOT NULL CHECK (TotalCost >= 0),
                    CONSTRAINT FK_ImportDetails_Import FOREIGN KEY (ImportId) REFERENCES dbo.PurchaseImports(ImportId) ON DELETE CASCADE,
                    CONSTRAINT FK_ImportDetails_Books FOREIGN KEY (BookId) REFERENCES dbo.Books(BookId)
                );
            END

            IF OBJECT_ID(N'dbo.StockExports', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.StockExports (
                    ExportId INT IDENTITY(1,1) PRIMARY KEY,
                    ExportCode NVARCHAR(30) NOT NULL UNIQUE,
                    ExportDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    ExportType NVARCHAR(60) NOT NULL,
                    CreatedByUserId INT NOT NULL,
                    TotalQuantity INT NOT NULL DEFAULT 0 CHECK (TotalQuantity >= 0),
                    EstimatedValue DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (EstimatedValue >= 0),
                    Status NVARCHAR(30) NOT NULL DEFAULT N'COMPLETED' CHECK (Status IN (N'COMPLETED', N'CANCELLED')),
                    Reason NVARCHAR(500) NULL,
                    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    CONSTRAINT FK_StockExports_Users FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId)
                );
            END

            IF OBJECT_ID(N'dbo.StockExportDetails', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.StockExportDetails (
                    ExportDetailId INT IDENTITY(1,1) PRIMARY KEY,
                    ExportId INT NOT NULL,
                    BookId INT NOT NULL,
                    Quantity INT NOT NULL CHECK (Quantity > 0),
                    UnitValue DECIMAL(18,2) NOT NULL DEFAULT 0,
                    TotalValue DECIMAL(18,2) NOT NULL DEFAULT 0,
                    CONSTRAINT FK_ExportDetails_Export FOREIGN KEY (ExportId) REFERENCES dbo.StockExports(ExportId) ON DELETE CASCADE,
                    CONSTRAINT FK_ExportDetails_Books FOREIGN KEY (BookId) REFERENCES dbo.Books(BookId)
                );
            END

            IF OBJECT_ID(N'dbo.StockAudits', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.StockAudits (
                    AuditId INT IDENTITY(1,1) PRIMARY KEY,
                    AuditCode NVARCHAR(30) NOT NULL UNIQUE,
                    AuditDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    CreatedByUserId INT NOT NULL,
                    Status NVARCHAR(30) NOT NULL DEFAULT N'COMPLETED' CHECK (Status IN (N'COMPLETED', N'APPLIED')),
                    TotalCheckedBooks INT NOT NULL DEFAULT 0,
                    TotalDiscrepancyQty INT NOT NULL DEFAULT 0,
                    ApplyStockAdjustment BIT NOT NULL DEFAULT 0,
                    Notes NVARCHAR(500) NULL,
                    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    CONSTRAINT FK_StockAudits_Users FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId)
                );
            END

            IF OBJECT_ID(N'dbo.StockAuditDetails', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.StockAuditDetails (
                    AuditDetailId INT IDENTITY(1,1) PRIMARY KEY,
                    AuditId INT NOT NULL,
                    BookId INT NOT NULL,
                    SystemQuantity INT NOT NULL,
                    ActualQuantity INT NOT NULL CHECK (ActualQuantity >= 0),
                    DiscrepancyQty INT NOT NULL,
                    Note NVARCHAR(255) NULL,
                    CONSTRAINT FK_AuditDetails_Audit FOREIGN KEY (AuditId) REFERENCES dbo.StockAudits(AuditId) ON DELETE CASCADE,
                    CONSTRAINT FK_AuditDetails_Books FOREIGN KEY (BookId) REFERENCES dbo.Books(BookId)
                );
            END

            IF OBJECT_ID(N'dbo.AccountingCategories', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.AccountingCategories (
                    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
                    CategoryCode NVARCHAR(30) NOT NULL UNIQUE,
                    CategoryName NVARCHAR(120) NOT NULL,
                    FlowType NVARCHAR(20) NOT NULL CHECK (FlowType IN (N'RECEIPT', N'PAYMENT')),
                    Description NVARCHAR(255) NULL,
                    IsActive BIT NOT NULL DEFAULT 1
                );
            END

            IF OBJECT_ID(N'dbo.CashReceipts', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.CashReceipts (
                    ReceiptId INT IDENTITY(1,1) PRIMARY KEY,
                    ReceiptCode NVARCHAR(35) NOT NULL UNIQUE,
                    ReceiptDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    AccountingCategoryId INT NOT NULL,
                    SourceType NVARCHAR(40) NOT NULL,
                    RelatedOrderId INT NULL,
                    RelatedDebtId INT NULL,
                    PayerName NVARCHAR(150) NOT NULL,
                    Amount DECIMAL(18,2) NOT NULL CHECK (Amount > 0),
                    PaymentMethod NVARCHAR(30) NOT NULL CHECK (PaymentMethod IN (N'CASH', N'BANK_TRANSFER_QR', N'BANK_TRANSFER')),
                    TransactionReference NVARCHAR(100) NULL,
                    Status NVARCHAR(30) NOT NULL DEFAULT N'COMPLETED' CHECK (Status IN (N'DRAFT', N'COMPLETED', N'CANCELLED')),
                    IsAutoGenerated BIT NOT NULL DEFAULT 0,
                    CreatedByUserId INT NOT NULL,
                    Notes NVARCHAR(500) NULL,
                    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    CONSTRAINT FK_CashReceipts_Category FOREIGN KEY (AccountingCategoryId) REFERENCES dbo.AccountingCategories(CategoryId),
                    CONSTRAINT FK_CashReceipts_Order FOREIGN KEY (RelatedOrderId) REFERENCES dbo.Orders(OrderId),
                    CONSTRAINT FK_CashReceipts_User FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId)
                );
            END

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_CashReceipts_RelatedOrderId' AND object_id = OBJECT_ID(N'dbo.CashReceipts'))
            BEGIN
                CREATE UNIQUE INDEX UX_CashReceipts_RelatedOrderId
                ON dbo.CashReceipts(RelatedOrderId)
                WHERE RelatedOrderId IS NOT NULL AND Status <> N'CANCELLED';
            END

            IF OBJECT_ID(N'dbo.CashPayments', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.CashPayments (
                    PaymentId INT IDENTITY(1,1) PRIMARY KEY,
                    PaymentCode NVARCHAR(35) NOT NULL UNIQUE,
                    PaymentDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    AccountingCategoryId INT NOT NULL,
                    ReceiverName NVARCHAR(150) NOT NULL,
                    Amount DECIMAL(18,2) NOT NULL CHECK (Amount > 0),
                    PaymentMethod NVARCHAR(30) NOT NULL CHECK (PaymentMethod IN (N'CASH', N'BANK_TRANSFER_QR', N'BANK_TRANSFER')),
                    RelatedImportId INT NULL,
                    RelatedDebtId INT NULL,
                    RelatedOrderId INT NULL,
                    ReferenceDoc NVARCHAR(100) NULL,
                    Status NVARCHAR(30) NOT NULL DEFAULT N'COMPLETED' CHECK (Status IN (N'DRAFT', N'COMPLETED', N'CANCELLED')),
                    IsPeriodClosed BIT NOT NULL DEFAULT 0,
                    CreatedByUserId INT NOT NULL,
                    CancelledByUserId INT NULL,
                    CancelReason NVARCHAR(300) NULL,
                    Notes NVARCHAR(500) NULL,
                    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    CONSTRAINT FK_CashPayments_Category FOREIGN KEY (AccountingCategoryId) REFERENCES dbo.AccountingCategories(CategoryId),
                    CONSTRAINT FK_CashPayments_Import FOREIGN KEY (RelatedImportId) REFERENCES dbo.PurchaseImports(ImportId),
                    CONSTRAINT FK_CashPayments_User FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId)
                );
            END

            IF OBJECT_ID(N'dbo.DebtRecords', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.DebtRecords (
                    DebtId INT IDENTITY(1,1) PRIMARY KEY,
                    DebtCode NVARCHAR(35) NOT NULL UNIQUE,
                    DebtType NVARCHAR(20) NOT NULL CHECK (DebtType IN (N'PAYABLE', N'RECEIVABLE')),
                    SupplierId INT NULL,
                    CustomerId INT NULL,
                    ReferenceType NVARCHAR(30) NOT NULL,
                    ReferenceId INT NULL,
                    ReferenceCode NVARCHAR(50) NULL,
                    OriginalAmount DECIMAL(18,2) NOT NULL CHECK (OriginalAmount > 0),
                    PaidAmount DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (PaidAmount >= 0),
                    RemainingAmount AS (OriginalAmount - PaidAmount) PERSISTED,
                    DueDate DATE NULL,
                    Status NVARCHAR(20) NOT NULL DEFAULT N'UNPAID' CHECK (Status IN (N'UNPAID', N'PARTIAL', N'PAID', N'OVERDUE', N'CANCELLED')),
                    Notes NVARCHAR(500) NULL,
                    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    CONSTRAINT FK_DebtRecords_Suppliers FOREIGN KEY (SupplierId) REFERENCES dbo.Suppliers(SupplierId),
                    CONSTRAINT FK_DebtRecords_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId)
                );
            END

            IF OBJECT_ID(N'dbo.SupplierPayments', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.SupplierPayments (
                    SupplierPaymentId INT IDENTITY(1,1) PRIMARY KEY,
                    DebtId INT NOT NULL,
                    ImportId INT NULL,
                    CashPaymentId INT NULL,
                    CashReceiptId INT NULL,
                    PaymentDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    Amount DECIMAL(18,2) NOT NULL CHECK (Amount > 0),
                    PaymentMethod NVARCHAR(30) NOT NULL,
                    PaidByUserId INT NOT NULL,
                    Notes NVARCHAR(500) NULL,
                    CONSTRAINT FK_SupplierPayments_Debt FOREIGN KEY (DebtId) REFERENCES dbo.DebtRecords(DebtId),
                    CONSTRAINT FK_SupplierPayments_Import FOREIGN KEY (ImportId) REFERENCES dbo.PurchaseImports(ImportId),
                    CONSTRAINT FK_SupplierPayments_CashPayment FOREIGN KEY (CashPaymentId) REFERENCES dbo.CashPayments(PaymentId),
                    CONSTRAINT FK_SupplierPayments_CashReceipt FOREIGN KEY (CashReceiptId) REFERENCES dbo.CashReceipts(ReceiptId),
                    CONSTRAINT FK_SupplierPayments_User FOREIGN KEY (PaidByUserId) REFERENCES dbo.Users(UserId)
                );
            END

            IF OBJECT_ID(N'dbo.ReconciliationRecords', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.ReconciliationRecords (
                    ReconciliationId INT IDENTITY(1,1) PRIMARY KEY,
                    ReconciliationCode NVARCHAR(35) NOT NULL UNIQUE,
                    OrderId INT NOT NULL UNIQUE,
                    OrderDate DATE NOT NULL,
                    PaymentMethod NVARCHAR(30) NOT NULL,
                    ExpectedAmount DECIMAL(18,2) NOT NULL,
                    ActualAmount DECIMAL(18,2) NOT NULL,
                    DiscrepancyAmount AS (ActualAmount - ExpectedAmount) PERSISTED,
                    Status NVARCHAR(30) NOT NULL DEFAULT N'PENDING' CHECK (Status IN (N'PENDING', N'MATCHED', N'DISCREPANCY')),
                    BankReference NVARCHAR(100) NULL,
                    Notes NVARCHAR(500) NULL,
                    ReconciledByUserId INT NULL,
                    ReconciledAt DATETIME2 NULL,
                    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    CONSTRAINT FK_Reconciliation_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders(OrderId),
                    CONSTRAINT FK_Reconciliation_Users FOREIGN KEY (ReconciledByUserId) REFERENCES dbo.Users(UserId)
                );
            END

            IF OBJECT_ID(N'dbo.OrderAdjustments', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.OrderAdjustments (
                    AdjustmentId INT IDENTITY(1,1) PRIMARY KEY,
                    AdjustmentCode NVARCHAR(35) NOT NULL UNIQUE,
                    OrderId INT NOT NULL,
                    AdjustmentType NVARCHAR(30) NOT NULL,
                    AdjustmentAmount DECIMAL(18,2) NOT NULL CHECK (AdjustmentAmount > 0),
                    Reason NVARCHAR(500) NOT NULL,
                    CreatedByUserId INT NOT NULL,
                    ApprovedByUserId INT NULL,
                    CashPaymentId INT NULL,
                    Status NVARCHAR(30) NOT NULL DEFAULT N'COMPLETED',
                    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
                    CONSTRAINT FK_OrderAdjustments_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders(OrderId),
                    CONSTRAINT FK_OrderAdjustments_CreatedUser FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
                    CONSTRAINT FK_OrderAdjustments_Payment FOREIGN KEY (CashPaymentId) REFERENCES dbo.CashPayments(PaymentId)
                );
            END
            """;

        using var cmd = new SqlCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }

    public static void EnsureRolesAndPermissions(SqlConnection conn)
    {
        const string roleSql = """
            IF EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'Quản lý cửa hàng')
               AND NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'Quản lý')
            BEGIN
                UPDATE dbo.Roles
                SET RoleName = N'Quản lý',
                    Description = N'Quản lý điều hành, xem báo cáo tổng hợp và hiệu quả kinh doanh'
                WHERE RoleName = N'Quản lý cửa hàng';
            END

            IF EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'Nhân viên')
               AND NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'Nhân viên bán hàng')
            BEGIN
                UPDATE dbo.Roles
                SET RoleName = N'Nhân viên bán hàng',
                    Description = N'Nhân viên bán hàng POS, khách hàng và xem sách'
                WHERE RoleName = N'Nhân viên';
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'Admin')
                INSERT INTO dbo.Roles (RoleName, Description) VALUES (N'Admin', N'Quản trị viên toàn quyền hệ thống');
            IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'Nhân viên bán hàng')
                INSERT INTO dbo.Roles (RoleName, Description) VALUES (N'Nhân viên bán hàng', N'Nhân viên bán hàng POS, khách hàng và xem sách');
            IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'Kế toán')
                INSERT INTO dbo.Roles (RoleName, Description) VALUES (N'Kế toán', N'Quản lý kế toán thu chi, công nợ, đối soát và báo cáo tài chính');
            IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'Nhân viên kho')
                INSERT INTO dbo.Roles (RoleName, Description) VALUES (N'Nhân viên kho', N'Quản lý nhập xuất kho, kiểm kê và theo dõi tồn kho');
            IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'Chăm sóc khách hàng')
                INSERT INTO dbo.Roles (RoleName, Description) VALUES (N'Chăm sóc khách hàng', N'Tư vấn, liên hệ và ghi nhận phản hồi của khách hàng');
            IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'Quản lý')
                INSERT INTO dbo.Roles (RoleName, Description) VALUES (N'Quản lý', N'Quản lý điều hành, xem báo cáo tổng hợp và hiệu quả kinh doanh');
            """;
        using (var roleCmd = new SqlCommand(roleSql, conn))
            roleCmd.ExecuteNonQuery();

        SeedPermissionCatalog(conn);
        SeedRolePermissionsIfMissing(conn);
        SynchronizeCustomerServiceRole(conn);
        SeedAccountingCategoriesAndSuppliers(conn);
        SeedAdditionalDefaultAccounts(conn);
        BackfillPosOrderReceipts(conn);
    }

    private static void SeedPermissionCatalog(SqlConnection conn)
    {
        var defs = GetPermissionCatalog();
        foreach (var d in defs)
        {
            const string sql = """
                IF NOT EXISTS (SELECT 1 FROM dbo.Permissions WHERE ModuleCode = @ModuleCode AND ActionCode = @ActionCode)
                BEGIN
                    INSERT INTO dbo.Permissions (ModuleCode, ModuleName, ModuleGroup, ActionCode, ActionName, Description)
                    VALUES (@ModuleCode, @ModuleName, @ModuleGroup, @ActionCode, @ActionName, @Description);
                END
                """;
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ModuleCode", d.ModuleCode);
            cmd.Parameters.AddWithValue("@ModuleName", d.ModuleName);
            cmd.Parameters.AddWithValue("@ModuleGroup", d.ModuleGroup);
            cmd.Parameters.AddWithValue("@ActionCode", d.ActionCode);
            cmd.Parameters.AddWithValue("@ActionName", d.ActionName);
            cmd.Parameters.AddWithValue("@Description", $"{d.ActionName} - {d.ModuleName}");
            cmd.ExecuteNonQuery();
        }

        // Migrate legacy ACC_REPORTS grants onto the 3 dedicated report modules without losing customizations
        const string migrateReportPermsSql = """
            IF EXISTS (SELECT 1 FROM dbo.Permissions WHERE ModuleCode = N'ACC_REPORTS')
            BEGIN
                INSERT INTO dbo.RolePermissions (RoleId, PermissionId, IsGranted)
                SELECT rp.RoleId, targetP.PermissionId, rp.IsGranted
                FROM dbo.RolePermissions rp
                INNER JOIN dbo.Permissions oldP ON rp.PermissionId = oldP.PermissionId AND oldP.ModuleCode = N'ACC_REPORTS'
                INNER JOIN dbo.Permissions targetP ON targetP.ActionCode = oldP.ActionCode
                    AND targetP.ModuleCode IN (N'ACC_REPORT_REVENUE', N'ACC_REPORT_EXPENSE', N'ACC_REPORT_FINANCIAL')
                WHERE NOT EXISTS (
                    SELECT 1 FROM dbo.RolePermissions existing
                    WHERE existing.RoleId = rp.RoleId AND existing.PermissionId = targetP.PermissionId
                );

                INSERT INTO dbo.UserPermissions (UserId, PermissionId, IsAllowed)
                SELECT up.UserId, targetP.PermissionId, up.IsAllowed
                FROM dbo.UserPermissions up
                INNER JOIN dbo.Permissions oldP ON up.PermissionId = oldP.PermissionId AND oldP.ModuleCode = N'ACC_REPORTS'
                INNER JOIN dbo.Permissions targetP ON targetP.ActionCode = oldP.ActionCode
                    AND targetP.ModuleCode IN (N'ACC_REPORT_REVENUE', N'ACC_REPORT_EXPENSE', N'ACC_REPORT_FINANCIAL')
                WHERE NOT EXISTS (
                    SELECT 1 FROM dbo.UserPermissions existing
                    WHERE existing.UserId = up.UserId AND existing.PermissionId = targetP.PermissionId
                );

                DELETE FROM dbo.Permissions WHERE ModuleCode = N'ACC_REPORTS';
            END
            """;
        using var migCmd = new SqlCommand(migrateReportPermsSql, conn);
        migCmd.ExecuteNonQuery();
    }

    private static void SynchronizeCustomerServiceRole(SqlConnection conn)
    {
        const string sql = """
            UPDATE s
            SET s.Position = N'Nhân viên chăm sóc khách hàng'
            FROM dbo.Staff s
            WHERE s.Position LIKE N'%CSKH%'
               OR s.Position LIKE N'%chăm sóc khách hàng%'
               OR s.Position LIKE N'%Chăm sóc khách hàng%';

            UPDATE u
            SET u.RoleId = cskh.RoleId,
                u.IsActive = 1
            FROM dbo.Users u
            INNER JOIN dbo.Staff s ON s.StaffId = u.StaffId
            INNER JOIN dbo.Roles cskh ON cskh.RoleName = N'Chăm sóc khách hàng'
            WHERE s.Position LIKE N'%chăm sóc khách hàng%'
               OR s.Position LIKE N'%CSKH%';

            DELETE up
            FROM dbo.UserPermissions up
            INNER JOIN dbo.Users u ON u.UserId = up.UserId
            INNER JOIN dbo.Staff s ON s.StaffId = u.StaffId
            INNER JOIN dbo.Permissions p ON p.PermissionId = up.PermissionId
            INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId
            WHERE r.RoleName = N'Chăm sóc khách hàng'
              AND p.ModuleCode IN (
                  N'SALES_DASHBOARD', N'POS', N'BOOKS', N'CATEGORIES',
                  N'WAREHOUSE_DASHBOARD', N'WAREHOUSE_SUPPLIERS', N'WAREHOUSE_IMPORTS',
                  N'WAREHOUSE_EXPORTS', N'WAREHOUSE_AUDITS', N'WAREHOUSE_HISTORY',
                  N'ACC_DASHBOARD', N'ACC_INVOICES', N'ACC_IMPORTS', N'ACC_RECEIPTS',
                  N'ACC_PAYMENTS', N'ACC_CASHBOOK', N'ACC_DEBTS', N'ACC_RECONCILIATION',
                  N'MANAGER_DASHBOARD', N'MANAGER_TRACK_SALES', N'MANAGER_TRACK_WAREHOUSE',
                  N'MANAGER_TRACK_ACCOUNTING', N'SALES_REPORTS', N'INVENTORY_REPORTS',
                  N'BUSINESS_REPORTS', N'STAFF', N'ACCOUNTS', N'PERMISSIONS',
                  N'SETTINGS', N'AUDIT_LOGS'
              )
              AND up.IsAllowed = 1;
            """;
        using var cmd = new SqlCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }

    private static void SeedRolePermissionsIfMissing(SqlConnection conn)
    {
        var roleDefaults = new Dictionary<string, Func<string, string, bool>>(StringComparer.OrdinalIgnoreCase)
        {
            [RoleNames.Admin] = (_, _) => true,

            [RoleNames.SalesStaff] = (m, a) => m switch
            {
                ModuleCodes.SalesDashboard => a == PermissionActions.View,
                ModuleCodes.Pos => a is PermissionActions.View or PermissionActions.Create,
                ModuleCodes.Orders => a is PermissionActions.View or PermissionActions.Export,
                ModuleCodes.Books => a is PermissionActions.View or PermissionActions.Export,
                ModuleCodes.Categories => a == PermissionActions.View,
                ModuleCodes.Customers => a is PermissionActions.View or PermissionActions.Create or PermissionActions.Update or PermissionActions.Export,
                _ => false
            },

            [RoleNames.CustomerService] = (m, a) => m switch
            {
                ModuleCodes.Customers => a is PermissionActions.View or PermissionActions.Create or PermissionActions.Update,
                ModuleCodes.CustomerCare => a is PermissionActions.View or PermissionActions.Create or PermissionActions.Update,
                ModuleCodes.Orders => a is PermissionActions.View,
                _ => false
            },

            [RoleNames.Accountant] = (m, a) => m switch
            {
                ModuleCodes.AccDashboard or ModuleCodes.AccCashbook
                    or ModuleCodes.AccReportRevenue or ModuleCodes.AccReportExpense or ModuleCodes.AccReportFinancial =>
                    a is PermissionActions.View or PermissionActions.Export,
                ModuleCodes.AccInvoices => a is PermissionActions.View or PermissionActions.Create or PermissionActions.Approve or PermissionActions.Export,
                ModuleCodes.AccImports => a is PermissionActions.View or PermissionActions.Update or PermissionActions.Export,
                ModuleCodes.AccReceipts or ModuleCodes.AccPayments => true,
                ModuleCodes.AccDebts => a is PermissionActions.View or PermissionActions.Create or PermissionActions.Update or PermissionActions.Export,
                ModuleCodes.AccReconciliation => a is PermissionActions.View or PermissionActions.Create or PermissionActions.Update or PermissionActions.Approve or PermissionActions.Export,
                ModuleCodes.WarehouseSuppliers or ModuleCodes.WarehouseImports => a == PermissionActions.View,
                ModuleCodes.Books or ModuleCodes.Customers or ModuleCodes.Orders => a == PermissionActions.View,
                ModuleCodes.SalesReports => a is PermissionActions.View or PermissionActions.Export,
                _ => false
            },

            [RoleNames.WarehouseStaff] = (m, a) => m switch
            {
                ModuleCodes.WarehouseDashboard => a == PermissionActions.View,
                ModuleCodes.WarehouseSuppliers => a is PermissionActions.View or PermissionActions.Create or PermissionActions.Update,
                ModuleCodes.WarehouseImports or ModuleCodes.WarehouseExports or ModuleCodes.WarehouseAudits =>
                    a is PermissionActions.View or PermissionActions.Create or PermissionActions.Update or PermissionActions.Approve or PermissionActions.Export,
                ModuleCodes.WarehouseHistory or ModuleCodes.InventoryReports => a is PermissionActions.View or PermissionActions.Export,
                ModuleCodes.Books => a is PermissionActions.View or PermissionActions.Create or PermissionActions.Update or PermissionActions.Export,
                ModuleCodes.Categories => a is PermissionActions.View or PermissionActions.Create or PermissionActions.Update,
                _ => false
            },

            [RoleNames.Manager] = (m, a) => m switch
            {
                ModuleCodes.ManagerDashboard or ModuleCodes.ManagerTrackSales or ModuleCodes.ManagerTrackWarehouse or ModuleCodes.ManagerTrackAccounting
                    or ModuleCodes.SalesDashboard or ModuleCodes.WarehouseDashboard or ModuleCodes.AccDashboard =>
                    a == PermissionActions.View,
                ModuleCodes.SalesReports or ModuleCodes.InventoryReports or ModuleCodes.BusinessReports
                    or ModuleCodes.AccReportRevenue or ModuleCodes.AccReportExpense or ModuleCodes.AccReportFinancial =>
                    a is PermissionActions.View or PermissionActions.Export,
                ModuleCodes.Books or ModuleCodes.Customers or ModuleCodes.Orders or ModuleCodes.WarehouseHistory or ModuleCodes.WarehouseImports =>
                    a is PermissionActions.View or PermissionActions.Export,
                ModuleCodes.Categories or ModuleCodes.WarehouseSuppliers or ModuleCodes.AccDebts or ModuleCodes.AccInvoices or ModuleCodes.Staff =>
                    a == PermissionActions.View,
                _ => false
            }
        };

        var roles = new List<(int RoleId, string RoleName)>();
        using (var cmd = new SqlCommand("SELECT RoleId, RoleName FROM dbo.Roles", conn))
        using (var r = cmd.ExecuteReader())
        {
            while (r.Read())
                roles.Add((r.GetInt32(0), r.GetString(1)));
        }

        var perms = new List<(int PermissionId, string ModuleCode, string ActionCode)>();
        using (var cmd = new SqlCommand("SELECT PermissionId, ModuleCode, ActionCode FROM dbo.Permissions", conn))
        using (var r = cmd.ExecuteReader())
        {
            while (r.Read())
                perms.Add((r.GetInt32(0), r.GetString(1), r.GetString(2)));
        }

        foreach (var (roleId, roleName) in roles)
        {
            string normalized = AuthorizationService.NormalizeRoleName(roleName);
            if (!roleDefaults.TryGetValue(normalized, out var rule))
                continue;

            foreach (var (permId, moduleCode, actionCode) in perms)
            {
                bool granted = rule(moduleCode, actionCode);
                const string insertSql = """
                    IF NOT EXISTS (SELECT 1 FROM dbo.RolePermissions WHERE RoleId = @RoleId AND PermissionId = @PermId)
                        INSERT INTO dbo.RolePermissions (RoleId, PermissionId, IsGranted) VALUES (@RoleId, @PermId, @Granted);
                    """;
                using var ins = new SqlCommand(insertSql, conn);
                ins.Parameters.AddWithValue("@RoleId", roleId);
                ins.Parameters.AddWithValue("@PermId", permId);
                ins.Parameters.AddWithValue("@Granted", granted);
                ins.ExecuteNonQuery();
            }
        }
    }

    private static void SeedAccountingCategoriesAndSuppliers(SqlConnection conn)
    {
        var categories = new (string Code, string Name, string Flow, string Desc)[]
        {
            ("THU_BANHANG", "Thu bán hàng POS", "RECEIPT", "Doanh thu tiền mặt và chuyển khoản QR từ quầy POS"),
            ("THU_CONGNO", "Thu công nợ khách hàng", "RECEIPT", "Thu hồi công nợ phải thu"),
            ("THU_HOANTRA_NCC", "Thu hoàn trả nhà cung cấp", "RECEIPT", "Khoản hoàn lại từ nhà cung cấp"),
            ("THU_KHAC", "Thu khác", "RECEIPT", "Khoản thu phát sinh khác"),
            ("CHI_MATBANG", "Chi phí mặt bằng", "PAYMENT", "Tiền thuê mặt bằng cửa hàng"),
            ("CHI_DIEN", "Tiền điện", "PAYMENT", "Hóa đơn tiền điện"),
            ("CHI_NUOC", "Tiền nước", "PAYMENT", "Hóa đơn tiền nước"),
            ("CHI_INTERNET", "Internet & Phần mềm", "PAYMENT", "Cước viễn thông, internet và phần mềm"),
            ("CHI_LUONG", "Chi lương nhân viên", "PAYMENT", "Chi trả lương và thưởng nhân viên"),
            ("CHI_VANCHUYEN", "Chi phí vận chuyển", "PAYMENT", "Phí giao nhận và vận tải"),
            ("CHI_NHAPHANG", "Thanh toán nhập hàng NCC", "PAYMENT", "Thanh toán tiền hàng nhập kho / công nợ nhà cung cấp"),
            ("CHI_VPP", "Văn phòng phẩm & Bao bì", "PAYMENT", "Túi giấy, hộp gói sách, mực in"),
            ("CHI_SUACHUA", "Sửa chữa & Bảo trì", "PAYMENT", "Bảo trì thiết bị quầy thu ngân, kệ sách"),
            ("CHI_HOANTIEN", "Hoàn tiền hóa đơn", "PAYMENT", "Hoàn trả hoặc điều chỉnh cho hóa đơn bán hàng"),
            ("CHI_KHAC", "Chi phí khác", "PAYMENT", "Khoản chi hợp lệ khác")
        };

        const string tierSettingsSql = """
            IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = N'TierBronzeMinPoints')
                INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description) VALUES (N'TierBronzeMinPoints', N'0', N'Ngưỡng điểm tối thiểu Hạng Đồng');
            IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = N'TierSilverMinPoints')
                INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description) VALUES (N'TierSilverMinPoints', N'500', N'Ngưỡng điểm tối thiểu Hạng Bạc');
            IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = N'TierGoldMinPoints')
                INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description) VALUES (N'TierGoldMinPoints', N'1000', N'Ngưỡng điểm tối thiểu Hạng Vàng');
            IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = N'TierDiamondMinPoints')
                INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description) VALUES (N'TierDiamondMinPoints', N'2000', N'Ngưỡng điểm tối thiểu Hạng Kim cương');
            """;
        using (var tCmd = new SqlCommand(tierSettingsSql, conn))
            tCmd.ExecuteNonQuery();

        foreach (var c in categories)
        {
            const string sql = """
                IF NOT EXISTS (SELECT 1 FROM dbo.AccountingCategories WHERE CategoryCode = @Code)
                    INSERT INTO dbo.AccountingCategories (CategoryCode, CategoryName, FlowType, Description)
                    VALUES (@Code, @Name, @Flow, @Desc);
                """;
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Code", c.Code);
            cmd.Parameters.AddWithValue("@Name", c.Name);
            cmd.Parameters.AddWithValue("@Flow", c.Flow);
            cmd.Parameters.AddWithValue("@Desc", c.Desc);
            cmd.ExecuteNonQuery();
        }

        const string supplierSql = """
            IF NOT EXISTS (SELECT 1 FROM dbo.Suppliers)
            BEGIN
                INSERT INTO dbo.Suppliers (SupplierCode, SupplierName, Phone, Email, Address, TaxCode, Notes) VALUES
                (N'NCC001', N'Nhà Xuất Bản Trẻ', '02839316289', 'phathanh@nxbtre.com.vn', N'161B Lý Chính Thắng, Q.3, TP.HCM', '0300592120', N'Nhà cung cấp sách văn học và kỹ năng'),
                (N'NCC002', N'Công ty Cổ phần Sách Alpha', '02437226234', 'kinhdoanh@alphabooks.vn', N'176 Thái Hà, Đống Đa, Hà Nội', '0101621809', N'Nhà cung cấp sách kinh tế và công nghệ');
            END
            """;
        using var supCmd = new SqlCommand(supplierSql, conn);
        supCmd.ExecuteNonQuery();
    }

    private static void SeedAdditionalDefaultAccounts(SqlConnection conn)
    {
        const string staffSql = """
            IF NOT EXISTS (SELECT 1 FROM dbo.Staff WHERE StaffCode = N'NV004')
                INSERT INTO dbo.Staff (StaffCode, FullName, Gender, Phone, Email, Address, Position, HireDate, IsActive)
                VALUES (N'NV004', N'Minh Thư', N'Nữ', '0905666777', 'ketoan@dndbooks.vn', N'Quận 1, TP.HCM', N'Kế toán tổng hợp', '2024-01-10', 1);
            IF NOT EXISTS (SELECT 1 FROM dbo.Staff WHERE StaffCode = N'NV005')
                INSERT INTO dbo.Staff (StaffCode, FullName, Gender, Phone, Email, Address, Position, HireDate, IsActive)
                VALUES (N'NV005', N'Hoàng Nam', N'Nam', '0906888999', 'kho@dndbooks.vn', N'Quận 5, TP.HCM', N'Nhân viên kho', '2024-02-15', 1);
            IF NOT EXISTS (SELECT 1 FROM dbo.Staff WHERE StaffCode = N'NV006')
                INSERT INTO dbo.Staff (StaffCode, FullName, Gender, Phone, Email, Address, Position, HireDate, IsActive)
                VALUES (N'NV006', N'Phong', N'Nam', '0907999000', 'cskh@dndbooks.vn', N'Quận 10, TP.HCM', N'Nhân viên chăm sóc khách hàng', '2024-02-20', 1);
            """;
        using (var stCmd = new SqlCommand(staffSql, conn))
            stCmd.ExecuteNonQuery();

        var newAccounts = new (string Username, string Password, string RoleName, string StaffCode)[]
        {
            ("ketoan", "KeToan@123", RoleNames.Accountant, "NV004"),
            ("kho", "KhoHang@123", RoleNames.WarehouseStaff, "NV005"),
            ("cskh", "CSKH@123", RoleNames.CustomerService, "NV006")
        };

        foreach (var (username, password, roleName, staffCode) in newAccounts)
        {
            var (hash, salt) = SecurityHelper.HashPassword(password);
            const string insertUserSql = """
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
            using var cmd = new SqlCommand(insertUserSql, conn);
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Hash", hash);
            cmd.Parameters.AddWithValue("@Salt", salt);
            cmd.Parameters.AddWithValue("@RoleName", roleName);
            cmd.Parameters.AddWithValue("@StaffCode", staffCode);
            cmd.ExecuteNonQuery();
        }
    }

    private static void BackfillPosOrderReceipts(SqlConnection conn)
    {
        const string sql = """
            DECLARE @PosCatId INT = (SELECT TOP 1 CategoryId FROM dbo.AccountingCategories WHERE CategoryCode = N'THU_BANHANG');
            IF @PosCatId IS NOT NULL
            BEGIN
                INSERT INTO dbo.CashReceipts
                (ReceiptCode, ReceiptDate, AccountingCategoryId, SourceType, RelatedOrderId, PayerName, Amount, PaymentMethod, TransactionReference, Status, IsAutoGenerated, CreatedByUserId, Notes)
                SELECT
                    N'PT-' + o.OrderCode,
                    ISNULL(o.PaymentDate, o.OrderDate),
                    @PosCatId,
                    N'POS_ORDER',
                    o.OrderId,
                    ISNULL(c.FullName, N'Khách lẻ'),
                    o.FinalAmount,
                    CASE WHEN o.PaymentMethod IN (N'CASH', N'BANK_TRANSFER_QR') THEN o.PaymentMethod ELSE N'CASH' END,
                    o.TransactionReference,
                    N'COMPLETED',
                    1,
                    o.StaffUserId,
                    N'Tự động ghi nhận từ hóa đơn bán hàng ' + o.OrderCode
                FROM dbo.Orders o
                LEFT JOIN dbo.Customers c ON o.CustomerId = c.CustomerId
                WHERE o.PaymentStatus = N'PAID'
                  AND o.Status = N'Đã thanh toán'
                  AND o.FinalAmount > 0
                  AND NOT EXISTS (
                      SELECT 1 FROM dbo.CashReceipts cr
                      WHERE cr.RelatedOrderId = o.OrderId AND cr.Status <> N'CANCELLED'
                  )
                  AND NOT EXISTS (
                      SELECT 1 FROM dbo.CashReceipts cr2
                      WHERE cr2.ReceiptCode = N'PT-' + o.OrderCode
                  );
            END
            """;
        using var cmd = new SqlCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }

    public static List<PermissionDefinition> GetPermissionCatalog()
    {
        var list = new List<PermissionDefinition>();

        void AddModule(string group, string code, string name, params string[] actions)
        {
            foreach (string action in actions)
            {
                list.Add(new PermissionDefinition
                {
                    ModuleGroup = group,
                    ModuleCode = code,
                    ModuleName = name,
                    ActionCode = action,
                    ActionName = action switch
                    {
                        PermissionActions.View => "Xem",
                        PermissionActions.Create => "Thêm / Lập phiếu",
                        PermissionActions.Update => "Sửa",
                        PermissionActions.Delete => "Xóa / Hủy",
                        PermissionActions.Approve => "Duyệt / Đối soát",
                        PermissionActions.Export => "Xuất file",
                        _ => action
                    }
                });
            }
        }

        AddModule("Bán hàng & POS", ModuleCodes.SalesDashboard, "Dashboard bán hàng", PermissionActions.View);
        AddModule("Bán hàng & POS", ModuleCodes.Pos, "Bán sách tại quầy (POS)", PermissionActions.View, PermissionActions.Create);
        AddModule("Bán hàng & POS", ModuleCodes.Orders, "Lịch sử đơn hàng", PermissionActions.View, PermissionActions.Export);
        AddModule("Bán hàng & POS", ModuleCodes.Books, "Danh sách & Quản lý sách", PermissionActions.View, PermissionActions.Create, PermissionActions.Update, PermissionActions.Delete, PermissionActions.Export);
        AddModule("Bán hàng & POS", ModuleCodes.Categories, "Danh mục sách", PermissionActions.View, PermissionActions.Create, PermissionActions.Update, PermissionActions.Delete);
        AddModule("Bán hàng & POS", ModuleCodes.Customers, "Khách hàng & Tích điểm", PermissionActions.View, PermissionActions.Create, PermissionActions.Update, PermissionActions.Delete, PermissionActions.Approve, PermissionActions.Export);
        AddModule("Chăm sóc khách hàng", ModuleCodes.CustomerCare, "Ghi chú tư vấn & chăm sóc", PermissionActions.View, PermissionActions.Create, PermissionActions.Update, PermissionActions.Delete);

        AddModule("Kho vận", ModuleCodes.WarehouseDashboard, "Dashboard kho", PermissionActions.View);
        AddModule("Kho vận", ModuleCodes.WarehouseSuppliers, "Nhà cung cấp", PermissionActions.View, PermissionActions.Create, PermissionActions.Update, PermissionActions.Delete);
        AddModule("Kho vận", ModuleCodes.WarehouseImports, "Phiếu nhập sách", PermissionActions.View, PermissionActions.Create, PermissionActions.Update, PermissionActions.Approve, PermissionActions.Export);
        AddModule("Kho vận", ModuleCodes.WarehouseExports, "Phiếu xuất sách", PermissionActions.View, PermissionActions.Create, PermissionActions.Update, PermissionActions.Approve, PermissionActions.Export);
        AddModule("Kho vận", ModuleCodes.WarehouseAudits, "Kiểm kê kho", PermissionActions.View, PermissionActions.Create, PermissionActions.Update, PermissionActions.Approve, PermissionActions.Export);
        AddModule("Kho vận", ModuleCodes.WarehouseHistory, "Lịch sử nhập xuất", PermissionActions.View, PermissionActions.Export);

        AddModule("Kế toán", ModuleCodes.AccDashboard, "Tổng quan kế toán", PermissionActions.View, PermissionActions.Export);
        AddModule("Kế toán", ModuleCodes.AccInvoices, "Quản lý hóa đơn bán hàng (Kế toán)", PermissionActions.View, PermissionActions.Create, PermissionActions.Approve, PermissionActions.Export);
        AddModule("Kế toán", ModuleCodes.AccImports, "Quản lý phiếu nhập hàng (Kế toán)", PermissionActions.View, PermissionActions.Update, PermissionActions.Export);
        AddModule("Kế toán", ModuleCodes.AccReceipts, "Sổ thu tiền", PermissionActions.View, PermissionActions.Create, PermissionActions.Update, PermissionActions.Delete, PermissionActions.Approve, PermissionActions.Export);
        AddModule("Kế toán", ModuleCodes.AccPayments, "Sổ chi tiền", PermissionActions.View, PermissionActions.Create, PermissionActions.Update, PermissionActions.Delete, PermissionActions.Approve, PermissionActions.Export);
        AddModule("Kế toán", ModuleCodes.AccCashbook, "Quản lý thu chi", PermissionActions.View, PermissionActions.Export);
        AddModule("Kế toán", ModuleCodes.AccDebts, "Quản lý công nợ", PermissionActions.View, PermissionActions.Create, PermissionActions.Update, PermissionActions.Export);
        AddModule("Kế toán", ModuleCodes.AccReconciliation, "Đối soát thanh toán", PermissionActions.View, PermissionActions.Create, PermissionActions.Update, PermissionActions.Approve, PermissionActions.Export);
        AddModule("Kế toán", ModuleCodes.AccReportRevenue, "Báo cáo doanh thu (Kế toán)", PermissionActions.View, PermissionActions.Export);
        AddModule("Kế toán", ModuleCodes.AccReportExpense, "Báo cáo chi phí (Kế toán)", PermissionActions.View, PermissionActions.Export);
        AddModule("Kế toán", ModuleCodes.AccReportFinancial, "Báo cáo tài chính (Kế toán)", PermissionActions.View, PermissionActions.Export);

        AddModule("Quản lý & Báo cáo", ModuleCodes.ManagerDashboard, "Dashboard tổng hợp", PermissionActions.View);
        AddModule("Quản lý & Báo cáo", ModuleCodes.ManagerTrackSales, "Theo dõi hoạt động bán hàng (Chỉ xem)", PermissionActions.View);
        AddModule("Quản lý & Báo cáo", ModuleCodes.ManagerTrackWarehouse, "Theo dõi hoạt động kho (Chỉ xem)", PermissionActions.View);
        AddModule("Quản lý & Báo cáo", ModuleCodes.ManagerTrackAccounting, "Theo dõi hoạt động kế toán (Chỉ xem)", PermissionActions.View);
        AddModule("Quản lý & Báo cáo", ModuleCodes.SalesReports, "Báo cáo hoạt động bán hàng", PermissionActions.View, PermissionActions.Export);
        AddModule("Quản lý & Báo cáo", ModuleCodes.InventoryReports, "Báo cáo tồn kho", PermissionActions.View, PermissionActions.Export);
        AddModule("Quản lý & Báo cáo", ModuleCodes.BusinessReports, "Báo cáo hiệu quả kinh doanh", PermissionActions.View, PermissionActions.Export);

        AddModule("Hệ thống (Admin)", ModuleCodes.Staff, "Quản lý nhân viên", PermissionActions.View, PermissionActions.Create, PermissionActions.Update, PermissionActions.Delete);
        AddModule("Hệ thống (Admin)", ModuleCodes.Accounts, "Quản lý tài khoản", PermissionActions.View, PermissionActions.Create, PermissionActions.Update, PermissionActions.Delete);
        AddModule("Hệ thống (Admin)", ModuleCodes.Permissions, "Phân quyền chức năng", PermissionActions.View, PermissionActions.Update);
        AddModule("Hệ thống (Admin)", ModuleCodes.Settings, "Cài đặt hệ thống", PermissionActions.View, PermissionActions.Update);
        AddModule("Hệ thống (Admin)", ModuleCodes.AuditLogs, "Nhật ký kiểm soát (Audit Log)", PermissionActions.View, PermissionActions.Export);

        return list;
    }
}

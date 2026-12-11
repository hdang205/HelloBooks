namespace BookstoreManagementSystem.Models;

public static class RoleNames
{
    public const string Admin = "Admin";
    public const string Manager = "Quản lý";
    public const string LegacyManager = "Quản lý cửa hàng";
    public const string SalesStaff = "Nhân viên bán hàng";
    public const string LegacySalesStaff = "Nhân viên";
    public const string CustomerService = "Chăm sóc khách hàng";
    public const string Accountant = "Kế toán";
    public const string WarehouseStaff = "Nhân viên kho";
}

public static class PermissionActions
{
    public const string View = "VIEW";
    public const string Create = "CREATE";
    public const string Update = "UPDATE";
    public const string Delete = "DELETE";
    public const string Approve = "APPROVE";
    public const string Export = "EXPORT";
}

public static class ModuleCodes
{
    public const string SalesDashboard = "SALES_DASHBOARD";
    public const string Pos = "POS";
    public const string Orders = "ORDERS";
    public const string Books = "BOOKS";
    public const string Categories = "CATEGORIES";
    public const string Customers = "CUSTOMERS";
    public const string CustomerCare = "CUSTOMER_CARE";

    public const string WarehouseDashboard = "WAREHOUSE_DASHBOARD";
    public const string WarehouseSuppliers = "WAREHOUSE_SUPPLIERS";
    public const string WarehouseImports = "WAREHOUSE_IMPORTS";
    public const string WarehouseExports = "WAREHOUSE_EXPORTS";
    public const string WarehouseAudits = "WAREHOUSE_AUDITS";
    public const string WarehouseHistory = "WAREHOUSE_HISTORY";

    public const string AccDashboard = "ACC_DASHBOARD";
    public const string AccInvoices = "ACC_INVOICES";
    public const string AccImports = "ACC_IMPORTS";
    public const string AccReceipts = "ACC_RECEIPTS";
    public const string AccPayments = "ACC_PAYMENTS";
    public const string AccCashbook = "ACC_CASHBOOK";
    public const string AccDebts = "ACC_DEBTS";
    public const string AccReconciliation = "ACC_RECONCILIATION";
    public const string AccReportRevenue = "ACC_REPORT_REVENUE";
    public const string AccReportExpense = "ACC_REPORT_EXPENSE";
    public const string AccReportFinancial = "ACC_REPORT_FINANCIAL";

    public const string ManagerDashboard = "MANAGER_DASHBOARD";
    public const string ManagerTrackSales = "MANAGER_TRACK_SALES";
    public const string ManagerTrackWarehouse = "MANAGER_TRACK_WAREHOUSE";
    public const string ManagerTrackAccounting = "MANAGER_TRACK_ACCOUNTING";
    public const string SalesReports = "SALES_REPORTS";
    public const string InventoryReports = "INVENTORY_REPORTS";
    public const string BusinessReports = "BUSINESS_REPORTS";

    public const string Staff = "STAFF";
    public const string Accounts = "ACCOUNTS";
    public const string Permissions = "PERMISSIONS";
    public const string Settings = "SETTINGS";
    public const string AuditLogs = "AUDIT_LOGS";
}

public enum WorkspaceKind
{
    Unknown,
    Sales,
    CustomerService,
    Accounting,
    Warehouse,
    Manager
}

public sealed class PermissionDefinition
{
    public int PermissionId { get; set; }
    public string ModuleCode { get; set; } = string.Empty;
    public string ModuleName { get; set; } = string.Empty;
    public string ModuleGroup { get; set; } = string.Empty;
    public string ActionCode { get; set; } = string.Empty;
    public string ActionName { get; set; } = string.Empty;
    public string Key => $"{ModuleCode}:{ActionCode}";
}

public sealed class RolePermissionMatrixItem
{
    public int PermissionId { get; set; }
    public string ModuleGroup { get; set; } = string.Empty;
    public string ModuleCode { get; set; } = string.Empty;
    public string ModuleName { get; set; } = string.Empty;
    public string ActionCode { get; set; } = string.Empty;
    public string ActionName { get; set; } = string.Empty;
    public bool IsGranted { get; set; }
}

public sealed class UserPermissionOverrideItem
{
    public int PermissionId { get; set; }
    public string ModuleGroup { get; set; } = string.Empty;
    public string ModuleCode { get; set; } = string.Empty;
    public string ModuleName { get; set; } = string.Empty;
    public string ActionCode { get; set; } = string.Empty;
    public string ActionName { get; set; } = string.Empty;
    public bool RoleDefaultGranted { get; set; }
    /// <summary>null = kế thừa theo vai trò, true = cho phép riêng, false = từ chối riêng</summary>
    public bool? UserOverride { get; set; }
    public bool EffectiveGranted => UserOverride ?? RoleDefaultGranted;
}

public sealed class Supplier
{
    public int SupplierId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? TaxCode { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class PurchaseImportSummary
{
    public int ImportId { get; set; }
    public string ImportCode { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public DateTime ImportDate { get; set; }
    public int CreatedByUserId { get; set; }
    public string StaffName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount => Math.Max(0, TotalAmount - PaidAmount);
    public string PaymentStatus { get; set; } = "UNPAID";
    public DateTime? DueDate { get; set; }
    public string Status { get; set; } = "COMPLETED";
    public string? Notes { get; set; }
}

public sealed class PurchaseImportDetailItem
{
    public int ImportDetailId { get; set; }
    public int ImportId { get; set; }
    public int BookId { get; set; }
    public string BookCode { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalCost { get; set; }
}

public sealed class StockExportSummary
{
    public int ExportId { get; set; }
    public string ExportCode { get; set; } = string.Empty;
    public DateTime ExportDate { get; set; }
    public string ExportType { get; set; } = string.Empty;
    public int CreatedByUserId { get; set; }
    public string StaffName { get; set; } = string.Empty;
    public int TotalQuantity { get; set; }
    public decimal EstimatedValue { get; set; }
    public string Status { get; set; } = "COMPLETED";
    public string? Reason { get; set; }
}

public sealed class StockExportDetailItem
{
    public int ExportDetailId { get; set; }
    public int ExportId { get; set; }
    public int BookId { get; set; }
    public string BookCode { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitValue { get; set; }
    public decimal TotalValue { get; set; }
}

public sealed class StockAuditSummary
{
    public int AuditId { get; set; }
    public string AuditCode { get; set; } = string.Empty;
    public DateTime AuditDate { get; set; }
    public int CreatedByUserId { get; set; }
    public string StaffName { get; set; } = string.Empty;
    public string Status { get; set; } = "COMPLETED";
    public int TotalCheckedBooks { get; set; }
    public int TotalDiscrepancyQty { get; set; }
    public bool ApplyStockAdjustment { get; set; }
    public string? Notes { get; set; }
}

public sealed class StockAuditDetailItem
{
    public int AuditDetailId { get; set; }
    public int AuditId { get; set; }
    public int BookId { get; set; }
    public string BookCode { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public int SystemQuantity { get; set; }
    public int ActualQuantity { get; set; }
    public int DiscrepancyQty => ActualQuantity - SystemQuantity;
    public string? Note { get; set; }
}

public sealed class StockMovementHistoryItem
{
    public DateTime MovementDate { get; set; }
    public string MovementType { get; set; } = string.Empty;
    public string DocumentCode { get; set; } = string.Empty;
    public string BookCode { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public int QuantityDelta { get; set; }
    public string ActorName { get; set; } = string.Empty;
    public string? Note { get; set; }
}

public sealed class WarehouseDashboardStats
{
    public int TotalTitles { get; set; }
    public int TotalStockCopies { get; set; }
    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
    public int ImportsTodayCount { get; set; }
    public int ExportsTodayCount { get; set; }
    public decimal TotalStockValue { get; set; }
    public int ImportsThisMonthCount { get; set; }
    public decimal ImportValueThisMonth { get; set; }
    public int ExportsThisMonthCount { get; set; }
    public int AuditsThisMonthCount { get; set; }
}

public sealed class AccountingCategory
{
    public int CategoryId { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string FlowType { get; set; } = "PAYMENT";
    public string? Description { get; set; }
}

public sealed class CashReceiptItem
{
    public int ReceiptId { get; set; }
    public string ReceiptCode { get; set; } = string.Empty;
    public DateTime ReceiptDate { get; set; }
    public int AccountingCategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string SourceType { get; set; } = string.Empty;
    public int? RelatedOrderId { get; set; }
    public string? RelatedOrderCode { get; set; }
    public int? RelatedDebtId { get; set; }
    public string PayerName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = "CASH";
    public string? TransactionReference { get; set; }
    public string Status { get; set; } = "COMPLETED";
    public bool IsAutoGenerated { get; set; }
    public int CreatedByUserId { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public sealed class CashPaymentItem
{
    public int PaymentId { get; set; }
    public string PaymentCode { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
    public int AccountingCategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string ReceiverName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = "CASH";
    public int? RelatedImportId { get; set; }
    public string? RelatedImportCode { get; set; }
    public int? RelatedDebtId { get; set; }
    public int? RelatedOrderId { get; set; }
    public string? ReferenceDoc { get; set; }
    public string Status { get; set; } = "COMPLETED";
    public bool IsPeriodClosed { get; set; }
    public int CreatedByUserId { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public string? CancelReason { get; set; }
    public string? Notes { get; set; }
}

public sealed class CashbookEntry
{
    public DateTime TransactionDate { get; set; }
    public string DocumentCode { get; set; } = string.Empty;
    public string VoucherType { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string Counterparty { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal CashIn { get; set; }
    public decimal CashOut { get; set; }
    public decimal RunningBalance { get; set; }
    public string? Notes { get; set; }
}

public sealed class DebtRecordItem
{
    public int DebtId { get; set; }
    public string DebtCode { get; set; } = string.Empty;
    public string DebtType { get; set; } = "PAYABLE";
    public int? SupplierId { get; set; }
    public int? CustomerId { get; set; }
    public string PartnerCode { get; set; } = string.Empty;
    public string PartnerName { get; set; } = string.Empty;
    public string ReferenceType { get; set; } = string.Empty;
    public int? ReferenceId { get; set; }
    public string? ReferenceCode { get; set; }
    public decimal OriginalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public DateTime? DueDate { get; set; }
    public string Status { get; set; } = "UNPAID";
    public bool IsOverdue => Status != "PAID" && Status != "CANCELLED" && DueDate.HasValue && DueDate.Value.Date < DateTime.Today;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class DebtPaymentHistoryItem
{
    public int SupplierPaymentId { get; set; }
    public int DebtId { get; set; }
    public string DebtCode { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaidByName { get; set; } = string.Empty;
    public string? VoucherCode { get; set; }
    public string? Notes { get; set; }
}

public sealed class ReconciliationItem
{
    public int? ReconciliationId { get; set; }
    public string? ReconciliationCode { get; set; }
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public string StaffName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = "CASH";
    public decimal ExpectedAmount { get; set; }
    public decimal ActualAmount { get; set; }
    public decimal DiscrepancyAmount => ActualAmount - ExpectedAmount;
    public string Status { get; set; } = "PENDING";
    public string? BankReference { get; set; }
    public string? Notes { get; set; }
    public string? ReconciledByName { get; set; }
    public DateTime? ReconciledAt { get; set; }
}

public sealed class OrderAdjustmentItem
{
    public int AdjustmentId { get; set; }
    public string AdjustmentCode { get; set; } = string.Empty;
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public string AdjustmentType { get; set; } = string.Empty;
    public decimal AdjustmentAmount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public sealed class OrderStaffFilterOption
{
    public int UserId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
}

public sealed class AccountingDashboardStats
{
    public bool CanViewRevenue { get; set; }
    public bool CanViewReceipts { get; set; }
    public bool CanViewExpenses { get; set; }
    public bool CanViewProfit { get; set; }
    public bool CanViewDebts { get; set; }
    public bool CanViewReconciliation { get; set; }

    public decimal RevenueToday { get; set; }
    public decimal RevenuePeriod { get; set; }
    public decimal CashCollectedPeriod { get; set; }
    public decimal QrCollectedPeriod { get; set; }
    public decimal OperatingExpensesPeriod { get; set; }
    public decimal SupplierImportPaidPeriod { get; set; }
    public decimal EstimatedCogsPeriod { get; set; }
    public decimal EstimatedProfitPeriod { get; set; }
    public bool HasCostBasisForAllSoldItems { get; set; }
    public decimal AccountsReceivableTotal { get; set; }
    public decimal AccountsPayableTotal { get; set; }
    public int UnreconciledCount { get; set; }
    public decimal UnreconciledAmount { get; set; }
}

public sealed class AuditLogEntry
{
    public long AuditLogId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string ModuleCode { get; set; } = string.Empty;
    public string ActionCode { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string Summary { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public sealed class ManagerComprehensiveStats
{
    // Bán hàng (theo kỳ lọc + hôm nay)
    public decimal RevenueToday { get; set; }
    public decimal RevenuePeriod { get; set; }
    public int TotalOrdersCount { get; set; }
    public int TotalBooksSold { get; set; }
    public decimal CashCollected { get; set; }
    public decimal TransferCollected { get; set; }
    public int PaidOrdersCount { get; set; }

    // Kho
    public int TotalBookTitles { get; set; }
    public int TotalStockCopies { get; set; }
    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
    public decimal InventoryCostValue { get; set; }
    public decimal InventoryRetailValue { get; set; }
    public int ImportsCountPeriod { get; set; }
    public int ExportsCountPeriod { get; set; }
    public int AuditsCountPeriod { get; set; }

    // Kế toán (theo kỳ lọc & công nợ hiện hành)
    public decimal TotalReceiptsPeriod { get; set; }
    public decimal TotalPaymentsPeriod { get; set; }
    public decimal AccountsPayableTotal { get; set; }
    public decimal AccountsReceivableTotal { get; set; }
    public decimal OperatingExpensesPeriod { get; set; }
    public decimal EstimatedProfitPeriod { get; set; }
    public bool HasCostBasisForAllSoldItems { get; set; }

    // Nhân sự
    public int TotalStaffCount { get; set; }
    public int ActiveAccountsCount { get; set; }
    public int SalesStaffAccountsCount { get; set; }
    public int WarehouseStaffAccountsCount { get; set; }
    public int AccountantAccountsCount { get; set; }
}

using BookstoreManagementSystem.Models;

namespace BookstoreManagementSystem.Services;

public static class AuthorizationService
{
    public static string NormalizeRoleName(string? roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName)) return string.Empty;
        string trimmed = roleName.Trim();
        if (trimmed.Equals(RoleNames.Admin, StringComparison.OrdinalIgnoreCase))
            return RoleNames.Admin;
        if (trimmed.Equals(RoleNames.Accountant, StringComparison.OrdinalIgnoreCase))
            return RoleNames.Accountant;
        if (trimmed.Equals(RoleNames.WarehouseStaff, StringComparison.OrdinalIgnoreCase))
            return RoleNames.WarehouseStaff;
        if (trimmed.Equals(RoleNames.Manager, StringComparison.OrdinalIgnoreCase) ||
            trimmed.Equals(RoleNames.LegacyManager, StringComparison.OrdinalIgnoreCase))
            return RoleNames.Manager;
        if (trimmed.Equals(RoleNames.SalesStaff, StringComparison.OrdinalIgnoreCase) ||
            trimmed.Equals(RoleNames.LegacySalesStaff, StringComparison.OrdinalIgnoreCase))
            return RoleNames.SalesStaff;
        if (trimmed.Equals(RoleNames.CustomerService, StringComparison.OrdinalIgnoreCase))
            return RoleNames.CustomerService;
        return trimmed;
    }

    public static WorkspaceKind GetDefaultWorkspace(string? roleName) => NormalizeRoleName(roleName) switch
    {
        RoleNames.Accountant => WorkspaceKind.Accounting,
        RoleNames.WarehouseStaff => WorkspaceKind.Warehouse,
        RoleNames.Manager => WorkspaceKind.Manager,
        RoleNames.Admin => WorkspaceKind.Manager,
        RoleNames.SalesStaff => WorkspaceKind.Sales,
        RoleNames.CustomerService => WorkspaceKind.CustomerService,
        _ => WorkspaceKind.Unknown
    };

    public static void EnsureWorkspaceAccess(WorkspaceKind expectedWorkspace)
    {
        EnsureAuthenticated();
        var actual = GetDefaultWorkspace(SessionContext.CurrentUser?.RoleName);
        if (actual == WorkspaceKind.Unknown)
            throw new UnauthorizedAccessException("Vai trò tài khoản không hợp lệ. Vui lòng liên hệ quản trị viên.");
        if (actual != expectedWorkspace)
            throw new UnauthorizedAccessException($"Tài khoản vai trò '{SessionContext.CurrentUser?.RoleName}' không được phép mở giao diện '{expectedWorkspace}'.");
    }

    public static string FormatKey(string moduleCode, string actionCode)
        => $"{moduleCode.Trim().ToUpperInvariant()}:{actionCode.Trim().ToUpperInvariant()}";

    public static bool IsAdminRestrictedModule(string? moduleCode, string? actionCode = null)
    {
        if (string.IsNullOrWhiteSpace(moduleCode)) return true;
        string m = moduleCode.Trim().ToUpperInvariant();
        if (m is ModuleCodes.Accounts or ModuleCodes.Permissions or ModuleCodes.Settings or ModuleCodes.AuditLogs)
            return true;
        if (m == ModuleCodes.Staff && !string.Equals(actionCode, PermissionActions.View, StringComparison.OrdinalIgnoreCase))
            return true;
        return false;
    }

    public static bool IsValidModuleAndAction(string? moduleCode, string? actionCode)
    {
        if (string.IsNullOrWhiteSpace(moduleCode) || string.IsNullOrWhiteSpace(actionCode))
            return false;
        string m = moduleCode.Trim().ToUpperInvariant();
        string a = actionCode.Trim().ToUpperInvariant();
        bool validAction = a is PermissionActions.View or PermissionActions.Create or PermissionActions.Update
            or PermissionActions.Delete or PermissionActions.Approve or PermissionActions.Export;
        if (!validAction) return false;

        return m is ModuleCodes.SalesDashboard or ModuleCodes.Pos or ModuleCodes.Orders or ModuleCodes.Books or ModuleCodes.Categories or ModuleCodes.Customers or ModuleCodes.CustomerCare
            or ModuleCodes.WarehouseDashboard or ModuleCodes.WarehouseSuppliers or ModuleCodes.WarehouseImports or ModuleCodes.WarehouseExports or ModuleCodes.WarehouseAudits or ModuleCodes.WarehouseHistory
            or ModuleCodes.AccDashboard or ModuleCodes.AccInvoices or ModuleCodes.AccImports or ModuleCodes.AccReceipts or ModuleCodes.AccPayments or ModuleCodes.AccCashbook or ModuleCodes.AccDebts or ModuleCodes.AccReconciliation
            or ModuleCodes.AccReportRevenue or ModuleCodes.AccReportExpense or ModuleCodes.AccReportFinancial
            or ModuleCodes.ManagerDashboard or ModuleCodes.ManagerTrackSales or ModuleCodes.ManagerTrackWarehouse or ModuleCodes.ManagerTrackAccounting
            or ModuleCodes.SalesReports or ModuleCodes.InventoryReports or ModuleCodes.BusinessReports
            or ModuleCodes.Staff or ModuleCodes.Accounts or ModuleCodes.Permissions or ModuleCodes.Settings or ModuleCodes.AuditLogs;
    }

    public static void EnsureAuthenticated()
    {
        if (SessionContext.CurrentUser == null)
            throw new UnauthorizedAccessException("Phiên làm việc chưa được xác thực. Vui lòng đăng nhập.");
    }

    public static void EnsurePermission(string moduleCode, string actionCode, string? customMessage = null)
    {
        EnsureAuthenticated();
        if (!IsValidModuleAndAction(moduleCode, actionCode))
            throw new UnauthorizedAccessException($"Mã quyền hoặc hành động không hợp lệ: '{moduleCode}:{actionCode}'.");

        SessionContext.SyncPermissionsIfDue();

        if (!SessionContext.HasPermission(moduleCode, actionCode))
        {
            throw new UnauthorizedAccessException(
                customMessage ?? $"Tài khoản hiện tại không có quyền '{actionCode}' trên phân hệ '{moduleCode}'.");
        }
    }
}

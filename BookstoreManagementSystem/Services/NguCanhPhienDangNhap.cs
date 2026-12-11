using BookstoreManagementSystem.Models;

namespace BookstoreManagementSystem.Services;

public sealed record SessionSyncState(bool IsActive, int RoleId, string RoleName, HashSet<string> Permissions);

public static class SessionContext
{
    private static HashSet<string> _effectivePermissions = new(StringComparer.OrdinalIgnoreCase);
    private static Func<int, SessionSyncState?>? _liveSyncProvider;
    private static DateTime _lastSyncUtc = DateTime.MinValue;
    private static bool _isSyncing;

    public static event Action? PermissionsChanged;

    public static UserSession? CurrentUser { get; private set; }

    public static IReadOnlyCollection<string> EffectivePermissions => _effectivePermissions;

    public static void RegisterLiveSyncProvider(Func<int, SessionSyncState?>? provider)
    {
        _liveSyncProvider = provider;
        _lastSyncUtc = DateTime.MinValue;
    }

    public static void SetUser(UserSession session, IEnumerable<string>? permissions = null)
    {
        CurrentUser = session;
        _effectivePermissions = permissions == null
            ? new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            : new HashSet<string>(permissions, StringComparer.OrdinalIgnoreCase);
        _lastSyncUtc = DateTime.UtcNow;
    }

    public static void SetPermissions(IEnumerable<string> permissions)
    {
        _effectivePermissions = new HashSet<string>(permissions, StringComparer.OrdinalIgnoreCase);
        _lastSyncUtc = DateTime.UtcNow;
        PermissionsChanged?.Invoke();
    }

    public static void ForceSyncPermissions() => SyncPermissionsIfDue(force: true);

    public static void SyncPermissionsIfDue(bool force = false)
    {
        if (_isSyncing || _liveSyncProvider == null || CurrentUser == null) return;
        if (!force && (DateTime.UtcNow - _lastSyncUtc).TotalSeconds < 2) return;

        _isSyncing = true;
        try
        {
            var latest = _liveSyncProvider(CurrentUser.UserId);
            _lastSyncUtc = DateTime.UtcNow;

            if (latest == null || !latest.IsActive)
            {
                Clear();
                throw new UnauthorizedAccessException("Tài khoản đã bị khóa hoặc không còn hoạt động.");
            }

            bool roleChanged = latest.RoleId != CurrentUser.RoleId ||
                               !string.Equals(latest.RoleName, CurrentUser.RoleName, StringComparison.OrdinalIgnoreCase);
            bool permsChanged = !_effectivePermissions.SetEquals(latest.Permissions);

            if (roleChanged || permsChanged)
            {
                CurrentUser = new UserSession
                {
                    UserId = CurrentUser.UserId,
                    Username = CurrentUser.Username,
                    RoleId = latest.RoleId,
                    RoleName = latest.RoleName,
                    StaffId = CurrentUser.StaffId,
                    FullName = CurrentUser.FullName
                };
                _effectivePermissions = new HashSet<string>(latest.Permissions, StringComparer.OrdinalIgnoreCase);
                PermissionsChanged?.Invoke();
            }
        }
        finally
        {
            _isSyncing = false;
        }
    }

    public static void Clear()
    {
        CurrentUser = null;
        _effectivePermissions.Clear();
        _lastSyncUtc = DateTime.MinValue;
    }

    public static string NormalizedRole => AuthorizationService.NormalizeRoleName(CurrentUser?.RoleName);

    public static WorkspaceKind DefaultWorkspace => AuthorizationService.GetDefaultWorkspace(CurrentUser?.RoleName);

    public static bool IsAdmin => string.Equals(NormalizedRole, RoleNames.Admin, StringComparison.OrdinalIgnoreCase);

    public static bool IsStoreManager => string.Equals(NormalizedRole, RoleNames.Manager, StringComparison.OrdinalIgnoreCase);

    public static bool IsAccountant => string.Equals(NormalizedRole, RoleNames.Accountant, StringComparison.OrdinalIgnoreCase);

    public static bool IsWarehouseStaff => string.Equals(NormalizedRole, RoleNames.WarehouseStaff, StringComparison.OrdinalIgnoreCase);

    public static bool IsSalesStaff => string.Equals(NormalizedRole, RoleNames.SalesStaff, StringComparison.OrdinalIgnoreCase);

    public static bool IsCustomerService => string.Equals(NormalizedRole, RoleNames.CustomerService, StringComparison.OrdinalIgnoreCase);

    public static bool HasPermission(string moduleCode, string actionCode)
    {
        if (CurrentUser == null) return false;
        if (!AuthorizationService.IsValidModuleAndAction(moduleCode, actionCode)) return false;
        if (!IsAdmin && AuthorizationService.IsAdminRestrictedModule(moduleCode, actionCode))
            return false;

        string key = AuthorizationService.FormatKey(moduleCode, actionCode);
        return _effectivePermissions.Contains(key);
    }

    public static void RequirePermission(string moduleCode, string actionCode, string? customMessage = null)
        => AuthorizationService.EnsurePermission(moduleCode, actionCode, customMessage);

    public static bool CanManageCatalog =>
        HasPermission(ModuleCodes.Books, PermissionActions.Create) ||
        HasPermission(ModuleCodes.Books, PermissionActions.Update) ||
        HasPermission(ModuleCodes.Categories, PermissionActions.Create);

    public static bool CanManageStaffAndAccounts =>
        HasPermission(ModuleCodes.Accounts, PermissionActions.View) ||
        HasPermission(ModuleCodes.Staff, PermissionActions.View);

    public static bool CanManageSettings =>
        HasPermission(ModuleCodes.Settings, PermissionActions.Update) ||
        HasPermission(ModuleCodes.Settings, PermissionActions.View);
}

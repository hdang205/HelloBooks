using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.UI.Views;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class ManagerMainForm : Form, IRoleWorkspaceForm
{
    private RoleWorkspaceShellController? _shell;
    private readonly SystemSettingsModel? _initialSettings;

    public ManagerMainForm() : this(null)
    {
    }

    public ManagerMainForm(SystemSettingsModel? initialSettings)
    {
        _initialSettings = initialSettings;
        InitializeComponent();
    }

    public bool RestartToLogin => _shell?.RestartToLogin ?? false;

    private RoleWorkspaceShellController Shell => _shell ??= new RoleWorkspaceShellController(
        this,
        WorkspaceKind.Manager,
        "",
        "",
        _sidebar,
        _navFlow,
        _brandPanel,
        _lblBrand,
        _lblBrandSub,
        _btnLogout,
        _topHeader,
        _lblHeaderTitle,
        _lblUserInfo,
        _contentHost,
        _navToolTip);

    private void ConfigureNavigation()
    {
        Shell.RegisterNav(_btnNavDashboard, "Dashboard tổng hợp", ModuleCodes.ManagerDashboard, () => new ManagerDashboardView());
        Shell.RegisterNav(_btnNavBooks, "Quản lý sách", ModuleCodes.Books, () => new BooksView());
        Shell.RegisterNav(_btnNavCategories, "Danh mục sách", ModuleCodes.Categories, () => new CategoriesView());
        Shell.RegisterNav(_btnNavCustomers, "Khách hàng và tích điểm", ModuleCodes.Customers, () => new CustomersView());
        Shell.RegisterNav(_btnNavStaff, "Quản lý nhân viên", ModuleCodes.Staff, () => new StaffView());
        Shell.RegisterNav(_btnNavAccounts, "Quản lý tài khoản", ModuleCodes.Accounts, () => new AccountsView());
        Shell.RegisterActionNav(_btnNavPermissions, "Phân quyền hệ thống", ModuleCodes.Permissions, OpenPermissionsDialog);
        Shell.RegisterNav(_btnNavAuditLogs, "Nhật ký Audit Log", ModuleCodes.AuditLogs, () => new AuditLogsView());
        Shell.RegisterNav(_btnNavSettings, "Cài đặt hệ thống", ModuleCodes.Settings, () => new SettingsView());
    }

    private void OpenPermissionsDialog()
    {
        using var f = new PermissionConfigForm();
        f.ShowDialog(this);
    }

    private async void ManagerMainForm_Load(object? sender, EventArgs e)
    {
        if (RoleWorkspaceShellController.IsDesignTime(this)) return;
        await Shell.HandleLoadAsync(ConfigureNavigation, _initialSettings);
    }

    private void ManagerMainForm_Resize(object? sender, EventArgs e)
    {
        _shell?.HandleResize();
    }

    private void ManagerMainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _shell?.HandleFormClosed();
    }

    private void TopHeader_Paint(object? sender, PaintEventArgs e)
    {
        if (_shell != null) _shell.HandleTopHeaderPaint(e);
        else
        {
            using var pen = new Pen(Theme.AppTheme.BorderColor, 1);
            e.Graphics.DrawLine(pen, 0, _topHeader.Height - 1, _topHeader.Width, _topHeader.Height - 1);
        }
    }

    private void ContentPlaceholder_Paint(object? sender, PaintEventArgs e)
    {
        RoleWorkspaceShellController.PaintCardBorder(sender, e);
    }

    private void BtnToggleSidebar_Click(object? sender, EventArgs e)
    {
        _shell?.HandleToggleSidebar();
    }

    private void BtnLogout_Click(object? sender, EventArgs e)
    {
        _shell?.HandleLogout();
    }
}

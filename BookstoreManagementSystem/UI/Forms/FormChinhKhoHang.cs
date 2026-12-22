using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.UI.Views;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class WarehouseMainForm : Form, IRoleWorkspaceForm
{
    private RoleWorkspaceShellController? _shell;
    private readonly SystemSettingsModel? _initialSettings;

    public WarehouseMainForm() : this(null)
    {
    }

    public WarehouseMainForm(SystemSettingsModel? initialSettings)
    {
        _initialSettings = initialSettings;
        InitializeComponent();
    }

    public bool RestartToLogin => _shell?.RestartToLogin ?? false;

    private RoleWorkspaceShellController Shell => _shell ??= new RoleWorkspaceShellController(
        this,
        WorkspaceKind.Warehouse,
        "",
        "HỆ THỐNG QUẢN LÝ KHO SÁCH",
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
        Shell.RegisterNav(_btnNavDashboard, "Dashboard kho", ModuleCodes.WarehouseDashboard, () => new WarehouseDashboardView());
        Shell.RegisterNav(_btnNavBooks, "Quản lý sách", ModuleCodes.Books, () => new BooksView());
        Shell.RegisterNav(_btnNavImports, "Nhập sách", ModuleCodes.WarehouseImports, () => new WarehouseImportsView());
        Shell.RegisterNav(_btnNavExports, "Xuất sách kho", ModuleCodes.WarehouseExports, () => new WarehouseExportsView());
        Shell.RegisterNav(_btnNavAudits, "Kiểm kê kho", ModuleCodes.WarehouseAudits, () => new WarehouseAuditsView());
        Shell.RegisterNav(_btnNavStock, "Tồn kho", ModuleCodes.WarehouseDashboard, () => new WarehouseStockView());
        Shell.RegisterNav(_btnNavLowStock, "Sách sắp hết hàng", ModuleCodes.WarehouseDashboard, () => new WarehouseLowStockView());
        Shell.RegisterNav(_btnNavHistory, "Lịch sử nhập xuất", ModuleCodes.WarehouseHistory, () => new WarehouseHistoryView());
    }

    private async void WarehouseMainForm_Load(object? sender, EventArgs e)
    {
        if (RoleWorkspaceShellController.IsDesignTime(this)) return;
        await Shell.HandleLoadAsync(ConfigureNavigation, _initialSettings);
    }

    private void WarehouseMainForm_Resize(object? sender, EventArgs e)
    {
        _shell?.HandleResize();
    }

    private void WarehouseMainForm_FormClosed(object? sender, FormClosedEventArgs e)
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

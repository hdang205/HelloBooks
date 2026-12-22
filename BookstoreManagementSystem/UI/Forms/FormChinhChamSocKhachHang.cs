using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.UI.Views;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class CustomerServiceMainForm : Form, IRoleWorkspaceForm
{
    private RoleWorkspaceShellController? _shell;
    private readonly SystemSettingsModel? _initialSettings;

    public CustomerServiceMainForm() : this(null)
    {
    }

    public CustomerServiceMainForm(SystemSettingsModel? initialSettings)
    {
        _initialSettings = initialSettings;
        InitializeComponent();
    }

    public bool RestartToLogin => _shell?.RestartToLogin ?? false;

    private RoleWorkspaceShellController Shell => _shell ??= new RoleWorkspaceShellController(
        this,
        WorkspaceKind.CustomerService,
        "CHĂM SÓC KHÁCH HÀNG",
        "HỆ THỐNG CHĂM SÓC KHÁCH HÀNG",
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
        Shell.RegisterNav(_btnNavCustomers, "Quản lý khách hàng", ModuleCodes.Customers, () => new CustomersView());
        Shell.RegisterNav(_btnNavMembership, "Thẻ thành viên", ModuleCodes.Customers, () => new CustomerMembershipView());
        Shell.RegisterNav(_btnNavPurchaseHistory, "Lịch sử mua hàng", ModuleCodes.Orders, () => new CustomerPurchaseHistoryView());
        Shell.RegisterNav(_btnNavCustomerCare, "Chăm sóc khách hàng", ModuleCodes.CustomerCare, () => new CustomerCareView());
    }

    private async void CustomerServiceMainForm_Load(object? sender, EventArgs e)
    {
        if (RoleWorkspaceShellController.IsDesignTime(this)) return;
        await Shell.HandleLoadAsync(ConfigureNavigation, _initialSettings);
    }

    private void CustomerServiceMainForm_Resize(object? sender, EventArgs e)
    {
        _shell?.HandleResize();
    }

    private void CustomerServiceMainForm_FormClosed(object? sender, FormClosedEventArgs e)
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

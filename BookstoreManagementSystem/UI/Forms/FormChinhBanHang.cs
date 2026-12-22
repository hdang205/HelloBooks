using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.UI.Views;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class SalesMainForm : Form, IRoleWorkspaceForm
{
    private RoleWorkspaceShellController? _shell;
    private readonly SystemSettingsModel? _initialSettings;

    public SalesMainForm() : this(null)
    {
    }

    public SalesMainForm(SystemSettingsModel? initialSettings)
    {
        _initialSettings = initialSettings;
        InitializeComponent();
    }

    public bool RestartToLogin => _shell?.RestartToLogin ?? false;

    private RoleWorkspaceShellController Shell => _shell ??= new RoleWorkspaceShellController(
        this,
        WorkspaceKind.Sales,
        "",
        "HỆ THỐNG BÁN HÀNG POS",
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
        Shell.RegisterNav(_btnNavPos, "Bán sách (POS)", ModuleCodes.Pos, () => new SalesView());
        Shell.RegisterNav(_btnNavOrderHistory, "Lịch sử đơn hàng", ModuleCodes.Orders, () => new OrderHistoryView());
        Shell.RegisterNav(_btnNavBooks, "Tra cứu sách", ModuleCodes.Books, () => new BooksView());
    }

    private async void SalesMainForm_Load(object? sender, EventArgs e)
    {
        if (RoleWorkspaceShellController.IsDesignTime(this)) return;
        await Shell.HandleLoadAsync(ConfigureNavigation, _initialSettings);
    }

    private void SalesMainForm_Resize(object? sender, EventArgs e)
    {
        _shell?.HandleResize();
    }

    private void SalesMainForm_FormClosed(object? sender, FormClosedEventArgs e)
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

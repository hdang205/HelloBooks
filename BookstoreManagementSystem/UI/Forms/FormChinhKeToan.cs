using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.UI.Views;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class AccountantMainForm : Form, IRoleWorkspaceForm
{
    private RoleWorkspaceShellController? _shell;
    private readonly SystemSettingsModel? _initialSettings;

    public AccountantMainForm() : this(null)
    {
    }

    public AccountantMainForm(SystemSettingsModel? initialSettings)
    {
        _initialSettings = initialSettings;
        InitializeComponent();
    }

    public bool RestartToLogin => _shell?.RestartToLogin ?? false;

    private RoleWorkspaceShellController Shell => _shell ??= new RoleWorkspaceShellController(
        this,
        WorkspaceKind.Accounting,
        "",
        "HỆ THỐNG QUẢN LÝ KẾ TOÁN",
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
        Shell.RegisterNav(_btnNavAccDashboard, "Tổng quan kế toán", ModuleCodes.AccDashboard, () => new AccountingDashboardView());
        Shell.RegisterNav(_btnNavInvoices, "Hóa đơn bán hàng", ModuleCodes.AccInvoices, () => new AccountingInvoicesView());
        Shell.RegisterNav(_btnNavImports, "Phiếu nhập hàng", ModuleCodes.AccImports, () => new AccountingImportsView());
        Shell.RegisterNav(_btnNavReceipts, "Sổ thu tiền", ModuleCodes.AccReceipts, () => new CashReceiptsView());
        Shell.RegisterNav(_btnNavPayments, "Sổ chi tiền", ModuleCodes.AccPayments, () => new CashPaymentsView());
        Shell.RegisterNav(_btnNavCashbook, "Quản lý thu chi", ModuleCodes.AccCashbook, () => new CashbookView());
        Shell.RegisterNav(_btnNavDebts, "Quản lý công nợ", ModuleCodes.AccDebts, () => new DebtManagementView());
        Shell.RegisterNav(_btnNavReconciliation, "Đối soát thanh toán", ModuleCodes.AccReconciliation, () => new PaymentReconciliationView());
        Shell.RegisterNav(_btnNavRevenueReport, "Báo cáo doanh thu", ModuleCodes.AccReportRevenue, () => new AccountingReportView("REVENUE"));
        Shell.RegisterNav(_btnNavExpenseReport, "Báo cáo chi phí", ModuleCodes.AccReportExpense, () => new AccountingReportView("EXPENSE"));
        Shell.RegisterNav(_btnNavFinancialReport, "Báo cáo tài chính", ModuleCodes.AccReportFinancial, () => new AccountingReportView("FINANCIAL"));
    }

    private async void AccountantMainForm_Load(object? sender, EventArgs e)
    {
        if (RoleWorkspaceShellController.IsDesignTime(this)) return;
        await Shell.HandleLoadAsync(ConfigureNavigation, _initialSettings);
    }

    private void AccountantMainForm_Resize(object? sender, EventArgs e)
    {
        _shell?.HandleResize();
    }

    private void AccountantMainForm_FormClosed(object? sender, FormClosedEventArgs e)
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

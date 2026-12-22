#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class AccountantMainForm
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _sidebar = null!;
    private System.Windows.Forms.FlowLayoutPanel _navFlow = null!;
    private System.Windows.Forms.Button _btnNavAccDashboard = null!;
    private System.Windows.Forms.Button _btnNavInvoices = null!;
    private System.Windows.Forms.Button _btnNavImports = null!;
    private System.Windows.Forms.Button _btnNavReceipts = null!;
    private System.Windows.Forms.Button _btnNavPayments = null!;
    private System.Windows.Forms.Button _btnNavCashbook = null!;
    private System.Windows.Forms.Button _btnNavDebts = null!;
    private System.Windows.Forms.Button _btnNavReconciliation = null!;
    private System.Windows.Forms.Button _btnNavRevenueReport = null!;
    private System.Windows.Forms.Button _btnNavExpenseReport = null!;
    private System.Windows.Forms.Button _btnNavFinancialReport = null!;
    private System.Windows.Forms.Panel _brandPanel = null!;
    private System.Windows.Forms.Label _lblBrand = null!;
    private System.Windows.Forms.Label _lblBrandSub = null!;
    private System.Windows.Forms.Panel _logoutPanel = null!;
    private System.Windows.Forms.Button _btnLogout = null!;
    private System.Windows.Forms.Panel _topHeader = null!;
    private System.Windows.Forms.Button _btnToggleSidebar = null!;
    private System.Windows.Forms.Label _lblHeaderTitle = null!;
    private System.Windows.Forms.Label _lblUserInfo = null!;
    private System.Windows.Forms.Panel _contentHost = null!;
    private System.Windows.Forms.Panel _pnlContentPlaceholder = null!;
    private System.Windows.Forms.Label _lblPreviewTitle = null!;
    private System.Windows.Forms.Label _lblPreviewDesc = null!;
    private System.Windows.Forms.ToolTip _navToolTip = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AccountantMainForm));
        _sidebar = new Panel();
        _navFlow = new FlowLayoutPanel();
        _btnNavAccDashboard = new Button();
        _btnNavInvoices = new Button();
        _btnNavImports = new Button();
        _btnNavReceipts = new Button();
        _btnNavPayments = new Button();
        _btnNavCashbook = new Button();
        _btnNavDebts = new Button();
        _btnNavReconciliation = new Button();
        _btnNavRevenueReport = new Button();
        _btnNavExpenseReport = new Button();
        _btnNavFinancialReport = new Button();
        _brandPanel = new Panel();
        _lblBrandSub = new Label();
        _lblBrand = new Label();
        _logoutPanel = new Panel();
        _btnLogout = new Button();
        _topHeader = new Panel();
        _lblHeaderTitle = new Label();
        _lblUserInfo = new Label();
        _btnToggleSidebar = new Button();
        _contentHost = new Panel();
        _pnlContentPlaceholder = new Panel();
        _lblPreviewDesc = new Label();
        _lblPreviewTitle = new Label();
        _navToolTip = new ToolTip(components);
        _sidebar.SuspendLayout();
        _navFlow.SuspendLayout();
        _brandPanel.SuspendLayout();
        _logoutPanel.SuspendLayout();
        _topHeader.SuspendLayout();
        _contentHost.SuspendLayout();
        _pnlContentPlaceholder.SuspendLayout();
        SuspendLayout();
        // 
        // _sidebar
        // 
        _sidebar.BackColor = Color.FromArgb(250, 231, 239);
        _sidebar.Controls.Add(_navFlow);
        _sidebar.Controls.Add(_brandPanel);
        _sidebar.Controls.Add(_logoutPanel);
        _sidebar.Dock = DockStyle.Left;
        _sidebar.Location = new Point(0, 0);
        _sidebar.Name = "_sidebar";
        _sidebar.Size = new Size(234, 821);
        _sidebar.TabIndex = 2;
        // 
        // _navFlow
        // 
        _navFlow.AutoScroll = true;
        _navFlow.Controls.Add(_btnNavAccDashboard);
        _navFlow.Controls.Add(_btnNavInvoices);
        _navFlow.Controls.Add(_btnNavImports);
        _navFlow.Controls.Add(_btnNavReceipts);
        _navFlow.Controls.Add(_btnNavPayments);
        _navFlow.Controls.Add(_btnNavCashbook);
        _navFlow.Controls.Add(_btnNavDebts);
        _navFlow.Controls.Add(_btnNavReconciliation);
        _navFlow.Controls.Add(_btnNavRevenueReport);
        _navFlow.Controls.Add(_btnNavExpenseReport);
        _navFlow.Controls.Add(_btnNavFinancialReport);
        _navFlow.Dock = DockStyle.Fill;
        _navFlow.FlowDirection = FlowDirection.TopDown;
        _navFlow.Location = new Point(0, 76);
        _navFlow.Name = "_navFlow";
        _navFlow.Padding = new Padding(8, 6, 8, 6);
        _navFlow.Size = new Size(234, 693);
        _navFlow.TabIndex = 0;
        _navFlow.WrapContents = false;
        // 
        // _btnNavAccDashboard
        // 
        _btnNavAccDashboard.AutoEllipsis = true;
        _btnNavAccDashboard.BackColor = Color.FromArgb(239, 190, 208);
        _btnNavAccDashboard.Cursor = Cursors.Hand;
        _btnNavAccDashboard.FlatAppearance.BorderSize = 0;
        _btnNavAccDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavAccDashboard.FlatStyle = FlatStyle.Flat;
        _btnNavAccDashboard.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnNavAccDashboard.ForeColor = Color.White;
        _btnNavAccDashboard.Location = new Point(8, 6);
        _btnNavAccDashboard.Margin = new Padding(0, 0, 0, 3);
        _btnNavAccDashboard.Name = "_btnNavAccDashboard";
        _btnNavAccDashboard.Padding = new Padding(4, 0, 4, 0);
        _btnNavAccDashboard.Size = new Size(212, 35);
        _btnNavAccDashboard.TabIndex = 0;
        _btnNavAccDashboard.Tag = "Tổng quan kế toán";
        _btnNavAccDashboard.Text = "  Tổng quan kế toán";
        _btnNavAccDashboard.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavAccDashboard.UseMnemonic = false;
        _btnNavAccDashboard.UseVisualStyleBackColor = false;
        // 
        // _btnNavInvoices
        // 
        _btnNavInvoices.AutoEllipsis = true;
        _btnNavInvoices.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavInvoices.Cursor = Cursors.Hand;
        _btnNavInvoices.FlatAppearance.BorderSize = 0;
        _btnNavInvoices.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavInvoices.FlatStyle = FlatStyle.Flat;
        _btnNavInvoices.Font = new Font("Segoe UI", 9.5F);
        _btnNavInvoices.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavInvoices.Location = new Point(8, 44);
        _btnNavInvoices.Margin = new Padding(0, 0, 0, 3);
        _btnNavInvoices.Name = "_btnNavInvoices";
        _btnNavInvoices.Padding = new Padding(4, 0, 4, 0);
        _btnNavInvoices.Size = new Size(212, 35);
        _btnNavInvoices.TabIndex = 1;
        _btnNavInvoices.Tag = "Hóa đơn bán hàng";
        _btnNavInvoices.Text = "  Hóa đơn bán hàng";
        _btnNavInvoices.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavInvoices.UseMnemonic = false;
        _btnNavInvoices.UseVisualStyleBackColor = false;
        // 
        // _btnNavImports
        // 
        _btnNavImports.AutoEllipsis = true;
        _btnNavImports.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavImports.Cursor = Cursors.Hand;
        _btnNavImports.FlatAppearance.BorderSize = 0;
        _btnNavImports.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavImports.FlatStyle = FlatStyle.Flat;
        _btnNavImports.Font = new Font("Segoe UI", 9.5F);
        _btnNavImports.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavImports.Location = new Point(8, 82);
        _btnNavImports.Margin = new Padding(0, 0, 0, 3);
        _btnNavImports.Name = "_btnNavImports";
        _btnNavImports.Padding = new Padding(4, 0, 4, 0);
        _btnNavImports.Size = new Size(212, 35);
        _btnNavImports.TabIndex = 2;
        _btnNavImports.Tag = "Phiếu nhập hàng";
        _btnNavImports.Text = "  Phiếu nhập hàng";
        _btnNavImports.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavImports.UseMnemonic = false;
        _btnNavImports.UseVisualStyleBackColor = false;
        // 
        // _btnNavReceipts
        // 
        _btnNavReceipts.AutoEllipsis = true;
        _btnNavReceipts.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavReceipts.Cursor = Cursors.Hand;
        _btnNavReceipts.FlatAppearance.BorderSize = 0;
        _btnNavReceipts.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavReceipts.FlatStyle = FlatStyle.Flat;
        _btnNavReceipts.Font = new Font("Segoe UI", 9.5F);
        _btnNavReceipts.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavReceipts.Location = new Point(8, 120);
        _btnNavReceipts.Margin = new Padding(0, 0, 0, 3);
        _btnNavReceipts.Name = "_btnNavReceipts";
        _btnNavReceipts.Padding = new Padding(4, 0, 4, 0);
        _btnNavReceipts.Size = new Size(212, 35);
        _btnNavReceipts.TabIndex = 3;
        _btnNavReceipts.Tag = "Sổ thu tiền";
        _btnNavReceipts.Text = "  Sổ thu tiền";
        _btnNavReceipts.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavReceipts.UseMnemonic = false;
        _btnNavReceipts.UseVisualStyleBackColor = false;
        // 
        // _btnNavPayments
        // 
        _btnNavPayments.AutoEllipsis = true;
        _btnNavPayments.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavPayments.Cursor = Cursors.Hand;
        _btnNavPayments.FlatAppearance.BorderSize = 0;
        _btnNavPayments.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavPayments.FlatStyle = FlatStyle.Flat;
        _btnNavPayments.Font = new Font("Segoe UI", 9.5F);
        _btnNavPayments.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavPayments.Location = new Point(8, 158);
        _btnNavPayments.Margin = new Padding(0, 0, 0, 3);
        _btnNavPayments.Name = "_btnNavPayments";
        _btnNavPayments.Padding = new Padding(4, 0, 4, 0);
        _btnNavPayments.Size = new Size(212, 35);
        _btnNavPayments.TabIndex = 4;
        _btnNavPayments.Tag = "Sổ chi tiền";
        _btnNavPayments.Text = "  Sổ chi tiền";
        _btnNavPayments.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavPayments.UseMnemonic = false;
        _btnNavPayments.UseVisualStyleBackColor = false;
        // 
        // _btnNavCashbook
        // 
        _btnNavCashbook.AutoEllipsis = true;
        _btnNavCashbook.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavCashbook.Cursor = Cursors.Hand;
        _btnNavCashbook.FlatAppearance.BorderSize = 0;
        _btnNavCashbook.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavCashbook.FlatStyle = FlatStyle.Flat;
        _btnNavCashbook.Font = new Font("Segoe UI", 9.5F);
        _btnNavCashbook.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavCashbook.Location = new Point(8, 196);
        _btnNavCashbook.Margin = new Padding(0, 0, 0, 3);
        _btnNavCashbook.Name = "_btnNavCashbook";
        _btnNavCashbook.Padding = new Padding(4, 0, 4, 0);
        _btnNavCashbook.Size = new Size(212, 35);
        _btnNavCashbook.TabIndex = 5;
        _btnNavCashbook.Tag = "Quản lý thu chi";
        _btnNavCashbook.Text = "  Quản lý thu chi";
        _btnNavCashbook.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavCashbook.UseMnemonic = false;
        _btnNavCashbook.UseVisualStyleBackColor = false;
        // 
        // _btnNavDebts
        // 
        _btnNavDebts.AutoEllipsis = true;
        _btnNavDebts.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavDebts.Cursor = Cursors.Hand;
        _btnNavDebts.FlatAppearance.BorderSize = 0;
        _btnNavDebts.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavDebts.FlatStyle = FlatStyle.Flat;
        _btnNavDebts.Font = new Font("Segoe UI", 9.5F);
        _btnNavDebts.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavDebts.Location = new Point(8, 234);
        _btnNavDebts.Margin = new Padding(0, 0, 0, 3);
        _btnNavDebts.Name = "_btnNavDebts";
        _btnNavDebts.Padding = new Padding(4, 0, 4, 0);
        _btnNavDebts.Size = new Size(212, 35);
        _btnNavDebts.TabIndex = 6;
        _btnNavDebts.Tag = "Quản lý công nợ";
        _btnNavDebts.Text = "  Quản lý công nợ";
        _btnNavDebts.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavDebts.UseMnemonic = false;
        _btnNavDebts.UseVisualStyleBackColor = false;
        // 
        // _btnNavReconciliation
        // 
        _btnNavReconciliation.AutoEllipsis = true;
        _btnNavReconciliation.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavReconciliation.Cursor = Cursors.Hand;
        _btnNavReconciliation.FlatAppearance.BorderSize = 0;
        _btnNavReconciliation.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavReconciliation.FlatStyle = FlatStyle.Flat;
        _btnNavReconciliation.Font = new Font("Segoe UI", 9.5F);
        _btnNavReconciliation.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavReconciliation.Location = new Point(8, 272);
        _btnNavReconciliation.Margin = new Padding(0, 0, 0, 3);
        _btnNavReconciliation.Name = "_btnNavReconciliation";
        _btnNavReconciliation.Padding = new Padding(4, 0, 4, 0);
        _btnNavReconciliation.Size = new Size(212, 35);
        _btnNavReconciliation.TabIndex = 7;
        _btnNavReconciliation.Tag = "Đối soát thanh toán";
        _btnNavReconciliation.Text = "  Đối soát thanh toán";
        _btnNavReconciliation.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavReconciliation.UseMnemonic = false;
        _btnNavReconciliation.UseVisualStyleBackColor = false;
        // 
        // _btnNavRevenueReport
        // 
        _btnNavRevenueReport.AutoEllipsis = true;
        _btnNavRevenueReport.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavRevenueReport.Cursor = Cursors.Hand;
        _btnNavRevenueReport.FlatAppearance.BorderSize = 0;
        _btnNavRevenueReport.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavRevenueReport.FlatStyle = FlatStyle.Flat;
        _btnNavRevenueReport.Font = new Font("Segoe UI", 9.5F);
        _btnNavRevenueReport.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavRevenueReport.Location = new Point(8, 310);
        _btnNavRevenueReport.Margin = new Padding(0, 0, 0, 3);
        _btnNavRevenueReport.Name = "_btnNavRevenueReport";
        _btnNavRevenueReport.Padding = new Padding(4, 0, 4, 0);
        _btnNavRevenueReport.Size = new Size(212, 35);
        _btnNavRevenueReport.TabIndex = 8;
        _btnNavRevenueReport.Tag = "Báo cáo doanh thu";
        _btnNavRevenueReport.Text = "  Báo cáo doanh thu";
        _btnNavRevenueReport.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavRevenueReport.UseMnemonic = false;
        _btnNavRevenueReport.UseVisualStyleBackColor = false;
        // 
        // _btnNavExpenseReport
        // 
        _btnNavExpenseReport.AutoEllipsis = true;
        _btnNavExpenseReport.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavExpenseReport.Cursor = Cursors.Hand;
        _btnNavExpenseReport.FlatAppearance.BorderSize = 0;
        _btnNavExpenseReport.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavExpenseReport.FlatStyle = FlatStyle.Flat;
        _btnNavExpenseReport.Font = new Font("Segoe UI", 9.5F);
        _btnNavExpenseReport.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavExpenseReport.Location = new Point(8, 348);
        _btnNavExpenseReport.Margin = new Padding(0, 0, 0, 3);
        _btnNavExpenseReport.Name = "_btnNavExpenseReport";
        _btnNavExpenseReport.Padding = new Padding(4, 0, 4, 0);
        _btnNavExpenseReport.Size = new Size(212, 35);
        _btnNavExpenseReport.TabIndex = 9;
        _btnNavExpenseReport.Tag = "Báo cáo chi phí";
        _btnNavExpenseReport.Text = "  Báo cáo chi phí";
        _btnNavExpenseReport.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavExpenseReport.UseMnemonic = false;
        _btnNavExpenseReport.UseVisualStyleBackColor = false;
        // 
        // _btnNavFinancialReport
        // 
        _btnNavFinancialReport.AutoEllipsis = true;
        _btnNavFinancialReport.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavFinancialReport.Cursor = Cursors.Hand;
        _btnNavFinancialReport.FlatAppearance.BorderSize = 0;
        _btnNavFinancialReport.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavFinancialReport.FlatStyle = FlatStyle.Flat;
        _btnNavFinancialReport.Font = new Font("Segoe UI", 9.5F);
        _btnNavFinancialReport.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavFinancialReport.Location = new Point(8, 386);
        _btnNavFinancialReport.Margin = new Padding(0, 0, 0, 3);
        _btnNavFinancialReport.Name = "_btnNavFinancialReport";
        _btnNavFinancialReport.Padding = new Padding(4, 0, 4, 0);
        _btnNavFinancialReport.Size = new Size(212, 35);
        _btnNavFinancialReport.TabIndex = 10;
        _btnNavFinancialReport.Tag = "Báo cáo tài chính";
        _btnNavFinancialReport.Text = "  Báo cáo tài chính";
        _btnNavFinancialReport.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavFinancialReport.UseMnemonic = false;
        _btnNavFinancialReport.UseVisualStyleBackColor = false;
        // 
        // _brandPanel
        // 
        _brandPanel.BackColor = Color.FromArgb(250, 231, 239);
        _brandPanel.Controls.Add(_lblBrandSub);
        _brandPanel.Controls.Add(_lblBrand);
        _brandPanel.Dock = DockStyle.Top;
        _brandPanel.Location = new Point(0, 0);
        _brandPanel.Name = "_brandPanel";
        _brandPanel.Padding = new Padding(14, 14, 10, 6);
        _brandPanel.Size = new Size(234, 76);
        _brandPanel.TabIndex = 1;
        // 
        // _lblBrandSub
        // 
        _lblBrandSub.AutoEllipsis = true;
        _lblBrandSub.Dock = DockStyle.Top;
        _lblBrandSub.Font = new Font("Segoe UI", 8.5F);
        _lblBrandSub.ForeColor = Color.FromArgb(145, 128, 140);
        _lblBrandSub.Location = new Point(14, 40);
        _lblBrandSub.Name = "_lblBrandSub";
        _lblBrandSub.Size = new Size(210, 18);
        _lblBrandSub.TabIndex = 1;
        _lblBrandSub.Text = "KẾ TOÁN";
        _lblBrandSub.UseMnemonic = false;
        // 
        // _lblBrand
        // 
        _lblBrand.AutoEllipsis = true;
        _lblBrand.Dock = DockStyle.Top;
        _lblBrand.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _lblBrand.ForeColor = Color.FromArgb(73, 59, 70);
        _lblBrand.Location = new Point(14, 14);
        _lblBrand.Name = "_lblBrand";
        _lblBrand.Size = new Size(210, 26);
        _lblBrand.TabIndex = 0;
        _lblBrand.Text = "NHÀ SÁCH D&D";
        _lblBrand.UseMnemonic = false;
        // 
        // _logoutPanel
        // 
        _logoutPanel.BackColor = Color.FromArgb(250, 231, 239);
        _logoutPanel.Controls.Add(_btnLogout);
        _logoutPanel.Dock = DockStyle.Bottom;
        _logoutPanel.Location = new Point(0, 769);
        _logoutPanel.Name = "_logoutPanel";
        _logoutPanel.Padding = new Padding(10, 6, 10, 10);
        _logoutPanel.Size = new Size(234, 52);
        _logoutPanel.TabIndex = 2;
        // 
        // _btnLogout
        // 
        _btnLogout.BackColor = Color.FromArgb(255, 242, 247);
        _btnLogout.Cursor = Cursors.Hand;
        _btnLogout.Dock = DockStyle.Fill;
        _btnLogout.FlatAppearance.BorderSize = 0;
        _btnLogout.FlatStyle = FlatStyle.Flat;
        _btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnLogout.ForeColor = Color.FromArgb(73, 59, 70);
        _btnLogout.Location = new Point(10, 6);
        _btnLogout.Name = "_btnLogout";
        _btnLogout.Size = new Size(214, 36);
        _btnLogout.TabIndex = 0;
        _btnLogout.Text = "Đăng xuất";
        _navToolTip.SetToolTip(_btnLogout, "Đăng xuất");
        _btnLogout.UseMnemonic = false;
        _btnLogout.UseVisualStyleBackColor = false;
        _btnLogout.Click += BtnLogout_Click;
        // 
        // _topHeader
        // 
        _topHeader.BackColor = Color.White;
        _topHeader.Controls.Add(_lblHeaderTitle);
        _topHeader.Controls.Add(_lblUserInfo);
        _topHeader.Controls.Add(_btnToggleSidebar);
        _topHeader.Dock = DockStyle.Top;
        _topHeader.Location = new Point(234, 0);
        _topHeader.Name = "_topHeader";
        _topHeader.Padding = new Padding(12, 0, 16, 0);
        _topHeader.Size = new Size(1170, 52);
        _topHeader.TabIndex = 1;
        _topHeader.Paint += TopHeader_Paint;
        // 
        // _lblHeaderTitle
        // 
        _lblHeaderTitle.AutoEllipsis = true;
        _lblHeaderTitle.Dock = DockStyle.Fill;
        _lblHeaderTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        _lblHeaderTitle.ForeColor = Color.FromArgb(73, 59, 70);
        _lblHeaderTitle.Location = new Point(50, 0);
        _lblHeaderTitle.Name = "_lblHeaderTitle";
        _lblHeaderTitle.Padding = new Padding(8, 0, 8, 0);
        _lblHeaderTitle.Size = new Size(844, 52);
        _lblHeaderTitle.TabIndex = 0;
        _lblHeaderTitle.Text = "Tổng quan kế toán";
        _lblHeaderTitle.TextAlign = ContentAlignment.MiddleLeft;
        _lblHeaderTitle.UseMnemonic = false;
        // 
        // _lblUserInfo
        // 
        _lblUserInfo.AutoEllipsis = true;
        _lblUserInfo.Dock = DockStyle.Right;
        _lblUserInfo.Font = new Font("Segoe UI", 9.5F);
        _lblUserInfo.ForeColor = Color.FromArgb(145, 128, 140);
        _lblUserInfo.Location = new Point(894, 0);
        _lblUserInfo.Name = "_lblUserInfo";
        _lblUserInfo.Size = new Size(260, 52);
        _lblUserInfo.TabIndex = 1;
        _lblUserInfo.Text = "Nhân viên · Kế toán";
        _lblUserInfo.TextAlign = ContentAlignment.MiddleRight;
        _lblUserInfo.UseMnemonic = false;
        // 
        // _btnToggleSidebar
        // 
        _btnToggleSidebar.BackColor = Color.White;
        _btnToggleSidebar.Cursor = Cursors.Hand;
        _btnToggleSidebar.Dock = DockStyle.Left;
        _btnToggleSidebar.FlatAppearance.BorderSize = 0;
        _btnToggleSidebar.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 242, 247);
        _btnToggleSidebar.FlatStyle = FlatStyle.Flat;
        _btnToggleSidebar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _btnToggleSidebar.ForeColor = Color.FromArgb(73, 59, 70);
        _btnToggleSidebar.Location = new Point(12, 0);
        _btnToggleSidebar.Name = "_btnToggleSidebar";
        _btnToggleSidebar.Size = new Size(38, 52);
        _btnToggleSidebar.TabIndex = 2;
        _btnToggleSidebar.Text = "☰";
        _navToolTip.SetToolTip(_btnToggleSidebar, "Thu gọn / Mở rộng menu bên trái");
        _btnToggleSidebar.UseMnemonic = false;
        _btnToggleSidebar.UseVisualStyleBackColor = false;
        _btnToggleSidebar.Click += BtnToggleSidebar_Click;
        // 
        // _contentHost
        // 
        _contentHost.BackColor = Color.FromArgb(255, 247, 250);
        _contentHost.Controls.Add(_pnlContentPlaceholder);
        _contentHost.Dock = DockStyle.Fill;
        _contentHost.Location = new Point(234, 52);
        _contentHost.Name = "_contentHost";
        _contentHost.Padding = new Padding(14);
        _contentHost.Size = new Size(1170, 769);
        _contentHost.TabIndex = 0;
        // 
        // _pnlContentPlaceholder
        // 
        _pnlContentPlaceholder.BackColor = Color.White;
        _pnlContentPlaceholder.Controls.Add(_lblPreviewDesc);
        _pnlContentPlaceholder.Controls.Add(_lblPreviewTitle);
        _pnlContentPlaceholder.Dock = DockStyle.Fill;
        _pnlContentPlaceholder.Location = new Point(14, 14);
        _pnlContentPlaceholder.Name = "_pnlContentPlaceholder";
        _pnlContentPlaceholder.Padding = new Padding(24);
        _pnlContentPlaceholder.Size = new Size(1142, 741);
        _pnlContentPlaceholder.TabIndex = 0;
        _pnlContentPlaceholder.Paint += ContentPlaceholder_Paint;
        // 
        // _lblPreviewDesc
        // 
        _lblPreviewDesc.Dock = DockStyle.Top;
        _lblPreviewDesc.Font = new Font("Segoe UI", 9.5F);
        _lblPreviewDesc.ForeColor = Color.FromArgb(145, 128, 140);
        _lblPreviewDesc.Location = new Point(24, 58);
        _lblPreviewDesc.Name = "_lblPreviewDesc";
        _lblPreviewDesc.Size = new Size(1094, 60);
        _lblPreviewDesc.TabIndex = 1;
        _lblPreviewDesc.Text = resources.GetString("_lblPreviewDesc.Text");
        _lblPreviewDesc.UseMnemonic = false;
        // 
        // _lblPreviewTitle
        // 
        _lblPreviewTitle.Dock = DockStyle.Top;
        _lblPreviewTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _lblPreviewTitle.ForeColor = Color.FromArgb(73, 59, 70);
        _lblPreviewTitle.Location = new Point(24, 24);
        _lblPreviewTitle.Name = "_lblPreviewTitle";
        _lblPreviewTitle.Size = new Size(1094, 34);
        _lblPreviewTitle.TabIndex = 0;
        _lblPreviewTitle.Text = "Khu vực nội dung phân hệ Kế toán";
        _lblPreviewTitle.UseMnemonic = false;
        // 
        // AccountantMainForm
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        ClientSize = new Size(1404, 821);
        Controls.Add(_contentHost);
        Controls.Add(_topHeader);
        Controls.Add(_sidebar);
        MinimumSize = new Size(920, 620);
        Name = "AccountantMainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "HỆ THỐNG QUẢN LÝ KẾ TOÁN";
        WindowState = FormWindowState.Maximized;
        FormClosed += AccountantMainForm_FormClosed;
        Load += AccountantMainForm_Load;
        Resize += AccountantMainForm_Resize;
        _sidebar.ResumeLayout(false);
        _navFlow.ResumeLayout(false);
        _brandPanel.ResumeLayout(false);
        _logoutPanel.ResumeLayout(false);
        _topHeader.ResumeLayout(false);
        _contentHost.ResumeLayout(false);
        _pnlContentPlaceholder.ResumeLayout(false);
        ResumeLayout(false);
    }
}

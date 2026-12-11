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
        this.components = new System.ComponentModel.Container();
        this._sidebar = new System.Windows.Forms.Panel();
        this._navFlow = new System.Windows.Forms.FlowLayoutPanel();
        this._btnNavAccDashboard = new System.Windows.Forms.Button();
        this._btnNavInvoices = new System.Windows.Forms.Button();
        this._btnNavImports = new System.Windows.Forms.Button();
        this._btnNavReceipts = new System.Windows.Forms.Button();
        this._btnNavPayments = new System.Windows.Forms.Button();
        this._btnNavCashbook = new System.Windows.Forms.Button();
        this._btnNavDebts = new System.Windows.Forms.Button();
        this._btnNavReconciliation = new System.Windows.Forms.Button();
        this._btnNavRevenueReport = new System.Windows.Forms.Button();
        this._btnNavExpenseReport = new System.Windows.Forms.Button();
        this._btnNavFinancialReport = new System.Windows.Forms.Button();
        this._brandPanel = new System.Windows.Forms.Panel();
        this._lblBrand = new System.Windows.Forms.Label();
        this._lblBrandSub = new System.Windows.Forms.Label();
        this._logoutPanel = new System.Windows.Forms.Panel();
        this._btnLogout = new System.Windows.Forms.Button();
        this._topHeader = new System.Windows.Forms.Panel();
        this._btnToggleSidebar = new System.Windows.Forms.Button();
        this._lblHeaderTitle = new System.Windows.Forms.Label();
        this._lblUserInfo = new System.Windows.Forms.Label();
        this._contentHost = new System.Windows.Forms.Panel();
        this._pnlContentPlaceholder = new System.Windows.Forms.Panel();
        this._lblPreviewTitle = new System.Windows.Forms.Label();
        this._lblPreviewDesc = new System.Windows.Forms.Label();
        this._navToolTip = new System.Windows.Forms.ToolTip(this.components);

        this._sidebar.SuspendLayout();
        this._navFlow.SuspendLayout();
        this._brandPanel.SuspendLayout();
        this._logoutPanel.SuspendLayout();
        this._topHeader.SuspendLayout();
        this._contentHost.SuspendLayout();
        this._pnlContentPlaceholder.SuspendLayout();
        this.SuspendLayout();

        // 
        // _lblBrand
        // 
        this._lblBrand.AutoEllipsis = true;
        this._lblBrand.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblBrand.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this._lblBrand.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblBrand.Location = new System.Drawing.Point(14, 14);
        this._lblBrand.Name = "_lblBrand";
        this._lblBrand.Size = new System.Drawing.Size(210, 26);
        this._lblBrand.TabIndex = 0;
        this._lblBrand.Text = "NHÀ SÁCH D&D";
        this._lblBrand.UseMnemonic = false;

        // 
        // _lblBrandSub
        // 
        this._lblBrandSub.AutoEllipsis = true;
        this._lblBrandSub.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this._lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblBrandSub.Location = new System.Drawing.Point(14, 40);
        this._lblBrandSub.Name = "_lblBrandSub";
        this._lblBrandSub.Size = new System.Drawing.Size(210, 18);
        this._lblBrandSub.TabIndex = 1;
        this._lblBrandSub.Text = "KẾ TOÁN";
        this._lblBrandSub.UseMnemonic = false;

        // 
        // _brandPanel
        // 
        this._brandPanel.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._brandPanel.Controls.Add(this._lblBrandSub);
        this._brandPanel.Controls.Add(this._lblBrand);
        this._brandPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this._brandPanel.Location = new System.Drawing.Point(0, 0);
        this._brandPanel.Name = "_brandPanel";
        this._brandPanel.Padding = new System.Windows.Forms.Padding(14, 14, 10, 6);
        this._brandPanel.Size = new System.Drawing.Size(234, 76);
        this._brandPanel.TabIndex = 1;

        // 
        // _btnNavAccDashboard
        // 
        this._btnNavAccDashboard.AutoEllipsis = true;
        this._btnNavAccDashboard.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnNavAccDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavAccDashboard.FlatAppearance.BorderSize = 0;
        this._btnNavAccDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavAccDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavAccDashboard.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnNavAccDashboard.ForeColor = System.Drawing.Color.White;
        this._btnNavAccDashboard.Location = new System.Drawing.Point(8, 6);
        this._btnNavAccDashboard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavAccDashboard.Name = "_btnNavAccDashboard";
        this._btnNavAccDashboard.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavAccDashboard.Size = new System.Drawing.Size(212, 35);
        this._btnNavAccDashboard.TabIndex = 0;
        this._btnNavAccDashboard.Tag = "Tổng quan kế toán";
        this._btnNavAccDashboard.Text = "  Tổng quan kế toán";
        this._btnNavAccDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavAccDashboard.UseMnemonic = false;
        this._btnNavAccDashboard.UseVisualStyleBackColor = false;

        // 
        // _btnNavInvoices
        // 
        this._btnNavInvoices.AutoEllipsis = true;
        this._btnNavInvoices.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavInvoices.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavInvoices.FlatAppearance.BorderSize = 0;
        this._btnNavInvoices.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavInvoices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavInvoices.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavInvoices.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavInvoices.Location = new System.Drawing.Point(8, 44);
        this._btnNavInvoices.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavInvoices.Name = "_btnNavInvoices";
        this._btnNavInvoices.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavInvoices.Size = new System.Drawing.Size(212, 35);
        this._btnNavInvoices.TabIndex = 1;
        this._btnNavInvoices.Tag = "Hóa đơn bán hàng";
        this._btnNavInvoices.Text = "  Hóa đơn bán hàng";
        this._btnNavInvoices.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavInvoices.UseMnemonic = false;
        this._btnNavInvoices.UseVisualStyleBackColor = false;

        // 
        // _btnNavImports
        // 
        this._btnNavImports.AutoEllipsis = true;
        this._btnNavImports.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavImports.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavImports.FlatAppearance.BorderSize = 0;
        this._btnNavImports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavImports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavImports.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavImports.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavImports.Location = new System.Drawing.Point(8, 82);
        this._btnNavImports.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavImports.Name = "_btnNavImports";
        this._btnNavImports.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavImports.Size = new System.Drawing.Size(212, 35);
        this._btnNavImports.TabIndex = 2;
        this._btnNavImports.Tag = "Phiếu nhập hàng";
        this._btnNavImports.Text = "  Phiếu nhập hàng";
        this._btnNavImports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavImports.UseMnemonic = false;
        this._btnNavImports.UseVisualStyleBackColor = false;

        // 
        // _btnNavReceipts
        // 
        this._btnNavReceipts.AutoEllipsis = true;
        this._btnNavReceipts.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavReceipts.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavReceipts.FlatAppearance.BorderSize = 0;
        this._btnNavReceipts.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavReceipts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavReceipts.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavReceipts.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavReceipts.Location = new System.Drawing.Point(8, 120);
        this._btnNavReceipts.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavReceipts.Name = "_btnNavReceipts";
        this._btnNavReceipts.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavReceipts.Size = new System.Drawing.Size(212, 35);
        this._btnNavReceipts.TabIndex = 3;
        this._btnNavReceipts.Tag = "Sổ thu tiền";
        this._btnNavReceipts.Text = "  Sổ thu tiền";
        this._btnNavReceipts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavReceipts.UseMnemonic = false;
        this._btnNavReceipts.UseVisualStyleBackColor = false;

        // 
        // _btnNavPayments
        // 
        this._btnNavPayments.AutoEllipsis = true;
        this._btnNavPayments.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavPayments.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavPayments.FlatAppearance.BorderSize = 0;
        this._btnNavPayments.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavPayments.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavPayments.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavPayments.Location = new System.Drawing.Point(8, 158);
        this._btnNavPayments.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavPayments.Name = "_btnNavPayments";
        this._btnNavPayments.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavPayments.Size = new System.Drawing.Size(212, 35);
        this._btnNavPayments.TabIndex = 4;
        this._btnNavPayments.Tag = "Sổ chi tiền";
        this._btnNavPayments.Text = "  Sổ chi tiền";
        this._btnNavPayments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavPayments.UseMnemonic = false;
        this._btnNavPayments.UseVisualStyleBackColor = false;

        // 
        // _btnNavCashbook
        // 
        this._btnNavCashbook.AutoEllipsis = true;
        this._btnNavCashbook.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavCashbook.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavCashbook.FlatAppearance.BorderSize = 0;
        this._btnNavCashbook.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavCashbook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavCashbook.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavCashbook.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavCashbook.Location = new System.Drawing.Point(8, 196);
        this._btnNavCashbook.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavCashbook.Name = "_btnNavCashbook";
        this._btnNavCashbook.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavCashbook.Size = new System.Drawing.Size(212, 35);
        this._btnNavCashbook.TabIndex = 5;
        this._btnNavCashbook.Tag = "Quản lý thu chi";
        this._btnNavCashbook.Text = "  Quản lý thu chi";
        this._btnNavCashbook.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavCashbook.UseMnemonic = false;
        this._btnNavCashbook.UseVisualStyleBackColor = false;

        // 
        // _btnNavDebts
        // 
        this._btnNavDebts.AutoEllipsis = true;
        this._btnNavDebts.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavDebts.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavDebts.FlatAppearance.BorderSize = 0;
        this._btnNavDebts.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavDebts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavDebts.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavDebts.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavDebts.Location = new System.Drawing.Point(8, 234);
        this._btnNavDebts.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavDebts.Name = "_btnNavDebts";
        this._btnNavDebts.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavDebts.Size = new System.Drawing.Size(212, 35);
        this._btnNavDebts.TabIndex = 6;
        this._btnNavDebts.Tag = "Quản lý công nợ";
        this._btnNavDebts.Text = "  Quản lý công nợ";
        this._btnNavDebts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavDebts.UseMnemonic = false;
        this._btnNavDebts.UseVisualStyleBackColor = false;

        // 
        // _btnNavReconciliation
        // 
        this._btnNavReconciliation.AutoEllipsis = true;
        this._btnNavReconciliation.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavReconciliation.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavReconciliation.FlatAppearance.BorderSize = 0;
        this._btnNavReconciliation.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavReconciliation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavReconciliation.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavReconciliation.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavReconciliation.Location = new System.Drawing.Point(8, 272);
        this._btnNavReconciliation.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavReconciliation.Name = "_btnNavReconciliation";
        this._btnNavReconciliation.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavReconciliation.Size = new System.Drawing.Size(212, 35);
        this._btnNavReconciliation.TabIndex = 7;
        this._btnNavReconciliation.Tag = "Đối soát thanh toán";
        this._btnNavReconciliation.Text = "  Đối soát thanh toán";
        this._btnNavReconciliation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavReconciliation.UseMnemonic = false;
        this._btnNavReconciliation.UseVisualStyleBackColor = false;

        // 
        // _btnNavRevenueReport
        // 
        this._btnNavRevenueReport.AutoEllipsis = true;
        this._btnNavRevenueReport.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavRevenueReport.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavRevenueReport.FlatAppearance.BorderSize = 0;
        this._btnNavRevenueReport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavRevenueReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavRevenueReport.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavRevenueReport.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavRevenueReport.Location = new System.Drawing.Point(8, 310);
        this._btnNavRevenueReport.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavRevenueReport.Name = "_btnNavRevenueReport";
        this._btnNavRevenueReport.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavRevenueReport.Size = new System.Drawing.Size(212, 35);
        this._btnNavRevenueReport.TabIndex = 8;
        this._btnNavRevenueReport.Tag = "Báo cáo doanh thu";
        this._btnNavRevenueReport.Text = "  Báo cáo doanh thu";
        this._btnNavRevenueReport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavRevenueReport.UseMnemonic = false;
        this._btnNavRevenueReport.UseVisualStyleBackColor = false;

        // 
        // _btnNavExpenseReport
        // 
        this._btnNavExpenseReport.AutoEllipsis = true;
        this._btnNavExpenseReport.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavExpenseReport.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavExpenseReport.FlatAppearance.BorderSize = 0;
        this._btnNavExpenseReport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavExpenseReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavExpenseReport.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavExpenseReport.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavExpenseReport.Location = new System.Drawing.Point(8, 348);
        this._btnNavExpenseReport.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavExpenseReport.Name = "_btnNavExpenseReport";
        this._btnNavExpenseReport.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavExpenseReport.Size = new System.Drawing.Size(212, 35);
        this._btnNavExpenseReport.TabIndex = 9;
        this._btnNavExpenseReport.Tag = "Báo cáo chi phí";
        this._btnNavExpenseReport.Text = "  Báo cáo chi phí";
        this._btnNavExpenseReport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavExpenseReport.UseMnemonic = false;
        this._btnNavExpenseReport.UseVisualStyleBackColor = false;

        // 
        // _btnNavFinancialReport
        // 
        this._btnNavFinancialReport.AutoEllipsis = true;
        this._btnNavFinancialReport.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavFinancialReport.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavFinancialReport.FlatAppearance.BorderSize = 0;
        this._btnNavFinancialReport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavFinancialReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavFinancialReport.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavFinancialReport.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavFinancialReport.Location = new System.Drawing.Point(8, 386);
        this._btnNavFinancialReport.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavFinancialReport.Name = "_btnNavFinancialReport";
        this._btnNavFinancialReport.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavFinancialReport.Size = new System.Drawing.Size(212, 35);
        this._btnNavFinancialReport.TabIndex = 10;
        this._btnNavFinancialReport.Tag = "Báo cáo tài chính";
        this._btnNavFinancialReport.Text = "  Báo cáo tài chính";
        this._btnNavFinancialReport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavFinancialReport.UseMnemonic = false;
        this._btnNavFinancialReport.UseVisualStyleBackColor = false;

        // 
        // _navFlow
        // 
        this._navFlow.AutoScroll = true;
        this._navFlow.Controls.Add(this._btnNavAccDashboard);
        this._navFlow.Controls.Add(this._btnNavInvoices);
        this._navFlow.Controls.Add(this._btnNavImports);
        this._navFlow.Controls.Add(this._btnNavReceipts);
        this._navFlow.Controls.Add(this._btnNavPayments);
        this._navFlow.Controls.Add(this._btnNavCashbook);
        this._navFlow.Controls.Add(this._btnNavDebts);
        this._navFlow.Controls.Add(this._btnNavReconciliation);
        this._navFlow.Controls.Add(this._btnNavRevenueReport);
        this._navFlow.Controls.Add(this._btnNavExpenseReport);
        this._navFlow.Controls.Add(this._btnNavFinancialReport);
        this._navFlow.Dock = System.Windows.Forms.DockStyle.Fill;
        this._navFlow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this._navFlow.Location = new System.Drawing.Point(0, 76);
        this._navFlow.Name = "_navFlow";
        this._navFlow.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
        this._navFlow.Size = new System.Drawing.Size(234, 693);
        this._navFlow.TabIndex = 0;
        this._navFlow.WrapContents = false;

        // 
        // _btnLogout
        // 
        this._btnLogout.BackColor = System.Drawing.Color.FromArgb(255, 242, 247);
        this._btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnLogout.Dock = System.Windows.Forms.DockStyle.Fill;
        this._btnLogout.FlatAppearance.BorderSize = 0;
        this._btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnLogout.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnLogout.Location = new System.Drawing.Point(10, 6);
        this._btnLogout.Name = "_btnLogout";
        this._btnLogout.Size = new System.Drawing.Size(214, 36);
        this._btnLogout.TabIndex = 0;
        this._btnLogout.Text = "Đăng xuất";
        this._navToolTip.SetToolTip(this._btnLogout, "Đăng xuất");
        this._btnLogout.UseMnemonic = false;
        this._btnLogout.UseVisualStyleBackColor = false;
        this._btnLogout.Click += new System.EventHandler(this.BtnLogout_Click);

        // 
        // _logoutPanel
        // 
        this._logoutPanel.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._logoutPanel.Controls.Add(this._btnLogout);
        this._logoutPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._logoutPanel.Location = new System.Drawing.Point(0, 769);
        this._logoutPanel.Name = "_logoutPanel";
        this._logoutPanel.Padding = new System.Windows.Forms.Padding(10, 6, 10, 10);
        this._logoutPanel.Size = new System.Drawing.Size(234, 52);
        this._logoutPanel.TabIndex = 2;

        // 
        // _sidebar
        // 
        this._sidebar.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._sidebar.Controls.Add(this._navFlow);
        this._sidebar.Controls.Add(this._brandPanel);
        this._sidebar.Controls.Add(this._logoutPanel);
        this._sidebar.Dock = System.Windows.Forms.DockStyle.Left;
        this._sidebar.Location = new System.Drawing.Point(0, 0);
        this._sidebar.Name = "_sidebar";
        this._sidebar.Size = new System.Drawing.Size(234, 821);
        this._sidebar.TabIndex = 2;

        // 
        // _btnToggleSidebar
        // 
        this._btnToggleSidebar.BackColor = System.Drawing.Color.White;
        this._btnToggleSidebar.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnToggleSidebar.Dock = System.Windows.Forms.DockStyle.Left;
        this._btnToggleSidebar.FlatAppearance.BorderSize = 0;
        this._btnToggleSidebar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 242, 247);
        this._btnToggleSidebar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnToggleSidebar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this._btnToggleSidebar.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnToggleSidebar.Location = new System.Drawing.Point(12, 0);
        this._btnToggleSidebar.Name = "_btnToggleSidebar";
        this._btnToggleSidebar.Size = new System.Drawing.Size(38, 52);
        this._btnToggleSidebar.TabIndex = 2;
        this._btnToggleSidebar.Text = "☰";
        this._navToolTip.SetToolTip(this._btnToggleSidebar, "Thu gọn / Mở rộng menu bên trái");
        this._btnToggleSidebar.UseMnemonic = false;
        this._btnToggleSidebar.UseVisualStyleBackColor = false;
        this._btnToggleSidebar.Click += new System.EventHandler(this.BtnToggleSidebar_Click);

        // 
        // _lblHeaderTitle
        // 
        this._lblHeaderTitle.AutoEllipsis = true;
        this._lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this._lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblHeaderTitle.Location = new System.Drawing.Point(50, 0);
        this._lblHeaderTitle.Name = "_lblHeaderTitle";
        this._lblHeaderTitle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
        this._lblHeaderTitle.Size = new System.Drawing.Size(844, 52);
        this._lblHeaderTitle.TabIndex = 0;
        this._lblHeaderTitle.Text = "Tổng quan kế toán";
        this._lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblHeaderTitle.UseMnemonic = false;

        // 
        // _lblUserInfo
        // 
        this._lblUserInfo.AutoEllipsis = true;
        this._lblUserInfo.Dock = System.Windows.Forms.DockStyle.Right;
        this._lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblUserInfo.Location = new System.Drawing.Point(894, 0);
        this._lblUserInfo.Name = "_lblUserInfo";
        this._lblUserInfo.Size = new System.Drawing.Size(260, 52);
        this._lblUserInfo.TabIndex = 1;
        this._lblUserInfo.Text = "Nhân viên · Kế toán";
        this._lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this._lblUserInfo.UseMnemonic = false;

        // 
        // _topHeader
        // 
        this._topHeader.BackColor = System.Drawing.Color.White;
        this._topHeader.Controls.Add(this._lblHeaderTitle);
        this._topHeader.Controls.Add(this._lblUserInfo);
        this._topHeader.Controls.Add(this._btnToggleSidebar);
        this._topHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this._topHeader.Location = new System.Drawing.Point(234, 0);
        this._topHeader.Name = "_topHeader";
        this._topHeader.Padding = new System.Windows.Forms.Padding(12, 0, 16, 0);
        this._topHeader.Size = new System.Drawing.Size(1170, 52);
        this._topHeader.TabIndex = 1;
        this._topHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.TopHeader_Paint);

        // 
        // _lblPreviewTitle
        // 
        this._lblPreviewTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblPreviewTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this._lblPreviewTitle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblPreviewTitle.Location = new System.Drawing.Point(24, 24);
        this._lblPreviewTitle.Name = "_lblPreviewTitle";
        this._lblPreviewTitle.Size = new System.Drawing.Size(1094, 34);
        this._lblPreviewTitle.TabIndex = 0;
        this._lblPreviewTitle.Text = "Khu vực nội dung phân hệ Kế toán";
        this._lblPreviewTitle.UseMnemonic = false;

        // 
        // _lblPreviewDesc
        // 
        this._lblPreviewDesc.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblPreviewDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._lblPreviewDesc.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblPreviewDesc.Location = new System.Drawing.Point(24, 58);
        this._lblPreviewDesc.Name = "_lblPreviewDesc";
        this._lblPreviewDesc.Size = new System.Drawing.Size(1094, 60);
        this._lblPreviewDesc.TabIndex = 1;
        this._lblPreviewDesc.Text = "Khi chạy ứng dụng, các màn hình UserControl kế toán (Tổng quan, Hóa đơn bán hàng, Phiếu nhập hàng, Sổ thu/chi, Thu chi, Công nợ, Đối soát và Báo cáo doanh thu/chi phí/tài chính) sẽ tự động nạp vào Panel _contentHost theo phân quyền.";
        this._lblPreviewDesc.UseMnemonic = false;

        // 
        // _pnlContentPlaceholder
        // 
        this._pnlContentPlaceholder.BackColor = System.Drawing.Color.White;
        this._pnlContentPlaceholder.Controls.Add(this._lblPreviewDesc);
        this._pnlContentPlaceholder.Controls.Add(this._lblPreviewTitle);
        this._pnlContentPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
        this._pnlContentPlaceholder.Location = new System.Drawing.Point(14, 14);
        this._pnlContentPlaceholder.Name = "_pnlContentPlaceholder";
        this._pnlContentPlaceholder.Padding = new System.Windows.Forms.Padding(24);
        this._pnlContentPlaceholder.Size = new System.Drawing.Size(1142, 741);
        this._pnlContentPlaceholder.TabIndex = 0;
        this._pnlContentPlaceholder.Paint += new System.Windows.Forms.PaintEventHandler(this.ContentPlaceholder_Paint);

        // 
        // _contentHost
        // 
        this._contentHost.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this._contentHost.Controls.Add(this._pnlContentPlaceholder);
        this._contentHost.Dock = System.Windows.Forms.DockStyle.Fill;
        this._contentHost.Location = new System.Drawing.Point(234, 52);
        this._contentHost.Name = "_contentHost";
        this._contentHost.Padding = new System.Windows.Forms.Padding(14);
        this._contentHost.Size = new System.Drawing.Size(1170, 769);
        this._contentHost.TabIndex = 0;

        // 
        // AccountantMainForm
        // 
        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.ClientSize = new System.Drawing.Size(1404, 821);
        this.Controls.Add(this._contentHost);
        this.Controls.Add(this._topHeader);
        this.Controls.Add(this._sidebar);
        this.MinimumSize = new System.Drawing.Size(920, 620);
        this.Name = "AccountantMainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "HỆ THỐNG QUẢN LÝ KẾ TOÁN";
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AccountantMainForm_FormClosed);
        this.Load += new System.EventHandler(this.AccountantMainForm_Load);
        this.Resize += new System.EventHandler(this.AccountantMainForm_Resize);

        this._sidebar.ResumeLayout(false);
        this._navFlow.ResumeLayout(false);
        this._brandPanel.ResumeLayout(false);
        this._logoutPanel.ResumeLayout(false);
        this._topHeader.ResumeLayout(false);
        this._contentHost.ResumeLayout(false);
        this._pnlContentPlaceholder.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}

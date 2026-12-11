#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class CustomerServiceMainForm
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _sidebar = null!;
    private System.Windows.Forms.FlowLayoutPanel _navFlow = null!;
    private System.Windows.Forms.Button _btnNavCustomers = null!;
    private System.Windows.Forms.Button _btnNavMembership = null!;
    private System.Windows.Forms.Button _btnNavPurchaseHistory = null!;
    private System.Windows.Forms.Button _btnNavCustomerCare = null!;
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
        _sidebar = new Panel();
        _navFlow = new FlowLayoutPanel();
        _btnNavCustomers = new Button();
        _btnNavMembership = new Button();
        _btnNavPurchaseHistory = new Button();
        _btnNavCustomerCare = new Button();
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
        _navFlow.Controls.Add(_btnNavCustomers);
        _navFlow.Controls.Add(_btnNavMembership);
        _navFlow.Controls.Add(_btnNavPurchaseHistory);
        _navFlow.Controls.Add(_btnNavCustomerCare);
        _navFlow.Dock = DockStyle.Fill;
        _navFlow.FlowDirection = FlowDirection.TopDown;
        _navFlow.Location = new Point(0, 76);
        _navFlow.Name = "_navFlow";
        _navFlow.Padding = new Padding(8, 6, 8, 6);
        _navFlow.Size = new Size(234, 693);
        _navFlow.TabIndex = 0;
        _navFlow.WrapContents = false;
        // 
        // _btnNavCustomers
        // 
        _btnNavCustomers.AutoEllipsis = true;
        _btnNavCustomers.BackColor = Color.FromArgb(239, 190, 208);
        _btnNavCustomers.Cursor = Cursors.Hand;
        _btnNavCustomers.FlatAppearance.BorderSize = 0;
        _btnNavCustomers.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavCustomers.FlatStyle = FlatStyle.Flat;
        _btnNavCustomers.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnNavCustomers.ForeColor = Color.White;
        _btnNavCustomers.Location = new Point(8, 6);
        _btnNavCustomers.Margin = new Padding(0, 0, 0, 8);
        _btnNavCustomers.Name = "_btnNavCustomers";
        _btnNavCustomers.Padding = new Padding(4, 0, 4, 0);
        _btnNavCustomers.Size = new Size(212, 42);
        _btnNavCustomers.TabIndex = 0;
        _btnNavCustomers.Tag = "Quản lý khách hàng";
        _btnNavCustomers.Text = "  Quản lý khách hàng";
        _btnNavCustomers.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavCustomers.UseMnemonic = false;
        _btnNavCustomers.UseVisualStyleBackColor = false;
        // 
        // _btnNavMembership
        // 
        _btnNavMembership.AutoEllipsis = true;
        _btnNavMembership.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavMembership.Cursor = Cursors.Hand;
        _btnNavMembership.FlatAppearance.BorderSize = 0;
        _btnNavMembership.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavMembership.FlatStyle = FlatStyle.Flat;
        _btnNavMembership.Font = new Font("Segoe UI", 9.5F);
        _btnNavMembership.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavMembership.Location = new Point(8, 56);
        _btnNavMembership.Margin = new Padding(0, 0, 0, 8);
        _btnNavMembership.Name = "_btnNavMembership";
        _btnNavMembership.Padding = new Padding(4, 0, 4, 0);
        _btnNavMembership.Size = new Size(212, 42);
        _btnNavMembership.TabIndex = 1;
        _btnNavMembership.Tag = "Thẻ thành viên";
        _btnNavMembership.Text = "  Thẻ thành viên";
        _btnNavMembership.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavMembership.UseMnemonic = false;
        _btnNavMembership.UseVisualStyleBackColor = false;
        // 
        // _btnNavPurchaseHistory
        // 
        _btnNavPurchaseHistory.AutoEllipsis = true;
        _btnNavPurchaseHistory.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavPurchaseHistory.Cursor = Cursors.Hand;
        _btnNavPurchaseHistory.FlatAppearance.BorderSize = 0;
        _btnNavPurchaseHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavPurchaseHistory.FlatStyle = FlatStyle.Flat;
        _btnNavPurchaseHistory.Font = new Font("Segoe UI", 9.5F);
        _btnNavPurchaseHistory.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavPurchaseHistory.Location = new Point(8, 106);
        _btnNavPurchaseHistory.Margin = new Padding(0, 0, 0, 8);
        _btnNavPurchaseHistory.Name = "_btnNavPurchaseHistory";
        _btnNavPurchaseHistory.Padding = new Padding(4, 0, 4, 0);
        _btnNavPurchaseHistory.Size = new Size(212, 42);
        _btnNavPurchaseHistory.TabIndex = 2;
        _btnNavPurchaseHistory.Tag = "Lịch sử mua hàng";
        _btnNavPurchaseHistory.Text = "  Lịch sử mua hàng";
        _btnNavPurchaseHistory.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavPurchaseHistory.UseMnemonic = false;
        _btnNavPurchaseHistory.UseVisualStyleBackColor = false;
        // 
        // _btnNavCustomerCare
        // 
        _btnNavCustomerCare.AutoEllipsis = true;
        _btnNavCustomerCare.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavCustomerCare.Cursor = Cursors.Hand;
        _btnNavCustomerCare.FlatAppearance.BorderSize = 0;
        _btnNavCustomerCare.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavCustomerCare.FlatStyle = FlatStyle.Flat;
        _btnNavCustomerCare.Font = new Font("Segoe UI", 9.5F);
        _btnNavCustomerCare.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavCustomerCare.Location = new Point(8, 156);
        _btnNavCustomerCare.Margin = new Padding(0, 0, 0, 8);
        _btnNavCustomerCare.Name = "_btnNavCustomerCare";
        _btnNavCustomerCare.Padding = new Padding(4, 0, 4, 0);
        _btnNavCustomerCare.Size = new Size(212, 42);
        _btnNavCustomerCare.TabIndex = 3;
        _btnNavCustomerCare.Tag = "Chăm sóc khách hàng";
        _btnNavCustomerCare.Text = "  Chăm sóc khách hàng";
        _btnNavCustomerCare.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavCustomerCare.UseMnemonic = false;
        _btnNavCustomerCare.UseVisualStyleBackColor = false;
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
        _lblBrandSub.Text = "CHĂM SÓC KHÁCH HÀNG";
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
        _lblBrand.Text = "NHÀ SÁCH ";
        _lblBrand.UseMnemonic = false;
        _lblBrand.Click += _lblBrand_Click;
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
        _lblHeaderTitle.Text = "Quản lý khách hàng";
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
        _lblUserInfo.Text = "Nhân viên · Chăm sóc khách hàng";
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
        _lblPreviewDesc.Text = "Khi chạy ứng dụng, các màn hình UserControl (Quản lý khách hàng, Thẻ thành viên, Lịch sử mua hàng, Chăm sóc khách hàng) .";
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
        _lblPreviewTitle.Text = "Khu vực nội dung phân hệ Chăm sóc khách hàng";
        _lblPreviewTitle.UseMnemonic = false;
        // 
        // CustomerServiceMainForm
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        ClientSize = new Size(1404, 821);
        Controls.Add(_contentHost);
        Controls.Add(_topHeader);
        Controls.Add(_sidebar);
        MinimumSize = new Size(920, 620);
        Name = "CustomerServiceMainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "HỆ THỐNG CHĂM SÓC KHÁCH HÀNG";
        WindowState = FormWindowState.Maximized;
        FormClosed += CustomerServiceMainForm_FormClosed;
        Load += CustomerServiceMainForm_Load;
        Resize += CustomerServiceMainForm_Resize;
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

#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class WarehouseMainForm
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _sidebar = null!;
    private System.Windows.Forms.FlowLayoutPanel _navFlow = null!;
    private System.Windows.Forms.Button _btnNavDashboard = null!;
    private System.Windows.Forms.Button _btnNavBooks = null!;
    private System.Windows.Forms.Button _btnNavImports = null!;
    private System.Windows.Forms.Button _btnNavExports = null!;
    private System.Windows.Forms.Button _btnNavAudits = null!;
    private System.Windows.Forms.Button _btnNavStock = null!;
    private System.Windows.Forms.Button _btnNavLowStock = null!;
    private System.Windows.Forms.Button _btnNavHistory = null!;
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
        _btnNavDashboard = new Button();
        _btnNavBooks = new Button();
        _btnNavImports = new Button();
        _btnNavExports = new Button();
        _btnNavAudits = new Button();
        _btnNavStock = new Button();
        _btnNavLowStock = new Button();
        _btnNavHistory = new Button();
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
        _navFlow.Controls.Add(_btnNavDashboard);
        _navFlow.Controls.Add(_btnNavBooks);
        _navFlow.Controls.Add(_btnNavImports);
        _navFlow.Controls.Add(_btnNavExports);
        _navFlow.Controls.Add(_btnNavAudits);
        _navFlow.Controls.Add(_btnNavStock);
        _navFlow.Controls.Add(_btnNavLowStock);
        _navFlow.Controls.Add(_btnNavHistory);
        _navFlow.Dock = DockStyle.Fill;
        _navFlow.FlowDirection = FlowDirection.TopDown;
        _navFlow.Location = new Point(0, 76);
        _navFlow.Name = "_navFlow";
        _navFlow.Padding = new Padding(8, 6, 8, 6);
        _navFlow.Size = new Size(234, 693);
        _navFlow.TabIndex = 0;
        _navFlow.WrapContents = false;
        // 
        // _btnNavDashboard
        // 
        _btnNavDashboard.AutoEllipsis = true;
        _btnNavDashboard.BackColor = Color.FromArgb(239, 190, 208);
        _btnNavDashboard.Cursor = Cursors.Hand;
        _btnNavDashboard.FlatAppearance.BorderSize = 0;
        _btnNavDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavDashboard.FlatStyle = FlatStyle.Flat;
        _btnNavDashboard.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnNavDashboard.ForeColor = Color.White;
        _btnNavDashboard.Location = new Point(8, 6);
        _btnNavDashboard.Margin = new Padding(0, 0, 0, 3);
        _btnNavDashboard.Name = "_btnNavDashboard";
        _btnNavDashboard.Padding = new Padding(4, 0, 4, 0);
        _btnNavDashboard.Size = new Size(212, 35);
        _btnNavDashboard.TabIndex = 0;
        _btnNavDashboard.Tag = "Dashboard kho";
        _btnNavDashboard.Text = "  Dashboard kho";
        _btnNavDashboard.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavDashboard.UseMnemonic = false;
        _btnNavDashboard.UseVisualStyleBackColor = false;
        // 
        // _btnNavBooks
        // 
        _btnNavBooks.AutoEllipsis = true;
        _btnNavBooks.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavBooks.Cursor = Cursors.Hand;
        _btnNavBooks.FlatAppearance.BorderSize = 0;
        _btnNavBooks.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavBooks.FlatStyle = FlatStyle.Flat;
        _btnNavBooks.Font = new Font("Segoe UI", 9.5F);
        _btnNavBooks.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavBooks.Location = new Point(8, 44);
        _btnNavBooks.Margin = new Padding(0, 0, 0, 3);
        _btnNavBooks.Name = "_btnNavBooks";
        _btnNavBooks.Padding = new Padding(4, 0, 4, 0);
        _btnNavBooks.Size = new Size(212, 35);
        _btnNavBooks.TabIndex = 1;
        _btnNavBooks.Tag = "Quản lý sách";
        _btnNavBooks.Text = "  Quản lý sách";
        _btnNavBooks.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavBooks.UseMnemonic = false;
        _btnNavBooks.UseVisualStyleBackColor = false;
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
        _btnNavImports.Tag = "Nhập sách";
        _btnNavImports.Text = "  Nhập sách";
        _btnNavImports.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavImports.UseMnemonic = false;
        _btnNavImports.UseVisualStyleBackColor = false;
        // 
        // _btnNavExports
        // 
        _btnNavExports.AutoEllipsis = true;
        _btnNavExports.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavExports.Cursor = Cursors.Hand;
        _btnNavExports.FlatAppearance.BorderSize = 0;
        _btnNavExports.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavExports.FlatStyle = FlatStyle.Flat;
        _btnNavExports.Font = new Font("Segoe UI", 9.5F);
        _btnNavExports.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavExports.Location = new Point(8, 120);
        _btnNavExports.Margin = new Padding(0, 0, 0, 3);
        _btnNavExports.Name = "_btnNavExports";
        _btnNavExports.Padding = new Padding(4, 0, 4, 0);
        _btnNavExports.Size = new Size(212, 35);
        _btnNavExports.TabIndex = 3;
        _btnNavExports.Tag = "Xuất sách kho";
        _btnNavExports.Text = "  Xuất sách kho";
        _btnNavExports.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavExports.UseMnemonic = false;
        _btnNavExports.UseVisualStyleBackColor = false;
        // 
        // _btnNavAudits
        // 
        _btnNavAudits.AutoEllipsis = true;
        _btnNavAudits.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavAudits.Cursor = Cursors.Hand;
        _btnNavAudits.FlatAppearance.BorderSize = 0;
        _btnNavAudits.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavAudits.FlatStyle = FlatStyle.Flat;
        _btnNavAudits.Font = new Font("Segoe UI", 9.5F);
        _btnNavAudits.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavAudits.Location = new Point(8, 158);
        _btnNavAudits.Margin = new Padding(0, 0, 0, 3);
        _btnNavAudits.Name = "_btnNavAudits";
        _btnNavAudits.Padding = new Padding(4, 0, 4, 0);
        _btnNavAudits.Size = new Size(212, 35);
        _btnNavAudits.TabIndex = 4;
        _btnNavAudits.Tag = "Kiểm kê kho";
        _btnNavAudits.Text = "  Kiểm kê kho";
        _btnNavAudits.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavAudits.UseMnemonic = false;
        _btnNavAudits.UseVisualStyleBackColor = false;
        // 
        // _btnNavStock
        // 
        _btnNavStock.AutoEllipsis = true;
        _btnNavStock.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavStock.Cursor = Cursors.Hand;
        _btnNavStock.FlatAppearance.BorderSize = 0;
        _btnNavStock.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavStock.FlatStyle = FlatStyle.Flat;
        _btnNavStock.Font = new Font("Segoe UI", 9.5F);
        _btnNavStock.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavStock.Location = new Point(8, 196);
        _btnNavStock.Margin = new Padding(0, 0, 0, 3);
        _btnNavStock.Name = "_btnNavStock";
        _btnNavStock.Padding = new Padding(4, 0, 4, 0);
        _btnNavStock.Size = new Size(212, 35);
        _btnNavStock.TabIndex = 5;
        _btnNavStock.Tag = "Tồn kho";
        _btnNavStock.Text = "  Tồn kho";
        _btnNavStock.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavStock.UseMnemonic = false;
        _btnNavStock.UseVisualStyleBackColor = false;
        // 
        // _btnNavLowStock
        // 
        _btnNavLowStock.AutoEllipsis = true;
        _btnNavLowStock.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavLowStock.Cursor = Cursors.Hand;
        _btnNavLowStock.FlatAppearance.BorderSize = 0;
        _btnNavLowStock.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavLowStock.FlatStyle = FlatStyle.Flat;
        _btnNavLowStock.Font = new Font("Segoe UI", 9.5F);
        _btnNavLowStock.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavLowStock.Location = new Point(8, 234);
        _btnNavLowStock.Margin = new Padding(0, 0, 0, 3);
        _btnNavLowStock.Name = "_btnNavLowStock";
        _btnNavLowStock.Padding = new Padding(4, 0, 4, 0);
        _btnNavLowStock.Size = new Size(212, 35);
        _btnNavLowStock.TabIndex = 6;
        _btnNavLowStock.Tag = "Sách sắp hết hàng";
        _btnNavLowStock.Text = "  Sách sắp hết hàng";
        _btnNavLowStock.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavLowStock.UseMnemonic = false;
        _btnNavLowStock.UseVisualStyleBackColor = false;
        // 
        // _btnNavHistory
        // 
        _btnNavHistory.AutoEllipsis = true;
        _btnNavHistory.BackColor = Color.FromArgb(250, 231, 239);
        _btnNavHistory.Cursor = Cursors.Hand;
        _btnNavHistory.FlatAppearance.BorderSize = 0;
        _btnNavHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 217, 231);
        _btnNavHistory.FlatStyle = FlatStyle.Flat;
        _btnNavHistory.Font = new Font("Segoe UI", 9.5F);
        _btnNavHistory.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNavHistory.Location = new Point(8, 272);
        _btnNavHistory.Margin = new Padding(0, 0, 0, 3);
        _btnNavHistory.Name = "_btnNavHistory";
        _btnNavHistory.Padding = new Padding(4, 0, 4, 0);
        _btnNavHistory.Size = new Size(212, 35);
        _btnNavHistory.TabIndex = 7;
        _btnNavHistory.Tag = "Lịch sử nhập xuất";
        _btnNavHistory.Text = "  Lịch sử nhập xuất";
        _btnNavHistory.TextAlign = ContentAlignment.MiddleLeft;
        _btnNavHistory.UseMnemonic = false;
        _btnNavHistory.UseVisualStyleBackColor = false;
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
        _lblBrandSub.Text = "KHO SÁCH";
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
        _lblHeaderTitle.Text = "Dashboard kho";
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
        _lblUserInfo.Text = "Nhân viên · Kho sách";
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
        _lblPreviewDesc.Text = "Khi chạy ứng dụng, các màn hình UserControl (Dashboard kho, Quản lý sách, Nhập sách, Xuất sách kho, Kiểm kê kho, Tồn kho, Sách sắp hết hàng, Lịch sử nhập xuất) .";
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
        _lblPreviewTitle.Text = "Khu vực nội dung phân hệ Kho sách";
        _lblPreviewTitle.UseMnemonic = false;
        // 
        // WarehouseMainForm
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        ClientSize = new Size(1404, 821);
        Controls.Add(_contentHost);
        Controls.Add(_topHeader);
        Controls.Add(_sidebar);
        MinimumSize = new Size(920, 620);
        Name = "WarehouseMainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "HỆ THỐNG QUẢN LÝ KHO SÁCH";
        WindowState = FormWindowState.Maximized;
        FormClosed += WarehouseMainForm_FormClosed;
        Load += WarehouseMainForm_Load;
        Resize += WarehouseMainForm_Resize;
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

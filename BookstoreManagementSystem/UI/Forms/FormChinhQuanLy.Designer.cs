#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class ManagerMainForm
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _sidebar = null!;
    private System.Windows.Forms.FlowLayoutPanel _navFlow = null!;
    private System.Windows.Forms.Button _btnNavDashboard = null!;
    private System.Windows.Forms.Button _btnNavBooks = null!;
    private System.Windows.Forms.Button _btnNavCategories = null!;
    private System.Windows.Forms.Button _btnNavCustomers = null!;
    private System.Windows.Forms.Button _btnNavStaff = null!;
    private System.Windows.Forms.Button _btnNavAccounts = null!;
    private System.Windows.Forms.Button _btnNavPermissions = null!;
    private System.Windows.Forms.Button _btnNavTrackSales = null!;
    private System.Windows.Forms.Button _btnNavTrackWarehouse = null!;
    private System.Windows.Forms.Button _btnNavTrackAccounting = null!;
    private System.Windows.Forms.Button _btnNavInventoryReports = null!;
    private System.Windows.Forms.Button _btnNavSalesReports = null!;
    private System.Windows.Forms.Button _btnNavBusinessReports = null!;
    private System.Windows.Forms.Button _btnNavAuditLogs = null!;
    private System.Windows.Forms.Button _btnNavSettings = null!;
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
        this._btnNavDashboard = new System.Windows.Forms.Button();
        this._btnNavBooks = new System.Windows.Forms.Button();
        this._btnNavCategories = new System.Windows.Forms.Button();
        this._btnNavCustomers = new System.Windows.Forms.Button();
        this._btnNavStaff = new System.Windows.Forms.Button();
        this._btnNavAccounts = new System.Windows.Forms.Button();
        this._btnNavPermissions = new System.Windows.Forms.Button();
        this._btnNavTrackSales = new System.Windows.Forms.Button();
        this._btnNavTrackWarehouse = new System.Windows.Forms.Button();
        this._btnNavTrackAccounting = new System.Windows.Forms.Button();
        this._btnNavInventoryReports = new System.Windows.Forms.Button();
        this._btnNavSalesReports = new System.Windows.Forms.Button();
        this._btnNavBusinessReports = new System.Windows.Forms.Button();
        this._btnNavAuditLogs = new System.Windows.Forms.Button();
        this._btnNavSettings = new System.Windows.Forms.Button();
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
        this._lblBrandSub.Text = "QUẢN LÝ";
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
        // _btnNavDashboard
        // 
        this._btnNavDashboard.AutoEllipsis = true;
        this._btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavDashboard.FlatAppearance.BorderSize = 0;
        this._btnNavDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnNavDashboard.ForeColor = System.Drawing.Color.White;
        this._btnNavDashboard.Location = new System.Drawing.Point(8, 6);
        this._btnNavDashboard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavDashboard.Name = "_btnNavDashboard";
        this._btnNavDashboard.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavDashboard.Size = new System.Drawing.Size(212, 35);
        this._btnNavDashboard.TabIndex = 0;
        this._btnNavDashboard.Tag = "Dashboard tổng hợp";
        this._btnNavDashboard.Text = "  Dashboard tổng hợp";
        this._btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavDashboard.UseMnemonic = false;
        this._btnNavDashboard.UseVisualStyleBackColor = false;

        // 
        // _btnNavBooks
        // 
        this._btnNavBooks.AutoEllipsis = true;
        this._btnNavBooks.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavBooks.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavBooks.FlatAppearance.BorderSize = 0;
        this._btnNavBooks.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavBooks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavBooks.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavBooks.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavBooks.Location = new System.Drawing.Point(8, 44);
        this._btnNavBooks.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavBooks.Name = "_btnNavBooks";
        this._btnNavBooks.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavBooks.Size = new System.Drawing.Size(212, 35);
        this._btnNavBooks.TabIndex = 1;
        this._btnNavBooks.Tag = "Quản lý sách";
        this._btnNavBooks.Text = "  Quản lý sách";
        this._btnNavBooks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavBooks.UseMnemonic = false;
        this._btnNavBooks.UseVisualStyleBackColor = false;

        // 
        // _btnNavCategories
        // 
        this._btnNavCategories.AutoEllipsis = true;
        this._btnNavCategories.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavCategories.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavCategories.FlatAppearance.BorderSize = 0;
        this._btnNavCategories.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavCategories.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavCategories.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavCategories.Location = new System.Drawing.Point(8, 82);
        this._btnNavCategories.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavCategories.Name = "_btnNavCategories";
        this._btnNavCategories.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavCategories.Size = new System.Drawing.Size(212, 35);
        this._btnNavCategories.TabIndex = 2;
        this._btnNavCategories.Tag = "Danh mục sách";
        this._btnNavCategories.Text = "  Danh mục sách";
        this._btnNavCategories.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavCategories.UseMnemonic = false;
        this._btnNavCategories.UseVisualStyleBackColor = false;

        // 
        // _btnNavCustomers
        // 
        this._btnNavCustomers.AutoEllipsis = true;
        this._btnNavCustomers.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavCustomers.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavCustomers.FlatAppearance.BorderSize = 0;
        this._btnNavCustomers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavCustomers.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavCustomers.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavCustomers.Location = new System.Drawing.Point(8, 120);
        this._btnNavCustomers.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavCustomers.Name = "_btnNavCustomers";
        this._btnNavCustomers.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavCustomers.Size = new System.Drawing.Size(212, 35);
        this._btnNavCustomers.TabIndex = 3;
        this._btnNavCustomers.Tag = "Khách hàng và tích điểm";
        this._btnNavCustomers.Text = "  Khách hàng và tích điểm";
        this._btnNavCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavCustomers.UseMnemonic = false;
        this._btnNavCustomers.UseVisualStyleBackColor = false;

        // 
        // _btnNavStaff
        // 
        this._btnNavStaff.AutoEllipsis = true;
        this._btnNavStaff.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavStaff.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavStaff.FlatAppearance.BorderSize = 0;
        this._btnNavStaff.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavStaff.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavStaff.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavStaff.Location = new System.Drawing.Point(8, 158);
        this._btnNavStaff.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavStaff.Name = "_btnNavStaff";
        this._btnNavStaff.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavStaff.Size = new System.Drawing.Size(212, 35);
        this._btnNavStaff.TabIndex = 4;
        this._btnNavStaff.Tag = "Quản lý nhân viên";
        this._btnNavStaff.Text = "  Quản lý nhân viên";
        this._btnNavStaff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavStaff.UseMnemonic = false;
        this._btnNavStaff.UseVisualStyleBackColor = false;

        // 
        // _btnNavAccounts
        // 
        this._btnNavAccounts.AutoEllipsis = true;
        this._btnNavAccounts.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavAccounts.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavAccounts.FlatAppearance.BorderSize = 0;
        this._btnNavAccounts.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavAccounts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavAccounts.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavAccounts.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavAccounts.Location = new System.Drawing.Point(8, 196);
        this._btnNavAccounts.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavAccounts.Name = "_btnNavAccounts";
        this._btnNavAccounts.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavAccounts.Size = new System.Drawing.Size(212, 35);
        this._btnNavAccounts.TabIndex = 5;
        this._btnNavAccounts.Tag = "Quản lý tài khoản";
        this._btnNavAccounts.Text = "  Quản lý tài khoản";
        this._btnNavAccounts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavAccounts.UseMnemonic = false;
        this._btnNavAccounts.UseVisualStyleBackColor = false;

        // 
        // _btnNavPermissions
        // 
        this._btnNavPermissions.AutoEllipsis = true;
        this._btnNavPermissions.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavPermissions.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavPermissions.FlatAppearance.BorderSize = 0;
        this._btnNavPermissions.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavPermissions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavPermissions.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavPermissions.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavPermissions.Location = new System.Drawing.Point(8, 234);
        this._btnNavPermissions.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavPermissions.Name = "_btnNavPermissions";
        this._btnNavPermissions.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavPermissions.Size = new System.Drawing.Size(212, 35);
        this._btnNavPermissions.TabIndex = 6;
        this._btnNavPermissions.Tag = "Phân quyền hệ thống";
        this._btnNavPermissions.Text = "  Phân quyền hệ thống";
        this._btnNavPermissions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavPermissions.UseMnemonic = false;
        this._btnNavPermissions.UseVisualStyleBackColor = false;

        // 
        // _btnNavTrackSales
        // 
        this._btnNavTrackSales.AutoEllipsis = true;
        this._btnNavTrackSales.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavTrackSales.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavTrackSales.FlatAppearance.BorderSize = 0;
        this._btnNavTrackSales.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavTrackSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavTrackSales.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavTrackSales.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavTrackSales.Location = new System.Drawing.Point(8, 272);
        this._btnNavTrackSales.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavTrackSales.Name = "_btnNavTrackSales";
        this._btnNavTrackSales.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavTrackSales.Size = new System.Drawing.Size(212, 35);
        this._btnNavTrackSales.TabIndex = 7;
        this._btnNavTrackSales.Tag = "Theo dõi hoạt động bán hàng";
        this._btnNavTrackSales.Text = "  Theo dõi hoạt động bán hàng";
        this._btnNavTrackSales.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavTrackSales.UseMnemonic = false;
        this._btnNavTrackSales.UseVisualStyleBackColor = false;

        // 
        // _btnNavTrackWarehouse
        // 
        this._btnNavTrackWarehouse.AutoEllipsis = true;
        this._btnNavTrackWarehouse.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavTrackWarehouse.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavTrackWarehouse.FlatAppearance.BorderSize = 0;
        this._btnNavTrackWarehouse.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavTrackWarehouse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavTrackWarehouse.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavTrackWarehouse.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavTrackWarehouse.Location = new System.Drawing.Point(8, 310);
        this._btnNavTrackWarehouse.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavTrackWarehouse.Name = "_btnNavTrackWarehouse";
        this._btnNavTrackWarehouse.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavTrackWarehouse.Size = new System.Drawing.Size(212, 35);
        this._btnNavTrackWarehouse.TabIndex = 8;
        this._btnNavTrackWarehouse.Tag = "Theo dõi hoạt động kho";
        this._btnNavTrackWarehouse.Text = "  Theo dõi hoạt động kho";
        this._btnNavTrackWarehouse.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavTrackWarehouse.UseMnemonic = false;
        this._btnNavTrackWarehouse.UseVisualStyleBackColor = false;

        // 
        // _btnNavTrackAccounting
        // 
        this._btnNavTrackAccounting.AutoEllipsis = true;
        this._btnNavTrackAccounting.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavTrackAccounting.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavTrackAccounting.FlatAppearance.BorderSize = 0;
        this._btnNavTrackAccounting.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavTrackAccounting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavTrackAccounting.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavTrackAccounting.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavTrackAccounting.Location = new System.Drawing.Point(8, 348);
        this._btnNavTrackAccounting.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavTrackAccounting.Name = "_btnNavTrackAccounting";
        this._btnNavTrackAccounting.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavTrackAccounting.Size = new System.Drawing.Size(212, 35);
        this._btnNavTrackAccounting.TabIndex = 9;
        this._btnNavTrackAccounting.Tag = "Theo dõi hoạt động kế toán";
        this._btnNavTrackAccounting.Text = "  Theo dõi hoạt động kế toán";
        this._btnNavTrackAccounting.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavTrackAccounting.UseMnemonic = false;
        this._btnNavTrackAccounting.UseVisualStyleBackColor = false;

        // 
        // _btnNavInventoryReports
        // 
        this._btnNavInventoryReports.AutoEllipsis = true;
        this._btnNavInventoryReports.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavInventoryReports.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavInventoryReports.FlatAppearance.BorderSize = 0;
        this._btnNavInventoryReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavInventoryReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavInventoryReports.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavInventoryReports.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavInventoryReports.Location = new System.Drawing.Point(8, 386);
        this._btnNavInventoryReports.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavInventoryReports.Name = "_btnNavInventoryReports";
        this._btnNavInventoryReports.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavInventoryReports.Size = new System.Drawing.Size(212, 35);
        this._btnNavInventoryReports.TabIndex = 10;
        this._btnNavInventoryReports.Tag = "Báo cáo tồn kho";
        this._btnNavInventoryReports.Text = "  Báo cáo tồn kho";
        this._btnNavInventoryReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavInventoryReports.UseMnemonic = false;
        this._btnNavInventoryReports.UseVisualStyleBackColor = false;

        // 
        // _btnNavSalesReports
        // 
        this._btnNavSalesReports.AutoEllipsis = true;
        this._btnNavSalesReports.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavSalesReports.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavSalesReports.FlatAppearance.BorderSize = 0;
        this._btnNavSalesReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavSalesReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavSalesReports.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavSalesReports.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavSalesReports.Location = new System.Drawing.Point(8, 424);
        this._btnNavSalesReports.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavSalesReports.Name = "_btnNavSalesReports";
        this._btnNavSalesReports.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavSalesReports.Size = new System.Drawing.Size(212, 35);
        this._btnNavSalesReports.TabIndex = 11;
        this._btnNavSalesReports.Tag = "Báo cáo thống kê";
        this._btnNavSalesReports.Text = "  Báo cáo thống kê";
        this._btnNavSalesReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavSalesReports.UseMnemonic = false;
        this._btnNavSalesReports.UseVisualStyleBackColor = false;

        // 
        // _btnNavBusinessReports
        // 
        this._btnNavBusinessReports.AutoEllipsis = true;
        this._btnNavBusinessReports.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavBusinessReports.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavBusinessReports.FlatAppearance.BorderSize = 0;
        this._btnNavBusinessReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavBusinessReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavBusinessReports.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavBusinessReports.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavBusinessReports.Location = new System.Drawing.Point(8, 462);
        this._btnNavBusinessReports.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavBusinessReports.Name = "_btnNavBusinessReports";
        this._btnNavBusinessReports.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavBusinessReports.Size = new System.Drawing.Size(212, 35);
        this._btnNavBusinessReports.TabIndex = 12;
        this._btnNavBusinessReports.Tag = "Hiệu quả kinh doanh";
        this._btnNavBusinessReports.Text = "  Hiệu quả kinh doanh";
        this._btnNavBusinessReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavBusinessReports.UseMnemonic = false;
        this._btnNavBusinessReports.UseVisualStyleBackColor = false;

        // 
        // _btnNavAuditLogs
        // 
        this._btnNavAuditLogs.AutoEllipsis = true;
        this._btnNavAuditLogs.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavAuditLogs.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavAuditLogs.FlatAppearance.BorderSize = 0;
        this._btnNavAuditLogs.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavAuditLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavAuditLogs.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavAuditLogs.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavAuditLogs.Location = new System.Drawing.Point(8, 500);
        this._btnNavAuditLogs.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavAuditLogs.Name = "_btnNavAuditLogs";
        this._btnNavAuditLogs.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavAuditLogs.Size = new System.Drawing.Size(212, 35);
        this._btnNavAuditLogs.TabIndex = 13;
        this._btnNavAuditLogs.Tag = "Nhật ký Audit Log";
        this._btnNavAuditLogs.Text = "  Nhật ký Audit Log";
        this._btnNavAuditLogs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavAuditLogs.UseMnemonic = false;
        this._btnNavAuditLogs.UseVisualStyleBackColor = false;

        // 
        // _btnNavSettings
        // 
        this._btnNavSettings.AutoEllipsis = true;
        this._btnNavSettings.BackColor = System.Drawing.Color.FromArgb(250, 231, 239);
        this._btnNavSettings.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNavSettings.FlatAppearance.BorderSize = 0;
        this._btnNavSettings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 217, 231);
        this._btnNavSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNavSettings.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnNavSettings.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNavSettings.Location = new System.Drawing.Point(8, 538);
        this._btnNavSettings.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._btnNavSettings.Name = "_btnNavSettings";
        this._btnNavSettings.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this._btnNavSettings.Size = new System.Drawing.Size(212, 35);
        this._btnNavSettings.TabIndex = 14;
        this._btnNavSettings.Tag = "Cài đặt hệ thống";
        this._btnNavSettings.Text = "  Cài đặt hệ thống";
        this._btnNavSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._btnNavSettings.UseMnemonic = false;
        this._btnNavSettings.UseVisualStyleBackColor = false;

        // 
        // _navFlow
        // 
        this._navFlow.AutoScroll = true;
        this._navFlow.Controls.Add(this._btnNavDashboard);
        this._navFlow.Controls.Add(this._btnNavBooks);
        this._navFlow.Controls.Add(this._btnNavCategories);
        this._navFlow.Controls.Add(this._btnNavCustomers);
        this._navFlow.Controls.Add(this._btnNavStaff);
        this._navFlow.Controls.Add(this._btnNavAccounts);
        this._navFlow.Controls.Add(this._btnNavPermissions);
        this._navFlow.Controls.Add(this._btnNavTrackSales);
        this._navFlow.Controls.Add(this._btnNavTrackWarehouse);
        this._navFlow.Controls.Add(this._btnNavTrackAccounting);
        this._navFlow.Controls.Add(this._btnNavInventoryReports);
        this._navFlow.Controls.Add(this._btnNavSalesReports);
        this._navFlow.Controls.Add(this._btnNavBusinessReports);
        this._navFlow.Controls.Add(this._btnNavAuditLogs);
        this._navFlow.Controls.Add(this._btnNavSettings);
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
        this._lblHeaderTitle.Text = "Dashboard tổng hợp";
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
        this._lblUserInfo.Text = "Quản lý · Admin";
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
        this._lblPreviewTitle.Text = "Khu vực nội dung phân hệ Quản lý tổng hợp";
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
        this._lblPreviewDesc.Text = "Khi chạy ứng dụng, Dashboard tổng hợp và các màn hình quản lý sách, nhân sự, tài khoản, theo dõi bộ phận, báo cáo và cài đặt hệ thống sẽ tự động nạp vào Panel _contentHost theo phân quyền.";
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
        // ManagerMainForm
        // 
        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.ClientSize = new System.Drawing.Size(1404, 821);
        this.Controls.Add(this._contentHost);
        this.Controls.Add(this._topHeader);
        this.Controls.Add(this._sidebar);
        this.MinimumSize = new System.Drawing.Size(920, 620);
        this.Name = "ManagerMainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "HỆ THỐNG QUẢN LÝ NHÀ SÁCH D&D";
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ManagerMainForm_FormClosed);
        this.Load += new System.EventHandler(this.ManagerMainForm_Load);
        this.Resize += new System.EventHandler(this.ManagerMainForm_Resize);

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

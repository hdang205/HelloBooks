#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public partial class RoleWorkspaceForm
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _sidebar = null!;
    private System.Windows.Forms.FlowLayoutPanel _navFlow = null!;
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
    private System.Windows.Forms.ToolTip _navToolTip = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this._sidebar = new System.Windows.Forms.Panel();
        this._navFlow = new System.Windows.Forms.FlowLayoutPanel();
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
        this._navToolTip = new System.Windows.Forms.ToolTip(this.components);

        this._sidebar.SuspendLayout();
        this._brandPanel.SuspendLayout();
        this._logoutPanel.SuspendLayout();
        this._topHeader.SuspendLayout();
        this.SuspendLayout();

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
        // _navFlow
        //
        this._navFlow.AutoScroll = true;
        this._navFlow.Dock = System.Windows.Forms.DockStyle.Fill;
        this._navFlow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this._navFlow.Location = new System.Drawing.Point(0, 76);
        this._navFlow.Name = "_navFlow";
        this._navFlow.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
        this._navFlow.Size = new System.Drawing.Size(234, 693);
        this._navFlow.TabIndex = 0;
        this._navFlow.WrapContents = false;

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
        this._lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
        this._lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblBrandSub.Location = new System.Drawing.Point(14, 40);
        this._lblBrandSub.Name = "_lblBrandSub";
        this._lblBrandSub.Size = new System.Drawing.Size(210, 18);
        this._lblBrandSub.TabIndex = 1;
        this._lblBrandSub.UseMnemonic = false;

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
        this._lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblHeaderTitle.UseMnemonic = false;

        //
        // _lblUserInfo
        //
        this._lblUserInfo.AutoEllipsis = true;
        this._lblUserInfo.Dock = System.Windows.Forms.DockStyle.Right;
        this._lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
        this._lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblUserInfo.Location = new System.Drawing.Point(894, 0);
        this._lblUserInfo.Name = "_lblUserInfo";
        this._lblUserInfo.Size = new System.Drawing.Size(260, 52);
        this._lblUserInfo.TabIndex = 1;
        this._lblUserInfo.Text = "Chưa đăng nhập";
        this._lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this._lblUserInfo.UseMnemonic = false;

        //
        // _contentHost
        //
        this._contentHost.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this._contentHost.Dock = System.Windows.Forms.DockStyle.Fill;
        this._contentHost.Location = new System.Drawing.Point(234, 52);
        this._contentHost.Name = "_contentHost";
        this._contentHost.Padding = new System.Windows.Forms.Padding(14);
        this._contentHost.Size = new System.Drawing.Size(1170, 769);
        this._contentHost.TabIndex = 0;

        //
        // RoleWorkspaceForm
        //
        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.ClientSize = new System.Drawing.Size(1404, 821);
        this.Controls.Add(this._contentHost);
        this.Controls.Add(this._topHeader);
        this.Controls.Add(this._sidebar);
        this.MinimumSize = new System.Drawing.Size(920, 620);
        this.Name = "RoleWorkspaceForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "NHÀ SÁCH D&D";
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.Load += new System.EventHandler(this.RoleWorkspaceForm_Load);
        this.Resize += new System.EventHandler(this.RoleWorkspaceForm_Resize);

        this._sidebar.ResumeLayout(false);
        this._brandPanel.ResumeLayout(false);
        this._logoutPanel.ResumeLayout(false);
        this._topHeader.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}

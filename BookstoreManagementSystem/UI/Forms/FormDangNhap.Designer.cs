#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _topBanner = null!;
    private System.Windows.Forms.Label _lblApp = null!;
    private System.Windows.Forms.Label _lblSub = null!;
    private System.Windows.Forms.Panel _body = null!;
    private System.Windows.Forms.Label _lblUser = null!;
    private System.Windows.Forms.TextBox _txtUsername = null!;
    private System.Windows.Forms.Label _lblPass = null!;
    private System.Windows.Forms.TextBox _txtPassword = null!;
    private System.Windows.Forms.Label _lblError = null!;
    private System.Windows.Forms.Button _btnLogin = null!;
    private System.Windows.Forms.Label _lblHint = null!;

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
        _topBanner = new Panel();
        _lblSub = new Label();
        _lblApp = new Label();
        _body = new Panel();
        _lblUser = new Label();
        _txtUsername = new TextBox();
        _lblPass = new Label();
        _txtPassword = new TextBox();
        _lblError = new Label();
        _btnLogin = new Button();
        _lblHint = new Label();
        _topBanner.SuspendLayout();
        _body.SuspendLayout();
        SuspendLayout();
        // 
        // _topBanner
        // 
        _topBanner.BackColor = Color.FromArgb(250, 231, 239);
        _topBanner.Controls.Add(_lblSub);
        _topBanner.Controls.Add(_lblApp);
        _topBanner.Dock = DockStyle.Top;
        _topBanner.Location = new Point(0, 0);
        _topBanner.Name = "_topBanner";
        _topBanner.Padding = new Padding(24, 20, 24, 16);
        _topBanner.Size = new Size(444, 96);
        _topBanner.TabIndex = 0;
        // 
        // _lblSub
        // 
        _lblSub.Dock = DockStyle.Top;
        _lblSub.Font = new Font("Segoe UI", 8.5F);
        _lblSub.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSub.Location = new Point(24, 50);
        _lblSub.Name = "_lblSub";
        _lblSub.Size = new Size(396, 22);
        _lblSub.TabIndex = 1;
        _lblSub.Text = "Phần mềm Quản lý Nhà sách - Bán sách";
        // 
        // _lblApp
        // 
        _lblApp.AutoEllipsis = true;
        _lblApp.Dock = DockStyle.Top;
        _lblApp.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        _lblApp.ForeColor = Color.FromArgb(73, 59, 70);
        _lblApp.Location = new Point(24, 20);
        _lblApp.Name = "_lblApp";
        _lblApp.Size = new Size(396, 30);
        _lblApp.TabIndex = 0;
        _lblApp.Text = "NHÀ SÁCH D&D";
        _lblApp.UseMnemonic = false;
        // 
        // _body
        // 
        _body.BackColor = Color.White;
        _body.Controls.Add(_lblUser);
        _body.Controls.Add(_txtUsername);
        _body.Controls.Add(_lblPass);
        _body.Controls.Add(_txtPassword);
        _body.Controls.Add(_lblError);
        _body.Controls.Add(_btnLogin);
        _body.Controls.Add(_lblHint);
        _body.Dock = DockStyle.Fill;
        _body.Location = new Point(0, 96);
        _body.Name = "_body";
        _body.Padding = new Padding(32, 24, 32, 24);
        _body.Size = new Size(444, 290);
        _body.TabIndex = 1;
        // 
        // _lblUser
        // 
        _lblUser.AutoSize = true;
        _lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblUser.ForeColor = Color.FromArgb(73, 59, 70);
        _lblUser.Location = new Point(32, 24);
        _lblUser.Name = "_lblUser";
        _lblUser.Size = new Size(123, 21);
        _lblUser.TabIndex = 0;
        _lblUser.Text = "Tên đăng nhập";
        // 
        // _txtUsername
        // 
        _txtUsername.Font = new Font("Segoe UI", 10.5F);
        _txtUsername.Location = new Point(32, 48);
        _txtUsername.Name = "_txtUsername";
        _txtUsername.Size = new Size(380, 30);
        _txtUsername.TabIndex = 1;
        _txtUsername.Text = "admin";
        // 
        // _lblPass
        // 
        _lblPass.AutoSize = true;
        _lblPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblPass.ForeColor = Color.FromArgb(73, 59, 70);
        _lblPass.Location = new Point(32, 92);
        _lblPass.Name = "_lblPass";
        _lblPass.Size = new Size(82, 21);
        _lblPass.TabIndex = 2;
        _lblPass.Text = "Mật khẩu";
        // 
        // _txtPassword
        // 
        _txtPassword.Font = new Font("Segoe UI", 10.5F);
        _txtPassword.Location = new Point(32, 116);
        _txtPassword.Name = "_txtPassword";
        _txtPassword.Size = new Size(380, 30);
        _txtPassword.TabIndex = 3;
        _txtPassword.Text = "Admin@123";
        _txtPassword.UseSystemPasswordChar = true;
        // 
        // _lblError
        // 
        _lblError.Font = new Font("Segoe UI", 8.5F);
        _lblError.ForeColor = Color.FromArgb(224, 135, 150);
        _lblError.Location = new Point(32, 152);
        _lblError.Name = "_lblError";
        _lblError.Size = new Size(380, 24);
        _lblError.TabIndex = 4;
        // 
        // _btnLogin
        // 
        _btnLogin.BackColor = Color.FromArgb(239, 190, 208);
        _btnLogin.Cursor = Cursors.Hand;
        _btnLogin.FlatAppearance.BorderSize = 0;
        _btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 171, 192);
        _btnLogin.FlatStyle = FlatStyle.Flat;
        _btnLogin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnLogin.ForeColor = Color.White;
        _btnLogin.Location = new Point(32, 179);
        _btnLogin.Name = "_btnLogin";
        _btnLogin.Size = new Size(380, 40);
        _btnLogin.TabIndex = 5;
        _btnLogin.Text = "Đăng nhập hệ thống";
        _btnLogin.UseMnemonic = false;
        _btnLogin.UseVisualStyleBackColor = false;
        _btnLogin.Click += BtnLogin_Click;
        // 
        // _lblHint
        // 
        _lblHint.Font = new Font("Segoe UI", 8.5F);
        _lblHint.ForeColor = Color.FromArgb(145, 128, 140);
        _lblHint.Location = new Point(32, 232);
        _lblHint.Name = "_lblHint";
        _lblHint.Size = new Size(380, 52);
        _lblHint.TabIndex = 6;
        // 
        // LoginForm
        // 
        AcceptButton = _btnLogin;
        BackColor = Color.White;
        ClientSize = new Size(444, 386);
        Controls.Add(_body);
        Controls.Add(_topBanner);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Đăng nhập - Hệ thống Quản lý Cửa hàng Sách Nhà sách D&D";
        Load += LoginForm_Load;
        _topBanner.ResumeLayout(false);
        _body.ResumeLayout(false);
        _body.PerformLayout();
        ResumeLayout(false);
    }
}

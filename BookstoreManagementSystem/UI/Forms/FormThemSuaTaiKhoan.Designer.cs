#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class AccountEditForm
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _panel = null!;
    private System.Windows.Forms.Label _lblUsername = null!;
    private System.Windows.Forms.TextBox _txtUsername = null!;
    private System.Windows.Forms.Label _lblPassword = null!;
    private System.Windows.Forms.TextBox _txtPassword = null!;
    private System.Windows.Forms.Label _lblRole = null!;
    private System.Windows.Forms.ComboBox _cboRole = null!;
    private System.Windows.Forms.Label _lblStaff = null!;
    private System.Windows.Forms.ComboBox _cboStaff = null!;
    private System.Windows.Forms.CheckBox _chkActive = null!;
    private System.Windows.Forms.Button _btnSave = null!;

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
        this._panel = new System.Windows.Forms.Panel();
        this._lblUsername = new System.Windows.Forms.Label();
        this._txtUsername = new System.Windows.Forms.TextBox();
        this._lblPassword = new System.Windows.Forms.Label();
        this._txtPassword = new System.Windows.Forms.TextBox();
        this._lblRole = new System.Windows.Forms.Label();
        this._cboRole = new System.Windows.Forms.ComboBox();
        this._lblStaff = new System.Windows.Forms.Label();
        this._cboStaff = new System.Windows.Forms.ComboBox();
        this._chkActive = new System.Windows.Forms.CheckBox();
        this._btnSave = new System.Windows.Forms.Button();

        this._panel.SuspendLayout();
        this.SuspendLayout();

        //
        // _panel
        //
        this._panel.BackColor = System.Drawing.Color.White;
        this._panel.Controls.Add(this._lblUsername);
        this._panel.Controls.Add(this._txtUsername);
        this._panel.Controls.Add(this._lblPassword);
        this._panel.Controls.Add(this._txtPassword);
        this._panel.Controls.Add(this._lblRole);
        this._panel.Controls.Add(this._cboRole);
        this._panel.Controls.Add(this._lblStaff);
        this._panel.Controls.Add(this._cboStaff);
        this._panel.Controls.Add(this._chkActive);
        this._panel.Controls.Add(this._btnSave);
        this._panel.Dock = System.Windows.Forms.DockStyle.Fill;
        this._panel.Location = new System.Drawing.Point(0, 0);
        this._panel.Name = "_panel";
        this._panel.Padding = new System.Windows.Forms.Padding(22);
        this._panel.Size = new System.Drawing.Size(424, 341);
        this._panel.TabIndex = 0;

        this._lblUsername.AutoSize = true;
        this._lblUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblUsername.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblUsername.Location = new System.Drawing.Point(22, 16);
        this._lblUsername.Name = "_lblUsername";
        this._lblUsername.Text = "Tên đăng nhập *";

        this._txtUsername.Location = new System.Drawing.Point(22, 38);
        this._txtUsername.Name = "_txtUsername";
        this._txtUsername.Size = new System.Drawing.Size(380, 26);
        this._txtUsername.TabIndex = 0;

        this._lblPassword.AutoSize = true;
        this._lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblPassword.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblPassword.Location = new System.Drawing.Point(22, 74);
        this._lblPassword.Name = "_lblPassword";
        this._lblPassword.Text = "Mật khẩu *";

        this._txtPassword.Location = new System.Drawing.Point(22, 96);
        this._txtPassword.Name = "_txtPassword";
        this._txtPassword.Size = new System.Drawing.Size(380, 26);
        this._txtPassword.TabIndex = 1;
        this._txtPassword.UseSystemPasswordChar = true;

        this._lblRole.AutoSize = true;
        this._lblRole.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblRole.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblRole.Location = new System.Drawing.Point(22, 132);
        this._lblRole.Name = "_lblRole";
        this._lblRole.Text = "Vai trò (Phân quyền) *";

        this._cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboRole.FormattingEnabled = true;
        this._cboRole.Location = new System.Drawing.Point(22, 154);
        this._cboRole.Name = "_cboRole";
        this._cboRole.Size = new System.Drawing.Size(380, 26);
        this._cboRole.TabIndex = 2;

        this._lblStaff.AutoSize = true;
        this._lblStaff.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblStaff.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblStaff.Location = new System.Drawing.Point(22, 190);
        this._lblStaff.Name = "_lblStaff";
        this._lblStaff.Text = "Tên nhân viên (nhập tên mới hoặc chọn sẵn)";

        this._cboStaff.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
        this._cboStaff.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
        this._cboStaff.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
        this._cboStaff.FormattingEnabled = true;
        this._cboStaff.Location = new System.Drawing.Point(22, 212);
        this._cboStaff.Name = "_cboStaff";
        this._cboStaff.Size = new System.Drawing.Size(380, 26);
        this._cboStaff.TabIndex = 3;

        this._chkActive.AutoSize = true;
        this._chkActive.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._chkActive.Location = new System.Drawing.Point(22, 250);
        this._chkActive.Name = "_chkActive";
        this._chkActive.Size = new System.Drawing.Size(141, 21);
        this._chkActive.TabIndex = 4;
        this._chkActive.Text = "Kích hoạt tài khoản";

        this._btnSave.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnSave.FlatAppearance.BorderSize = 0;
        this._btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(229, 171, 192);
        this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnSave.ForeColor = System.Drawing.Color.White;
        this._btnSave.Location = new System.Drawing.Point(272, 286);
        this._btnSave.Name = "_btnSave";
        this._btnSave.Size = new System.Drawing.Size(130, 36);
        this._btnSave.TabIndex = 5;
        this._btnSave.Text = "Lưu tài khoản";
        this._btnSave.UseMnemonic = false;
        this._btnSave.UseVisualStyleBackColor = false;
        this._btnSave.Click += new System.EventHandler(this.BtnSave_Click);

        //
        // AccountEditForm
        //
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(424, 341);
        this.Controls.Add(this._panel);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "AccountEditForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Tạo tài khoản mới";
        this.Load += new System.EventHandler(this.AccountEditForm_Load);

        this._panel.ResumeLayout(false);
        this._panel.PerformLayout();
        this.ResumeLayout(false);
    }
}

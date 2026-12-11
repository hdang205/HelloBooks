#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class StaffEditForm
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _panel = null!;
    private System.Windows.Forms.Label _lblCode = null!;
    private System.Windows.Forms.TextBox _txtCode = null!;
    private System.Windows.Forms.Label _lblGender = null!;
    private System.Windows.Forms.ComboBox _cboGender = null!;
    private System.Windows.Forms.Label _lblName = null!;
    private System.Windows.Forms.TextBox _txtName = null!;
    private System.Windows.Forms.Label _lblPosition = null!;
    private System.Windows.Forms.TextBox _txtPosition = null!;
    private System.Windows.Forms.Label _lblHire = null!;
    private System.Windows.Forms.DateTimePicker _dtpHire = null!;
    private System.Windows.Forms.Label _lblPhone = null!;
    private System.Windows.Forms.TextBox _txtPhone = null!;
    private System.Windows.Forms.Label _lblEmail = null!;
    private System.Windows.Forms.TextBox _txtEmail = null!;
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
        _panel = new Panel();
        _lblCode = new Label();
        _txtCode = new TextBox();
        _lblGender = new Label();
        _cboGender = new ComboBox();
        _lblName = new Label();
        _txtName = new TextBox();
        _lblPosition = new Label();
        _txtPosition = new TextBox();
        _lblHire = new Label();
        _dtpHire = new DateTimePicker();
        _lblPhone = new Label();
        _txtPhone = new TextBox();
        _lblEmail = new Label();
        _txtEmail = new TextBox();
        _chkActive = new CheckBox();
        _btnSave = new Button();
        _panel.SuspendLayout();
        SuspendLayout();
        // 
        // _panel
        // 
        _panel.BackColor = Color.White;
        _panel.Controls.Add(_lblCode);
        _panel.Controls.Add(_txtCode);
        _panel.Controls.Add(_lblGender);
        _panel.Controls.Add(_cboGender);
        _panel.Controls.Add(_lblName);
        _panel.Controls.Add(_txtName);
        _panel.Controls.Add(_lblPosition);
        _panel.Controls.Add(_txtPosition);
        _panel.Controls.Add(_lblHire);
        _panel.Controls.Add(_dtpHire);
        _panel.Controls.Add(_lblPhone);
        _panel.Controls.Add(_txtPhone);
        _panel.Controls.Add(_lblEmail);
        _panel.Controls.Add(_txtEmail);
        _panel.Controls.Add(_chkActive);
        _panel.Controls.Add(_btnSave);
        _panel.Dock = DockStyle.Fill;
        _panel.Location = new Point(0, 0);
        _panel.Name = "_panel";
        _panel.Padding = new Padding(22);
        _panel.Size = new Size(464, 381);
        _panel.TabIndex = 0;
        // 
        // _lblCode
        // 
        _lblCode.AutoSize = true;
        _lblCode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblCode.ForeColor = Color.FromArgb(73, 59, 70);
        _lblCode.Location = new Point(22, 16);
        _lblCode.Name = "_lblCode";
        _lblCode.Size = new Size(125, 21);
        _lblCode.TabIndex = 0;
        _lblCode.Text = "Mã nhân viên *";
        // 
        // _txtCode
        // 
        _txtCode.Location = new Point(22, 38);
        _txtCode.Name = "_txtCode";
        _txtCode.Size = new Size(190, 26);
        _txtCode.TabIndex = 0;
        _txtCode.TextChanged += _txtCode_TextChanged;
        // 
        // _lblGender
        // 
        _lblGender.AutoSize = true;
        _lblGender.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblGender.ForeColor = Color.FromArgb(73, 59, 70);
        _lblGender.Location = new Point(230, 16);
        _lblGender.Name = "_lblGender";
        _lblGender.Size = new Size(76, 21);
        _lblGender.TabIndex = 1;
        _lblGender.Text = "Giới tính";
        // 
        // _cboGender
        // 
        _cboGender.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboGender.FormattingEnabled = true;
        _cboGender.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
        _cboGender.Location = new Point(230, 38);
        _cboGender.Name = "_cboGender";
        _cboGender.Size = new Size(206, 27);
        _cboGender.TabIndex = 1;
        _cboGender.SelectedIndexChanged += _cboGender_SelectedIndexChanged;
        // 
        // _lblName
        // 
        _lblName.AutoSize = true;
        _lblName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblName.ForeColor = Color.FromArgb(73, 59, 70);
        _lblName.Location = new Point(22, 74);
        _lblName.Name = "_lblName";
        _lblName.Size = new Size(94, 21);
        _lblName.TabIndex = 2;
        _lblName.Text = "Họ và tên *";
        // 
        // _txtName
        // 
        _txtName.Location = new Point(22, 96);
        _txtName.Name = "_txtName";
        _txtName.Size = new Size(414, 26);
        _txtName.TabIndex = 2;
        // 
        // _lblPosition
        // 
        _lblPosition.AutoSize = true;
        _lblPosition.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblPosition.ForeColor = Color.FromArgb(73, 59, 70);
        _lblPosition.Location = new Point(22, 132);
        _lblPosition.Name = "_lblPosition";
        _lblPosition.Size = new Size(83, 21);
        _lblPosition.TabIndex = 3;
        _lblPosition.Text = "Chức vụ *";
        // 
        // _txtPosition
        // 
        _txtPosition.Location = new Point(22, 154);
        _txtPosition.Name = "_txtPosition";
        _txtPosition.Size = new Size(210, 26);
        _txtPosition.TabIndex = 3;
        // 
        // _lblHire
        // 
        _lblHire.AutoSize = true;
        _lblHire.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblHire.ForeColor = Color.FromArgb(73, 59, 70);
        _lblHire.Location = new Point(246, 132);
        _lblHire.Name = "_lblHire";
        _lblHire.Size = new Size(116, 21);
        _lblHire.TabIndex = 4;
        _lblHire.Text = "Ngày vào làm";
        // 
        // _dtpHire
        // 
        _dtpHire.Format = DateTimePickerFormat.Short;
        _dtpHire.Location = new Point(246, 154);
        _dtpHire.Name = "_dtpHire";
        _dtpHire.Size = new Size(190, 26);
        _dtpHire.TabIndex = 4;
        // 
        // _lblPhone
        // 
        _lblPhone.AutoSize = true;
        _lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblPhone.ForeColor = Color.FromArgb(73, 59, 70);
        _lblPhone.Location = new Point(22, 190);
        _lblPhone.Name = "_lblPhone";
        _lblPhone.Size = new Size(90, 21);
        _lblPhone.TabIndex = 5;
        _lblPhone.Text = "Điện thoại";
        // 
        // _txtPhone
        // 
        _txtPhone.Location = new Point(22, 212);
        _txtPhone.Name = "_txtPhone";
        _txtPhone.Size = new Size(190, 26);
        _txtPhone.TabIndex = 5;
        // 
        // _lblEmail
        // 
        _lblEmail.AutoSize = true;
        _lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblEmail.ForeColor = Color.FromArgb(73, 59, 70);
        _lblEmail.Location = new Point(230, 190);
        _lblEmail.Name = "_lblEmail";
        _lblEmail.Size = new Size(53, 21);
        _lblEmail.TabIndex = 6;
        _lblEmail.Text = "Email";
        // 
        // _txtEmail
        // 
        _txtEmail.Location = new Point(230, 212);
        _txtEmail.Name = "_txtEmail";
        _txtEmail.Size = new Size(206, 26);
        _txtEmail.TabIndex = 6;
        // 
        // _chkActive
        // 
        _chkActive.AutoSize = true;
        _chkActive.ForeColor = Color.FromArgb(73, 59, 70);
        _chkActive.Location = new Point(22, 254);
        _chkActive.Name = "_chkActive";
        _chkActive.Size = new Size(125, 24);
        _chkActive.TabIndex = 7;
        _chkActive.Text = "Đang công tác";
        // 
        // _btnSave
        // 
        _btnSave.BackColor = Color.FromArgb(239, 190, 208);
        _btnSave.Cursor = Cursors.Hand;
        _btnSave.FlatAppearance.BorderSize = 0;
        _btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 171, 192);
        _btnSave.FlatStyle = FlatStyle.Flat;
        _btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnSave.ForeColor = Color.White;
        _btnSave.Location = new Point(306, 314);
        _btnSave.Name = "_btnSave";
        _btnSave.Size = new Size(130, 36);
        _btnSave.TabIndex = 8;
        _btnSave.Text = "Lưu nhân viên";
        _btnSave.UseMnemonic = false;
        _btnSave.UseVisualStyleBackColor = false;
        _btnSave.Click += BtnSave_Click;
        // 
        // StaffEditForm
        // 
        BackColor = Color.White;
        ClientSize = new Size(464, 381);
        Controls.Add(_panel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "StaffEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thêm nhân viên";
        Load += StaffEditForm_Load;
        _panel.ResumeLayout(false);
        _panel.PerformLayout();
        ResumeLayout(false);
    }
}

#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class CustomerEditForm
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.ErrorProvider _errorProvider = null!;
    private System.Windows.Forms.TableLayoutPanel _table = null!;
    private System.Windows.Forms.Label _lblCode = null!;
    private System.Windows.Forms.TextBox _txtCode = null!;
    private System.Windows.Forms.Label _errCode = null!;
    private System.Windows.Forms.Label _lblName = null!;
    private System.Windows.Forms.TextBox _txtName = null!;
    private System.Windows.Forms.Label _errName = null!;
    private System.Windows.Forms.Label _lblGender = null!;
    private System.Windows.Forms.ComboBox _cboGender = null!;
    private System.Windows.Forms.Label _lblDob = null!;
    private System.Windows.Forms.DateTimePicker _dtpDob = null!;
    private System.Windows.Forms.Label _lblPhone = null!;
    private System.Windows.Forms.TextBox _txtPhone = null!;
    private System.Windows.Forms.Label _errPhone = null!;
    private System.Windows.Forms.Label _lblEmail = null!;
    private System.Windows.Forms.TextBox _txtEmail = null!;
    private System.Windows.Forms.Label _errEmail = null!;
    private System.Windows.Forms.Label _lblPoints = null!;
    private System.Windows.Forms.NumericUpDown _numPoints = null!;
    private System.Windows.Forms.Label _lblTier = null!;
    private System.Windows.Forms.TextBox _txtTier = null!;
    private System.Windows.Forms.Label _lblStatus = null!;
    private System.Windows.Forms.ComboBox _cboStatus = null!;
    private System.Windows.Forms.Label _lblCardStatus = null!;
    private System.Windows.Forms.ComboBox _cboCardStatus = null!;
    private System.Windows.Forms.Label _lblAddress = null!;
    private System.Windows.Forms.TextBox _txtAddress = null!;
    private System.Windows.Forms.Label _errAddress = null!;
    private System.Windows.Forms.Label _lblNotes = null!;
    private System.Windows.Forms.TextBox _txtNotes = null!;
    private System.Windows.Forms.Panel _footer = null!;
    private System.Windows.Forms.Button _btnSave = null!;
    private System.Windows.Forms.Panel _footerSpacer = null!;
    private System.Windows.Forms.Button _btnCancel = null!;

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
        components = new System.ComponentModel.Container();
        _errorProvider = new ErrorProvider(components);
        _table = new TableLayoutPanel();
        _txtName = new TextBox();
        _txtCode = new TextBox();
        _errCode = new Label();
        _lblName = new Label();
        _errName = new Label();
        _lblGender = new Label();
        _cboGender = new ComboBox();
        _lblDob = new Label();
        _dtpDob = new DateTimePicker();
        _lblPhone = new Label();
        _txtPhone = new TextBox();
        _errPhone = new Label();
        _lblEmail = new Label();
        _txtEmail = new TextBox();
        _errEmail = new Label();
        _lblPoints = new Label();
        _numPoints = new NumericUpDown();
        _lblTier = new Label();
        _txtTier = new TextBox();
        _lblStatus = new Label();
        _cboStatus = new ComboBox();
        _lblCardStatus = new Label();
        _cboCardStatus = new ComboBox();
        _lblAddress = new Label();
        _txtAddress = new TextBox();
        _errAddress = new Label();
        _lblNotes = new Label();
        _txtNotes = new TextBox();
        _lblCode = new Label();
        _footer = new Panel();
        _btnCancel = new Button();
        _footerSpacer = new Panel();
        _btnSave = new Button();
        ((System.ComponentModel.ISupportInitialize)_errorProvider).BeginInit();
        _table.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_numPoints).BeginInit();
        _footer.SuspendLayout();
        SuspendLayout();
        // 
        // _errorProvider
        // 
        _errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        _errorProvider.ContainerControl = this;
        // 
        // _table
        // 
        _table.AutoScroll = true;
        _table.ColumnCount = 2;
        _table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _table.Controls.Add(_txtName, 1, 1);
        _table.Controls.Add(_txtCode, 0, 1);
        _table.Controls.Add(_errCode, 0, 2);
        _table.Controls.Add(_lblName, 1, 0);
        _table.Controls.Add(_errName, 1, 2);
        _table.Controls.Add(_lblGender, 0, 3);
        _table.Controls.Add(_cboGender, 0, 4);
        _table.Controls.Add(_lblDob, 1, 3);
        _table.Controls.Add(_dtpDob, 1, 4);
        _table.Controls.Add(_lblPhone, 0, 6);
        _table.Controls.Add(_txtPhone, 0, 7);
        _table.Controls.Add(_errPhone, 0, 8);
        _table.Controls.Add(_lblEmail, 1, 6);
        _table.Controls.Add(_txtEmail, 1, 7);
        _table.Controls.Add(_errEmail, 1, 8);
        _table.Controls.Add(_lblPoints, 0, 9);
        _table.Controls.Add(_numPoints, 0, 10);
        _table.Controls.Add(_lblTier, 1, 9);
        _table.Controls.Add(_txtTier, 1, 10);
        _table.Controls.Add(_lblStatus, 0, 12);
        _table.Controls.Add(_cboStatus, 0, 13);
        _table.Controls.Add(_lblCardStatus, 1, 12);
        _table.Controls.Add(_cboCardStatus, 1, 13);
        _table.Controls.Add(_lblAddress, 0, 15);
        _table.Controls.Add(_txtAddress, 0, 16);
        _table.Controls.Add(_errAddress, 0, 17);
        _table.Controls.Add(_lblNotes, 0, 18);
        _table.Controls.Add(_txtNotes, 0, 19);
        _table.Controls.Add(_lblCode, 0, 0);
        _table.Dock = DockStyle.Fill;
        _table.Location = new Point(0, 0);
        _table.Name = "_table";
        _table.Padding = new Padding(24, 14, 24, 10);
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.RowStyles.Add(new RowStyle());
        _table.Size = new Size(683, 531);
        _table.TabIndex = 0;
        // 
        // _txtName
        // 
        _txtName.Dock = DockStyle.Fill;
        _txtName.Location = new Point(345, 41);
        _txtName.Margin = new Padding(4, 0, 14, 1);
        _txtName.Name = "_txtName";
        _txtName.Size = new Size(300, 26);
        _txtName.TabIndex = 4;
        _txtName.TextChanged += InputField_TextChanged;
        // 
        // _txtCode
        // 
        _txtCode.Dock = DockStyle.Bottom;
        _txtCode.Location = new Point(28, 41);
        _txtCode.Margin = new Padding(4, 0, 14, 1);
        _txtCode.Name = "_txtCode";
        _txtCode.Size = new Size(299, 26);
        _txtCode.TabIndex = 1;
        _txtCode.TextChanged += InputField_TextChanged;
        // 
        // _errCode
        // 
        _errCode.AutoSize = true;
        _errCode.Font = new Font("Segoe UI", 8.2F);
        _errCode.ForeColor = Color.FromArgb(200, 35, 51);
        _errCode.Location = new Point(28, 68);
        _errCode.Margin = new Padding(4, 0, 4, 4);
        _errCode.MaximumSize = new Size(290, 0);
        _errCode.Name = "_errCode";
        _errCode.Size = new Size(0, 19);
        _errCode.TabIndex = 2;
        _errCode.Visible = false;
        // 
        // _lblName
        // 
        _lblName.AutoSize = true;
        _lblName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblName.ForeColor = Color.FromArgb(73, 59, 70);
        _lblName.Location = new Point(345, 18);
        _lblName.Margin = new Padding(4, 4, 4, 2);
        _lblName.Name = "_lblName";
        _lblName.Size = new Size(94, 21);
        _lblName.TabIndex = 3;
        _lblName.Text = "Họ và tên *";
        // 
        // _errName
        // 
        _errName.AutoSize = true;
        _errName.Font = new Font("Segoe UI", 8.2F);
        _errName.ForeColor = Color.FromArgb(200, 35, 51);
        _errName.Location = new Point(345, 68);
        _errName.Margin = new Padding(4, 0, 4, 4);
        _errName.MaximumSize = new Size(290, 0);
        _errName.Name = "_errName";
        _errName.Size = new Size(0, 19);
        _errName.TabIndex = 5;
        _errName.Visible = false;
        // 
        // _lblGender
        // 
        _lblGender.AutoSize = true;
        _lblGender.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblGender.ForeColor = Color.FromArgb(73, 59, 70);
        _lblGender.Location = new Point(28, 95);
        _lblGender.Margin = new Padding(4, 4, 4, 2);
        _lblGender.Name = "_lblGender";
        _lblGender.Size = new Size(76, 21);
        _lblGender.TabIndex = 6;
        _lblGender.Text = "Giới tính";
        // 
        // _cboGender
        // 
        _cboGender.Dock = DockStyle.Fill;
        _cboGender.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboGender.FormattingEnabled = true;
        _cboGender.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
        _cboGender.Location = new Point(28, 118);
        _cboGender.Margin = new Padding(4, 0, 14, 6);
        _cboGender.Name = "_cboGender";
        _cboGender.Size = new Size(299, 27);
        _cboGender.TabIndex = 7;
        // 
        // _lblDob
        // 
        _lblDob.AutoSize = true;
        _lblDob.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblDob.ForeColor = Color.FromArgb(73, 59, 70);
        _lblDob.Location = new Point(345, 95);
        _lblDob.Margin = new Padding(4, 4, 4, 2);
        _lblDob.Name = "_lblDob";
        _lblDob.Size = new Size(154, 21);
        _lblDob.TabIndex = 8;
        _lblDob.Text = "Ngày sinh (nếu có)";
        // 
        // _dtpDob
        // 
        _dtpDob.Dock = DockStyle.Fill;
        _dtpDob.Format = DateTimePickerFormat.Short;
        _dtpDob.Location = new Point(345, 118);
        _dtpDob.Margin = new Padding(4, 0, 14, 6);
        _dtpDob.Name = "_dtpDob";
        _dtpDob.ShowCheckBox = true;
        _dtpDob.Size = new Size(300, 26);
        _dtpDob.TabIndex = 9;
        // 
        // _lblPhone
        // 
        _lblPhone.AutoSize = true;
        _lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblPhone.ForeColor = Color.FromArgb(73, 59, 70);
        _lblPhone.Location = new Point(28, 155);
        _lblPhone.Margin = new Padding(4, 4, 4, 2);
        _lblPhone.Name = "_lblPhone";
        _lblPhone.Size = new Size(162, 21);
        _lblPhone.TabIndex = 10;
        _lblPhone.Text = "Số điện thoại * (VN)";
        // 
        // _txtPhone
        // 
        _txtPhone.Dock = DockStyle.Fill;
        _txtPhone.Location = new Point(28, 178);
        _txtPhone.Margin = new Padding(4, 0, 14, 1);
        _txtPhone.Name = "_txtPhone";
        _txtPhone.Size = new Size(299, 26);
        _txtPhone.TabIndex = 11;
        _txtPhone.TextChanged += InputField_TextChanged;
        // 
        // _errPhone
        // 
        _errPhone.AutoSize = true;
        _errPhone.Font = new Font("Segoe UI", 8.2F);
        _errPhone.ForeColor = Color.FromArgb(200, 35, 51);
        _errPhone.Location = new Point(28, 205);
        _errPhone.Margin = new Padding(4, 0, 4, 4);
        _errPhone.MaximumSize = new Size(290, 0);
        _errPhone.Name = "_errPhone";
        _errPhone.Size = new Size(0, 19);
        _errPhone.TabIndex = 12;
        _errPhone.Visible = false;
        // 
        // _lblEmail
        // 
        _lblEmail.AutoSize = true;
        _lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblEmail.ForeColor = Color.FromArgb(73, 59, 70);
        _lblEmail.Location = new Point(345, 155);
        _lblEmail.Margin = new Padding(4, 4, 4, 2);
        _lblEmail.Name = "_lblEmail";
        _lblEmail.Size = new Size(53, 21);
        _lblEmail.TabIndex = 13;
        _lblEmail.Text = "Email";
        // 
        // _txtEmail
        // 
        _txtEmail.Dock = DockStyle.Fill;
        _txtEmail.Location = new Point(345, 178);
        _txtEmail.Margin = new Padding(4, 0, 14, 1);
        _txtEmail.Name = "_txtEmail";
        _txtEmail.Size = new Size(300, 26);
        _txtEmail.TabIndex = 14;
        _txtEmail.TextChanged += InputField_TextChanged;
        // 
        // _errEmail
        // 
        _errEmail.AutoSize = true;
        _errEmail.Font = new Font("Segoe UI", 8.2F);
        _errEmail.ForeColor = Color.FromArgb(200, 35, 51);
        _errEmail.Location = new Point(345, 205);
        _errEmail.Margin = new Padding(4, 0, 4, 4);
        _errEmail.MaximumSize = new Size(290, 0);
        _errEmail.Name = "_errEmail";
        _errEmail.Size = new Size(0, 19);
        _errEmail.TabIndex = 15;
        _errEmail.Visible = false;
        // 
        // _lblPoints
        // 
        _lblPoints.AutoSize = true;
        _lblPoints.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblPoints.ForeColor = Color.FromArgb(73, 59, 70);
        _lblPoints.Location = new Point(28, 232);
        _lblPoints.Margin = new Padding(4, 4, 4, 2);
        _lblPoints.Name = "_lblPoints";
        _lblPoints.Size = new Size(112, 21);
        _lblPoints.TabIndex = 16;
        _lblPoints.Text = "Điểm tích lũy";
        // 
        // _numPoints
        // 
        _numPoints.Dock = DockStyle.Fill;
        _numPoints.Location = new Point(28, 255);
        _numPoints.Margin = new Padding(4, 0, 14, 6);
        _numPoints.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        _numPoints.Name = "_numPoints";
        _numPoints.Size = new Size(299, 26);
        _numPoints.TabIndex = 17;
        _numPoints.ThousandsSeparator = true;
        _numPoints.ValueChanged += NumPoints_ValueChanged;
        // 
        // _lblTier
        // 
        _lblTier.AutoSize = true;
        _lblTier.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblTier.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTier.Location = new Point(345, 232);
        _lblTier.Margin = new Padding(4, 4, 4, 2);
        _lblTier.Name = "_lblTier";
        _lblTier.Size = new Size(239, 21);
        _lblTier.TabIndex = 18;
        _lblTier.Text = "Hạng thẻ (tự động theo điểm)";
        // 
        // _txtTier
        // 
        _txtTier.BackColor = Color.FromArgb(255, 247, 250);
        _txtTier.Dock = DockStyle.Fill;
        _txtTier.ForeColor = Color.FromArgb(73, 59, 70);
        _txtTier.Location = new Point(345, 255);
        _txtTier.Margin = new Padding(4, 0, 14, 6);
        _txtTier.Name = "_txtTier";
        _txtTier.ReadOnly = true;
        _txtTier.Size = new Size(300, 26);
        _txtTier.TabIndex = 19;
        _txtTier.Text = "Đồng";
        // 
        // _lblStatus
        // 
        _lblStatus.AutoSize = true;
        _lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblStatus.ForeColor = Color.FromArgb(73, 59, 70);
        _lblStatus.Location = new Point(28, 291);
        _lblStatus.Margin = new Padding(4, 4, 4, 2);
        _lblStatus.Name = "_lblStatus";
        _lblStatus.Size = new Size(180, 21);
        _lblStatus.TabIndex = 20;
        _lblStatus.Text = "Trạng thái khách hàng";
        // 
        // _cboStatus
        // 
        _cboStatus.Dock = DockStyle.Fill;
        _cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboStatus.FormattingEnabled = true;
        _cboStatus.Items.AddRange(new object[] { "Đang hoạt động", "Ngừng giao dịch", "Tạm khóa" });
        _cboStatus.Location = new Point(28, 314);
        _cboStatus.Margin = new Padding(4, 0, 14, 6);
        _cboStatus.Name = "_cboStatus";
        _cboStatus.Size = new Size(299, 27);
        _cboStatus.TabIndex = 21;
        // 
        // _lblCardStatus
        // 
        _lblCardStatus.AutoSize = true;
        _lblCardStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblCardStatus.ForeColor = Color.FromArgb(73, 59, 70);
        _lblCardStatus.Location = new Point(345, 291);
        _lblCardStatus.Margin = new Padding(4, 4, 4, 2);
        _lblCardStatus.Name = "_lblCardStatus";
        _lblCardStatus.Size = new Size(202, 21);
        _lblCardStatus.TabIndex = 22;
        _lblCardStatus.Text = "Trạng thái thẻ thành viên";
        // 
        // _cboCardStatus
        // 
        _cboCardStatus.Dock = DockStyle.Fill;
        _cboCardStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboCardStatus.Enabled = false;
        _cboCardStatus.FormattingEnabled = true;
        _cboCardStatus.Items.AddRange(new object[] { "Hoạt động (ACTIVE)", "Đang khóa (LOCKED)" });
        _cboCardStatus.Location = new Point(345, 314);
        _cboCardStatus.Margin = new Padding(4, 0, 14, 6);
        _cboCardStatus.Name = "_cboCardStatus";
        _cboCardStatus.Size = new Size(300, 27);
        _cboCardStatus.TabIndex = 23;
        // 
        // _lblAddress
        // 
        _lblAddress.AutoSize = true;
        _table.SetColumnSpan(_lblAddress, 2);
        _lblAddress.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblAddress.ForeColor = Color.FromArgb(73, 59, 70);
        _lblAddress.Location = new Point(28, 351);
        _lblAddress.Margin = new Padding(4, 4, 4, 2);
        _lblAddress.Name = "_lblAddress";
        _lblAddress.Size = new Size(63, 21);
        _lblAddress.TabIndex = 24;
        _lblAddress.Text = "Địa chỉ";
        // 
        // _txtAddress
        // 
        _table.SetColumnSpan(_txtAddress, 2);
        _txtAddress.Dock = DockStyle.Fill;
        _txtAddress.Location = new Point(28, 374);
        _txtAddress.Margin = new Padding(4, 0, 14, 1);
        _txtAddress.Name = "_txtAddress";
        _txtAddress.Size = new Size(617, 26);
        _txtAddress.TabIndex = 25;
        _txtAddress.TextChanged += InputField_TextChanged;
        // 
        // _errAddress
        // 
        _errAddress.AutoSize = true;
        _table.SetColumnSpan(_errAddress, 2);
        _errAddress.Font = new Font("Segoe UI", 8.2F);
        _errAddress.ForeColor = Color.FromArgb(200, 35, 51);
        _errAddress.Location = new Point(28, 401);
        _errAddress.Margin = new Padding(4, 0, 4, 4);
        _errAddress.MaximumSize = new Size(590, 0);
        _errAddress.Name = "_errAddress";
        _errAddress.Size = new Size(0, 19);
        _errAddress.TabIndex = 26;
        _errAddress.Visible = false;
        // 
        // _lblNotes
        // 
        _lblNotes.AutoSize = true;
        _table.SetColumnSpan(_lblNotes, 2);
        _lblNotes.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblNotes.ForeColor = Color.FromArgb(73, 59, 70);
        _lblNotes.Location = new Point(28, 428);
        _lblNotes.Margin = new Padding(4, 4, 4, 2);
        _lblNotes.Name = "_lblNotes";
        _lblNotes.Size = new Size(68, 21);
        _lblNotes.TabIndex = 27;
        _lblNotes.Text = "Ghi chú";
        // 
        // _txtNotes
        // 
        _table.SetColumnSpan(_txtNotes, 2);
        _txtNotes.Dock = DockStyle.Fill;
        _txtNotes.Location = new Point(28, 451);
        _txtNotes.Margin = new Padding(4, 0, 14, 6);
        _txtNotes.Multiline = true;
        _txtNotes.Name = "_txtNotes";
        _txtNotes.Size = new Size(617, 64);
        _txtNotes.TabIndex = 28;
        // 
        // _lblCode
        // 
        _lblCode.AutoSize = true;
        _lblCode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblCode.ForeColor = Color.FromArgb(73, 59, 70);
        _lblCode.Location = new Point(28, 18);
        _lblCode.Margin = new Padding(4, 4, 4, 2);
        _lblCode.Name = "_lblCode";
        _lblCode.Size = new Size(138, 21);
        _lblCode.TabIndex = 0;
        _lblCode.Text = "Mã khách hàng *";
        // 
        // _footer
        // 
        _footer.BackColor = Color.FromArgb(255, 247, 250);
        _footer.Controls.Add(_btnCancel);
        _footer.Controls.Add(_footerSpacer);
        _footer.Controls.Add(_btnSave);
        _footer.Dock = DockStyle.Bottom;
        _footer.Location = new Point(0, 531);
        _footer.Name = "_footer";
        _footer.Padding = new Padding(24, 10, 24, 10);
        _footer.Size = new Size(683, 58);
        _footer.TabIndex = 1;
        // 
        // _btnCancel
        // 
        _btnCancel.BackColor = Color.White;
        _btnCancel.Cursor = Cursors.Hand;
        _btnCancel.Dock = DockStyle.Right;
        _btnCancel.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnCancel.FlatStyle = FlatStyle.Flat;
        _btnCancel.Font = new Font("Segoe UI", 9.5F);
        _btnCancel.ForeColor = Color.FromArgb(73, 59, 70);
        _btnCancel.Location = new Point(399, 10);
        _btnCancel.Name = "_btnCancel";
        _btnCancel.Size = new Size(100, 38);
        _btnCancel.TabIndex = 1;
        _btnCancel.Text = "Hủy bỏ";
        _btnCancel.UseMnemonic = false;
        _btnCancel.UseVisualStyleBackColor = false;
        _btnCancel.Click += BtnCancel_Click;
        // 
        // _footerSpacer
        // 
        _footerSpacer.Dock = DockStyle.Right;
        _footerSpacer.Location = new Point(499, 10);
        _footerSpacer.Name = "_footerSpacer";
        _footerSpacer.Size = new Size(10, 38);
        _footerSpacer.TabIndex = 2;
        // 
        // _btnSave
        // 
        _btnSave.BackColor = Color.FromArgb(239, 190, 208);
        _btnSave.Cursor = Cursors.Hand;
        _btnSave.Dock = DockStyle.Right;
        _btnSave.FlatAppearance.BorderSize = 0;
        _btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 171, 192);
        _btnSave.FlatStyle = FlatStyle.Flat;
        _btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnSave.ForeColor = Color.White;
        _btnSave.Location = new Point(509, 10);
        _btnSave.Name = "_btnSave";
        _btnSave.Size = new Size(150, 38);
        _btnSave.TabIndex = 0;
        _btnSave.Text = "Lưu khách hàng";
        _btnSave.UseMnemonic = false;
        _btnSave.UseVisualStyleBackColor = false;
        _btnSave.Click += BtnSave_Click;
        // 
        // CustomerEditForm
        // 
        BackColor = Color.White;
        ClientSize = new Size(683, 589);
        Controls.Add(_table);
        Controls.Add(_footer);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "CustomerEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thêm khách hàng mới";
        Load += CustomerEditForm_Load;
        ((System.ComponentModel.ISupportInitialize)_errorProvider).EndInit();
        _table.ResumeLayout(false);
        _table.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_numPoints).EndInit();
        _footer.ResumeLayout(false);
        ResumeLayout(false);
    }
}

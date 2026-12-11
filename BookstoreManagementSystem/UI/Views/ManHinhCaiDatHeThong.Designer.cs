#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class SettingsView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _card = null!;
    private System.Windows.Forms.TableLayoutPanel _grid = null!;
    private System.Windows.Forms.FlowLayoutPanel _btnPanel = null!;
    private System.Windows.Forms.Button _btnSave = null!;
    private System.Windows.Forms.Button _btnTestDb = null!;

    private System.Windows.Forms.Label _lblStoreName = null!;
    private System.Windows.Forms.TextBox _txtStoreName = null!;
    private System.Windows.Forms.Label _lblStorePhone = null!;
    private System.Windows.Forms.TextBox _txtStorePhone = null!;
    private System.Windows.Forms.Label _lblStoreAddress = null!;
    private System.Windows.Forms.TextBox _txtStoreAddress = null!;
    private System.Windows.Forms.Label _lblStoreEmail = null!;
    private System.Windows.Forms.TextBox _txtStoreEmail = null!;
    private System.Windows.Forms.Label _lblPointEarn = null!;
    private System.Windows.Forms.NumericUpDown _numPointEarn = null!;
    private System.Windows.Forms.Label _lblPointRedeem = null!;
    private System.Windows.Forms.NumericUpDown _numPointRedeem = null!;
    private System.Windows.Forms.Label _lblTierBronze = null!;
    private System.Windows.Forms.NumericUpDown _numTierBronze = null!;
    private System.Windows.Forms.Label _lblTierSilver = null!;
    private System.Windows.Forms.NumericUpDown _numTierSilver = null!;
    private System.Windows.Forms.Label _lblTierGold = null!;
    private System.Windows.Forms.NumericUpDown _numTierGold = null!;
    private System.Windows.Forms.Label _lblTierDiamond = null!;
    private System.Windows.Forms.NumericUpDown _numTierDiamond = null!;
    private System.Windows.Forms.Label _lblConnString = null!;
    private System.Windows.Forms.TextBox _txtConnString = null!;
    private System.Windows.Forms.Label _lblBankName = null!;
    private System.Windows.Forms.TextBox _txtBankName = null!;
    private System.Windows.Forms.Label _lblBankBin = null!;
    private System.Windows.Forms.TextBox _txtBankBin = null!;
    private System.Windows.Forms.Label _lblBankAccountNumber = null!;
    private System.Windows.Forms.TextBox _txtBankAccountNumber = null!;
    private System.Windows.Forms.Label _lblBankAccountHolder = null!;
    private System.Windows.Forms.TextBox _txtBankAccountHolder = null!;
    private System.Windows.Forms.Label _lblBankTransferTemplate = null!;
    private System.Windows.Forms.TextBox _txtBankTransferTemplate = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _card = new Panel();
        _grid = new TableLayoutPanel();
        _lblStoreName = new Label();
        _txtStoreName = new TextBox();
        _lblStorePhone = new Label();
        _txtStorePhone = new TextBox();
        _lblStoreAddress = new Label();
        _txtStoreAddress = new TextBox();
        _lblStoreEmail = new Label();
        _txtStoreEmail = new TextBox();
        _lblPointEarn = new Label();
        _numPointEarn = new NumericUpDown();
        _lblPointRedeem = new Label();
        _numPointRedeem = new NumericUpDown();
        _lblTierBronze = new Label();
        _numTierBronze = new NumericUpDown();
        _lblTierSilver = new Label();
        _numTierSilver = new NumericUpDown();
        _lblTierGold = new Label();
        _numTierGold = new NumericUpDown();
        _lblTierDiamond = new Label();
        _numTierDiamond = new NumericUpDown();
        _lblConnString = new Label();
        _txtConnString = new TextBox();
        _lblBankName = new Label();
        _txtBankName = new TextBox();
        _lblBankBin = new Label();
        _txtBankBin = new TextBox();
        _lblBankAccountNumber = new Label();
        _txtBankAccountNumber = new TextBox();
        _lblBankAccountHolder = new Label();
        _txtBankAccountHolder = new TextBox();
        _lblBankTransferTemplate = new Label();
        _txtBankTransferTemplate = new TextBox();
        _btnPanel = new FlowLayoutPanel();
        _btnSave = new Button();
        _btnTestDb = new Button();
        _card.SuspendLayout();
        _grid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_numPointEarn).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numPointRedeem).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numTierBronze).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numTierSilver).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numTierGold).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numTierDiamond).BeginInit();
        _btnPanel.SuspendLayout();
        SuspendLayout();
        // 
        // _card
        // 
        _card.BackColor = Color.White;
        _card.BorderStyle = BorderStyle.FixedSingle;
        _card.Controls.Add(_grid);
        _card.Controls.Add(_btnPanel);
        _card.Dock = DockStyle.Top;
        _card.Location = new Point(0, 0);
        _card.Name = "_card";
        _card.Padding = new Padding(24);
        _card.Size = new Size(1000, 960);
        _card.TabIndex = 0;
        // 
        // _grid
        // 
        _grid.ColumnCount = 2;
        _grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _grid.Controls.Add(_lblStoreName, 0, 0);
        _grid.Controls.Add(_txtStoreName, 0, 1);
        _grid.Controls.Add(_lblStorePhone, 1, 0);
        _grid.Controls.Add(_txtStorePhone, 1, 1);
        _grid.Controls.Add(_lblStoreAddress, 0, 2);
        _grid.Controls.Add(_txtStoreAddress, 0, 3);
        _grid.Controls.Add(_lblStoreEmail, 1, 2);
        _grid.Controls.Add(_txtStoreEmail, 1, 3);
        _grid.Controls.Add(_lblPointEarn, 0, 4);
        _grid.Controls.Add(_numPointEarn, 0, 5);
        _grid.Controls.Add(_lblPointRedeem, 1, 4);
        _grid.Controls.Add(_numPointRedeem, 1, 5);
        _grid.Controls.Add(_lblTierBronze, 0, 6);
        _grid.Controls.Add(_numTierBronze, 0, 7);
        _grid.Controls.Add(_lblTierSilver, 1, 6);
        _grid.Controls.Add(_numTierSilver, 1, 7);
        _grid.Controls.Add(_lblTierGold, 0, 8);
        _grid.Controls.Add(_numTierGold, 0, 9);
        _grid.Controls.Add(_lblTierDiamond, 1, 8);
        _grid.Controls.Add(_numTierDiamond, 1, 9);
        _grid.Controls.Add(_lblConnString, 0, 10);
        _grid.Controls.Add(_txtConnString, 0, 11);
        _grid.Controls.Add(_lblBankName, 0, 12);
        _grid.Controls.Add(_txtBankName, 0, 13);
        _grid.Controls.Add(_lblBankBin, 1, 12);
        _grid.Controls.Add(_txtBankBin, 1, 13);
        _grid.Controls.Add(_lblBankAccountNumber, 0, 14);
        _grid.Controls.Add(_txtBankAccountNumber, 0, 15);
        _grid.Controls.Add(_lblBankAccountHolder, 1, 14);
        _grid.Controls.Add(_txtBankAccountHolder, 1, 15);
        _grid.Controls.Add(_lblBankTransferTemplate, 0, 16);
        _grid.Controls.Add(_txtBankTransferTemplate, 0, 17);
        _grid.Dock = DockStyle.Fill;
        _grid.Location = new Point(24, 24);
        _grid.Name = "_grid";
        _grid.RowCount = 18;
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        _grid.Size = new Size(950, 864);
        _grid.TabIndex = 0;
        // 
        // _lblStoreName
        // 
        _lblStoreName.AutoSize = true;
        _lblStoreName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblStoreName.ForeColor = Color.FromArgb(73, 59, 70);
        _lblStoreName.Location = new Point(4, 3);
        _lblStoreName.Margin = new Padding(4, 3, 4, 2);
        _lblStoreName.Name = "_lblStoreName";
        _lblStoreName.Size = new Size(150, 21);
        _lblStoreName.TabIndex = 0;
        _lblStoreName.Text = "Tên cửa hàng sách";
        // 
        // _txtStoreName
        // 
        _txtStoreName.Dock = DockStyle.Fill;
        _txtStoreName.Font = new Font("Segoe UI", 9.5F);
        _txtStoreName.Location = new Point(4, 26);
        _txtStoreName.Margin = new Padding(4, 0, 12, 8);
        _txtStoreName.Name = "_txtStoreName";
        _txtStoreName.Size = new Size(459, 28);
        _txtStoreName.TabIndex = 1;
        // 
        // _lblStorePhone
        // 
        _lblStorePhone.AutoSize = true;
        _lblStorePhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblStorePhone.ForeColor = Color.FromArgb(73, 59, 70);
        _lblStorePhone.Location = new Point(479, 3);
        _lblStorePhone.Margin = new Padding(4, 3, 4, 2);
        _lblStorePhone.Name = "_lblStorePhone";
        _lblStorePhone.Size = new Size(111, 21);
        _lblStorePhone.TabIndex = 2;
        _lblStorePhone.Text = "Số điện thoại";
        // 
        // _txtStorePhone
        // 
        _txtStorePhone.Dock = DockStyle.Fill;
        _txtStorePhone.Font = new Font("Segoe UI", 9.5F);
        _txtStorePhone.Location = new Point(479, 26);
        _txtStorePhone.Margin = new Padding(4, 0, 12, 8);
        _txtStorePhone.Name = "_txtStorePhone";
        _txtStorePhone.Size = new Size(459, 28);
        _txtStorePhone.TabIndex = 3;
        // 
        // _lblStoreAddress
        // 
        _lblStoreAddress.AutoSize = true;
        _lblStoreAddress.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblStoreAddress.ForeColor = Color.FromArgb(73, 59, 70);
        _lblStoreAddress.Location = new Point(4, 67);
        _lblStoreAddress.Margin = new Padding(4, 3, 4, 2);
        _lblStoreAddress.Name = "_lblStoreAddress";
        _lblStoreAddress.Size = new Size(138, 21);
        _lblStoreAddress.TabIndex = 4;
        _lblStoreAddress.Text = "Địa chỉ cửa hàng";
        // 
        // _txtStoreAddress
        // 
        _txtStoreAddress.Dock = DockStyle.Fill;
        _txtStoreAddress.Font = new Font("Segoe UI", 9.5F);
        _txtStoreAddress.Location = new Point(4, 90);
        _txtStoreAddress.Margin = new Padding(4, 0, 12, 8);
        _txtStoreAddress.Name = "_txtStoreAddress";
        _txtStoreAddress.Size = new Size(459, 28);
        _txtStoreAddress.TabIndex = 5;
        // 
        // _lblStoreEmail
        // 
        _lblStoreEmail.AutoSize = true;
        _lblStoreEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblStoreEmail.ForeColor = Color.FromArgb(73, 59, 70);
        _lblStoreEmail.Location = new Point(479, 67);
        _lblStoreEmail.Margin = new Padding(4, 3, 4, 2);
        _lblStoreEmail.Name = "_lblStoreEmail";
        _lblStoreEmail.Size = new Size(109, 21);
        _lblStoreEmail.TabIndex = 6;
        _lblStoreEmail.Text = "Email liên hệ";
        // 
        // _txtStoreEmail
        // 
        _txtStoreEmail.Dock = DockStyle.Fill;
        _txtStoreEmail.Font = new Font("Segoe UI", 9.5F);
        _txtStoreEmail.Location = new Point(479, 90);
        _txtStoreEmail.Margin = new Padding(4, 0, 12, 8);
        _txtStoreEmail.Name = "_txtStoreEmail";
        _txtStoreEmail.Size = new Size(459, 28);
        _txtStoreEmail.TabIndex = 7;
        // 
        // _lblPointEarn
        // 
        _lblPointEarn.AutoSize = true;
        _lblPointEarn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblPointEarn.ForeColor = Color.FromArgb(73, 59, 70);
        _lblPointEarn.Location = new Point(4, 131);
        _lblPointEarn.Margin = new Padding(4, 3, 4, 2);
        _lblPointEarn.Name = "_lblPointEarn";
        _lblPointEarn.Size = new Size(210, 21);
        _lblPointEarn.TabIndex = 8;
        _lblPointEarn.Text = "Chi tiêu tích 1 điểm (VNĐ)";
        // 
        // _numPointEarn
        // 
        _numPointEarn.Dock = DockStyle.Fill;
        _numPointEarn.Font = new Font("Segoe UI", 9.5F);
        _numPointEarn.Location = new Point(4, 154);
        _numPointEarn.Margin = new Padding(4, 0, 12, 8);
        _numPointEarn.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        _numPointEarn.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
        _numPointEarn.Name = "_numPointEarn";
        _numPointEarn.Size = new Size(459, 28);
        _numPointEarn.TabIndex = 9;
        _numPointEarn.ThousandsSeparator = true;
        _numPointEarn.Value = new decimal(new int[] { 10000, 0, 0, 0 });
        // 
        // _lblPointRedeem
        // 
        _lblPointRedeem.AutoSize = true;
        _lblPointRedeem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblPointRedeem.ForeColor = Color.FromArgb(73, 59, 70);
        _lblPointRedeem.Location = new Point(479, 131);
        _lblPointRedeem.Margin = new Padding(4, 3, 4, 2);
        _lblPointRedeem.Name = "_lblPointRedeem";
        _lblPointRedeem.Size = new Size(297, 21);
        _lblPointRedeem.TabIndex = 10;
        _lblPointRedeem.Text = "Giá trị quy đổi 1 điểm giảm giá (VNĐ)";
        // 
        // _numPointRedeem
        // 
        _numPointRedeem.Dock = DockStyle.Fill;
        _numPointRedeem.Font = new Font("Segoe UI", 9.5F);
        _numPointRedeem.Location = new Point(479, 154);
        _numPointRedeem.Margin = new Padding(4, 0, 12, 8);
        _numPointRedeem.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        _numPointRedeem.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
        _numPointRedeem.Name = "_numPointRedeem";
        _numPointRedeem.Size = new Size(459, 28);
        _numPointRedeem.TabIndex = 11;
        _numPointRedeem.ThousandsSeparator = true;
        _numPointRedeem.Value = new decimal(new int[] { 1000, 0, 0, 0 });
        // 
        // _lblTierBronze
        // 
        _lblTierBronze.AutoSize = true;
        _lblTierBronze.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblTierBronze.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTierBronze.Location = new Point(4, 195);
        _lblTierBronze.Margin = new Padding(4, 3, 4, 2);
        _lblTierBronze.Name = "_lblTierBronze";
        _lblTierBronze.Size = new Size(275, 21);
        _lblTierBronze.TabIndex = 12;
        _lblTierBronze.Text = "Ngưỡng điểm tối thiểu hạng Đồng";
        // 
        // _numTierBronze
        // 
        _numTierBronze.Dock = DockStyle.Fill;
        _numTierBronze.Font = new Font("Segoe UI", 9.5F);
        _numTierBronze.Location = new Point(4, 218);
        _numTierBronze.Margin = new Padding(4, 0, 12, 8);
        _numTierBronze.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        _numTierBronze.Name = "_numTierBronze";
        _numTierBronze.Size = new Size(459, 28);
        _numTierBronze.TabIndex = 13;
        _numTierBronze.ThousandsSeparator = true;
        // 
        // _lblTierSilver
        // 
        _lblTierSilver.AutoSize = true;
        _lblTierSilver.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblTierSilver.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTierSilver.Location = new Point(479, 195);
        _lblTierSilver.Margin = new Padding(4, 3, 4, 2);
        _lblTierSilver.Name = "_lblTierSilver";
        _lblTierSilver.Size = new Size(260, 21);
        _lblTierSilver.TabIndex = 14;
        _lblTierSilver.Text = "Ngưỡng điểm tối thiểu hạng Bạc";
        // 
        // _numTierSilver
        // 
        _numTierSilver.Dock = DockStyle.Fill;
        _numTierSilver.Font = new Font("Segoe UI", 9.5F);
        _numTierSilver.Location = new Point(479, 218);
        _numTierSilver.Margin = new Padding(4, 0, 12, 8);
        _numTierSilver.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        _numTierSilver.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _numTierSilver.Name = "_numTierSilver";
        _numTierSilver.Size = new Size(459, 28);
        _numTierSilver.TabIndex = 15;
        _numTierSilver.ThousandsSeparator = true;
        _numTierSilver.Value = new decimal(new int[] { 500, 0, 0, 0 });
        // 
        // _lblTierGold
        // 
        _lblTierGold.AutoSize = true;
        _lblTierGold.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblTierGold.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTierGold.Location = new Point(4, 259);
        _lblTierGold.Margin = new Padding(4, 3, 4, 2);
        _lblTierGold.Name = "_lblTierGold";
        _lblTierGold.Size = new Size(272, 21);
        _lblTierGold.TabIndex = 16;
        _lblTierGold.Text = "Ngưỡng điểm tối thiểu hạng Vàng";
        // 
        // _numTierGold
        // 
        _numTierGold.Dock = DockStyle.Fill;
        _numTierGold.Font = new Font("Segoe UI", 9.5F);
        _numTierGold.Location = new Point(4, 282);
        _numTierGold.Margin = new Padding(4, 0, 12, 8);
        _numTierGold.Maximum = new decimal(new int[] { 500000, 0, 0, 0 });
        _numTierGold.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
        _numTierGold.Name = "_numTierGold";
        _numTierGold.Size = new Size(459, 28);
        _numTierGold.TabIndex = 17;
        _numTierGold.ThousandsSeparator = true;
        _numTierGold.Value = new decimal(new int[] { 1000, 0, 0, 0 });
        // 
        // _lblTierDiamond
        // 
        _lblTierDiamond.AutoSize = true;
        _lblTierDiamond.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblTierDiamond.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTierDiamond.Location = new Point(479, 259);
        _lblTierDiamond.Margin = new Padding(4, 3, 4, 2);
        _lblTierDiamond.Name = "_lblTierDiamond";
        _lblTierDiamond.Size = new Size(316, 21);
        _lblTierDiamond.TabIndex = 18;
        _lblTierDiamond.Text = "Ngưỡng điểm tối thiểu hạng Kim cương";
        // 
        // _numTierDiamond
        // 
        _numTierDiamond.Dock = DockStyle.Fill;
        _numTierDiamond.Font = new Font("Segoe UI", 9.5F);
        _numTierDiamond.Location = new Point(479, 282);
        _numTierDiamond.Margin = new Padding(4, 0, 12, 8);
        _numTierDiamond.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        _numTierDiamond.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
        _numTierDiamond.Name = "_numTierDiamond";
        _numTierDiamond.Size = new Size(459, 28);
        _numTierDiamond.TabIndex = 19;
        _numTierDiamond.ThousandsSeparator = true;
        _numTierDiamond.Value = new decimal(new int[] { 2000, 0, 0, 0 });
        // 
        // _lblConnString
        // 
        _lblConnString.AutoSize = true;
        _lblConnString.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblConnString.ForeColor = Color.FromArgb(73, 59, 70);
        _lblConnString.Location = new Point(4, 323);
        _lblConnString.Margin = new Padding(4, 3, 4, 2);
        _lblConnString.Name = "_lblConnString";
        _lblConnString.Size = new Size(313, 21);
        _lblConnString.TabIndex = 20;
        _lblConnString.Text = "Chuỗi kết nối SQL Server (BookstoreDB)";
        // 
        // _txtConnString
        // 
        _txtConnString.Dock = DockStyle.Fill;
        _txtConnString.Font = new Font("Segoe UI", 9.5F);
        _txtConnString.Location = new Point(4, 346);
        _txtConnString.Margin = new Padding(4, 0, 12, 8);
        _txtConnString.Name = "_txtConnString";
        _txtConnString.Size = new Size(459, 28);
        _txtConnString.TabIndex = 21;
        // 
        // _lblBankName
        // 
        _lblBankName.AutoSize = true;
        _lblBankName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblBankName.ForeColor = Color.FromArgb(73, 59, 70);
        _lblBankName.Location = new Point(4, 387);
        _lblBankName.Margin = new Padding(4, 3, 4, 2);
        _lblBankName.Name = "_lblBankName";
        _lblBankName.Size = new Size(250, 21);
        _lblBankName.TabIndex = 22;
        _lblBankName.Text = "Ngân hàng nhận chuyển khoản";
        // 
        // _txtBankName
        // 
        _txtBankName.Dock = DockStyle.Fill;
        _txtBankName.Font = new Font("Segoe UI", 9.5F);
        _txtBankName.Location = new Point(4, 410);
        _txtBankName.Margin = new Padding(4, 0, 12, 8);
        _txtBankName.Name = "_txtBankName";
        _txtBankName.Size = new Size(459, 28);
        _txtBankName.TabIndex = 23;
        // 
        // _lblBankBin
        // 
        _lblBankBin.AutoSize = true;
        _lblBankBin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblBankBin.ForeColor = Color.FromArgb(73, 59, 70);
        _lblBankBin.Location = new Point(479, 387);
        _lblBankBin.Margin = new Padding(4, 3, 4, 2);
        _lblBankBin.Name = "_lblBankBin";
        _lblBankBin.Size = new Size(202, 21);
        _lblBankBin.TabIndex = 24;
        _lblBankBin.Text = "Mã BIN VietQR (6 chữ số)";
        // 
        // _txtBankBin
        // 
        _txtBankBin.Dock = DockStyle.Fill;
        _txtBankBin.Font = new Font("Segoe UI", 9.5F);
        _txtBankBin.Location = new Point(479, 410);
        _txtBankBin.Margin = new Padding(4, 0, 12, 8);
        _txtBankBin.Name = "_txtBankBin";
        _txtBankBin.Size = new Size(459, 28);
        _txtBankBin.TabIndex = 25;
        // 
        // _lblBankAccountNumber
        // 
        _lblBankAccountNumber.AutoSize = true;
        _lblBankAccountNumber.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblBankAccountNumber.ForeColor = Color.FromArgb(73, 59, 70);
        _lblBankAccountNumber.Location = new Point(4, 451);
        _lblBankAccountNumber.Margin = new Padding(4, 3, 4, 2);
        _lblBankAccountNumber.Name = "_lblBankAccountNumber";
        _lblBankAccountNumber.Size = new Size(182, 21);
        _lblBankAccountNumber.TabIndex = 26;
        _lblBankAccountNumber.Text = "Số tài khoản nhận tiền";
        // 
        // _txtBankAccountNumber
        // 
        _txtBankAccountNumber.Dock = DockStyle.Fill;
        _txtBankAccountNumber.Font = new Font("Segoe UI", 9.5F);
        _txtBankAccountNumber.Location = new Point(4, 474);
        _txtBankAccountNumber.Margin = new Padding(4, 0, 12, 8);
        _txtBankAccountNumber.Name = "_txtBankAccountNumber";
        _txtBankAccountNumber.Size = new Size(459, 28);
        _txtBankAccountNumber.TabIndex = 27;
        // 
        // _lblBankAccountHolder
        // 
        _lblBankAccountHolder.AutoSize = true;
        _lblBankAccountHolder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblBankAccountHolder.ForeColor = Color.FromArgb(73, 59, 70);
        _lblBankAccountHolder.Location = new Point(479, 451);
        _lblBankAccountHolder.Margin = new Padding(4, 3, 4, 2);
        _lblBankAccountHolder.Name = "_lblBankAccountHolder";
        _lblBankAccountHolder.Size = new Size(145, 21);
        _lblBankAccountHolder.TabIndex = 28;
        _lblBankAccountHolder.Text = "Tên chủ tài khoản";
        // 
        // _txtBankAccountHolder
        // 
        _txtBankAccountHolder.Dock = DockStyle.Fill;
        _txtBankAccountHolder.Font = new Font("Segoe UI", 9.5F);
        _txtBankAccountHolder.Location = new Point(479, 474);
        _txtBankAccountHolder.Margin = new Padding(4, 0, 12, 8);
        _txtBankAccountHolder.Name = "_txtBankAccountHolder";
        _txtBankAccountHolder.Size = new Size(459, 28);
        _txtBankAccountHolder.TabIndex = 29;
        // 
        // _lblBankTransferTemplate
        // 
        _lblBankTransferTemplate.AutoSize = true;
        _lblBankTransferTemplate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblBankTransferTemplate.ForeColor = Color.FromArgb(73, 59, 70);
        _lblBankTransferTemplate.Location = new Point(4, 515);
        _lblBankTransferTemplate.Margin = new Padding(4, 3, 4, 2);
        _lblBankTransferTemplate.Name = "_lblBankTransferTemplate";
        _lblBankTransferTemplate.Size = new Size(339, 21);
        _lblBankTransferTemplate.TabIndex = 30;
        _lblBankTransferTemplate.Text = "Mẫu nội dung chuyển khoản ({OrderCode})";
        // 
        // _txtBankTransferTemplate
        // 
        _txtBankTransferTemplate.Dock = DockStyle.Fill;
        _txtBankTransferTemplate.Font = new Font("Segoe UI", 9.5F);
        _txtBankTransferTemplate.Location = new Point(4, 538);
        _txtBankTransferTemplate.Margin = new Padding(4, 0, 12, 8);
        _txtBankTransferTemplate.Name = "_txtBankTransferTemplate";
        _txtBankTransferTemplate.Size = new Size(459, 28);
        _txtBankTransferTemplate.TabIndex = 31;
        // 
        // _btnPanel
        // 
        _btnPanel.Controls.Add(_btnSave);
        _btnPanel.Controls.Add(_btnTestDb);
        _btnPanel.Dock = DockStyle.Bottom;
        _btnPanel.FlowDirection = FlowDirection.RightToLeft;
        _btnPanel.Location = new Point(24, 888);
        _btnPanel.Name = "_btnPanel";
        _btnPanel.Size = new Size(950, 46);
        _btnPanel.TabIndex = 1;
        // 
        // _btnSave
        // 
        _btnSave.BackColor = Color.FromArgb(239, 190, 208);
        _btnSave.Cursor = Cursors.Hand;
        _btnSave.FlatAppearance.BorderSize = 0;
        _btnSave.FlatStyle = FlatStyle.Flat;
        _btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnSave.ForeColor = Color.White;
        _btnSave.Location = new Point(807, 3);
        _btnSave.Name = "_btnSave";
        _btnSave.Size = new Size(140, 34);
        _btnSave.TabIndex = 0;
        _btnSave.Text = "Lưu cấu hình";
        _btnSave.UseVisualStyleBackColor = false;
        _btnSave.Click += _btnSave_Click;
        // 
        // _btnTestDb
        // 
        _btnTestDb.BackColor = Color.White;
        _btnTestDb.Cursor = Cursors.Hand;
        _btnTestDb.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnTestDb.FlatStyle = FlatStyle.Flat;
        _btnTestDb.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnTestDb.ForeColor = Color.FromArgb(73, 59, 70);
        _btnTestDb.Location = new Point(641, 3);
        _btnTestDb.Name = "_btnTestDb";
        _btnTestDb.Size = new Size(160, 34);
        _btnTestDb.TabIndex = 1;
        _btnTestDb.Text = "Kiểm tra kết nối SQL";
        _btnTestDb.UseVisualStyleBackColor = false;
        _btnTestDb.Click += _btnTestDb_Click;
        // 
        // SettingsView
        // 
        AutoScroll = true;
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_card);
        Name = "SettingsView";
        Size = new Size(1000, 980);
        _card.ResumeLayout(false);
        _grid.ResumeLayout(false);
        _grid.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_numPointEarn).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numPointRedeem).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numTierBronze).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numTierSilver).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numTierGold).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numTierDiamond).EndInit();
        _btnPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}

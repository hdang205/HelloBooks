#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class BookEditForm
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.TableLayoutPanel _table = null!;
    private System.Windows.Forms.Label _lblCode = null!;
    private System.Windows.Forms.TextBox _txtCode = null!;
    private System.Windows.Forms.Label _lblIsbn = null!;
    private System.Windows.Forms.TextBox _txtIsbn = null!;
    private System.Windows.Forms.Label _lblTitle = null!;
    private System.Windows.Forms.TextBox _txtTitle = null!;
    private System.Windows.Forms.Label _lblCategory = null!;
    private System.Windows.Forms.ComboBox _cboCategory = null!;
    private System.Windows.Forms.Label _lblYear = null!;
    private System.Windows.Forms.NumericUpDown _numYear = null!;
    private System.Windows.Forms.Label _lblLanguage = null!;
    private System.Windows.Forms.TextBox _txtLanguage = null!;
    private System.Windows.Forms.Label _lblPrice = null!;
    private System.Windows.Forms.NumericUpDown _numPrice = null!;
    private System.Windows.Forms.Label _lblTotal = null!;
    private System.Windows.Forms.NumericUpDown _numTotal = null!;
    private System.Windows.Forms.Label _lblAvailable = null!;
    private System.Windows.Forms.NumericUpDown _numAvailable = null!;
    private System.Windows.Forms.Label _lblShelf = null!;
    private System.Windows.Forms.TextBox _txtShelf = null!;
    private System.Windows.Forms.Label _lblDesc = null!;
    private System.Windows.Forms.TextBox _txtDesc = null!;
    private System.Windows.Forms.Panel _imagePanel = null!;
    private System.Windows.Forms.Label _lblImg = null!;
    private System.Windows.Forms.PictureBox _picPreview = null!;
    private System.Windows.Forms.Button _btnChooseImg = null!;
    private System.Windows.Forms.Button _btnClearImg = null!;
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
        _table = new TableLayoutPanel();
        _lblCode = new Label();
        _txtCode = new TextBox();
        _lblIsbn = new Label();
        _txtIsbn = new TextBox();
        _lblTitle = new Label();
        _txtTitle = new TextBox();
        _lblCategory = new Label();
        _cboCategory = new ComboBox();
        _lblYear = new Label();
        _numYear = new NumericUpDown();
        _lblLanguage = new Label();
        _txtLanguage = new TextBox();
        _lblPrice = new Label();
        _numPrice = new NumericUpDown();
        _lblTotal = new Label();
        _numTotal = new NumericUpDown();
        _lblAvailable = new Label();
        _numAvailable = new NumericUpDown();
        _lblShelf = new Label();
        _txtShelf = new TextBox();
        _lblDesc = new Label();
        _txtDesc = new TextBox();
        _imagePanel = new Panel();
        _lblImg = new Label();
        _picPreview = new PictureBox();
        _btnChooseImg = new Button();
        _btnClearImg = new Button();
        _footer = new Panel();
        _btnCancel = new Button();
        _footerSpacer = new Panel();
        _btnSave = new Button();
        _table.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_numYear).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numPrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numTotal).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numAvailable).BeginInit();
        _imagePanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_picPreview).BeginInit();
        _footer.SuspendLayout();
        SuspendLayout();
        // 
        // _table
        // 
        _table.AutoScroll = true;
        _table.ColumnCount = 2;
        _table.ColumnStyles.Add(new ColumnStyle());
        _table.ColumnStyles.Add(new ColumnStyle());
        _table.Controls.Add(_lblCode, 0, 0);
        _table.Controls.Add(_txtCode, 0, 1);
        _table.Controls.Add(_lblIsbn, 1, 0);
        _table.Controls.Add(_txtIsbn, 1, 1);
        _table.Controls.Add(_lblTitle, 0, 2);
        _table.Controls.Add(_txtTitle, 0, 3);
        _table.Controls.Add(_lblCategory, 0, 4);
        _table.Controls.Add(_cboCategory, 0, 5);
        _table.Controls.Add(_lblYear, 1, 4);
        _table.Controls.Add(_numYear, 1, 5);
        _table.Controls.Add(_lblLanguage, 0, 6);
        _table.Controls.Add(_txtLanguage, 0, 7);
        _table.Controls.Add(_lblPrice, 1, 6);
        _table.Controls.Add(_numPrice, 1, 7);
        _table.Controls.Add(_lblTotal, 0, 8);
        _table.Controls.Add(_numTotal, 0, 9);
        _table.Controls.Add(_lblAvailable, 1, 8);
        _table.Controls.Add(_numAvailable, 1, 9);
        _table.Controls.Add(_lblShelf, 0, 10);
        _table.Controls.Add(_txtShelf, 0, 11);
        _table.Controls.Add(_lblDesc, 0, 12);
        _table.Controls.Add(_txtDesc, 0, 13);
        _table.Dock = DockStyle.Fill;
        _table.Location = new Point(0, 0);
        _table.Name = "_table";
        _table.Padding = new Padding(24, 18, 24, 12);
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
        _table.Size = new Size(631, 463);
        _table.TabIndex = 0;
        // 
        // _lblCode
        // 
        _lblCode.AutoSize = true;
        _lblCode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblCode.ForeColor = Color.FromArgb(73, 59, 70);
        _lblCode.Location = new Point(28, 24);
        _lblCode.Margin = new Padding(4, 6, 4, 2);
        _lblCode.Name = "_lblCode";
        _lblCode.Size = new Size(83, 21);
        _lblCode.TabIndex = 0;
        _lblCode.Text = "Mã sách *";
        // 
        // _txtCode
        // 
        _txtCode.Dock = DockStyle.Fill;
        _txtCode.Location = new Point(28, 47);
        _txtCode.Margin = new Padding(4, 0, 8, 6);
        _txtCode.Name = "_txtCode";
        _txtCode.Size = new Size(276, 26);
        _txtCode.TabIndex = 1;
        // 
        // _lblIsbn
        // 
        _lblIsbn.AutoSize = true;
        _lblIsbn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblIsbn.ForeColor = Color.FromArgb(73, 59, 70);
        _lblIsbn.Location = new Point(316, 24);
        _lblIsbn.Margin = new Padding(4, 6, 4, 2);
        _lblIsbn.Name = "_lblIsbn";
        _lblIsbn.Size = new Size(47, 21);
        _lblIsbn.TabIndex = 2;
        _lblIsbn.Text = "ISBN";
        // 
        // _txtIsbn
        // 
        _txtIsbn.Dock = DockStyle.Fill;
        _txtIsbn.Location = new Point(316, 47);
        _txtIsbn.Margin = new Padding(4, 0, 8, 6);
        _txtIsbn.Name = "_txtIsbn";
        _txtIsbn.Size = new Size(276, 26);
        _txtIsbn.TabIndex = 3;
        // 
        // _lblTitle
        // 
        _lblTitle.AutoSize = true;
        _table.SetColumnSpan(_lblTitle, 2);
        _lblTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblTitle.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTitle.Location = new Point(28, 85);
        _lblTitle.Margin = new Padding(4, 6, 4, 2);
        _lblTitle.Name = "_lblTitle";
        _lblTitle.Size = new Size(86, 21);
        _lblTitle.TabIndex = 4;
        _lblTitle.Text = "Tên sách *";
        // 
        // _txtTitle
        // 
        _table.SetColumnSpan(_txtTitle, 2);
        _txtTitle.Dock = DockStyle.Fill;
        _txtTitle.Location = new Point(28, 108);
        _txtTitle.Margin = new Padding(4, 0, 8, 6);
        _txtTitle.Name = "_txtTitle";
        _txtTitle.Size = new Size(564, 26);
        _txtTitle.TabIndex = 5;
        // 
        // _lblCategory
        // 
        _lblCategory.AutoSize = true;
        _lblCategory.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblCategory.ForeColor = Color.FromArgb(73, 59, 70);
        _lblCategory.Location = new Point(28, 146);
        _lblCategory.Margin = new Padding(4, 6, 4, 2);
        _lblCategory.Name = "_lblCategory";
        _lblCategory.Size = new Size(99, 21);
        _lblCategory.TabIndex = 6;
        _lblCategory.Text = "Danh mục *";
        // 
        // _cboCategory
        // 
        _cboCategory.Dock = DockStyle.Fill;
        _cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboCategory.FormattingEnabled = true;
        _cboCategory.Location = new Point(28, 169);
        _cboCategory.Margin = new Padding(4, 0, 8, 6);
        _cboCategory.Name = "_cboCategory";
        _cboCategory.Size = new Size(276, 27);
        _cboCategory.TabIndex = 7;
        // 
        // _lblYear
        // 
        _lblYear.AutoSize = true;
        _lblYear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblYear.ForeColor = Color.FromArgb(73, 59, 70);
        _lblYear.Location = new Point(316, 146);
        _lblYear.Margin = new Padding(4, 6, 4, 2);
        _lblYear.Name = "_lblYear";
        _lblYear.Size = new Size(129, 21);
        _lblYear.TabIndex = 8;
        _lblYear.Text = "Năm xuất bản *";
        // 
        // _numYear
        // 
        _numYear.Dock = DockStyle.Fill;
        _numYear.Location = new Point(316, 169);
        _numYear.Margin = new Padding(4, 0, 8, 6);
        _numYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
        _numYear.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
        _numYear.Name = "_numYear";
        _numYear.Size = new Size(276, 26);
        _numYear.TabIndex = 9;
        _numYear.Value = new decimal(new int[] { 2024, 0, 0, 0 });
        // 
        // _lblLanguage
        // 
        _lblLanguage.AutoSize = true;
        _lblLanguage.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblLanguage.ForeColor = Color.FromArgb(73, 59, 70);
        _lblLanguage.Location = new Point(28, 208);
        _lblLanguage.Margin = new Padding(4, 6, 4, 2);
        _lblLanguage.Name = "_lblLanguage";
        _lblLanguage.Size = new Size(88, 21);
        _lblLanguage.TabIndex = 10;
        _lblLanguage.Text = "Ngôn ngữ";
        // 
        // _txtLanguage
        // 
        _txtLanguage.Dock = DockStyle.Fill;
        _txtLanguage.Location = new Point(28, 231);
        _txtLanguage.Margin = new Padding(4, 0, 8, 6);
        _txtLanguage.Name = "_txtLanguage";
        _txtLanguage.Size = new Size(276, 26);
        _txtLanguage.TabIndex = 11;
        // 
        // _lblPrice
        // 
        _lblPrice.AutoSize = true;
        _lblPrice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblPrice.ForeColor = Color.FromArgb(73, 59, 70);
        _lblPrice.Location = new Point(316, 208);
        _lblPrice.Margin = new Padding(4, 6, 4, 2);
        _lblPrice.Name = "_lblPrice";
        _lblPrice.Size = new Size(125, 21);
        _lblPrice.TabIndex = 12;
        _lblPrice.Text = "Giá sách (VNĐ)";
        // 
        // _numPrice
        // 
        _numPrice.Dock = DockStyle.Fill;
        _numPrice.Location = new Point(316, 231);
        _numPrice.Margin = new Padding(4, 0, 8, 6);
        _numPrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        _numPrice.Name = "_numPrice";
        _numPrice.Size = new Size(276, 26);
        _numPrice.TabIndex = 13;
        _numPrice.ThousandsSeparator = true;
        // 
        // _lblTotal
        // 
        _lblTotal.AutoSize = true;
        _lblTotal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblTotal.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTotal.Location = new Point(28, 269);
        _lblTotal.Margin = new Padding(4, 6, 4, 2);
        _lblTotal.Name = "_lblTotal";
        _lblTotal.Size = new Size(114, 21);
        _lblTotal.TabIndex = 14;
        _lblTotal.Text = "Tổng số bản *";
        // 
        // _numTotal
        // 
        _numTotal.Dock = DockStyle.Fill;
        _numTotal.Location = new Point(28, 292);
        _numTotal.Margin = new Padding(4, 0, 8, 6);
        _numTotal.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        _numTotal.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _numTotal.Name = "_numTotal";
        _numTotal.Size = new Size(276, 26);
        _numTotal.TabIndex = 15;
        _numTotal.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // _lblAvailable
        // 
        _lblAvailable.AutoSize = true;
        _lblAvailable.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblAvailable.ForeColor = Color.FromArgb(73, 59, 70);
        _lblAvailable.Location = new Point(316, 269);
        _lblAvailable.Margin = new Padding(4, 6, 4, 2);
        _lblAvailable.Name = "_lblAvailable";
        _lblAvailable.Size = new Size(184, 21);
        _lblAvailable.TabIndex = 16;
        _lblAvailable.Text = "Số bản còn trong kho *";
        // 
        // _numAvailable
        // 
        _numAvailable.Dock = DockStyle.Fill;
        _numAvailable.Location = new Point(316, 292);
        _numAvailable.Margin = new Padding(4, 0, 8, 6);
        _numAvailable.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        _numAvailable.Name = "_numAvailable";
        _numAvailable.Size = new Size(276, 26);
        _numAvailable.TabIndex = 17;
        // 
        // _lblShelf
        // 
        _lblShelf.AutoSize = true;
        _table.SetColumnSpan(_lblShelf, 2);
        _lblShelf.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblShelf.ForeColor = Color.FromArgb(73, 59, 70);
        _lblShelf.Location = new Point(28, 330);
        _lblShelf.Margin = new Padding(4, 6, 4, 2);
        _lblShelf.Name = "_lblShelf";
        _lblShelf.Size = new Size(107, 21);
        _lblShelf.TabIndex = 18;
        _lblShelf.Text = "Vị trí kệ sách";
        // 
        // _txtShelf
        // 
        _table.SetColumnSpan(_txtShelf, 2);
        _txtShelf.Dock = DockStyle.Fill;
        _txtShelf.Location = new Point(28, 353);
        _txtShelf.Margin = new Padding(4, 0, 8, 6);
        _txtShelf.Name = "_txtShelf";
        _txtShelf.Size = new Size(564, 26);
        _txtShelf.TabIndex = 19;
        // 
        // _lblDesc
        // 
        _lblDesc.AutoSize = true;
        _table.SetColumnSpan(_lblDesc, 2);
        _lblDesc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblDesc.ForeColor = Color.FromArgb(73, 59, 70);
        _lblDesc.Location = new Point(28, 391);
        _lblDesc.Margin = new Padding(4, 6, 4, 2);
        _lblDesc.Name = "_lblDesc";
        _lblDesc.Size = new Size(97, 21);
        _lblDesc.TabIndex = 20;
        _lblDesc.Text = "Mô tả ngắn";
        // 
        // _txtDesc
        // 
        _table.SetColumnSpan(_txtDesc, 2);
        _txtDesc.Dock = DockStyle.Fill;
        _txtDesc.Location = new Point(28, 414);
        _txtDesc.Margin = new Padding(4, 0, 8, 6);
        _txtDesc.Multiline = true;
        _txtDesc.Name = "_txtDesc";
        _txtDesc.Size = new Size(564, 167);
        _txtDesc.TabIndex = 21;
        // 
        // _imagePanel
        // 
        _imagePanel.AutoSize = true;
        _imagePanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _imagePanel.BackColor = Color.FromArgb(255, 247, 250);
        _imagePanel.Controls.Add(_lblImg);
        _imagePanel.Controls.Add(_picPreview);
        _imagePanel.Controls.Add(_btnChooseImg);
        _imagePanel.Controls.Add(_btnClearImg);
        _imagePanel.Dock = DockStyle.Right;
        _imagePanel.Location = new Point(631, 0);
        _imagePanel.Name = "_imagePanel";
        _imagePanel.Padding = new Padding(12, 22, 24, 12);
        _imagePanel.Size = new Size(193, 463);
        _imagePanel.TabIndex = 1;
        // 
        // _lblImg
        // 
        _lblImg.AutoSize = true;
        _lblImg.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblImg.ForeColor = Color.FromArgb(73, 59, 70);
        _lblImg.Location = new Point(16, 18);
        _lblImg.Name = "_lblImg";
        _lblImg.Size = new Size(107, 21);
        _lblImg.TabIndex = 0;
        _lblImg.Text = "Ảnh bìa sách";
        // 
        // _picPreview
        // 
        _picPreview.BackColor = Color.FromArgb(255, 247, 250);
        _picPreview.BorderStyle = BorderStyle.FixedSingle;
        _picPreview.Location = new Point(16, 44);
        _picPreview.Name = "_picPreview";
        _picPreview.Size = new Size(150, 200);
        _picPreview.SizeMode = PictureBoxSizeMode.Zoom;
        _picPreview.TabIndex = 1;
        _picPreview.TabStop = false;
        // 
        // _btnChooseImg
        // 
        _btnChooseImg.BackColor = Color.White;
        _btnChooseImg.Cursor = Cursors.Hand;
        _btnChooseImg.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnChooseImg.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnChooseImg.FlatStyle = FlatStyle.Flat;
        _btnChooseImg.Font = new Font("Segoe UI", 9.5F);
        _btnChooseImg.ForeColor = Color.FromArgb(73, 59, 70);
        _btnChooseImg.Location = new Point(16, 256);
        _btnChooseImg.Name = "_btnChooseImg";
        _btnChooseImg.Size = new Size(150, 36);
        _btnChooseImg.TabIndex = 2;
        _btnChooseImg.Text = "Chọn ảnh...";
        _btnChooseImg.UseMnemonic = false;
        _btnChooseImg.UseVisualStyleBackColor = false;
        _btnChooseImg.Click += BtnChooseImg_Click;
        // 
        // _btnClearImg
        // 
        _btnClearImg.BackColor = Color.White;
        _btnClearImg.Cursor = Cursors.Hand;
        _btnClearImg.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnClearImg.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnClearImg.FlatStyle = FlatStyle.Flat;
        _btnClearImg.Font = new Font("Segoe UI", 9.5F);
        _btnClearImg.ForeColor = Color.FromArgb(73, 59, 70);
        _btnClearImg.Location = new Point(16, 300);
        _btnClearImg.Name = "_btnClearImg";
        _btnClearImg.Size = new Size(150, 36);
        _btnClearImg.TabIndex = 3;
        _btnClearImg.Text = "Xóa ảnh";
        _btnClearImg.UseMnemonic = false;
        _btnClearImg.UseVisualStyleBackColor = false;
        _btnClearImg.Click += BtnClearImg_Click;
        // 
        // _footer
        // 
        _footer.BackColor = Color.FromArgb(255, 247, 250);
        _footer.Controls.Add(_btnCancel);
        _footer.Controls.Add(_footerSpacer);
        _footer.Controls.Add(_btnSave);
        _footer.Dock = DockStyle.Bottom;
        _footer.Location = new Point(0, 463);
        _footer.Name = "_footer";
        _footer.Padding = new Padding(24, 10, 24, 10);
        _footer.Size = new Size(824, 58);
        _footer.TabIndex = 2;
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
        _btnCancel.Location = new Point(560, 10);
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
        _footerSpacer.Location = new Point(660, 10);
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
        _btnSave.Location = new Point(670, 10);
        _btnSave.Name = "_btnSave";
        _btnSave.Size = new Size(130, 38);
        _btnSave.TabIndex = 0;
        _btnSave.Text = "Lưu thông tin";
        _btnSave.UseMnemonic = false;
        _btnSave.UseVisualStyleBackColor = false;
        _btnSave.Click += BtnSave_Click;
        // 
        // BookEditForm
        // 
        AutoSize = true;
        BackColor = Color.White;
        ClientSize = new Size(824, 521);
        Controls.Add(_table);
        Controls.Add(_imagePanel);
        Controls.Add(_footer);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "BookEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thêm sách mới";
        Load += BookEditForm_Load;
        _table.ResumeLayout(false);
        _table.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_numYear).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numPrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numTotal).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numAvailable).EndInit();
        _imagePanel.ResumeLayout(false);
        _imagePanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_picPreview).EndInit();
        _footer.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }
}

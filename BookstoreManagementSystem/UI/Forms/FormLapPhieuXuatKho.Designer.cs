#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class StockExportCreateForm
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _topCard = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow1 = null!;
    private System.Windows.Forms.Label _lblType = null!;
    private System.Windows.Forms.ComboBox _cboType = null!;
    private System.Windows.Forms.Label _lblDate = null!;
    private System.Windows.Forms.DateTimePicker _dtpDate = null!;
    private System.Windows.Forms.TextBox _txtReason = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow2 = null!;
    private System.Windows.Forms.Label _lblBook = null!;
    private System.Windows.Forms.ComboBox _cboBook = null!;
    private System.Windows.Forms.Label _lblQty = null!;
    private System.Windows.Forms.NumericUpDown _numQty = null!;
    private System.Windows.Forms.Button _btnAdd = null!;
    private System.Windows.Forms.Button _btnDel = null!;
    private System.Windows.Forms.Panel _spacer = null!;
    private System.Windows.Forms.Panel _card = null!;
    private System.Windows.Forms.DataGridView _gridLines = null!;
    private System.Windows.Forms.Panel _bottomCard = null!;
    private System.Windows.Forms.Label _lblSummary = null!;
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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        _topCard = new Panel();
        _flow2 = new FlowLayoutPanel();
        _lblBook = new Label();
        _cboBook = new ComboBox();
        _lblQty = new Label();
        _numQty = new NumericUpDown();
        _btnAdd = new Button();
        _btnDel = new Button();
        _flow1 = new FlowLayoutPanel();
        _lblType = new Label();
        _cboType = new ComboBox();
        _lblDate = new Label();
        _dtpDate = new DateTimePicker();
        _txtReason = new TextBox();
        _spacer = new Panel();
        _card = new Panel();
        _gridLines = new DataGridView();
        _bottomCard = new Panel();
        _lblSummary = new Label();
        _btnSave = new Button();
        _topCard.SuspendLayout();
        _flow2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_numQty).BeginInit();
        _flow1.SuspendLayout();
        _card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_gridLines).BeginInit();
        _bottomCard.SuspendLayout();
        SuspendLayout();
        // 
        // _topCard
        // 
        _topCard.BackColor = Color.White;
        _topCard.Controls.Add(_flow2);
        _topCard.Controls.Add(_flow1);
        _topCard.Dock = DockStyle.Top;
        _topCard.Location = new Point(0, 0);
        _topCard.Name = "_topCard";
        _topCard.Padding = new Padding(12);
        _topCard.Size = new Size(844, 120);
        _topCard.TabIndex = 2;
        _topCard.Paint += CardPanel_Paint;
        // 
        // _flow2
        // 
        _flow2.Controls.Add(_lblBook);
        _flow2.Controls.Add(_cboBook);
        _flow2.Controls.Add(_lblQty);
        _flow2.Controls.Add(_numQty);
        _flow2.Controls.Add(_btnAdd);
        _flow2.Controls.Add(_btnDel);
        _flow2.Dock = DockStyle.Bottom;
        _flow2.Location = new Point(12, 64);
        _flow2.Name = "_flow2";
        _flow2.Size = new Size(820, 44);
        _flow2.TabIndex = 0;
        _flow2.WrapContents = false;
        // 
        // _lblBook
        // 
        _lblBook.AutoSize = true;
        _lblBook.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblBook.ForeColor = Color.FromArgb(73, 59, 70);
        _lblBook.Location = new Point(3, 0);
        _lblBook.Name = "_lblBook";
        _lblBook.Padding = new Padding(0, 8, 6, 0);
        _lblBook.Size = new Size(56, 29);
        _lblBook.TabIndex = 0;
        _lblBook.Text = "Sách:";
        // 
        // _cboBook
        // 
        _cboBook.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboBook.FormattingEnabled = true;
        _cboBook.Location = new Point(65, 3);
        _cboBook.Name = "_cboBook";
        _cboBook.Size = new Size(320, 27);
        _cboBook.TabIndex = 1;
        // 
        // _lblQty
        // 
        _lblQty.AutoSize = true;
        _lblQty.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblQty.ForeColor = Color.FromArgb(73, 59, 70);
        _lblQty.Location = new Point(391, 0);
        _lblQty.Name = "_lblQty";
        _lblQty.Padding = new Padding(10, 8, 6, 0);
        _lblQty.Size = new Size(85, 29);
        _lblQty.TabIndex = 2;
        _lblQty.Text = "SL xuất:";
        // 
        // _numQty
        // 
        _numQty.Location = new Point(482, 3);
        _numQty.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
        _numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _numQty.Name = "_numQty";
        _numQty.Size = new Size(80, 26);
        _numQty.TabIndex = 3;
        _numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // _btnAdd
        // 
        _btnAdd.BackColor = Color.FromArgb(239, 190, 208);
        _btnAdd.Cursor = Cursors.Hand;
        _btnAdd.FlatAppearance.BorderSize = 0;
        _btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 171, 192);
        _btnAdd.FlatStyle = FlatStyle.Flat;
        _btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnAdd.ForeColor = Color.White;
        _btnAdd.Location = new Point(568, 3);
        _btnAdd.Name = "_btnAdd";
        _btnAdd.Size = new Size(90, 36);
        _btnAdd.TabIndex = 4;
        _btnAdd.Text = "+ Thêm";
        _btnAdd.UseMnemonic = false;
        _btnAdd.UseVisualStyleBackColor = false;
        _btnAdd.Click += BtnAdd_Click;
        // 
        // _btnDel
        // 
        _btnDel.BackColor = Color.FromArgb(224, 135, 150);
        _btnDel.Cursor = Cursors.Hand;
        _btnDel.FlatAppearance.BorderSize = 0;
        _btnDel.FlatStyle = FlatStyle.Flat;
        _btnDel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnDel.ForeColor = Color.White;
        _btnDel.Location = new Point(664, 3);
        _btnDel.Name = "_btnDel";
        _btnDel.Size = new Size(90, 36);
        _btnDel.TabIndex = 5;
        _btnDel.Text = "Xóa dòng";
        _btnDel.UseMnemonic = false;
        _btnDel.UseVisualStyleBackColor = false;
        _btnDel.Click += BtnDel_Click;
        // 
        // _flow1
        // 
        _flow1.Controls.Add(_lblType);
        _flow1.Controls.Add(_cboType);
        _flow1.Controls.Add(_lblDate);
        _flow1.Controls.Add(_dtpDate);
        _flow1.Controls.Add(_txtReason);
        _flow1.Dock = DockStyle.Top;
        _flow1.Location = new Point(12, 12);
        _flow1.Name = "_flow1";
        _flow1.Size = new Size(820, 44);
        _flow1.TabIndex = 1;
        _flow1.WrapContents = false;
        // 
        // _lblType
        // 
        _lblType.AutoSize = true;
        _lblType.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblType.ForeColor = Color.FromArgb(73, 59, 70);
        _lblType.Location = new Point(3, 0);
        _lblType.Name = "_lblType";
        _lblType.Padding = new Padding(0, 8, 6, 0);
        _lblType.Size = new Size(90, 29);
        _lblType.TabIndex = 0;
        _lblType.Text = "Loại xuất:";
        // 
        // _cboType
        // 
        _cboType.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboType.FormattingEnabled = true;
        _cboType.Items.AddRange(new object[] { "Xuất trả NCC", "Xuất hủy / hư hỏng", "Xuất nội bộ / trưng bày", "Khác" });
        _cboType.Location = new Point(99, 3);
        _cboType.Name = "_cboType";
        _cboType.Size = new Size(220, 27);
        _cboType.TabIndex = 1;
        // 
        // _lblDate
        // 
        _lblDate.AutoSize = true;
        _lblDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblDate.ForeColor = Color.FromArgb(73, 59, 70);
        _lblDate.Location = new Point(325, 0);
        _lblDate.Name = "_lblDate";
        _lblDate.Padding = new Padding(12, 8, 6, 0);
        _lblDate.Size = new Size(111, 29);
        _lblDate.TabIndex = 2;
        _lblDate.Text = "Ngày xuất:";
        // 
        // _dtpDate
        // 
        _dtpDate.Format = DateTimePickerFormat.Short;
        _dtpDate.Location = new Point(442, 3);
        _dtpDate.Name = "_dtpDate";
        _dtpDate.Size = new Size(115, 26);
        _dtpDate.TabIndex = 3;
        // 
        // _txtReason
        // 
        _txtReason.Location = new Point(563, 3);
        _txtReason.Name = "_txtReason";
        _txtReason.PlaceholderText = "Lý do xuất kho...";
        _txtReason.Size = new Size(340, 26);
        _txtReason.TabIndex = 4;
        // 
        // _spacer
        // 
        _spacer.Dock = DockStyle.Top;
        _spacer.Location = new Point(0, 120);
        _spacer.Name = "_spacer";
        _spacer.Size = new Size(844, 10);
        _spacer.TabIndex = 1;
        // 
        // _card
        // 
        _card.BackColor = Color.White;
        _card.Controls.Add(_gridLines);
        _card.Dock = DockStyle.Fill;
        _card.Location = new Point(0, 130);
        _card.Name = "_card";
        _card.Padding = new Padding(1);
        _card.Size = new Size(844, 351);
        _card.TabIndex = 0;
        _card.Paint += CardPanel_Paint;
        // 
        // _gridLines
        // 
        _gridLines.AllowUserToAddRows = false;
        _gridLines.AllowUserToDeleteRows = false;
        _gridLines.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 250, 252);
        _gridLines.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        _gridLines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _gridLines.BackgroundColor = Color.White;
        _gridLines.BorderStyle = BorderStyle.None;
        _gridLines.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _gridLines.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle2.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        _gridLines.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        _gridLines.ColumnHeadersHeight = 42;
        _gridLines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle3.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(252, 229, 239);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        _gridLines.DefaultCellStyle = dataGridViewCellStyle3;
        _gridLines.Dock = DockStyle.Fill;
        _gridLines.EnableHeadersVisualStyles = false;
        _gridLines.GridColor = Color.FromArgb(242, 220, 230);
        _gridLines.Location = new Point(1, 1);
        _gridLines.MultiSelect = false;
        _gridLines.Name = "_gridLines";
        _gridLines.ReadOnly = true;
        _gridLines.RowHeadersVisible = false;
        _gridLines.RowHeadersWidth = 49;
        _gridLines.RowTemplate.Height = 38;
        _gridLines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _gridLines.Size = new Size(842, 349);
        _gridLines.TabIndex = 0;
        // 
        // _bottomCard
        // 
        _bottomCard.BackColor = Color.White;
        _bottomCard.Controls.Add(_lblSummary);
        _bottomCard.Controls.Add(_btnSave);
        _bottomCard.Dock = DockStyle.Bottom;
        _bottomCard.Location = new Point(0, 481);
        _bottomCard.Name = "_bottomCard";
        _bottomCard.Padding = new Padding(12);
        _bottomCard.Size = new Size(844, 60);
        _bottomCard.TabIndex = 3;
        _bottomCard.Paint += CardPanel_Paint;
        // 
        // _lblSummary
        // 
        _lblSummary.AutoSize = true;
        _lblSummary.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblSummary.ForeColor = Color.FromArgb(73, 59, 70);
        _lblSummary.Location = new Point(16, 18);
        _lblSummary.Name = "_lblSummary";
        _lblSummary.Size = new Size(143, 25);
        _lblSummary.TabIndex = 0;
        _lblSummary.Text = "Tổng SL xuất: 0";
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
        _btnSave.Location = new Point(687, 12);
        _btnSave.Name = "_btnSave";
        _btnSave.Size = new Size(145, 36);
        _btnSave.TabIndex = 1;
        _btnSave.Text = "Lưu phiếu xuất";
        _btnSave.UseMnemonic = false;
        _btnSave.UseVisualStyleBackColor = false;
        _btnSave.Click += BtnSave_Click;
        // 
        // StockExportCreateForm
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        ClientSize = new Size(844, 541);
        Controls.Add(_card);
        Controls.Add(_spacer);
        Controls.Add(_topCard);
        Controls.Add(_bottomCard);
        Name = "StockExportCreateForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Lập phiếu xuất kho";
        Load += StockExportCreateForm_Load;
        _topCard.ResumeLayout(false);
        _flow2.ResumeLayout(false);
        _flow2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_numQty).EndInit();
        _flow1.ResumeLayout(false);
        _flow1.PerformLayout();
        _card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_gridLines).EndInit();
        _bottomCard.ResumeLayout(false);
        _bottomCard.PerformLayout();
        ResumeLayout(false);
    }
}

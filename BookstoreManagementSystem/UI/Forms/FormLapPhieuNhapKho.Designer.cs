#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class PurchaseImportCreateForm
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _topCard = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow1 = null!;
    private System.Windows.Forms.Label _lblSupplier = null!;
    private System.Windows.Forms.ComboBox _cboSupplier = null!;
    private System.Windows.Forms.Label _lblDate = null!;
    private System.Windows.Forms.DateTimePicker _dtpDate = null!;
    private System.Windows.Forms.Label _lblDueDate = null!;
    private System.Windows.Forms.DateTimePicker _dtpDueDate = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow2 = null!;
    private System.Windows.Forms.Label _lblBook = null!;
    private System.Windows.Forms.ComboBox _cboBook = null!;
    private System.Windows.Forms.Label _lblQty = null!;
    private System.Windows.Forms.NumericUpDown _numQty = null!;
    private System.Windows.Forms.Label _lblCost = null!;
    private System.Windows.Forms.NumericUpDown _numCost = null!;
    private System.Windows.Forms.Button _btnAddLine = null!;
    private System.Windows.Forms.Button _btnRemoveLine = null!;
    private System.Windows.Forms.Panel _spacer = null!;
    private System.Windows.Forms.Panel _gridCard = null!;
    private System.Windows.Forms.DataGridView _gridLines = null!;
    private System.Windows.Forms.Panel _bottomCard = null!;
    private System.Windows.Forms.TextBox _txtNotes = null!;
    private System.Windows.Forms.Label _lblTotal = null!;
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
        _lblCost = new Label();
        _numCost = new NumericUpDown();
        _btnAddLine = new Button();
        _btnRemoveLine = new Button();
        _flow1 = new FlowLayoutPanel();
        _lblSupplier = new Label();
        _cboSupplier = new ComboBox();
        _lblDate = new Label();
        _dtpDate = new DateTimePicker();
        _lblDueDate = new Label();
        _dtpDueDate = new DateTimePicker();
        _spacer = new Panel();
        _gridCard = new Panel();
        _gridLines = new DataGridView();
        _bottomCard = new Panel();
        _txtNotes = new TextBox();
        _lblTotal = new Label();
        _btnSave = new Button();
        _topCard.SuspendLayout();
        _flow2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_numQty).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numCost).BeginInit();
        _flow1.SuspendLayout();
        _gridCard.SuspendLayout();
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
        _topCard.Size = new Size(884, 125);
        _topCard.TabIndex = 0;
        _topCard.Paint += CardPanel_Paint;
        // 
        // _flow2
        // 
        _flow2.Controls.Add(_lblBook);
        _flow2.Controls.Add(_cboBook);
        _flow2.Controls.Add(_lblQty);
        _flow2.Controls.Add(_numQty);
        _flow2.Controls.Add(_lblCost);
        _flow2.Controls.Add(_numCost);
        _flow2.Controls.Add(_btnAddLine);
        _flow2.Controls.Add(_btnRemoveLine);
        _flow2.Dock = DockStyle.Bottom;
        _flow2.Location = new Point(12, 65);
        _flow2.Name = "_flow2";
        _flow2.Size = new Size(860, 48);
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
        _lblBook.Size = new Size(98, 29);
        _lblBook.TabIndex = 0;
        _lblBook.Text = "Chọn sách:";
        // 
        // _cboBook
        // 
        _cboBook.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboBook.FormattingEnabled = true;
        _cboBook.Location = new Point(107, 3);
        _cboBook.Name = "_cboBook";
        _cboBook.Size = new Size(290, 27);
        _cboBook.TabIndex = 1;
        _cboBook.SelectedIndexChanged += CboBook_SelectedIndexChanged;
        // 
        // _lblQty
        // 
        _lblQty.AutoSize = true;
        _lblQty.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblQty.ForeColor = Color.FromArgb(73, 59, 70);
        _lblQty.Location = new Point(403, 0);
        _lblQty.Name = "_lblQty";
        _lblQty.Padding = new Padding(8, 8, 4, 0);
        _lblQty.Size = new Size(43, 29);
        _lblQty.TabIndex = 2;
        _lblQty.Text = "SL:";
        // 
        // _numQty
        // 
        _numQty.Location = new Point(452, 3);
        _numQty.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
        _numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _numQty.Name = "_numQty";
        _numQty.Size = new Size(80, 26);
        _numQty.TabIndex = 3;
        _numQty.Value = new decimal(new int[] { 10, 0, 0, 0 });
        // 
        // _lblCost
        // 
        _lblCost.AutoSize = true;
        _lblCost.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblCost.ForeColor = Color.FromArgb(73, 59, 70);
        _lblCost.Location = new Point(538, 0);
        _lblCost.Name = "_lblCost";
        _lblCost.Padding = new Padding(8, 8, 4, 0);
        _lblCost.Size = new Size(129, 29);
        _lblCost.TabIndex = 4;
        _lblCost.Text = "Đơn giá nhập:";
        // 
        // _numCost
        // 
        _numCost.Location = new Point(673, 3);
        _numCost.Maximum = new decimal(new int[] { 50000000, 0, 0, 0 });
        _numCost.Name = "_numCost";
        _numCost.Size = new Size(120, 26);
        _numCost.TabIndex = 5;
        _numCost.ThousandsSeparator = true;
        _numCost.Value = new decimal(new int[] { 80000, 0, 0, 0 });
        // 
        // _btnAddLine
        // 
        _btnAddLine.BackColor = Color.FromArgb(239, 190, 208);
        _btnAddLine.Cursor = Cursors.Hand;
        _btnAddLine.FlatAppearance.BorderSize = 0;
        _btnAddLine.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 171, 192);
        _btnAddLine.FlatStyle = FlatStyle.Flat;
        _btnAddLine.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnAddLine.ForeColor = Color.White;
        _btnAddLine.Location = new Point(799, 3);
        _btnAddLine.Name = "_btnAddLine";
        _btnAddLine.Size = new Size(110, 36);
        _btnAddLine.TabIndex = 6;
        _btnAddLine.Text = "+ Thêm dòng";
        _btnAddLine.UseMnemonic = false;
        _btnAddLine.UseVisualStyleBackColor = false;
        _btnAddLine.Click += BtnAddLine_Click;
        // 
        // _btnRemoveLine
        // 
        _btnRemoveLine.BackColor = Color.FromArgb(224, 135, 150);
        _btnRemoveLine.Cursor = Cursors.Hand;
        _btnRemoveLine.FlatAppearance.BorderSize = 0;
        _btnRemoveLine.FlatStyle = FlatStyle.Flat;
        _btnRemoveLine.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnRemoveLine.ForeColor = Color.White;
        _btnRemoveLine.Location = new Point(915, 3);
        _btnRemoveLine.Name = "_btnRemoveLine";
        _btnRemoveLine.Size = new Size(95, 36);
        _btnRemoveLine.TabIndex = 7;
        _btnRemoveLine.Text = "Xóa dòng";
        _btnRemoveLine.UseMnemonic = false;
        _btnRemoveLine.UseVisualStyleBackColor = false;
        _btnRemoveLine.Click += BtnRemoveLine_Click;
        // 
        // _flow1
        // 
        _flow1.Controls.Add(_lblSupplier);
        _flow1.Controls.Add(_cboSupplier);
        _flow1.Controls.Add(_lblDate);
        _flow1.Controls.Add(_dtpDate);
        _flow1.Controls.Add(_lblDueDate);
        _flow1.Controls.Add(_dtpDueDate);
        _flow1.Dock = DockStyle.Top;
        _flow1.Location = new Point(12, 12);
        _flow1.Name = "_flow1";
        _flow1.Size = new Size(860, 44);
        _flow1.TabIndex = 1;
        _flow1.WrapContents = false;
        // 
        // _lblSupplier
        // 
        _lblSupplier.AutoSize = true;
        _lblSupplier.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblSupplier.ForeColor = Color.FromArgb(73, 59, 70);
        _lblSupplier.Location = new Point(3, 0);
        _lblSupplier.Name = "_lblSupplier";
        _lblSupplier.Padding = new Padding(0, 8, 6, 0);
        _lblSupplier.Size = new Size(132, 29);
        _lblSupplier.TabIndex = 0;
        _lblSupplier.Text = "Nhà cung cấp *";
        // 
        // _cboSupplier
        // 
        _cboSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboSupplier.FormattingEnabled = true;
        _cboSupplier.Location = new Point(141, 3);
        _cboSupplier.Name = "_cboSupplier";
        _cboSupplier.Size = new Size(280, 27);
        _cboSupplier.TabIndex = 1;
        // 
        // _lblDate
        // 
        _lblDate.AutoSize = true;
        _lblDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblDate.ForeColor = Color.FromArgb(73, 59, 70);
        _lblDate.Location = new Point(427, 0);
        _lblDate.Name = "_lblDate";
        _lblDate.Padding = new Padding(12, 8, 6, 0);
        _lblDate.Size = new Size(116, 29);
        _lblDate.TabIndex = 2;
        _lblDate.Text = "Ngày nhập:";
        // 
        // _dtpDate
        // 
        _dtpDate.Format = DateTimePickerFormat.Short;
        _dtpDate.Location = new Point(549, 3);
        _dtpDate.Name = "_dtpDate";
        _dtpDate.Size = new Size(115, 26);
        _dtpDate.TabIndex = 3;
        // 
        // _lblDueDate
        // 
        _lblDueDate.AutoSize = true;
        _lblDueDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblDueDate.ForeColor = Color.FromArgb(73, 59, 70);
        _lblDueDate.Location = new Point(670, 0);
        _lblDueDate.Name = "_lblDueDate";
        _lblDueDate.Padding = new Padding(12, 8, 6, 0);
        _lblDueDate.Size = new Size(129, 29);
        _lblDueDate.TabIndex = 4;
        _lblDueDate.Text = "Hạn công nợ:";
        // 
        // _dtpDueDate
        // 
        _dtpDueDate.Format = DateTimePickerFormat.Short;
        _dtpDueDate.Location = new Point(805, 3);
        _dtpDueDate.Name = "_dtpDueDate";
        _dtpDueDate.Size = new Size(115, 26);
        _dtpDueDate.TabIndex = 5;
        // 
        // _spacer
        // 
        _spacer.Dock = DockStyle.Top;
        _spacer.Location = new Point(0, 125);
        _spacer.Name = "_spacer";
        _spacer.Size = new Size(884, 10);
        _spacer.TabIndex = 1;
        // 
        // _gridCard
        // 
        _gridCard.BackColor = Color.White;
        _gridCard.Controls.Add(_gridLines);
        _gridCard.Dock = DockStyle.Fill;
        _gridCard.Location = new Point(0, 135);
        _gridCard.Name = "_gridCard";
        _gridCard.Padding = new Padding(1);
        _gridCard.Size = new Size(884, 382);
        _gridCard.TabIndex = 0;
        _gridCard.Paint += CardPanel_Paint;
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
        _gridLines.Size = new Size(882, 380);
        _gridLines.TabIndex = 0;
        // 
        // _bottomCard
        // 
        _bottomCard.BackColor = Color.White;
        _bottomCard.Controls.Add(_txtNotes);
        _bottomCard.Controls.Add(_lblTotal);
        _bottomCard.Controls.Add(_btnSave);
        _bottomCard.Dock = DockStyle.Bottom;
        _bottomCard.Location = new Point(0, 517);
        _bottomCard.Name = "_bottomCard";
        _bottomCard.Padding = new Padding(12);
        _bottomCard.Size = new Size(884, 64);
        _bottomCard.TabIndex = 2;
        _bottomCard.Paint += CardPanel_Paint;
        // 
        // _txtNotes
        // 
        _txtNotes.Location = new Point(14, 18);
        _txtNotes.Name = "_txtNotes";
        _txtNotes.PlaceholderText = "Ghi chú phiếu nhập...";
        _txtNotes.Size = new Size(280, 26);
        _txtNotes.TabIndex = 0;
        // 
        // _lblTotal
        // 
        _lblTotal.AutoSize = true;
        _lblTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblTotal.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTotal.Location = new Point(320, 20);
        _lblTotal.Name = "_lblTotal";
        _lblTotal.Size = new Size(178, 25);
        _lblTotal.TabIndex = 1;
        _lblTotal.Text = "Tổng tiền nhập: 0 đ";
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
        _btnSave.Location = new Point(722, 12);
        _btnSave.Name = "_btnSave";
        _btnSave.Size = new Size(150, 40);
        _btnSave.TabIndex = 2;
        _btnSave.Text = "Lưu phiếu nhập";
        _btnSave.UseMnemonic = false;
        _btnSave.UseVisualStyleBackColor = false;
        _btnSave.Click += BtnSave_Click;
        // 
        // PurchaseImportCreateForm
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        ClientSize = new Size(884, 581);
        Controls.Add(_gridCard);
        Controls.Add(_spacer);
        Controls.Add(_topCard);
        Controls.Add(_bottomCard);
        Name = "PurchaseImportCreateForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Lập phiếu nhập sách từ Nhà cung cấp";
        Load += PurchaseImportCreateForm_Load;
        _topCard.ResumeLayout(false);
        _flow2.ResumeLayout(false);
        _flow2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_numQty).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numCost).EndInit();
        _flow1.ResumeLayout(false);
        _flow1.PerformLayout();
        _gridCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_gridLines).EndInit();
        _bottomCard.ResumeLayout(false);
        _bottomCard.PerformLayout();
        ResumeLayout(false);
    }
}

#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class CashbookView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.Label _lblFrom = null!;
    private System.Windows.Forms.DateTimePicker _dtpFrom = null!;
    private System.Windows.Forms.Label _lblTo = null!;
    private System.Windows.Forms.DateTimePicker _dtpTo = null!;
    private System.Windows.Forms.ComboBox _cboMethod = null!;
    private System.Windows.Forms.Button _btnRun = null!;
    private System.Windows.Forms.Button _btnExport = null!;
    private System.Windows.Forms.Panel _spacer1 = null!;
    private System.Windows.Forms.TableLayoutPanel _kpiRow = null!;
    private System.Windows.Forms.Panel _kpiOpening = null!;
    private System.Windows.Forms.Label _lblValOpening = null!;
    private System.Windows.Forms.Panel _kpiIn = null!;
    private System.Windows.Forms.Label _lblValIn = null!;
    private System.Windows.Forms.Panel _kpiOut = null!;
    private System.Windows.Forms.Label _lblValOut = null!;
    private System.Windows.Forms.Panel _kpiClosing = null!;
    private System.Windows.Forms.Label _lblValClosing = null!;
    private System.Windows.Forms.Panel _spacer2 = null!;
    private System.Windows.Forms.Panel _card = null!;
    private System.Windows.Forms.DataGridView _grid = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        _toolbar = new Panel();
        _flow = new FlowLayoutPanel();
        _lblFrom = new Label();
        _dtpFrom = new DateTimePicker();
        _lblTo = new Label();
        _dtpTo = new DateTimePicker();
        _cboMethod = new ComboBox();
        _btnRun = new Button();
        _btnExport = new Button();
        _spacer1 = new Panel();
        _kpiRow = new TableLayoutPanel();
        _kpiOpening = new Panel();
        _lblValOpening = new Label();
        _kpiOpening_sub = new Label();
        _kpiOpening_title = new Label();
        _kpiOpening_accent = new Panel();
        _kpiIn = new Panel();
        _lblValIn = new Label();
        _kpiIn_sub = new Label();
        _kpiIn_title = new Label();
        _kpiIn_accent = new Panel();
        _kpiOut = new Panel();
        _lblValOut = new Label();
        _kpiOut_sub = new Label();
        _kpiOut_title = new Label();
        _kpiOut_accent = new Panel();
        _kpiClosing = new Panel();
        _lblValClosing = new Label();
        _kpiClosing_sub = new Label();
        _kpiClosing_title = new Label();
        _kpiClosing_accent = new Panel();
        _spacer2 = new Panel();
        _card = new Panel();
        _grid = new DataGridView();
        _toolbar.SuspendLayout();
        _flow.SuspendLayout();
        _kpiRow.SuspendLayout();
        _kpiOpening.SuspendLayout();
        _kpiIn.SuspendLayout();
        _kpiOut.SuspendLayout();
        _kpiClosing.SuspendLayout();
        _card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
        SuspendLayout();
        // 
        // _toolbar
        // 
        _toolbar.BackColor = Color.White;
        _toolbar.BorderStyle = BorderStyle.FixedSingle;
        _toolbar.Controls.Add(_flow);
        _toolbar.Dock = DockStyle.Top;
        _toolbar.Location = new Point(0, 0);
        _toolbar.Name = "_toolbar";
        _toolbar.Padding = new Padding(10);
        _toolbar.Size = new Size(1050, 58);
        _toolbar.TabIndex = 0;
        // 
        // _flow
        // 
        _flow.Controls.Add(_lblFrom);
        _flow.Controls.Add(_dtpFrom);
        _flow.Controls.Add(_lblTo);
        _flow.Controls.Add(_dtpTo);
        _flow.Controls.Add(_cboMethod);
        _flow.Controls.Add(_btnRun);
        _flow.Controls.Add(_btnExport);
        _flow.Dock = DockStyle.Fill;
        _flow.Location = new Point(10, 10);
        _flow.Name = "_flow";
        _flow.Size = new Size(1028, 36);
        _flow.TabIndex = 0;
        _flow.WrapContents = false;
        // 
        // _lblFrom
        // 
        _lblFrom.AutoSize = true;
        _lblFrom.Font = new Font("Segoe UI", 9.5F);
        _lblFrom.ForeColor = Color.FromArgb(73, 59, 70);
        _lblFrom.Location = new Point(3, 0);
        _lblFrom.Name = "_lblFrom";
        _lblFrom.Padding = new Padding(0, 8, 4, 0);
        _lblFrom.Size = new Size(34, 29);
        _lblFrom.TabIndex = 0;
        _lblFrom.Text = "Từ:";
        // 
        // _dtpFrom
        // 
        _dtpFrom.Font = new Font("Segoe UI", 9.5F);
        _dtpFrom.Format = DateTimePickerFormat.Short;
        _dtpFrom.Location = new Point(43, 3);
        _dtpFrom.Name = "_dtpFrom";
        _dtpFrom.Size = new Size(110, 28);
        _dtpFrom.TabIndex = 1;
        // 
        // _lblTo
        // 
        _lblTo.AutoSize = true;
        _lblTo.Font = new Font("Segoe UI", 9.5F);
        _lblTo.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTo.Location = new Point(159, 0);
        _lblTo.Name = "_lblTo";
        _lblTo.Padding = new Padding(8, 8, 4, 0);
        _lblTo.Size = new Size(53, 29);
        _lblTo.TabIndex = 2;
        _lblTo.Text = "Đến:";
        // 
        // _dtpTo
        // 
        _dtpTo.Font = new Font("Segoe UI", 9.5F);
        _dtpTo.Format = DateTimePickerFormat.Short;
        _dtpTo.Location = new Point(218, 3);
        _dtpTo.Name = "_dtpTo";
        _dtpTo.Size = new Size(110, 28);
        _dtpTo.TabIndex = 3;
        // 
        // _cboMethod
        // 
        _cboMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboMethod.Font = new Font("Segoe UI", 9.5F);
        _cboMethod.FormattingEnabled = true;
        _cboMethod.Items.AddRange(new object[] { "Tất cả", "CASH", "BANK_TRANSFER_QR", "BANK_TRANSFER" });
        _cboMethod.Location = new Point(334, 3);
        _cboMethod.Name = "_cboMethod";
        _cboMethod.Size = new Size(140, 28);
        _cboMethod.TabIndex = 4;
        // 
        // _btnRun
        // 
        _btnRun.BackColor = Color.FromArgb(239, 190, 208);
        _btnRun.Cursor = Cursors.Hand;
        _btnRun.FlatAppearance.BorderSize = 0;
        _btnRun.FlatStyle = FlatStyle.Flat;
        _btnRun.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnRun.ForeColor = Color.White;
        _btnRun.Location = new Point(480, 3);
        _btnRun.Name = "_btnRun";
        _btnRun.Size = new Size(110, 34);
        _btnRun.TabIndex = 5;
        _btnRun.Text = "Xem sổ quỹ";
        _btnRun.UseVisualStyleBackColor = false;
        _btnRun.Click += _btnRun_Click;
        // 
        // _btnExport
        // 
        _btnExport.BackColor = Color.White;
        _btnExport.Cursor = Cursors.Hand;
        _btnExport.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnExport.FlatStyle = FlatStyle.Flat;
        _btnExport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnExport.ForeColor = Color.FromArgb(73, 59, 70);
        _btnExport.Location = new Point(596, 3);
        _btnExport.Name = "_btnExport";
        _btnExport.Size = new Size(105, 34);
        _btnExport.TabIndex = 6;
        _btnExport.Text = "Xuất Excel";
        _btnExport.UseVisualStyleBackColor = false;
        _btnExport.Click += _btnExport_Click;
        // 
        // _spacer1
        // 
        _spacer1.Dock = DockStyle.Top;
        _spacer1.Location = new Point(0, 58);
        _spacer1.Name = "_spacer1";
        _spacer1.Size = new Size(1050, 10);
        _spacer1.TabIndex = 1;
        // 
        // _kpiRow
        // 
        _kpiRow.ColumnCount = 4;
        _kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _kpiRow.Controls.Add(_kpiOpening, 0, 0);
        _kpiRow.Controls.Add(_kpiIn, 1, 0);
        _kpiRow.Controls.Add(_kpiOut, 2, 0);
        _kpiRow.Controls.Add(_kpiClosing, 3, 0);
        _kpiRow.Dock = DockStyle.Top;
        _kpiRow.Location = new Point(0, 68);
        _kpiRow.Name = "_kpiRow";
        _kpiRow.RowCount = 1;
        _kpiRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _kpiRow.Size = new Size(1050, 104);
        _kpiRow.TabIndex = 2;
        // 
        // _kpiOpening
        // 
        _kpiOpening.BackColor = Color.White;
        _kpiOpening.BorderStyle = BorderStyle.FixedSingle;
        _kpiOpening.Controls.Add(_lblValOpening);
        _kpiOpening.Controls.Add(_kpiOpening_sub);
        _kpiOpening.Controls.Add(_kpiOpening_title);
        _kpiOpening.Controls.Add(_kpiOpening_accent);
        _kpiOpening.Dock = DockStyle.Fill;
        _kpiOpening.Location = new Point(0, 0);
        _kpiOpening.Margin = new Padding(0, 0, 10, 0);
        _kpiOpening.Name = "_kpiOpening";
        _kpiOpening.Padding = new Padding(10, 6, 10, 6);
        _kpiOpening.Size = new Size(252, 104);
        _kpiOpening.TabIndex = 0;
        // 
        // _lblValOpening
        // 
        _lblValOpening.Dock = DockStyle.Fill;
        _lblValOpening.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValOpening.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValOpening.Location = new Point(10, 29);
        _lblValOpening.Name = "_lblValOpening";
        _lblValOpening.Size = new Size(230, 51);
        _lblValOpening.TabIndex = 0;
        _lblValOpening.Text = "0 đ";
        _lblValOpening.TextAlign = ContentAlignment.MiddleLeft;
        _lblValOpening.UseMnemonic = false;
        // 
        // _kpiOpening_sub
        // 
        _kpiOpening_sub.Dock = DockStyle.Bottom;
        _kpiOpening_sub.Font = new Font("Segoe UI", 8F);
        _kpiOpening_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiOpening_sub.Location = new Point(10, 80);
        _kpiOpening_sub.Name = "_kpiOpening_sub";
        _kpiOpening_sub.Size = new Size(230, 16);
        _kpiOpening_sub.TabIndex = 1;
        _kpiOpening_sub.Text = "Trước kỳ lọc";
        _kpiOpening_sub.UseMnemonic = false;
        // 
        // _kpiOpening_title
        // 
        _kpiOpening_title.Dock = DockStyle.Top;
        _kpiOpening_title.Font = new Font("Segoe UI", 8.5F);
        _kpiOpening_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiOpening_title.Location = new Point(10, 9);
        _kpiOpening_title.Name = "_kpiOpening_title";
        _kpiOpening_title.Size = new Size(230, 20);
        _kpiOpening_title.TabIndex = 2;
        _kpiOpening_title.Text = "Số dư đầu kỳ";
        _kpiOpening_title.UseMnemonic = false;
        // 
        // _kpiOpening_accent
        // 
        _kpiOpening_accent.BackColor = Color.FromArgb(248, 210, 169);
        _kpiOpening_accent.Dock = DockStyle.Top;
        _kpiOpening_accent.Location = new Point(10, 6);
        _kpiOpening_accent.Name = "_kpiOpening_accent";
        _kpiOpening_accent.Size = new Size(230, 3);
        _kpiOpening_accent.TabIndex = 3;
        // 
        // _kpiIn
        // 
        _kpiIn.BackColor = Color.White;
        _kpiIn.BorderStyle = BorderStyle.FixedSingle;
        _kpiIn.Controls.Add(_lblValIn);
        _kpiIn.Controls.Add(_kpiIn_sub);
        _kpiIn.Controls.Add(_kpiIn_title);
        _kpiIn.Controls.Add(_kpiIn_accent);
        _kpiIn.Dock = DockStyle.Fill;
        _kpiIn.Location = new Point(262, 0);
        _kpiIn.Margin = new Padding(0, 0, 10, 0);
        _kpiIn.Name = "_kpiIn";
        _kpiIn.Padding = new Padding(10, 6, 10, 6);
        _kpiIn.Size = new Size(252, 104);
        _kpiIn.TabIndex = 1;
        // 
        // _lblValIn
        // 
        _lblValIn.Dock = DockStyle.Fill;
        _lblValIn.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValIn.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValIn.Location = new Point(10, 29);
        _lblValIn.Name = "_lblValIn";
        _lblValIn.Size = new Size(230, 51);
        _lblValIn.TabIndex = 0;
        _lblValIn.Text = "0 đ";
        _lblValIn.TextAlign = ContentAlignment.MiddleLeft;
        _lblValIn.UseMnemonic = false;
        // 
        // _kpiIn_sub
        // 
        _kpiIn_sub.Dock = DockStyle.Bottom;
        _kpiIn_sub.Font = new Font("Segoe UI", 8F);
        _kpiIn_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiIn_sub.Location = new Point(10, 80);
        _kpiIn_sub.Name = "_kpiIn_sub";
        _kpiIn_sub.Size = new Size(230, 16);
        _kpiIn_sub.TabIndex = 1;
        _kpiIn_sub.Text = "Phiếu thu hiệu lực";
        _kpiIn_sub.UseMnemonic = false;
        // 
        // _kpiIn_title
        // 
        _kpiIn_title.Dock = DockStyle.Top;
        _kpiIn_title.Font = new Font("Segoe UI", 8.5F);
        _kpiIn_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiIn_title.Location = new Point(10, 9);
        _kpiIn_title.Name = "_kpiIn_title";
        _kpiIn_title.Size = new Size(230, 20);
        _kpiIn_title.TabIndex = 2;
        _kpiIn_title.Text = "Tổng thu trong kỳ";
        _kpiIn_title.UseMnemonic = false;
        // 
        // _kpiIn_accent
        // 
        _kpiIn_accent.BackColor = Color.FromArgb(177, 211, 190);
        _kpiIn_accent.Dock = DockStyle.Top;
        _kpiIn_accent.Location = new Point(10, 6);
        _kpiIn_accent.Name = "_kpiIn_accent";
        _kpiIn_accent.Size = new Size(230, 3);
        _kpiIn_accent.TabIndex = 3;
        // 
        // _kpiOut
        // 
        _kpiOut.BackColor = Color.White;
        _kpiOut.BorderStyle = BorderStyle.FixedSingle;
        _kpiOut.Controls.Add(_lblValOut);
        _kpiOut.Controls.Add(_kpiOut_sub);
        _kpiOut.Controls.Add(_kpiOut_title);
        _kpiOut.Controls.Add(_kpiOut_accent);
        _kpiOut.Dock = DockStyle.Fill;
        _kpiOut.Location = new Point(524, 0);
        _kpiOut.Margin = new Padding(0, 0, 10, 0);
        _kpiOut.Name = "_kpiOut";
        _kpiOut.Padding = new Padding(10, 6, 10, 6);
        _kpiOut.Size = new Size(252, 104);
        _kpiOut.TabIndex = 2;
        // 
        // _lblValOut
        // 
        _lblValOut.Dock = DockStyle.Fill;
        _lblValOut.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValOut.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValOut.Location = new Point(10, 29);
        _lblValOut.Name = "_lblValOut";
        _lblValOut.Size = new Size(230, 51);
        _lblValOut.TabIndex = 0;
        _lblValOut.Text = "0 đ";
        _lblValOut.TextAlign = ContentAlignment.MiddleLeft;
        _lblValOut.UseMnemonic = false;
        // 
        // _kpiOut_sub
        // 
        _kpiOut_sub.Dock = DockStyle.Bottom;
        _kpiOut_sub.Font = new Font("Segoe UI", 8F);
        _kpiOut_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiOut_sub.Location = new Point(10, 80);
        _kpiOut_sub.Name = "_kpiOut_sub";
        _kpiOut_sub.Size = new Size(230, 16);
        _kpiOut_sub.TabIndex = 1;
        _kpiOut_sub.Text = "Phiếu chi hiệu lực";
        _kpiOut_sub.UseMnemonic = false;
        // 
        // _kpiOut_title
        // 
        _kpiOut_title.Dock = DockStyle.Top;
        _kpiOut_title.Font = new Font("Segoe UI", 8.5F);
        _kpiOut_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiOut_title.Location = new Point(10, 9);
        _kpiOut_title.Name = "_kpiOut_title";
        _kpiOut_title.Size = new Size(230, 20);
        _kpiOut_title.TabIndex = 2;
        _kpiOut_title.Text = "Tổng chi trong kỳ";
        _kpiOut_title.UseMnemonic = false;
        // 
        // _kpiOut_accent
        // 
        _kpiOut_accent.BackColor = Color.FromArgb(224, 135, 150);
        _kpiOut_accent.Dock = DockStyle.Top;
        _kpiOut_accent.Location = new Point(10, 6);
        _kpiOut_accent.Name = "_kpiOut_accent";
        _kpiOut_accent.Size = new Size(230, 3);
        _kpiOut_accent.TabIndex = 3;
        // 
        // _kpiClosing
        // 
        _kpiClosing.BackColor = Color.White;
        _kpiClosing.BorderStyle = BorderStyle.FixedSingle;
        _kpiClosing.Controls.Add(_lblValClosing);
        _kpiClosing.Controls.Add(_kpiClosing_sub);
        _kpiClosing.Controls.Add(_kpiClosing_title);
        _kpiClosing.Controls.Add(_kpiClosing_accent);
        _kpiClosing.Dock = DockStyle.Fill;
        _kpiClosing.Location = new Point(786, 0);
        _kpiClosing.Margin = new Padding(0);
        _kpiClosing.Name = "_kpiClosing";
        _kpiClosing.Padding = new Padding(10, 6, 10, 6);
        _kpiClosing.Size = new Size(264, 104);
        _kpiClosing.TabIndex = 3;
        // 
        // _lblValClosing
        // 
        _lblValClosing.Dock = DockStyle.Fill;
        _lblValClosing.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValClosing.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValClosing.Location = new Point(10, 29);
        _lblValClosing.Name = "_lblValClosing";
        _lblValClosing.Size = new Size(242, 51);
        _lblValClosing.TabIndex = 0;
        _lblValClosing.Text = "0 đ";
        _lblValClosing.TextAlign = ContentAlignment.MiddleLeft;
        _lblValClosing.UseMnemonic = false;
        // 
        // _kpiClosing_sub
        // 
        _kpiClosing_sub.Dock = DockStyle.Bottom;
        _kpiClosing_sub.Font = new Font("Segoe UI", 8F);
        _kpiClosing_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiClosing_sub.Location = new Point(10, 80);
        _kpiClosing_sub.Name = "_kpiClosing_sub";
        _kpiClosing_sub.Size = new Size(242, 16);
        _kpiClosing_sub.TabIndex = 1;
        _kpiClosing_sub.Text = "Đầu kỳ + Thu - Chi";
        _kpiClosing_sub.UseMnemonic = false;
        // 
        // _kpiClosing_title
        // 
        _kpiClosing_title.Dock = DockStyle.Top;
        _kpiClosing_title.Font = new Font("Segoe UI", 8.5F);
        _kpiClosing_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiClosing_title.Location = new Point(10, 9);
        _kpiClosing_title.Name = "_kpiClosing_title";
        _kpiClosing_title.Size = new Size(242, 20);
        _kpiClosing_title.TabIndex = 2;
        _kpiClosing_title.Text = "Số dư cuối kỳ";
        _kpiClosing_title.UseMnemonic = false;
        // 
        // _kpiClosing_accent
        // 
        _kpiClosing_accent.BackColor = Color.FromArgb(239, 190, 208);
        _kpiClosing_accent.Dock = DockStyle.Top;
        _kpiClosing_accent.Location = new Point(10, 6);
        _kpiClosing_accent.Name = "_kpiClosing_accent";
        _kpiClosing_accent.Size = new Size(242, 3);
        _kpiClosing_accent.TabIndex = 3;
        // 
        // _spacer2
        // 
        _spacer2.Dock = DockStyle.Top;
        _spacer2.Location = new Point(0, 172);
        _spacer2.Name = "_spacer2";
        _spacer2.Size = new Size(1050, 10);
        _spacer2.TabIndex = 3;
        // 
        // _card
        // 
        _card.BackColor = Color.White;
        _card.BorderStyle = BorderStyle.FixedSingle;
        _card.Controls.Add(_grid);
        _card.Dock = DockStyle.Fill;
        _card.Location = new Point(0, 182);
        _card.Name = "_card";
        _card.Padding = new Padding(1);
        _card.Size = new Size(1050, 438);
        _card.TabIndex = 4;
        // 
        // _grid
        // 
        _grid.AllowUserToAddRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.765218F);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        _grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        _grid.ColumnHeadersHeight = 28;
        _grid.Dock = DockStyle.Fill;
        _grid.EnableHeadersVisualStyles = false;
        _grid.Location = new Point(1, 1);
        _grid.Name = "_grid";
        _grid.ReadOnly = true;
        _grid.RowHeadersVisible = false;
        _grid.RowHeadersWidth = 49;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Size = new Size(1046, 434);
        _grid.TabIndex = 0;
        // 
        // CashbookView
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_card);
        Controls.Add(_spacer2);
        Controls.Add(_kpiRow);
        Controls.Add(_spacer1);
        Controls.Add(_toolbar);
        Name = "CashbookView";
        Size = new Size(1050, 620);
        _toolbar.ResumeLayout(false);
        _flow.ResumeLayout(false);
        _flow.PerformLayout();
        _kpiRow.ResumeLayout(false);
        _kpiOpening.ResumeLayout(false);
        _kpiIn.ResumeLayout(false);
        _kpiOut.ResumeLayout(false);
        _kpiClosing.ResumeLayout(false);
        _card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        ResumeLayout(false);
    }
    private Label _kpiOpening_sub;
    private Label _kpiOpening_title;
    private Panel _kpiOpening_accent;
    private Label _kpiIn_sub;
    private Label _kpiIn_title;
    private Panel _kpiIn_accent;
    private Label _kpiOut_sub;
    private Label _kpiOut_title;
    private Panel _kpiOut_accent;
    private Label _kpiClosing_sub;
    private Label _kpiClosing_title;
    private Panel _kpiClosing_accent;
}

#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class AccountingReportView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.ComboBox _cboReport = null!;
    private System.Windows.Forms.Label _lblFrom = null!;
    private System.Windows.Forms.DateTimePicker _dtpFrom = null!;
    private System.Windows.Forms.Label _lblTo = null!;
    private System.Windows.Forms.DateTimePicker _dtpTo = null!;
    private System.Windows.Forms.Button _btnRun = null!;
    private System.Windows.Forms.Button _btnExcel = null!;
    private System.Windows.Forms.Button _btnPdf = null!;
    private System.Windows.Forms.Panel _spacer1 = null!;
    private System.Windows.Forms.Panel _chart = null!;
    private System.Windows.Forms.Panel _spacer2 = null!;
    private System.Windows.Forms.Panel _gridCard = null!;
    private System.Windows.Forms.DataGridView _grid = null!;
    private System.Windows.Forms.Label _lblFooter = null!;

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
        _cboReport = new ComboBox();
        _lblFrom = new Label();
        _dtpFrom = new DateTimePicker();
        _lblTo = new Label();
        _dtpTo = new DateTimePicker();
        _btnRun = new Button();
        _btnExcel = new Button();
        _btnPdf = new Button();
        _spacer1 = new Panel();
        _chart = new Panel();
        _spacer2 = new Panel();
        _gridCard = new Panel();
        _grid = new DataGridView();
        _lblFooter = new Label();
        _toolbar.SuspendLayout();
        _flow.SuspendLayout();
        _gridCard.SuspendLayout();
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
        _toolbar.Size = new Size(953, 60);
        _toolbar.TabIndex = 0;
        // 
        // _flow
        // 
        _flow.Controls.Add(_cboReport);
        _flow.Controls.Add(_lblFrom);
        _flow.Controls.Add(_dtpFrom);
        _flow.Controls.Add(_lblTo);
        _flow.Controls.Add(_dtpTo);
        _flow.Controls.Add(_btnRun);
        _flow.Controls.Add(_btnExcel);
        _flow.Controls.Add(_btnPdf);
        _flow.Dock = DockStyle.Fill;
        _flow.Location = new Point(10, 10);
        _flow.Name = "_flow";
        _flow.Size = new Size(931, 38);
        _flow.TabIndex = 0;
        _flow.WrapContents = false;
        // 
        // _cboReport
        // 
        _cboReport.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboReport.Font = new Font("Segoe UI", 9.5F);
        _cboReport.FormattingEnabled = true;
        _cboReport.Items.AddRange(new object[] { "Thu chi tổng hợp", "Công nợ nhà cung cấp", "Nhập hàng & Thanh toán NCC" });
        _cboReport.Location = new Point(3, 3);
        _cboReport.Name = "_cboReport";
        _cboReport.Size = new Size(230, 28);
        _cboReport.TabIndex = 0;
        _cboReport.SelectedIndexChanged += _cboReport_SelectedIndexChanged;
        // 
        // _lblFrom
        // 
        _lblFrom.AutoSize = true;
        _lblFrom.Font = new Font("Segoe UI", 9.5F);
        _lblFrom.ForeColor = Color.FromArgb(73, 59, 70);
        _lblFrom.Location = new Point(239, 0);
        _lblFrom.Name = "_lblFrom";
        _lblFrom.Padding = new Padding(8, 8, 4, 0);
        _lblFrom.Size = new Size(42, 29);
        _lblFrom.TabIndex = 1;
        _lblFrom.Text = "Từ:";
        // 
        // _dtpFrom
        // 
        _dtpFrom.Font = new Font("Segoe UI", 9.5F);
        _dtpFrom.Format = DateTimePickerFormat.Short;
        _dtpFrom.Location = new Point(287, 3);
        _dtpFrom.Name = "_dtpFrom";
        _dtpFrom.Size = new Size(110, 28);
        _dtpFrom.TabIndex = 2;
        _dtpFrom.ValueChanged += _dtpRange_ValueChanged;
        // 
        // _lblTo
        // 
        _lblTo.AutoSize = true;
        _lblTo.Font = new Font("Segoe UI", 9.5F);
        _lblTo.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTo.Location = new Point(403, 0);
        _lblTo.Name = "_lblTo";
        _lblTo.Padding = new Padding(6, 8, 4, 0);
        _lblTo.Size = new Size(51, 29);
        _lblTo.TabIndex = 3;
        _lblTo.Text = "Đến:";
        // 
        // _dtpTo
        // 
        _dtpTo.Font = new Font("Segoe UI", 9.5F);
        _dtpTo.Format = DateTimePickerFormat.Short;
        _dtpTo.Location = new Point(460, 3);
        _dtpTo.Name = "_dtpTo";
        _dtpTo.Size = new Size(110, 28);
        _dtpTo.TabIndex = 4;
        _dtpTo.ValueChanged += _dtpRange_ValueChanged;
        // 
        // _btnRun
        // 
        _btnRun.BackColor = Color.FromArgb(239, 190, 208);
        _btnRun.Cursor = Cursors.Hand;
        _btnRun.FlatAppearance.BorderSize = 0;
        _btnRun.FlatStyle = FlatStyle.Flat;
        _btnRun.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnRun.ForeColor = Color.White;
        _btnRun.Location = new Point(576, 3);
        _btnRun.Name = "_btnRun";
        _btnRun.Size = new Size(142, 34);
        _btnRun.TabIndex = 5;
        _btnRun.Text = "Xem báo cáo";
        _btnRun.UseVisualStyleBackColor = false;
        _btnRun.Click += _btnRun_Click;
        // 
        // _btnExcel
        // 
        _btnExcel.BackColor = Color.White;
        _btnExcel.Cursor = Cursors.Hand;
        _btnExcel.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnExcel.FlatStyle = FlatStyle.Flat;
        _btnExcel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnExcel.ForeColor = Color.FromArgb(73, 59, 70);
        _btnExcel.Location = new Point(724, 3);
        _btnExcel.Name = "_btnExcel";
        _btnExcel.Size = new Size(100, 34);
        _btnExcel.TabIndex = 6;
        _btnExcel.Text = "Xuất Excel";
        _btnExcel.UseVisualStyleBackColor = false;
        _btnExcel.Click += _btnExcel_Click;
        // 
        // _btnPdf
        // 
        _btnPdf.BackColor = Color.White;
        _btnPdf.Cursor = Cursors.Hand;
        _btnPdf.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnPdf.FlatStyle = FlatStyle.Flat;
        _btnPdf.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnPdf.ForeColor = Color.FromArgb(73, 59, 70);
        _btnPdf.Location = new Point(830, 3);
        _btnPdf.Name = "_btnPdf";
        _btnPdf.Size = new Size(95, 34);
        _btnPdf.TabIndex = 7;
        _btnPdf.Text = "Xuất PDF";
        _btnPdf.UseVisualStyleBackColor = false;
        _btnPdf.Click += _btnPdf_Click;
        // 
        // _spacer1
        // 
        _spacer1.Dock = DockStyle.Top;
        _spacer1.Location = new Point(0, 60);
        _spacer1.Name = "_spacer1";
        _spacer1.Size = new Size(953, 10);
        _spacer1.TabIndex = 1;
        // 
        // _chart
        // 
        _chart.BackColor = Color.White;
        _chart.BorderStyle = BorderStyle.FixedSingle;
        _chart.Dock = DockStyle.Top;
        _chart.Location = new Point(0, 70);
        _chart.Name = "_chart";
        _chart.Size = new Size(953, 215);
        _chart.TabIndex = 2;
        _chart.Paint += _chart_Paint;
        _chart.Resize += _chart_Resize;
        // 
        // _spacer2
        // 
        _spacer2.Dock = DockStyle.Top;
        _spacer2.Location = new Point(0, 285);
        _spacer2.Name = "_spacer2";
        _spacer2.Size = new Size(953, 10);
        _spacer2.TabIndex = 3;
        // 
        // _gridCard
        // 
        _gridCard.BackColor = Color.White;
        _gridCard.BorderStyle = BorderStyle.FixedSingle;
        _gridCard.Controls.Add(_grid);
        _gridCard.Controls.Add(_lblFooter);
        _gridCard.Dock = DockStyle.Fill;
        _gridCard.Location = new Point(0, 295);
        _gridCard.Name = "_gridCard";
        _gridCard.Padding = new Padding(1);
        _gridCard.Size = new Size(953, 347);
        _gridCard.TabIndex = 4;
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
        _grid.Size = new Size(949, 307);
        _grid.TabIndex = 0;
        // 
        // _lblFooter
        // 
        _lblFooter.Dock = DockStyle.Bottom;
        _lblFooter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblFooter.ForeColor = Color.FromArgb(145, 128, 140);
        _lblFooter.Location = new Point(1, 308);
        _lblFooter.Name = "_lblFooter";
        _lblFooter.Padding = new Padding(8, 4, 8, 4);
        _lblFooter.Size = new Size(949, 36);
        _lblFooter.TabIndex = 1;
        _lblFooter.Text = "Số dòng dữ liệu: 0";
        // 
        // AccountingReportView
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_gridCard);
        Controls.Add(_spacer2);
        Controls.Add(_chart);
        Controls.Add(_spacer1);
        Controls.Add(_toolbar);
        Name = "AccountingReportView";
        Size = new Size(953, 642);
        _toolbar.ResumeLayout(false);
        _flow.ResumeLayout(false);
        _flow.PerformLayout();
        _gridCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        ResumeLayout(false);
    }
}

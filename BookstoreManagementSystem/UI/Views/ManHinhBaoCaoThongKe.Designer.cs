#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class ReportsView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.ComboBox _cboReportType = null!;
    private System.Windows.Forms.Label _lblFrom = null!;
    private System.Windows.Forms.DateTimePicker _dtpFrom = null!;
    private System.Windows.Forms.Label _lblTo = null!;
    private System.Windows.Forms.DateTimePicker _dtpTo = null!;
    private System.Windows.Forms.Button _btnRun = null!;
    private System.Windows.Forms.Button _btnExcel = null!;
    private System.Windows.Forms.Button _btnPdf = null!;
    private System.Windows.Forms.Panel _spacer = null!;
    private System.Windows.Forms.Panel _card = null!;
    private System.Windows.Forms.DataGridView _grid = null!;
    private System.Windows.Forms.Label _lblSummary = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this._toolbar = new System.Windows.Forms.Panel();
        this._flow = new System.Windows.Forms.FlowLayoutPanel();
        this._cboReportType = new System.Windows.Forms.ComboBox();
        this._lblFrom = new System.Windows.Forms.Label();
        this._dtpFrom = new System.Windows.Forms.DateTimePicker();
        this._lblTo = new System.Windows.Forms.Label();
        this._dtpTo = new System.Windows.Forms.DateTimePicker();
        this._btnRun = new System.Windows.Forms.Button();
        this._btnExcel = new System.Windows.Forms.Button();
        this._btnPdf = new System.Windows.Forms.Button();
        this._spacer = new System.Windows.Forms.Panel();
        this._card = new System.Windows.Forms.Panel();
        this._grid = new System.Windows.Forms.DataGridView();
        this._lblSummary = new System.Windows.Forms.Label();
        this._toolbar.SuspendLayout();
        this._flow.SuspendLayout();
        this._card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
        this.SuspendLayout();
        // 
        // _toolbar
        // 
        this._toolbar.BackColor = System.Drawing.Color.White;
        this._toolbar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._toolbar.Controls.Add(this._flow);
        this._toolbar.Dock = System.Windows.Forms.DockStyle.Top;
        this._toolbar.Location = new System.Drawing.Point(0, 0);
        this._toolbar.MinimumSize = new System.Drawing.Size(0, 62);
        this._toolbar.Name = "_toolbar";
        this._toolbar.Padding = new System.Windows.Forms.Padding(12);
        this._toolbar.Size = new System.Drawing.Size(1000, 62);
        this._toolbar.TabIndex = 0;
        // 
        // _flow
        // 
        this._flow.AutoSize = true;
        this._flow.Controls.Add(this._cboReportType);
        this._flow.Controls.Add(this._lblFrom);
        this._flow.Controls.Add(this._dtpFrom);
        this._flow.Controls.Add(this._lblTo);
        this._flow.Controls.Add(this._dtpTo);
        this._flow.Controls.Add(this._btnRun);
        this._flow.Controls.Add(this._btnExcel);
        this._flow.Controls.Add(this._btnPdf);
        this._flow.Dock = System.Windows.Forms.DockStyle.Fill;
        this._flow.Location = new System.Drawing.Point(12, 12);
        this._flow.Name = "_flow";
        this._flow.Size = new System.Drawing.Size(974, 36);
        this._flow.TabIndex = 0;
        // 
        // _cboReportType
        // 
        this._cboReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboReportType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._cboReportType.FormattingEnabled = true;
        this._cboReportType.Items.AddRange(new object[] { "Thống kê doanh thu bán hàng", "Top sách bán chạy", "Thống kê khách hàng VIP" });
        this._cboReportType.Location = new System.Drawing.Point(3, 3);
        this._cboReportType.Name = "_cboReportType";
        this._cboReportType.Size = new System.Drawing.Size(220, 29);
        this._cboReportType.TabIndex = 0;
        this._cboReportType.SelectedIndexChanged += new System.EventHandler(this._cboReportType_SelectedIndexChanged);
        // 
        // _lblFrom
        // 
        this._lblFrom.AutoSize = true;
        this._lblFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._lblFrom.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblFrom.Location = new System.Drawing.Point(229, 0);
        this._lblFrom.Name = "_lblFrom";
        this._lblFrom.Padding = new System.Windows.Forms.Padding(6, 8, 2, 0);
        this._lblFrom.Size = new System.Drawing.Size(37, 29);
        this._lblFrom.TabIndex = 1;
        this._lblFrom.Text = "Từ:";
        // 
        // _dtpFrom
        // 
        this._dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpFrom.Location = new System.Drawing.Point(272, 3);
        this._dtpFrom.Name = "_dtpFrom";
        this._dtpFrom.Size = new System.Drawing.Size(115, 29);
        this._dtpFrom.TabIndex = 2;
        this._dtpFrom.ValueChanged += new System.EventHandler(this._dtpRange_ValueChanged);
        // 
        // _lblTo
        // 
        this._lblTo.AutoSize = true;
        this._lblTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._lblTo.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblTo.Location = new System.Drawing.Point(393, 0);
        this._lblTo.Name = "_lblTo";
        this._lblTo.Padding = new System.Windows.Forms.Padding(6, 8, 2, 0);
        this._lblTo.Size = new System.Drawing.Size(44, 29);
        this._lblTo.TabIndex = 3;
        this._lblTo.Text = "Đến:";
        // 
        // _dtpTo
        // 
        this._dtpTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpTo.Location = new System.Drawing.Point(443, 3);
        this._dtpTo.Name = "_dtpTo";
        this._dtpTo.Size = new System.Drawing.Size(115, 29);
        this._dtpTo.TabIndex = 4;
        this._dtpTo.ValueChanged += new System.EventHandler(this._dtpRange_ValueChanged);
        // 
        // _btnRun
        // 
        this._btnRun.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnRun.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnRun.FlatAppearance.BorderSize = 0;
        this._btnRun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnRun.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnRun.ForeColor = System.Drawing.Color.White;
        this._btnRun.Location = new System.Drawing.Point(564, 3);
        this._btnRun.Name = "_btnRun";
        this._btnRun.Size = new System.Drawing.Size(120, 34);
        this._btnRun.TabIndex = 5;
        this._btnRun.Text = "Xem báo cáo";
        this._btnRun.UseVisualStyleBackColor = false;
        this._btnRun.Click += new System.EventHandler(this._btnRun_Click);
        // 
        // _btnExcel
        // 
        this._btnExcel.BackColor = System.Drawing.Color.White;
        this._btnExcel.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnExcel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnExcel.FlatAppearance.BorderSize = 1;
        this._btnExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnExcel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnExcel.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnExcel.Location = new System.Drawing.Point(690, 3);
        this._btnExcel.Name = "_btnExcel";
        this._btnExcel.Size = new System.Drawing.Size(105, 34);
        this._btnExcel.TabIndex = 6;
        this._btnExcel.Text = "Xuất Excel";
        this._btnExcel.UseVisualStyleBackColor = false;
        this._btnExcel.Click += new System.EventHandler(this._btnExcel_Click);
        // 
        // _btnPdf
        // 
        this._btnPdf.BackColor = System.Drawing.Color.White;
        this._btnPdf.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnPdf.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnPdf.FlatAppearance.BorderSize = 1;
        this._btnPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnPdf.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnPdf.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnPdf.Location = new System.Drawing.Point(801, 3);
        this._btnPdf.Name = "_btnPdf";
        this._btnPdf.Size = new System.Drawing.Size(100, 34);
        this._btnPdf.TabIndex = 7;
        this._btnPdf.Text = "Xuất PDF";
        this._btnPdf.UseVisualStyleBackColor = false;
        this._btnPdf.Click += new System.EventHandler(this._btnPdf_Click);
        // 
        // _spacer
        // 
        this._spacer.Dock = System.Windows.Forms.DockStyle.Top;
        this._spacer.Location = new System.Drawing.Point(0, 62);
        this._spacer.Name = "_spacer";
        this._spacer.Size = new System.Drawing.Size(1000, 12);
        this._spacer.TabIndex = 1;
        // 
        // _card
        // 
        this._card.BackColor = System.Drawing.Color.White;
        this._card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._card.Controls.Add(this._grid);
        this._card.Controls.Add(this._lblSummary);
        this._card.Dock = System.Windows.Forms.DockStyle.Fill;
        this._card.Location = new System.Drawing.Point(0, 74);
        this._card.Name = "_card";
        this._card.Padding = new System.Windows.Forms.Padding(1);
        this._card.Size = new System.Drawing.Size(1000, 526);
        this._card.TabIndex = 2;
        // 
        // _grid
        // 
        this._grid.AllowUserToAddRows = false;
        this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this._grid.BackgroundColor = System.Drawing.Color.White;
        this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this._grid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._grid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
        this._grid.EnableHeadersVisualStyles = false;
        this._grid.Location = new System.Drawing.Point(1, 1);
        this._grid.Name = "_grid";
        this._grid.ReadOnly = true;
        this._grid.RowHeadersVisible = false;
        this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this._grid.Size = new System.Drawing.Size(996, 495);
        this._grid.TabIndex = 0;
        // 
        // _lblSummary
        // 
        this._lblSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._lblSummary.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblSummary.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblSummary.Location = new System.Drawing.Point(1, 496);
        this._lblSummary.Name = "_lblSummary";
        this._lblSummary.Padding = new System.Windows.Forms.Padding(0, 0, 12, 0);
        this._lblSummary.Size = new System.Drawing.Size(996, 28);
        this._lblSummary.TabIndex = 1;
        this._lblSummary.Text = "Số bản ghi: 0";
        this._lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // ReportsView
        // 
        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.Controls.Add(this._card);
        this.Controls.Add(this._spacer);
        this.Controls.Add(this._toolbar);
        this.Name = "ReportsView";
        this.Size = new System.Drawing.Size(1000, 600);
        this._toolbar.ResumeLayout(false);
        this._toolbar.PerformLayout();
        this._flow.ResumeLayout(false);
        this._flow.PerformLayout();
        this._card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
        this.ResumeLayout(false);
    }
}

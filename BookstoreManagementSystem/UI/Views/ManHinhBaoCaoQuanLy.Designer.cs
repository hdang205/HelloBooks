#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class ManagerReportView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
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
    private System.Windows.Forms.Label _lblNote = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this._toolbar = new System.Windows.Forms.Panel();
        this._flow = new System.Windows.Forms.FlowLayoutPanel();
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
        this._lblNote = new System.Windows.Forms.Label();
        this._toolbar.SuspendLayout();
        this._flow.SuspendLayout();
        this._card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
        this.SuspendLayout();

        this._toolbar.BackColor = System.Drawing.Color.White;
        this._toolbar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._toolbar.Controls.Add(this._flow);
        this._toolbar.Dock = System.Windows.Forms.DockStyle.Top;
        this._toolbar.Name = "_toolbar";
        this._toolbar.Padding = new System.Windows.Forms.Padding(10);
        this._toolbar.Size = new System.Drawing.Size(1000, 60);

        this._flow.Controls.Add(this._lblFrom);
        this._flow.Controls.Add(this._dtpFrom);
        this._flow.Controls.Add(this._lblTo);
        this._flow.Controls.Add(this._dtpTo);
        this._flow.Controls.Add(this._btnRun);
        this._flow.Controls.Add(this._btnExcel);
        this._flow.Controls.Add(this._btnPdf);
        this._flow.Dock = System.Windows.Forms.DockStyle.Fill;
        this._flow.Name = "_flow";
        this._flow.WrapContents = false;

        this._lblFrom.AutoSize = true;
        this._lblFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._lblFrom.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblFrom.Name = "_lblFrom";
        this._lblFrom.Padding = new System.Windows.Forms.Padding(0, 8, 4, 0);
        this._lblFrom.Text = "Từ:";

        this._dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpFrom.Name = "_dtpFrom";
        this._dtpFrom.Size = new System.Drawing.Size(110, 29);

        this._lblTo.AutoSize = true;
        this._lblTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._lblTo.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblTo.Name = "_lblTo";
        this._lblTo.Padding = new System.Windows.Forms.Padding(8, 8, 4, 0);
        this._lblTo.Text = "Đến:";

        this._dtpTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpTo.Name = "_dtpTo";
        this._dtpTo.Size = new System.Drawing.Size(110, 29);

        this._btnRun.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnRun.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnRun.FlatAppearance.BorderSize = 0;
        this._btnRun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnRun.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnRun.ForeColor = System.Drawing.Color.White;
        this._btnRun.Name = "_btnRun";
        this._btnRun.Size = new System.Drawing.Size(110, 34);
        this._btnRun.Text = "Xem báo cáo";
        this._btnRun.UseVisualStyleBackColor = false;
        this._btnRun.Click += new System.EventHandler(this._btnRun_Click);

        this._btnExcel.BackColor = System.Drawing.Color.White;
        this._btnExcel.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnExcel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnExcel.FlatAppearance.BorderSize = 1;
        this._btnExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnExcel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnExcel.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnExcel.Name = "_btnExcel";
        this._btnExcel.Size = new System.Drawing.Size(100, 34);
        this._btnExcel.Text = "Xuất Excel";
        this._btnExcel.UseVisualStyleBackColor = false;
        this._btnExcel.Click += new System.EventHandler(this._btnExcel_Click);

        this._btnPdf.BackColor = System.Drawing.Color.White;
        this._btnPdf.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnPdf.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnPdf.FlatAppearance.BorderSize = 1;
        this._btnPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnPdf.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnPdf.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnPdf.Name = "_btnPdf";
        this._btnPdf.Size = new System.Drawing.Size(95, 34);
        this._btnPdf.Text = "Xuất PDF";
        this._btnPdf.UseVisualStyleBackColor = false;
        this._btnPdf.Click += new System.EventHandler(this._btnPdf_Click);

        this._spacer.Dock = System.Windows.Forms.DockStyle.Top;
        this._spacer.Height = 10;
        this._spacer.Name = "_spacer";

        this._grid.AllowUserToAddRows = false;
        this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this._grid.BackgroundColor = System.Drawing.Color.White;
        this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this._grid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._grid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
        this._grid.EnableHeadersVisualStyles = false;
        this._grid.Name = "_grid";
        this._grid.ReadOnly = true;
        this._grid.RowHeadersVisible = false;
        this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        this._lblNote.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._lblNote.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblNote.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblNote.Height = 28;
        this._lblNote.Name = "_lblNote";
        this._lblNote.Padding = new System.Windows.Forms.Padding(8, 4, 8, 0);
        this._lblNote.Text = "Tổng số dòng dữ liệu: 0";

        this._card.BackColor = System.Drawing.Color.White;
        this._card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._card.Controls.Add(this._grid);
        this._card.Controls.Add(this._lblNote);
        this._card.Dock = System.Windows.Forms.DockStyle.Fill;
        this._card.Name = "_card";
        this._card.Padding = new System.Windows.Forms.Padding(1);

        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.Controls.Add(this._card);
        this.Controls.Add(this._spacer);
        this.Controls.Add(this._toolbar);
        this.Name = "ManagerReportView";
        this.Size = new System.Drawing.Size(1000, 600);

        this._toolbar.ResumeLayout(false);
        this._flow.ResumeLayout(false);
        this._flow.PerformLayout();
        this._card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
        this.ResumeLayout(false);
    }
}

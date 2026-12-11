#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class PaymentReconciliationView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.DateTimePicker _dtpFrom = null!;
    private System.Windows.Forms.DateTimePicker _dtpTo = null!;
    private System.Windows.Forms.ComboBox _cboMethod = null!;
    private System.Windows.Forms.ComboBox _cboStatus = null!;
    private System.Windows.Forms.Button _btnFilter = null!;
    private System.Windows.Forms.Button _btnReconcile = null!;
    private System.Windows.Forms.Button _btnExport = null!;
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
        this._dtpFrom = new System.Windows.Forms.DateTimePicker();
        this._dtpTo = new System.Windows.Forms.DateTimePicker();
        this._cboMethod = new System.Windows.Forms.ComboBox();
        this._cboStatus = new System.Windows.Forms.ComboBox();
        this._btnFilter = new System.Windows.Forms.Button();
        this._btnReconcile = new System.Windows.Forms.Button();
        this._btnExport = new System.Windows.Forms.Button();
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
        this._toolbar.Name = "_toolbar";
        this._toolbar.Padding = new System.Windows.Forms.Padding(10);
        this._toolbar.Size = new System.Drawing.Size(1050, 62);
        this._toolbar.TabIndex = 0;
        // 
        // _flow
        // 
        this._flow.Controls.Add(this._dtpFrom);
        this._flow.Controls.Add(this._dtpTo);
        this._flow.Controls.Add(this._cboMethod);
        this._flow.Controls.Add(this._cboStatus);
        this._flow.Controls.Add(this._btnFilter);
        this._flow.Controls.Add(this._btnReconcile);
        this._flow.Controls.Add(this._btnExport);
        this._flow.Dock = System.Windows.Forms.DockStyle.Fill;
        this._flow.Location = new System.Drawing.Point(10, 10);
        this._flow.Name = "_flow";
        this._flow.Size = new System.Drawing.Size(1028, 40);
        this._flow.TabIndex = 0;
        this._flow.WrapContents = false;
        // 
        // _dtpFrom
        // 
        this._dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpFrom.Location = new System.Drawing.Point(3, 3);
        this._dtpFrom.Name = "_dtpFrom";
        this._dtpFrom.Size = new System.Drawing.Size(110, 29);
        this._dtpFrom.TabIndex = 0;
        // 
        // _dtpTo
        // 
        this._dtpTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpTo.Location = new System.Drawing.Point(119, 3);
        this._dtpTo.Name = "_dtpTo";
        this._dtpTo.Size = new System.Drawing.Size(110, 29);
        this._dtpTo.TabIndex = 1;
        // 
        // _cboMethod
        // 
        this._cboMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._cboMethod.FormattingEnabled = true;
        this._cboMethod.Items.AddRange(new object[] { "Tất cả", "CASH", "BANK_TRANSFER_QR" });
        this._cboMethod.Location = new System.Drawing.Point(235, 3);
        this._cboMethod.Name = "_cboMethod";
        this._cboMethod.Size = new System.Drawing.Size(140, 29);
        this._cboMethod.TabIndex = 2;
        this._cboMethod.SelectedIndexChanged += new System.EventHandler(this._cboMethod_SelectedIndexChanged);
        // 
        // _cboStatus
        // 
        this._cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._cboStatus.FormattingEnabled = true;
        this._cboStatus.Items.AddRange(new object[] { "Tất cả", "PENDING", "MATCHED", "DISCREPANCY" });
        this._cboStatus.Location = new System.Drawing.Point(381, 3);
        this._cboStatus.Name = "_cboStatus";
        this._cboStatus.Size = new System.Drawing.Size(145, 29);
        this._cboStatus.TabIndex = 3;
        this._cboStatus.SelectedIndexChanged += new System.EventHandler(this._cboStatus_SelectedIndexChanged);
        // 
        // _btnFilter
        // 
        this._btnFilter.BackColor = System.Drawing.Color.White;
        this._btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnFilter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnFilter.FlatAppearance.BorderSize = 1;
        this._btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnFilter.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnFilter.Location = new System.Drawing.Point(532, 3);
        this._btnFilter.Name = "_btnFilter";
        this._btnFilter.Size = new System.Drawing.Size(70, 34);
        this._btnFilter.TabIndex = 4;
        this._btnFilter.Text = "Lọc";
        this._btnFilter.UseVisualStyleBackColor = false;
        this._btnFilter.Click += new System.EventHandler(this._btnFilter_Click);
        // 
        // _btnReconcile
        // 
        this._btnReconcile.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnReconcile.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnReconcile.FlatAppearance.BorderSize = 0;
        this._btnReconcile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnReconcile.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnReconcile.ForeColor = System.Drawing.Color.White;
        this._btnReconcile.Location = new System.Drawing.Point(608, 3);
        this._btnReconcile.Name = "_btnReconcile";
        this._btnReconcile.Size = new System.Drawing.Size(150, 34);
        this._btnReconcile.TabIndex = 5;
        this._btnReconcile.Text = "Đối soát đơn chọn";
        this._btnReconcile.UseVisualStyleBackColor = false;
        this._btnReconcile.Click += new System.EventHandler(this._btnReconcile_Click);
        // 
        // _btnExport
        // 
        this._btnExport.BackColor = System.Drawing.Color.White;
        this._btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnExport.FlatAppearance.BorderSize = 1;
        this._btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnExport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnExport.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnExport.Location = new System.Drawing.Point(764, 3);
        this._btnExport.Name = "_btnExport";
        this._btnExport.Size = new System.Drawing.Size(100, 34);
        this._btnExport.TabIndex = 6;
        this._btnExport.Text = "Xuất Excel";
        this._btnExport.UseVisualStyleBackColor = false;
        this._btnExport.Click += new System.EventHandler(this._btnExport_Click);
        // 
        // _spacer
        // 
        this._spacer.Dock = System.Windows.Forms.DockStyle.Top;
        this._spacer.Location = new System.Drawing.Point(0, 62);
        this._spacer.Name = "_spacer";
        this._spacer.Size = new System.Drawing.Size(1050, 10);
        this._spacer.TabIndex = 1;
        // 
        // _card
        // 
        this._card.BackColor = System.Drawing.Color.White;
        this._card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._card.Controls.Add(this._grid);
        this._card.Controls.Add(this._lblSummary);
        this._card.Dock = System.Windows.Forms.DockStyle.Fill;
        this._card.Location = new System.Drawing.Point(0, 72);
        this._card.Name = "_card";
        this._card.Padding = new System.Windows.Forms.Padding(1);
        this._card.Size = new System.Drawing.Size(1050, 528);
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
        this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
        this._grid.EnableHeadersVisualStyles = false;
        this._grid.Location = new System.Drawing.Point(1, 1);
        this._grid.Name = "_grid";
        this._grid.ReadOnly = true;
        this._grid.RowHeadersVisible = false;
        this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this._grid.Size = new System.Drawing.Size(1046, 497);
        this._grid.TabIndex = 0;
        // 
        // _lblSummary
        // 
        this._lblSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._lblSummary.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblSummary.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblSummary.Location = new System.Drawing.Point(1, 498);
        this._lblSummary.Name = "_lblSummary";
        this._lblSummary.Padding = new System.Windows.Forms.Padding(0, 0, 12, 0);
        this._lblSummary.Size = new System.Drawing.Size(1046, 28);
        this._lblSummary.TabIndex = 1;
        this._lblSummary.Text = "Tiền mặt: 0 đ | QR: 0 đ | Chờ đối soát: 0 đơn";
        this._lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // PaymentReconciliationView
        // 
        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.Controls.Add(this._card);
        this.Controls.Add(this._spacer);
        this.Controls.Add(this._toolbar);
        this.Name = "PaymentReconciliationView";
        this.Size = new System.Drawing.Size(1050, 600);
        this._toolbar.ResumeLayout(false);
        this._flow.ResumeLayout(false);
        this._flow.PerformLayout();
        this._card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
        this.ResumeLayout(false);
    }
}

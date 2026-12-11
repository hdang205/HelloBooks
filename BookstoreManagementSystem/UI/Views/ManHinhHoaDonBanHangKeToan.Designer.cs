#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class AccountingInvoicesView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.TextBox _txtSearch = null!;
    private System.Windows.Forms.ComboBox _cboStaff = null!;
    private System.Windows.Forms.ComboBox _cboMethod = null!;
    private System.Windows.Forms.DateTimePicker _dtpFrom = null!;
    private System.Windows.Forms.DateTimePicker _dtpTo = null!;
    private System.Windows.Forms.Button _btnFilter = null!;
    private System.Windows.Forms.Button _btnPdf = null!;
    private System.Windows.Forms.Button _btnExcel = null!;
    private System.Windows.Forms.Button _btnAdjust = null!;
    private System.Windows.Forms.Panel _spacer = null!;
    private System.Windows.Forms.SplitContainer _split = null!;
    private System.Windows.Forms.Panel _topCard = null!;
    private System.Windows.Forms.DataGridView _gridOrders = null!;
    private System.Windows.Forms.Panel _bottomCard = null!;
    private System.Windows.Forms.Label _lblDet = null!;
    private System.Windows.Forms.DataGridView _gridDetails = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this._toolbar = new System.Windows.Forms.Panel();
        this._flow = new System.Windows.Forms.FlowLayoutPanel();
        this._txtSearch = new System.Windows.Forms.TextBox();
        this._cboStaff = new System.Windows.Forms.ComboBox();
        this._cboMethod = new System.Windows.Forms.ComboBox();
        this._dtpFrom = new System.Windows.Forms.DateTimePicker();
        this._dtpTo = new System.Windows.Forms.DateTimePicker();
        this._btnFilter = new System.Windows.Forms.Button();
        this._btnPdf = new System.Windows.Forms.Button();
        this._btnExcel = new System.Windows.Forms.Button();
        this._btnAdjust = new System.Windows.Forms.Button();
        this._spacer = new System.Windows.Forms.Panel();
        this._split = new System.Windows.Forms.SplitContainer();
        this._topCard = new System.Windows.Forms.Panel();
        this._gridOrders = new System.Windows.Forms.DataGridView();
        this._bottomCard = new System.Windows.Forms.Panel();
        this._lblDet = new System.Windows.Forms.Label();
        this._gridDetails = new System.Windows.Forms.DataGridView();
        this._toolbar.SuspendLayout();
        this._flow.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._split)).BeginInit();
        this._split.Panel1.SuspendLayout();
        this._split.Panel2.SuspendLayout();
        this._split.SuspendLayout();
        this._topCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._gridOrders)).BeginInit();
        this._bottomCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._gridDetails)).BeginInit();
        this.SuspendLayout();

        // 
        // _toolbar
        // 
        this._toolbar.AutoSize = true;
        this._toolbar.BackColor = System.Drawing.Color.White;
        this._toolbar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._toolbar.Controls.Add(this._flow);
        this._toolbar.Dock = System.Windows.Forms.DockStyle.Top;
        this._toolbar.Location = new System.Drawing.Point(0, 0);
        this._toolbar.MinimumSize = new System.Drawing.Size(0, 62);
        this._toolbar.Name = "_toolbar";
        this._toolbar.Padding = new System.Windows.Forms.Padding(10);
        this._toolbar.Size = new System.Drawing.Size(1100, 62);
        this._toolbar.TabIndex = 0;
        // 
        // _flow
        // 
        this._flow.AutoSize = true;
        this._flow.Controls.Add(this._txtSearch);
        this._flow.Controls.Add(this._cboStaff);
        this._flow.Controls.Add(this._cboMethod);
        this._flow.Controls.Add(this._dtpFrom);
        this._flow.Controls.Add(this._dtpTo);
        this._flow.Controls.Add(this._btnFilter);
        this._flow.Controls.Add(this._btnPdf);
        this._flow.Controls.Add(this._btnExcel);
        this._flow.Controls.Add(this._btnAdjust);
        this._flow.Dock = System.Windows.Forms.DockStyle.Fill;
        this._flow.Location = new System.Drawing.Point(10, 10);
        this._flow.Name = "_flow";
        this._flow.Size = new System.Drawing.Size(1078, 40);
        this._flow.TabIndex = 0;
        this._flow.WrapContents = true;
        // 
        // _txtSearch
        // 
        this._txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtSearch.Location = new System.Drawing.Point(3, 3);
        this._txtSearch.Name = "_txtSearch";
        this._txtSearch.PlaceholderText = "Tìm mã hóa đơn, khách hàng, NV...";
        this._txtSearch.Size = new System.Drawing.Size(210, 29);
        this._txtSearch.TabIndex = 0;
        this._txtSearch.TextChanged += new System.EventHandler(this._txtSearch_TextChanged);
        // 
        // _cboStaff
        // 
        this._cboStaff.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboStaff.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._cboStaff.FormattingEnabled = true;
        this._cboStaff.Location = new System.Drawing.Point(219, 3);
        this._cboStaff.Name = "_cboStaff";
        this._cboStaff.Size = new System.Drawing.Size(155, 29);
        this._cboStaff.TabIndex = 1;
        this._cboStaff.SelectedIndexChanged += new System.EventHandler(this._cboStaff_SelectedIndexChanged);
        // 
        // _cboMethod
        // 
        this._cboMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._cboMethod.FormattingEnabled = true;
        this._cboMethod.Items.AddRange(new object[] { "Tất cả", "CASH", "BANK_TRANSFER_QR" });
        this._cboMethod.Location = new System.Drawing.Point(380, 3);
        this._cboMethod.Name = "_cboMethod";
        this._cboMethod.Size = new System.Drawing.Size(140, 29);
        this._cboMethod.TabIndex = 2;
        this._cboMethod.SelectedIndexChanged += new System.EventHandler(this._cboMethod_SelectedIndexChanged);
        // 
        // _dtpFrom
        // 
        this._dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpFrom.Location = new System.Drawing.Point(526, 3);
        this._dtpFrom.Name = "_dtpFrom";
        this._dtpFrom.Size = new System.Drawing.Size(105, 29);
        this._dtpFrom.TabIndex = 3;
        // 
        // _dtpTo
        // 
        this._dtpTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpTo.Location = new System.Drawing.Point(637, 3);
        this._dtpTo.Name = "_dtpTo";
        this._dtpTo.Size = new System.Drawing.Size(105, 29);
        this._dtpTo.TabIndex = 4;
        // 
        // _btnFilter
        // 
        this._btnFilter.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnFilter.FlatAppearance.BorderSize = 0;
        this._btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnFilter.ForeColor = System.Drawing.Color.White;
        this._btnFilter.Location = new System.Drawing.Point(748, 3);
        this._btnFilter.Name = "_btnFilter";
        this._btnFilter.Size = new System.Drawing.Size(75, 34);
        this._btnFilter.TabIndex = 5;
        this._btnFilter.Text = "Lọc";
        this._btnFilter.UseVisualStyleBackColor = false;
        this._btnFilter.Click += new System.EventHandler(this._btnFilter_Click);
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
        this._btnPdf.Location = new System.Drawing.Point(829, 3);
        this._btnPdf.Name = "_btnPdf";
        this._btnPdf.Size = new System.Drawing.Size(125, 34);
        this._btnPdf.TabIndex = 6;
        this._btnPdf.Text = "In hóa đơn PDF";
        this._btnPdf.UseVisualStyleBackColor = false;
        this._btnPdf.Click += new System.EventHandler(this._btnPdf_Click);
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
        this._btnExcel.Location = new System.Drawing.Point(960, 3);
        this._btnExcel.Name = "_btnExcel";
        this._btnExcel.Size = new System.Drawing.Size(100, 34);
        this._btnExcel.TabIndex = 7;
        this._btnExcel.Text = "Xuất Excel";
        this._btnExcel.UseVisualStyleBackColor = false;
        this._btnExcel.Click += new System.EventHandler(this._btnExcel_Click);
        // 
        // _btnAdjust
        // 
        this._btnAdjust.BackColor = System.Drawing.Color.FromArgb(224, 135, 150);
        this._btnAdjust.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnAdjust.FlatAppearance.BorderSize = 0;
        this._btnAdjust.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnAdjust.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnAdjust.ForeColor = System.Drawing.Color.White;
        this._btnAdjust.Location = new System.Drawing.Point(3, 43);
        this._btnAdjust.Name = "_btnAdjust";
        this._btnAdjust.Size = new System.Drawing.Size(145, 34);
        this._btnAdjust.TabIndex = 8;
        this._btnAdjust.Text = "Hoàn / Điều chỉnh";
        this._btnAdjust.UseVisualStyleBackColor = false;
        this._btnAdjust.Click += new System.EventHandler(this._btnAdjust_Click);
        // 
        // _spacer
        // 
        this._spacer.Dock = System.Windows.Forms.DockStyle.Top;
        this._spacer.Location = new System.Drawing.Point(0, 62);
        this._spacer.Name = "_spacer";
        this._spacer.Size = new System.Drawing.Size(1100, 10);
        this._spacer.TabIndex = 1;
        // 
        // _split
        // 
        this._split.Dock = System.Windows.Forms.DockStyle.Fill;
        this._split.Location = new System.Drawing.Point(0, 72);
        this._split.Name = "_split";
        this._split.Orientation = System.Windows.Forms.Orientation.Horizontal;
        this._split.Panel1.Controls.Add(this._topCard);
        this._split.Panel2.Controls.Add(this._bottomCard);
        this._split.Size = new System.Drawing.Size(1100, 528);
        this._split.SplitterDistance = 285;
        this._split.TabIndex = 2;
        // 
        // _topCard
        // 
        this._topCard.BackColor = System.Drawing.Color.White;
        this._topCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._topCard.Controls.Add(this._gridOrders);
        this._topCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this._topCard.Location = new System.Drawing.Point(0, 0);
        this._topCard.Name = "_topCard";
        this._topCard.Padding = new System.Windows.Forms.Padding(1);
        this._topCard.Size = new System.Drawing.Size(1100, 285);
        this._topCard.TabIndex = 0;
        // 
        // _gridOrders
        // 
        this._gridOrders.AllowUserToAddRows = false;
        this._gridOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this._gridOrders.BackgroundColor = System.Drawing.Color.White;
        this._gridOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this._gridOrders.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._gridOrders.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._gridOrders.Dock = System.Windows.Forms.DockStyle.Fill;
        this._gridOrders.EnableHeadersVisualStyles = false;
        this._gridOrders.Location = new System.Drawing.Point(1, 1);
        this._gridOrders.Name = "_gridOrders";
        this._gridOrders.ReadOnly = true;
        this._gridOrders.RowHeadersVisible = false;
        this._gridOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this._gridOrders.Size = new System.Drawing.Size(1096, 281);
        this._gridOrders.TabIndex = 0;
        this._gridOrders.SelectionChanged += new System.EventHandler(this._gridOrders_SelectionChanged);
        // 
        // _bottomCard
        // 
        this._bottomCard.BackColor = System.Drawing.Color.White;
        this._bottomCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._bottomCard.Controls.Add(this._gridDetails);
        this._bottomCard.Controls.Add(this._lblDet);
        this._bottomCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this._bottomCard.Location = new System.Drawing.Point(0, 0);
        this._bottomCard.Name = "_bottomCard";
        this._bottomCard.Padding = new System.Windows.Forms.Padding(10);
        this._bottomCard.Size = new System.Drawing.Size(1100, 239);
        this._bottomCard.TabIndex = 0;
        // 
        // _lblDet
        // 
        this._lblDet.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblDet.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this._lblDet.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblDet.Location = new System.Drawing.Point(10, 10);
        this._lblDet.Name = "_lblDet";
        this._lblDet.Size = new System.Drawing.Size(1078, 24);
        this._lblDet.TabIndex = 1;
        this._lblDet.Text = "Chi tiết sản phẩm hóa đơn (Hóa đơn đã thanh toán không cho sửa trực tiếp — mọi hoàn/điều chỉnh đi qua phiếu điều chỉnh có Audit Log)";
        // 
        // _gridDetails
        // 
        this._gridDetails.AllowUserToAddRows = false;
        this._gridDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this._gridDetails.BackgroundColor = System.Drawing.Color.White;
        this._gridDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this._gridDetails.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._gridDetails.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._gridDetails.Dock = System.Windows.Forms.DockStyle.Fill;
        this._gridDetails.EnableHeadersVisualStyles = false;
        this._gridDetails.Location = new System.Drawing.Point(10, 34);
        this._gridDetails.Name = "_gridDetails";
        this._gridDetails.ReadOnly = true;
        this._gridDetails.RowHeadersVisible = false;
        this._gridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this._gridDetails.Size = new System.Drawing.Size(1078, 193);
        this._gridDetails.TabIndex = 0;
        // 
        // AccountingInvoicesView
        // 
        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.Controls.Add(this._split);
        this.Controls.Add(this._spacer);
        this.Controls.Add(this._toolbar);
        this.Name = "AccountingInvoicesView";
        this.Size = new System.Drawing.Size(1100, 600);
        this._toolbar.ResumeLayout(false);
        this._toolbar.PerformLayout();
        this._flow.ResumeLayout(false);
        this._flow.PerformLayout();
        this._topCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._gridOrders)).EndInit();
        this._bottomCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._gridDetails)).EndInit();
        this._split.Panel1.ResumeLayout(false);
        this._split.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._split)).EndInit();
        this._split.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}

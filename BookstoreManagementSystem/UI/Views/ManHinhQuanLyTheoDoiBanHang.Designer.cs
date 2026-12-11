#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class ManagerTrackSalesView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.TextBox _txtSearch = null!;
    private System.Windows.Forms.DateTimePicker _dtpFrom = null!;
    private System.Windows.Forms.DateTimePicker _dtpTo = null!;
    private System.Windows.Forms.Button _btnFilter = null!;
    private System.Windows.Forms.Panel _spacer = null!;
    private System.Windows.Forms.SplitContainer _split = null!;
    private System.Windows.Forms.Panel _topCard = null!;
    private System.Windows.Forms.Label _lblTopTitle = null!;
    private System.Windows.Forms.DataGridView _gridOrders = null!;
    private System.Windows.Forms.Panel _botCard = null!;
    private System.Windows.Forms.Label _lblBotTitle = null!;
    private System.Windows.Forms.DataGridView _gridByStaff = null!;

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
        this._dtpFrom = new System.Windows.Forms.DateTimePicker();
        this._dtpTo = new System.Windows.Forms.DateTimePicker();
        this._btnFilter = new System.Windows.Forms.Button();
        this._spacer = new System.Windows.Forms.Panel();
        this._split = new System.Windows.Forms.SplitContainer();
        this._topCard = new System.Windows.Forms.Panel();
        this._lblTopTitle = new System.Windows.Forms.Label();
        this._gridOrders = new System.Windows.Forms.DataGridView();
        this._botCard = new System.Windows.Forms.Panel();
        this._lblBotTitle = new System.Windows.Forms.Label();
        this._gridByStaff = new System.Windows.Forms.DataGridView();
        this._toolbar.SuspendLayout();
        this._flow.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._split)).BeginInit();
        this._split.Panel1.SuspendLayout();
        this._split.Panel2.SuspendLayout();
        this._split.SuspendLayout();
        this._topCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._gridOrders)).BeginInit();
        this._botCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._gridByStaff)).BeginInit();
        this.SuspendLayout();

        this._toolbar.BackColor = System.Drawing.Color.White;
        this._toolbar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._toolbar.Controls.Add(this._flow);
        this._toolbar.Dock = System.Windows.Forms.DockStyle.Top;
        this._toolbar.Name = "_toolbar";
        this._toolbar.Padding = new System.Windows.Forms.Padding(10);
        this._toolbar.Size = new System.Drawing.Size(1000, 60);

        this._flow.Controls.Add(this._txtSearch);
        this._flow.Controls.Add(this._dtpFrom);
        this._flow.Controls.Add(this._dtpTo);
        this._flow.Controls.Add(this._btnFilter);
        this._flow.Dock = System.Windows.Forms.DockStyle.Fill;
        this._flow.Name = "_flow";
        this._flow.WrapContents = false;

        this._txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtSearch.Name = "_txtSearch";
        this._txtSearch.PlaceholderText = "Tìm mã hóa đơn, khách hàng, NV...";
        this._txtSearch.Size = new System.Drawing.Size(240, 29);
        this._txtSearch.TextChanged += new System.EventHandler(this._txtSearch_TextChanged);

        this._dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpFrom.Name = "_dtpFrom";
        this._dtpFrom.Size = new System.Drawing.Size(110, 29);

        this._dtpTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpTo.Name = "_dtpTo";
        this._dtpTo.Size = new System.Drawing.Size(110, 29);

        this._btnFilter.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnFilter.FlatAppearance.BorderSize = 0;
        this._btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnFilter.ForeColor = System.Drawing.Color.White;
        this._btnFilter.Name = "_btnFilter";
        this._btnFilter.Size = new System.Drawing.Size(110, 34);
        this._btnFilter.Text = "Xem dữ liệu";
        this._btnFilter.UseVisualStyleBackColor = false;
        this._btnFilter.Click += new System.EventHandler(this._btnFilter_Click);

        this._spacer.Dock = System.Windows.Forms.DockStyle.Top;
        this._spacer.Height = 10;
        this._spacer.Name = "_spacer";

        this._lblTopTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblTopTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblTopTitle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblTopTitle.Height = 24;
        this._lblTopTitle.Name = "_lblTopTitle";
        this._lblTopTitle.Text = "Theo dõi hóa đơn bán hàng (Chế độ chỉ xem)";

        this._gridOrders.AllowUserToAddRows = false;
        this._gridOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this._gridOrders.BackgroundColor = System.Drawing.Color.White;
        this._gridOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this._gridOrders.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._gridOrders.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._gridOrders.Dock = System.Windows.Forms.DockStyle.Fill;
        this._gridOrders.EnableHeadersVisualStyles = false;
        this._gridOrders.Name = "_gridOrders";
        this._gridOrders.ReadOnly = true;
        this._gridOrders.RowHeadersVisible = false;
        this._gridOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        this._topCard.BackColor = System.Drawing.Color.White;
        this._topCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._topCard.Controls.Add(this._gridOrders);
        this._topCard.Controls.Add(this._lblTopTitle);
        this._topCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this._topCard.Name = "_topCard";
        this._topCard.Padding = new System.Windows.Forms.Padding(10);

        this._lblBotTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblBotTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblBotTitle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblBotTitle.Height = 24;
        this._lblBotTitle.Name = "_lblBotTitle";
        this._lblBotTitle.Text = "Hiệu suất bán hàng theo nhân viên";

        this._gridByStaff.AllowUserToAddRows = false;
        this._gridByStaff.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this._gridByStaff.BackgroundColor = System.Drawing.Color.White;
        this._gridByStaff.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this._gridByStaff.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._gridByStaff.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._gridByStaff.Dock = System.Windows.Forms.DockStyle.Fill;
        this._gridByStaff.EnableHeadersVisualStyles = false;
        this._gridByStaff.Name = "_gridByStaff";
        this._gridByStaff.ReadOnly = true;
        this._gridByStaff.RowHeadersVisible = false;
        this._gridByStaff.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        this._botCard.BackColor = System.Drawing.Color.White;
        this._botCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._botCard.Controls.Add(this._gridByStaff);
        this._botCard.Controls.Add(this._lblBotTitle);
        this._botCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this._botCard.Name = "_botCard";
        this._botCard.Padding = new System.Windows.Forms.Padding(10);

        this._split.Dock = System.Windows.Forms.DockStyle.Fill;
        this._split.Name = "_split";
        this._split.Orientation = System.Windows.Forms.Orientation.Horizontal;
        this._split.Panel1.Controls.Add(this._topCard);
        this._split.Panel2.Controls.Add(this._botCard);
        this._split.Size = new System.Drawing.Size(1000, 530);
        this._split.SplitterDistance = 280;

        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.Controls.Add(this._split);
        this.Controls.Add(this._spacer);
        this.Controls.Add(this._toolbar);
        this.Name = "ManagerTrackSalesView";
        this.Size = new System.Drawing.Size(1000, 600);

        this._toolbar.ResumeLayout(false);
        this._flow.ResumeLayout(false);
        this._flow.PerformLayout();
        this._topCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._gridOrders)).EndInit();
        this._botCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._gridByStaff)).EndInit();
        this._split.Panel1.ResumeLayout(false);
        this._split.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._split)).EndInit();
        this._split.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}

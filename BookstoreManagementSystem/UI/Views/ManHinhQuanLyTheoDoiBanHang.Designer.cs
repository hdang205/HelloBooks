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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        _toolbar = new Panel();
        _flow = new FlowLayoutPanel();
        _txtSearch = new TextBox();
        _dtpFrom = new DateTimePicker();
        _dtpTo = new DateTimePicker();
        _spacer = new Panel();
        _split = new SplitContainer();
        _topCard = new Panel();
        _gridOrders = new DataGridView();
        _lblTopTitle = new Label();
        _botCard = new Panel();
        _gridByStaff = new DataGridView();
        _lblBotTitle = new Label();
        _toolbar.SuspendLayout();
        _flow.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_split).BeginInit();
        _split.Panel1.SuspendLayout();
        _split.Panel2.SuspendLayout();
        _split.SuspendLayout();
        _topCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_gridOrders).BeginInit();
        _botCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_gridByStaff).BeginInit();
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
        _toolbar.Size = new Size(1000, 60);
        _toolbar.TabIndex = 2;
        // 
        // _flow
        // 
        _flow.Controls.Add(_txtSearch);
        _flow.Controls.Add(_dtpFrom);
        _flow.Controls.Add(_dtpTo);
        _flow.Dock = DockStyle.Fill;
        _flow.Location = new Point(10, 10);
        _flow.Name = "_flow";
        _flow.Size = new Size(978, 38);
        _flow.TabIndex = 0;
        _flow.WrapContents = false;
        // 
        // _txtSearch
        // 
        _txtSearch.Font = new Font("Segoe UI", 9.5F);
        _txtSearch.Location = new Point(3, 3);
        _txtSearch.Name = "_txtSearch";
        _txtSearch.PlaceholderText = "Tìm mã hóa đơn, khách hàng, NV...";
        _txtSearch.Size = new Size(240, 28);
        _txtSearch.TabIndex = 0;
        _txtSearch.TextChanged += _txtSearch_TextChanged;
        // 
        // _dtpFrom
        // 
        _dtpFrom.Font = new Font("Segoe UI", 9.5F);
        _dtpFrom.Format = DateTimePickerFormat.Short;
        _dtpFrom.Location = new Point(249, 3);
        _dtpFrom.Name = "_dtpFrom";
        _dtpFrom.Size = new Size(110, 28);
        _dtpFrom.TabIndex = 1;
        _dtpFrom.ValueChanged += _dtpRange_ValueChanged;
        // 
        // _dtpTo
        // 
        _dtpTo.Font = new Font("Segoe UI", 9.5F);
        _dtpTo.Format = DateTimePickerFormat.Short;
        _dtpTo.Location = new Point(365, 3);
        _dtpTo.Name = "_dtpTo";
        _dtpTo.Size = new Size(110, 28);
        _dtpTo.TabIndex = 2;
        _dtpTo.ValueChanged += _dtpRange_ValueChanged;
        // 
        // _spacer
        // 
        _spacer.Dock = DockStyle.Top;
        _spacer.Location = new Point(0, 60);
        _spacer.Name = "_spacer";
        _spacer.Size = new Size(1000, 10);
        _spacer.TabIndex = 1;
        // 
        // _split
        // 
        _split.Dock = DockStyle.Fill;
        _split.Location = new Point(0, 70);
        _split.Name = "_split";
        _split.Orientation = Orientation.Horizontal;
        // 
        // _split.Panel1
        // 
        _split.Panel1.Controls.Add(_topCard);
        // 
        // _split.Panel2
        // 
        _split.Panel2.Controls.Add(_botCard);
        _split.Size = new Size(1000, 530);
        _split.SplitterDistance = 280;
        _split.TabIndex = 0;
        // 
        // _topCard
        // 
        _topCard.BackColor = Color.White;
        _topCard.BorderStyle = BorderStyle.FixedSingle;
        _topCard.Controls.Add(_gridOrders);
        _topCard.Controls.Add(_lblTopTitle);
        _topCard.Dock = DockStyle.Fill;
        _topCard.Location = new Point(0, 0);
        _topCard.Name = "_topCard";
        _topCard.Padding = new Padding(10);
        _topCard.Size = new Size(1000, 280);
        _topCard.TabIndex = 0;
        // 
        // _gridOrders
        // 
        _gridOrders.AllowUserToAddRows = false;
        _gridOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _gridOrders.BackgroundColor = Color.White;
        _gridOrders.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.765218F);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        _gridOrders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        _gridOrders.ColumnHeadersHeight = 28;
        _gridOrders.Dock = DockStyle.Fill;
        _gridOrders.EnableHeadersVisualStyles = false;
        _gridOrders.Location = new Point(10, 34);
        _gridOrders.Name = "_gridOrders";
        _gridOrders.ReadOnly = true;
        _gridOrders.RowHeadersVisible = false;
        _gridOrders.RowHeadersWidth = 49;
        _gridOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _gridOrders.Size = new Size(978, 234);
        _gridOrders.TabIndex = 0;
        // 
        // _lblTopTitle
        // 
        _lblTopTitle.Dock = DockStyle.Top;
        _lblTopTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblTopTitle.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTopTitle.Location = new Point(10, 10);
        _lblTopTitle.Name = "_lblTopTitle";
        _lblTopTitle.Size = new Size(978, 24);
        _lblTopTitle.TabIndex = 1;
        _lblTopTitle.Text = "Theo dõi hóa đơn bán hàng ";
        // 
        // _botCard
        // 
        _botCard.BackColor = Color.White;
        _botCard.BorderStyle = BorderStyle.FixedSingle;
        _botCard.Controls.Add(_gridByStaff);
        _botCard.Controls.Add(_lblBotTitle);
        _botCard.Dock = DockStyle.Fill;
        _botCard.Location = new Point(0, 0);
        _botCard.Name = "_botCard";
        _botCard.Padding = new Padding(10);
        _botCard.Size = new Size(1000, 246);
        _botCard.TabIndex = 0;
        // 
        // _gridByStaff
        // 
        _gridByStaff.AllowUserToAddRows = false;
        _gridByStaff.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _gridByStaff.BackgroundColor = Color.White;
        _gridByStaff.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 8.765218F);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        _gridByStaff.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        _gridByStaff.ColumnHeadersHeight = 28;
        _gridByStaff.Dock = DockStyle.Fill;
        _gridByStaff.EnableHeadersVisualStyles = false;
        _gridByStaff.Location = new Point(10, 34);
        _gridByStaff.Name = "_gridByStaff";
        _gridByStaff.ReadOnly = true;
        _gridByStaff.RowHeadersVisible = false;
        _gridByStaff.RowHeadersWidth = 49;
        _gridByStaff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _gridByStaff.Size = new Size(978, 200);
        _gridByStaff.TabIndex = 0;
        // 
        // _lblBotTitle
        // 
        _lblBotTitle.Dock = DockStyle.Top;
        _lblBotTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblBotTitle.ForeColor = Color.FromArgb(73, 59, 70);
        _lblBotTitle.Location = new Point(10, 10);
        _lblBotTitle.Name = "_lblBotTitle";
        _lblBotTitle.Size = new Size(978, 24);
        _lblBotTitle.TabIndex = 1;
        _lblBotTitle.Text = "Hiệu suất bán hàng theo nhân viên";
        // 
        // ManagerTrackSalesView
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_split);
        Controls.Add(_spacer);
        Controls.Add(_toolbar);
        Name = "ManagerTrackSalesView";
        Size = new Size(1000, 600);
        _toolbar.ResumeLayout(false);
        _flow.ResumeLayout(false);
        _flow.PerformLayout();
        _split.Panel1.ResumeLayout(false);
        _split.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_split).EndInit();
        _split.ResumeLayout(false);
        _topCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_gridOrders).EndInit();
        _botCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_gridByStaff).EndInit();
        ResumeLayout(false);
    }
}

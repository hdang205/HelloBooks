#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class WarehouseImportsView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.TextBox _txtSearch = null!;
    private System.Windows.Forms.ComboBox _cboPayStatus = null!;
    private System.Windows.Forms.Button _btnAdd = null!;
    private System.Windows.Forms.Button _btnSup = null!;
    private System.Windows.Forms.Button _btnExport = null!;
    private System.Windows.Forms.Panel _spacer = null!;
    private System.Windows.Forms.SplitContainer _split = null!;
    private System.Windows.Forms.Panel _topCard = null!;
    private System.Windows.Forms.DataGridView _gridMaster = null!;
    private System.Windows.Forms.Panel _bottomCard = null!;
    private System.Windows.Forms.Label _lblDet = null!;
    private System.Windows.Forms.DataGridView _gridDetail = null!;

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
        _cboPayStatus = new ComboBox();
        _btnAdd = new Button();
        _btnSup = new Button();
        _btnExport = new Button();
        _spacer = new Panel();
        _split = new SplitContainer();
        _topCard = new Panel();
        _gridMaster = new DataGridView();
        _bottomCard = new Panel();
        _gridDetail = new DataGridView();
        _lblDet = new Label();
        _toolbar.SuspendLayout();
        _flow.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_split).BeginInit();
        _split.Panel1.SuspendLayout();
        _split.Panel2.SuspendLayout();
        _split.SuspendLayout();
        _topCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_gridMaster).BeginInit();
        _bottomCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_gridDetail).BeginInit();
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
        _toolbar.Padding = new Padding(12);
        _toolbar.Size = new Size(1000, 64);
        _toolbar.TabIndex = 2;
        // 
        // _flow
        // 
        _flow.Controls.Add(_txtSearch);
        _flow.Controls.Add(_cboPayStatus);
        _flow.Controls.Add(_btnAdd);
        _flow.Controls.Add(_btnSup);
        _flow.Controls.Add(_btnExport);
        _flow.Dock = DockStyle.Fill;
        _flow.Location = new Point(12, 12);
        _flow.Name = "_flow";
        _flow.Size = new Size(974, 38);
        _flow.TabIndex = 0;
        _flow.WrapContents = false;
        // 
        // _txtSearch
        // 
        _txtSearch.Font = new Font("Segoe UI", 9.5F);
        _txtSearch.Location = new Point(3, 3);
        _txtSearch.Name = "_txtSearch";
        _txtSearch.PlaceholderText = "Tìm mã phiếu nhập, nhà cung cấp...";
        _txtSearch.Size = new Size(260, 28);
        _txtSearch.TabIndex = 0;
        _txtSearch.TextChanged += _txtSearch_TextChanged;
        // 
        // _cboPayStatus
        // 
        _cboPayStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboPayStatus.Font = new Font("Segoe UI", 9.5F);
        _cboPayStatus.FormattingEnabled = true;
        _cboPayStatus.Items.AddRange(new object[] { "Tất cả", "UNPAID", "PARTIAL", "PAID" });
        _cboPayStatus.Location = new Point(269, 3);
        _cboPayStatus.Name = "_cboPayStatus";
        _cboPayStatus.Size = new Size(155, 28);
        _cboPayStatus.TabIndex = 1;
        _cboPayStatus.SelectedIndexChanged += _cboPayStatus_SelectedIndexChanged;
        // 
        // _btnAdd
        // 
        _btnAdd.BackColor = Color.FromArgb(239, 190, 208);
        _btnAdd.Cursor = Cursors.Hand;
        _btnAdd.FlatAppearance.BorderSize = 0;
        _btnAdd.FlatStyle = FlatStyle.Flat;
        _btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnAdd.ForeColor = Color.White;
        _btnAdd.Location = new Point(430, 3);
        _btnAdd.Name = "_btnAdd";
        _btnAdd.Size = new Size(140, 34);
        _btnAdd.TabIndex = 2;
        _btnAdd.Text = "+ Lập phiếu nhập";
        _btnAdd.UseVisualStyleBackColor = false;
        _btnAdd.Click += _btnAdd_Click;
        // 
        // _btnSup
        // 
        _btnSup.BackColor = Color.White;
        _btnSup.Cursor = Cursors.Hand;
        _btnSup.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnSup.FlatStyle = FlatStyle.Flat;
        _btnSup.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnSup.ForeColor = Color.FromArgb(73, 59, 70);
        _btnSup.Location = new Point(576, 3);
        _btnSup.Name = "_btnSup";
        _btnSup.Size = new Size(120, 34);
        _btnSup.TabIndex = 3;
        _btnSup.Text = "Nhà cung cấp";
        _btnSup.UseVisualStyleBackColor = false;
        _btnSup.Click += _btnSup_Click;
        // 
        // _btnExport
        // 
        _btnExport.BackColor = Color.White;
        _btnExport.Cursor = Cursors.Hand;
        _btnExport.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnExport.FlatStyle = FlatStyle.Flat;
        _btnExport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnExport.ForeColor = Color.FromArgb(73, 59, 70);
        _btnExport.Location = new Point(702, 3);
        _btnExport.Name = "_btnExport";
        _btnExport.Size = new Size(105, 34);
        _btnExport.TabIndex = 4;
        _btnExport.Text = "Xuất Excel";
        _btnExport.UseVisualStyleBackColor = false;
        _btnExport.Click += _btnExport_Click;
        // 
        // _spacer
        // 
        _spacer.Dock = DockStyle.Top;
        _spacer.Location = new Point(0, 64);
        _spacer.Name = "_spacer";
        _spacer.Size = new Size(1000, 10);
        _spacer.TabIndex = 1;
        // 
        // _split
        // 
        _split.Dock = DockStyle.Fill;
        _split.Location = new Point(0, 74);
        _split.Name = "_split";
        _split.Orientation = Orientation.Horizontal;
        // 
        // _split.Panel1
        // 
        _split.Panel1.Controls.Add(_topCard);
        // 
        // _split.Panel2
        // 
        _split.Panel2.Controls.Add(_bottomCard);
        _split.Size = new Size(1000, 526);
        _split.SplitterDistance = 280;
        _split.TabIndex = 0;
        // 
        // _topCard
        // 
        _topCard.BackColor = Color.White;
        _topCard.BorderStyle = BorderStyle.FixedSingle;
        _topCard.Controls.Add(_gridMaster);
        _topCard.Dock = DockStyle.Fill;
        _topCard.Location = new Point(0, 0);
        _topCard.Name = "_topCard";
        _topCard.Padding = new Padding(1);
        _topCard.Size = new Size(1000, 280);
        _topCard.TabIndex = 0;
        // 
        // _gridMaster
        // 
        _gridMaster.AllowUserToAddRows = false;
        _gridMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _gridMaster.BackgroundColor = Color.White;
        _gridMaster.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.765218F);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        _gridMaster.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        _gridMaster.ColumnHeadersHeight = 28;
        _gridMaster.Dock = DockStyle.Fill;
        _gridMaster.EnableHeadersVisualStyles = false;
        _gridMaster.Location = new Point(1, 1);
        _gridMaster.Name = "_gridMaster";
        _gridMaster.ReadOnly = true;
        _gridMaster.RowHeadersVisible = false;
        _gridMaster.RowHeadersWidth = 49;
        _gridMaster.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _gridMaster.Size = new Size(996, 276);
        _gridMaster.TabIndex = 0;
        _gridMaster.SelectionChanged += _gridMaster_SelectionChanged;
        // 
        // _bottomCard
        // 
        _bottomCard.BackColor = Color.White;
        _bottomCard.BorderStyle = BorderStyle.FixedSingle;
        _bottomCard.Controls.Add(_gridDetail);
        _bottomCard.Controls.Add(_lblDet);
        _bottomCard.Dock = DockStyle.Fill;
        _bottomCard.Location = new Point(0, 0);
        _bottomCard.Name = "_bottomCard";
        _bottomCard.Padding = new Padding(10);
        _bottomCard.Size = new Size(1000, 242);
        _bottomCard.TabIndex = 0;
        // 
        // _gridDetail
        // 
        _gridDetail.AllowUserToAddRows = false;
        _gridDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _gridDetail.BackgroundColor = Color.White;
        _gridDetail.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 8.765218F);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        _gridDetail.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        _gridDetail.ColumnHeadersHeight = 28;
        _gridDetail.Dock = DockStyle.Fill;
        _gridDetail.EnableHeadersVisualStyles = false;
        _gridDetail.Location = new Point(10, 36);
        _gridDetail.Name = "_gridDetail";
        _gridDetail.ReadOnly = true;
        _gridDetail.RowHeadersVisible = false;
        _gridDetail.RowHeadersWidth = 49;
        _gridDetail.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _gridDetail.Size = new Size(978, 194);
        _gridDetail.TabIndex = 0;
        // 
        // _lblDet
        // 
        _lblDet.Dock = DockStyle.Top;
        _lblDet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblDet.ForeColor = Color.FromArgb(73, 59, 70);
        _lblDet.Location = new Point(10, 10);
        _lblDet.Name = "_lblDet";
        _lblDet.Size = new Size(978, 26);
        _lblDet.TabIndex = 1;
        _lblDet.Text = "Chi tiết sách trong phiếu nhập";
        // 
        // WarehouseImportsView
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_split);
        Controls.Add(_spacer);
        Controls.Add(_toolbar);
        Name = "WarehouseImportsView";
        Size = new Size(1000, 600);
        _toolbar.ResumeLayout(false);
        _flow.ResumeLayout(false);
        _flow.PerformLayout();
        _split.Panel1.ResumeLayout(false);
        _split.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_split).EndInit();
        _split.ResumeLayout(false);
        _topCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_gridMaster).EndInit();
        _bottomCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_gridDetail).EndInit();
        ResumeLayout(false);
    }
}

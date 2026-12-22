#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class CustomerMembershipView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.TableLayoutPanel _toolbarLayout = null!;
    private System.Windows.Forms.TableLayoutPanel _filterGrid = null!;
    private System.Windows.Forms.Label _lblTitle = null!;
    private System.Windows.Forms.Label _lblSearch = null!;
    private System.Windows.Forms.TextBox _txtSearch = null!;
    private System.Windows.Forms.Label _lblTier = null!;
    private System.Windows.Forms.ComboBox _cboTier = null!;
    private System.Windows.Forms.Button _btnRefresh = null!;
    private System.Windows.Forms.Panel _spacerTop = null!;
    private System.Windows.Forms.TableLayoutPanel _summaryGrid = null!;
    private System.Windows.Forms.Panel _cardTotalCards = null!;
    private System.Windows.Forms.Panel _cardTotalCardsAccent = null!;
    private System.Windows.Forms.Label _lblTotalCardsTitle = null!;
    private System.Windows.Forms.Label _lblTotalCardsValue = null!;
    private System.Windows.Forms.Panel _cardActiveCards = null!;
    private System.Windows.Forms.Panel _cardActiveCardsAccent = null!;
    private System.Windows.Forms.Label _lblActiveCardsTitle = null!;
    private System.Windows.Forms.Label _lblActiveCardsValue = null!;
    private System.Windows.Forms.Panel _cardTotalPoints = null!;
    private System.Windows.Forms.Panel _cardTotalPointsAccent = null!;
    private System.Windows.Forms.Label _lblTotalPointsTitle = null!;
    private System.Windows.Forms.Label _lblTotalPointsValue = null!;
    private System.Windows.Forms.Panel _spacerMid = null!;
    private System.Windows.Forms.Panel _cardGrid = null!;
    private System.Windows.Forms.Panel _pnlGridHeader = null!;
    private System.Windows.Forms.Label _lblGridSection = null!;
    private System.Windows.Forms.Label _lblGridCount = null!;
    private System.Windows.Forms.Panel _pnlGridFooter = null!;
    private System.Windows.Forms.Label _lblGridFooter = null!;
    private System.Windows.Forms.DataGridView _grid = null!;
    private System.Windows.Forms.Panel _pnlEmptyState = null!;
    private System.Windows.Forms.TableLayoutPanel _emptyLayout = null!;
    private System.Windows.Forms.Label _lblEmptyTitle = null!;
    private System.Windows.Forms.Label _lblEmptyDesc = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        _toolbar = new Panel();
        _toolbarLayout = new TableLayoutPanel();
        _lblTitle = new Label();
        _filterGrid = new TableLayoutPanel();
        _lblSearch = new Label();
        _txtSearch = new TextBox();
        _lblTier = new Label();
        _cboTier = new ComboBox();
        _btnRefresh = new Button();
        _spacerTop = new Panel();
        _summaryGrid = new TableLayoutPanel();
        _cardTotalCards = new Panel();
        _lblTotalCardsValue = new Label();
        _lblTotalCardsTitle = new Label();
        _cardTotalCardsAccent = new Panel();
        _cardActiveCards = new Panel();
        _lblActiveCardsValue = new Label();
        _lblActiveCardsTitle = new Label();
        _cardActiveCardsAccent = new Panel();
        _cardTotalPoints = new Panel();
        _lblTotalPointsValue = new Label();
        _lblTotalPointsTitle = new Label();
        _cardTotalPointsAccent = new Panel();
        _spacerMid = new Panel();
        _cardGrid = new Panel();
        _pnlEmptyState = new Panel();
        _emptyLayout = new TableLayoutPanel();
        _lblEmptyTitle = new Label();
        _lblEmptyDesc = new Label();
        _grid = new DataGridView();
        _pnlGridFooter = new Panel();
        _lblGridFooter = new Label();
        _pnlGridHeader = new Panel();
        _lblGridSection = new Label();
        _lblGridCount = new Label();
        _toolbar.SuspendLayout();
        _toolbarLayout.SuspendLayout();
        _filterGrid.SuspendLayout();
        _summaryGrid.SuspendLayout();
        _cardTotalCards.SuspendLayout();
        _cardActiveCards.SuspendLayout();
        _cardTotalPoints.SuspendLayout();
        _cardGrid.SuspendLayout();
        _pnlEmptyState.SuspendLayout();
        _emptyLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
        _pnlGridFooter.SuspendLayout();
        _pnlGridHeader.SuspendLayout();
        SuspendLayout();
        // 
        // _toolbar
        // 
        _toolbar.AutoSize = true;
        _toolbar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _toolbar.BackColor = Color.White;
        _toolbar.Controls.Add(_toolbarLayout);
        _toolbar.Dock = DockStyle.Top;
        _toolbar.Location = new Point(0, 0);
        _toolbar.Margin = new Padding(3, 4, 3, 4);
        _toolbar.Name = "_toolbar";
        _toolbar.Padding = new Padding(18);
        _toolbar.Size = new Size(1257, 115);
        _toolbar.TabIndex = 0;
        _toolbar.Paint += CardPanel_Paint;
        // 
        // _toolbarLayout
        // 
        _toolbarLayout.AutoSize = true;
        _toolbarLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _toolbarLayout.ColumnCount = 1;
        _toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _toolbarLayout.Controls.Add(_lblTitle, 0, 0);
        _toolbarLayout.Controls.Add(_filterGrid, 0, 2);
        _toolbarLayout.Dock = DockStyle.Top;
        _toolbarLayout.Location = new Point(18, 18);
        _toolbarLayout.Margin = new Padding(3, 4, 3, 4);
        _toolbarLayout.Name = "_toolbarLayout";
        _toolbarLayout.RowCount = 3;
        _toolbarLayout.RowStyles.Add(new RowStyle());
        _toolbarLayout.RowStyles.Add(new RowStyle());
        _toolbarLayout.RowStyles.Add(new RowStyle());
        _toolbarLayout.Size = new Size(1221, 79);
        _toolbarLayout.TabIndex = 0;
        // 
        // _lblTitle
        // 
        _lblTitle.AutoSize = true;
        _lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        _lblTitle.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTitle.Location = new Point(0, 0);
        _lblTitle.Margin = new Padding(0, 0, 0, 3);
        _lblTitle.Name = "_lblTitle";
        _lblTitle.Size = new Size(341, 30);
        _lblTitle.TabIndex = 0;
        _lblTitle.Text = "Thẻ thành viên & Hạng tích điểm";
        _lblTitle.UseMnemonic = false;
        // 
        // _filterGrid
        // 
        _filterGrid.AutoSize = true;
        _filterGrid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _filterGrid.ColumnCount = 5;
        _filterGrid.ColumnStyles.Add(new ColumnStyle());
        _filterGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _filterGrid.ColumnStyles.Add(new ColumnStyle());
        _filterGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 233F));
        _filterGrid.ColumnStyles.Add(new ColumnStyle());
        _filterGrid.Controls.Add(_lblSearch, 0, 0);
        _filterGrid.Controls.Add(_txtSearch, 1, 0);
        _filterGrid.Controls.Add(_lblTier, 2, 0);
        _filterGrid.Controls.Add(_cboTier, 3, 0);
        _filterGrid.Controls.Add(_btnRefresh, 4, 0);
        _filterGrid.Dock = DockStyle.Fill;
        _filterGrid.Location = new Point(0, 33);
        _filterGrid.Margin = new Padding(0);
        _filterGrid.Name = "_filterGrid";
        _filterGrid.RowCount = 1;
        _filterGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        _filterGrid.Size = new Size(1221, 46);
        _filterGrid.TabIndex = 2;
        // 
        // _lblSearch
        // 
        _lblSearch.Anchor = AnchorStyles.Left;
        _lblSearch.AutoSize = true;
        _lblSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblSearch.ForeColor = Color.FromArgb(73, 59, 70);
        _lblSearch.Location = new Point(0, 12);
        _lblSearch.Margin = new Padding(0, 0, 11, 0);
        _lblSearch.Name = "_lblSearch";
        _lblSearch.Size = new Size(85, 21);
        _lblSearch.TabIndex = 0;
        _lblSearch.Text = "Tìm kiếm:";
        _lblSearch.UseMnemonic = false;
        // 
        // _txtSearch
        // 
        _txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _txtSearch.Font = new Font("Segoe UI", 9.5F);
        _txtSearch.Location = new Point(96, 9);
        _txtSearch.Margin = new Padding(0, 5, 21, 5);
        _txtSearch.MaximumSize = new Size(594, 30);
        _txtSearch.Name = "_txtSearch";
        _txtSearch.PlaceholderText = "Tìm theo mã thẻ, họ tên hoặc số điện thoại...";
        _txtSearch.Size = new Size(594, 28);
        _txtSearch.TabIndex = 1;
        _txtSearch.TextChanged += FilterChanged;
        // 
        // _lblTier
        // 
        _lblTier.Anchor = AnchorStyles.Left;
        _lblTier.AutoSize = true;
        _lblTier.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblTier.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTier.Location = new Point(770, 12);
        _lblTier.Margin = new Padding(0, 0, 11, 0);
        _lblTier.Name = "_lblTier";
        _lblTier.Size = new Size(84, 21);
        _lblTier.TabIndex = 2;
        _lblTier.Text = "Hạng thẻ:";
        _lblTier.UseMnemonic = false;
        // 
        // _cboTier
        // 
        _cboTier.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _cboTier.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboTier.Font = new Font("Segoe UI", 9.5F);
        _cboTier.FormattingEnabled = true;
        _cboTier.Items.AddRange(new object[] { "Tất cả hạng thẻ", "Đồng", "Bạc", "Vàng", "Kim cương" });
        _cboTier.Location = new Point(865, 8);
        _cboTier.Margin = new Padding(0, 4, 16, 4);
        _cboTier.Name = "_cboTier";
        _cboTier.Size = new Size(217, 28);
        _cboTier.TabIndex = 3;
        _cboTier.SelectedIndexChanged += FilterChanged;
        // 
        // _btnRefresh
        // 
        _btnRefresh.Anchor = AnchorStyles.Left;
        _btnRefresh.BackColor = Color.White;
        _btnRefresh.Cursor = Cursors.Hand;
        _btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnRefresh.FlatStyle = FlatStyle.Flat;
        _btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnRefresh.ForeColor = Color.FromArgb(73, 59, 70);
        _btnRefresh.Location = new Point(1098, 2);
        _btnRefresh.Margin = new Padding(0);
        _btnRefresh.Name = "_btnRefresh";
        _btnRefresh.Size = new Size(123, 41);
        _btnRefresh.TabIndex = 4;
        _btnRefresh.Text = "Làm mới";
        _btnRefresh.UseMnemonic = false;
        _btnRefresh.UseVisualStyleBackColor = false;
        _btnRefresh.Click += BtnRefresh_Click;
        // 
        // _spacerTop
        // 
        _spacerTop.Dock = DockStyle.Top;
        _spacerTop.Location = new Point(0, 115);
        _spacerTop.Margin = new Padding(3, 4, 3, 4);
        _spacerTop.Name = "_spacerTop";
        _spacerTop.Size = new Size(1257, 15);
        _spacerTop.TabIndex = 1;
        // 
        // _summaryGrid
        // 
        _summaryGrid.ColumnCount = 3;
        _summaryGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
        _summaryGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
        _summaryGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3334F));
        _summaryGrid.Controls.Add(_cardTotalCards, 0, 0);
        _summaryGrid.Controls.Add(_cardActiveCards, 1, 0);
        _summaryGrid.Controls.Add(_cardTotalPoints, 2, 0);
        _summaryGrid.Dock = DockStyle.Top;
        _summaryGrid.Location = new Point(0, 130);
        _summaryGrid.Margin = new Padding(3, 4, 3, 4);
        _summaryGrid.Name = "_summaryGrid";
        _summaryGrid.RowCount = 1;
        _summaryGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _summaryGrid.Size = new Size(1257, 109);
        _summaryGrid.TabIndex = 2;
        // 
        // _cardTotalCards
        // 
        _cardTotalCards.BackColor = Color.White;
        _cardTotalCards.Controls.Add(_lblTotalCardsValue);
        _cardTotalCards.Controls.Add(_lblTotalCardsTitle);
        _cardTotalCards.Controls.Add(_cardTotalCardsAccent);
        _cardTotalCards.Dock = DockStyle.Fill;
        _cardTotalCards.Location = new Point(0, 0);
        _cardTotalCards.Margin = new Padding(0, 0, 14, 0);
        _cardTotalCards.Name = "_cardTotalCards";
        _cardTotalCards.Padding = new Padding(18, 13, 18, 13);
        _cardTotalCards.Size = new Size(404, 109);
        _cardTotalCards.TabIndex = 0;
        _cardTotalCards.Paint += CardPanel_Paint;
        // 
        // _lblTotalCardsValue
        // 
        _lblTotalCardsValue.Dock = DockStyle.Fill;
        _lblTotalCardsValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _lblTotalCardsValue.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTotalCardsValue.Location = new Point(18, 45);
        _lblTotalCardsValue.Name = "_lblTotalCardsValue";
        _lblTotalCardsValue.Size = new Size(368, 51);
        _lblTotalCardsValue.TabIndex = 2;
        _lblTotalCardsValue.Text = "0 thẻ";
        _lblTotalCardsValue.TextAlign = ContentAlignment.MiddleLeft;
        _lblTotalCardsValue.UseMnemonic = false;
        // 
        // _lblTotalCardsTitle
        // 
        _lblTotalCardsTitle.Dock = DockStyle.Top;
        _lblTotalCardsTitle.Font = new Font("Segoe UI", 8.75F);
        _lblTotalCardsTitle.ForeColor = Color.FromArgb(145, 128, 140);
        _lblTotalCardsTitle.Location = new Point(18, 17);
        _lblTotalCardsTitle.Name = "_lblTotalCardsTitle";
        _lblTotalCardsTitle.Size = new Size(368, 28);
        _lblTotalCardsTitle.TabIndex = 1;
        _lblTotalCardsTitle.Text = "Tổng số thẻ thành viên";
        _lblTotalCardsTitle.TextAlign = ContentAlignment.BottomLeft;
        _lblTotalCardsTitle.UseMnemonic = false;
        // 
        // _cardTotalCardsAccent
        // 
        _cardTotalCardsAccent.BackColor = Color.FromArgb(239, 190, 208);
        _cardTotalCardsAccent.Dock = DockStyle.Top;
        _cardTotalCardsAccent.Location = new Point(18, 13);
        _cardTotalCardsAccent.Margin = new Padding(3, 4, 3, 4);
        _cardTotalCardsAccent.Name = "_cardTotalCardsAccent";
        _cardTotalCardsAccent.Size = new Size(368, 4);
        _cardTotalCardsAccent.TabIndex = 0;
        // 
        // _cardActiveCards
        // 
        _cardActiveCards.BackColor = Color.White;
        _cardActiveCards.Controls.Add(_lblActiveCardsValue);
        _cardActiveCards.Controls.Add(_lblActiveCardsTitle);
        _cardActiveCards.Controls.Add(_cardActiveCardsAccent);
        _cardActiveCards.Dock = DockStyle.Fill;
        _cardActiveCards.Location = new Point(418, 0);
        _cardActiveCards.Margin = new Padding(0, 0, 14, 0);
        _cardActiveCards.Name = "_cardActiveCards";
        _cardActiveCards.Padding = new Padding(18, 13, 18, 13);
        _cardActiveCards.Size = new Size(404, 109);
        _cardActiveCards.TabIndex = 1;
        _cardActiveCards.Paint += CardPanel_Paint;
        // 
        // _lblActiveCardsValue
        // 
        _lblActiveCardsValue.Dock = DockStyle.Fill;
        _lblActiveCardsValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _lblActiveCardsValue.ForeColor = Color.FromArgb(73, 59, 70);
        _lblActiveCardsValue.Location = new Point(18, 45);
        _lblActiveCardsValue.Name = "_lblActiveCardsValue";
        _lblActiveCardsValue.Size = new Size(368, 51);
        _lblActiveCardsValue.TabIndex = 2;
        _lblActiveCardsValue.Text = "0 thẻ";
        _lblActiveCardsValue.TextAlign = ContentAlignment.MiddleLeft;
        _lblActiveCardsValue.UseMnemonic = false;
        // 
        // _lblActiveCardsTitle
        // 
        _lblActiveCardsTitle.Dock = DockStyle.Top;
        _lblActiveCardsTitle.Font = new Font("Segoe UI", 8.75F);
        _lblActiveCardsTitle.ForeColor = Color.FromArgb(145, 128, 140);
        _lblActiveCardsTitle.Location = new Point(18, 17);
        _lblActiveCardsTitle.Name = "_lblActiveCardsTitle";
        _lblActiveCardsTitle.Size = new Size(368, 28);
        _lblActiveCardsTitle.TabIndex = 1;
        _lblActiveCardsTitle.Text = "Thẻ đang hoạt động";
        _lblActiveCardsTitle.TextAlign = ContentAlignment.BottomLeft;
        _lblActiveCardsTitle.UseMnemonic = false;
        // 
        // _cardActiveCardsAccent
        // 
        _cardActiveCardsAccent.BackColor = Color.FromArgb(34, 150, 100);
        _cardActiveCardsAccent.Dock = DockStyle.Top;
        _cardActiveCardsAccent.Location = new Point(18, 13);
        _cardActiveCardsAccent.Margin = new Padding(3, 4, 3, 4);
        _cardActiveCardsAccent.Name = "_cardActiveCardsAccent";
        _cardActiveCardsAccent.Size = new Size(368, 4);
        _cardActiveCardsAccent.TabIndex = 0;
        // 
        // _cardTotalPoints
        // 
        _cardTotalPoints.BackColor = Color.White;
        _cardTotalPoints.Controls.Add(_lblTotalPointsValue);
        _cardTotalPoints.Controls.Add(_lblTotalPointsTitle);
        _cardTotalPoints.Controls.Add(_cardTotalPointsAccent);
        _cardTotalPoints.Dock = DockStyle.Fill;
        _cardTotalPoints.Location = new Point(836, 0);
        _cardTotalPoints.Margin = new Padding(0);
        _cardTotalPoints.Name = "_cardTotalPoints";
        _cardTotalPoints.Padding = new Padding(18, 13, 18, 13);
        _cardTotalPoints.Size = new Size(421, 109);
        _cardTotalPoints.TabIndex = 2;
        _cardTotalPoints.Paint += CardPanel_Paint;
        // 
        // _lblTotalPointsValue
        // 
        _lblTotalPointsValue.Dock = DockStyle.Fill;
        _lblTotalPointsValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _lblTotalPointsValue.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTotalPointsValue.Location = new Point(18, 45);
        _lblTotalPointsValue.Name = "_lblTotalPointsValue";
        _lblTotalPointsValue.Size = new Size(385, 51);
        _lblTotalPointsValue.TabIndex = 2;
        _lblTotalPointsValue.Text = "0 điểm";
        _lblTotalPointsValue.TextAlign = ContentAlignment.MiddleLeft;
        _lblTotalPointsValue.UseMnemonic = false;
        // 
        // _lblTotalPointsTitle
        // 
        _lblTotalPointsTitle.Dock = DockStyle.Top;
        _lblTotalPointsTitle.Font = new Font("Segoe UI", 8.75F);
        _lblTotalPointsTitle.ForeColor = Color.FromArgb(145, 128, 140);
        _lblTotalPointsTitle.Location = new Point(18, 17);
        _lblTotalPointsTitle.Name = "_lblTotalPointsTitle";
        _lblTotalPointsTitle.Size = new Size(385, 28);
        _lblTotalPointsTitle.TabIndex = 1;
        _lblTotalPointsTitle.Text = "Tổng điểm tích lũy";
        _lblTotalPointsTitle.TextAlign = ContentAlignment.BottomLeft;
        _lblTotalPointsTitle.UseMnemonic = false;
        // 
        // _cardTotalPointsAccent
        // 
        _cardTotalPointsAccent.BackColor = Color.FromArgb(132, 102, 196);
        _cardTotalPointsAccent.Dock = DockStyle.Top;
        _cardTotalPointsAccent.Location = new Point(18, 13);
        _cardTotalPointsAccent.Margin = new Padding(3, 4, 3, 4);
        _cardTotalPointsAccent.Name = "_cardTotalPointsAccent";
        _cardTotalPointsAccent.Size = new Size(385, 4);
        _cardTotalPointsAccent.TabIndex = 0;
        // 
        // _spacerMid
        // 
        _spacerMid.Dock = DockStyle.Top;
        _spacerMid.Location = new Point(0, 239);
        _spacerMid.Margin = new Padding(3, 4, 3, 4);
        _spacerMid.Name = "_spacerMid";
        _spacerMid.Size = new Size(1257, 15);
        _spacerMid.TabIndex = 3;
        // 
        // _cardGrid
        // 
        _cardGrid.BackColor = Color.White;
        _cardGrid.Controls.Add(_pnlEmptyState);
        _cardGrid.Controls.Add(_grid);
        _cardGrid.Controls.Add(_pnlGridFooter);
        _cardGrid.Controls.Add(_pnlGridHeader);
        _cardGrid.Dock = DockStyle.Fill;
        _cardGrid.Location = new Point(0, 254);
        _cardGrid.Margin = new Padding(3, 4, 3, 4);
        _cardGrid.Name = "_cardGrid";
        _cardGrid.Padding = new Padding(1);
        _cardGrid.Size = new Size(1257, 607);
        _cardGrid.TabIndex = 4;
        _cardGrid.Paint += CardPanel_Paint;
        // 
        // _pnlEmptyState
        // 
        _pnlEmptyState.BackColor = Color.FromArgb(255, 251, 253);
        _pnlEmptyState.Controls.Add(_emptyLayout);
        _pnlEmptyState.Dock = DockStyle.Fill;
        _pnlEmptyState.Location = new Point(1, 50);
        _pnlEmptyState.Margin = new Padding(3, 4, 3, 4);
        _pnlEmptyState.Name = "_pnlEmptyState";
        _pnlEmptyState.Size = new Size(1255, 515);
        _pnlEmptyState.TabIndex = 3;
        _pnlEmptyState.Visible = false;
        // 
        // _emptyLayout
        // 
        _emptyLayout.ColumnCount = 1;
        _emptyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _emptyLayout.Controls.Add(_lblEmptyTitle, 0, 1);
        _emptyLayout.Controls.Add(_lblEmptyDesc, 0, 2);
        _emptyLayout.Dock = DockStyle.Fill;
        _emptyLayout.Location = new Point(0, 0);
        _emptyLayout.Margin = new Padding(3, 4, 3, 4);
        _emptyLayout.Name = "_emptyLayout";
        _emptyLayout.RowCount = 4;
        _emptyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        _emptyLayout.RowStyles.Add(new RowStyle());
        _emptyLayout.RowStyles.Add(new RowStyle());
        _emptyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        _emptyLayout.Size = new Size(1255, 515);
        _emptyLayout.TabIndex = 0;
        // 
        // _lblEmptyTitle
        // 
        _lblEmptyTitle.AutoSize = true;
        _lblEmptyTitle.Dock = DockStyle.Fill;
        _lblEmptyTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _lblEmptyTitle.ForeColor = Color.FromArgb(73, 59, 70);
        _lblEmptyTitle.Location = new Point(3, 206);
        _lblEmptyTitle.Name = "_lblEmptyTitle";
        _lblEmptyTitle.Size = new Size(1249, 28);
        _lblEmptyTitle.TabIndex = 0;
        _lblEmptyTitle.Text = "Không tìm thấy thẻ thành viên phù hợp";
        _lblEmptyTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // _lblEmptyDesc
        // 
        _lblEmptyDesc.AutoSize = true;
        _lblEmptyDesc.Dock = DockStyle.Fill;
        _lblEmptyDesc.Font = new Font("Segoe UI", 9.5F);
        _lblEmptyDesc.ForeColor = Color.FromArgb(145, 128, 140);
        _lblEmptyDesc.Location = new Point(3, 234);
        _lblEmptyDesc.Name = "_lblEmptyDesc";
        _lblEmptyDesc.Padding = new Padding(27, 8, 27, 0);
        _lblEmptyDesc.Size = new Size(1249, 29);
        _lblEmptyDesc.TabIndex = 1;
        _lblEmptyDesc.Text = "Thử thay đổi từ khóa tìm kiếm hoặc bộ lọc hạng thẻ.";
        _lblEmptyDesc.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // _grid
        // 
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 250, 252);
        _grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.None;
        _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle2.Padding = new Padding(12, 0, 12, 0);
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        _grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        _grid.ColumnHeadersHeight = 44;
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle3.Padding = new Padding(12, 0, 12, 0);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(252, 229, 239);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        _grid.DefaultCellStyle = dataGridViewCellStyle3;
        _grid.Dock = DockStyle.Fill;
        _grid.EnableHeadersVisualStyles = false;
        _grid.GridColor = Color.FromArgb(242, 220, 230);
        _grid.Location = new Point(1, 50);
        _grid.Margin = new Padding(3, 4, 3, 4);
        _grid.MultiSelect = false;
        _grid.Name = "_grid";
        _grid.ReadOnly = true;
        _grid.RowHeadersVisible = false;
        _grid.RowHeadersWidth = 49;
        _grid.RowTemplate.Height = 42;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Size = new Size(1255, 515);
        _grid.TabIndex = 1;
        // 
        // _pnlGridFooter
        // 
        _pnlGridFooter.BackColor = Color.FromArgb(255, 250, 252);
        _pnlGridFooter.Controls.Add(_lblGridFooter);
        _pnlGridFooter.Dock = DockStyle.Bottom;
        _pnlGridFooter.Location = new Point(1, 565);
        _pnlGridFooter.Margin = new Padding(3, 4, 3, 4);
        _pnlGridFooter.Name = "_pnlGridFooter";
        _pnlGridFooter.Padding = new Padding(18, 1, 18, 0);
        _pnlGridFooter.Size = new Size(1255, 41);
        _pnlGridFooter.TabIndex = 2;
        _pnlGridFooter.Paint += GridFooterPanel_Paint;
        // 
        // _lblGridFooter
        // 
        _lblGridFooter.Dock = DockStyle.Fill;
        _lblGridFooter.Font = new Font("Segoe UI", 8.5F);
        _lblGridFooter.ForeColor = Color.FromArgb(145, 128, 140);
        _lblGridFooter.Location = new Point(18, 1);
        _lblGridFooter.Name = "_lblGridFooter";
        _lblGridFooter.Size = new Size(1219, 40);
        _lblGridFooter.TabIndex = 0;
        _lblGridFooter.Text = "Dữ liệu thẻ thành viên cập nhật theo giao dịch thực tế";
        _lblGridFooter.TextAlign = ContentAlignment.MiddleLeft;
        _lblGridFooter.UseMnemonic = false;
        // 
        // _pnlGridHeader
        // 
        _pnlGridHeader.BackColor = Color.White;
        _pnlGridHeader.Controls.Add(_lblGridSection);
        _pnlGridHeader.Controls.Add(_lblGridCount);
        _pnlGridHeader.Dock = DockStyle.Top;
        _pnlGridHeader.Location = new Point(1, 1);
        _pnlGridHeader.Margin = new Padding(3, 4, 3, 4);
        _pnlGridHeader.Name = "_pnlGridHeader";
        _pnlGridHeader.Padding = new Padding(18, 0, 18, 1);
        _pnlGridHeader.Size = new Size(1255, 49);
        _pnlGridHeader.TabIndex = 0;
        _pnlGridHeader.Paint += GridHeaderPanel_Paint;
        // 
        // _lblGridSection
        // 
        _lblGridSection.Dock = DockStyle.Left;
        _lblGridSection.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblGridSection.ForeColor = Color.FromArgb(73, 59, 70);
        _lblGridSection.Location = new Point(18, 0);
        _lblGridSection.Name = "_lblGridSection";
        _lblGridSection.Size = new Size(389, 48);
        _lblGridSection.TabIndex = 0;
        _lblGridSection.Text = "Danh sách thẻ thành viên";
        _lblGridSection.TextAlign = ContentAlignment.MiddleLeft;
        _lblGridSection.UseMnemonic = false;
        // 
        // _lblGridCount
        // 
        _lblGridCount.Dock = DockStyle.Right;
        _lblGridCount.Font = new Font("Segoe UI", 8.75F);
        _lblGridCount.ForeColor = Color.FromArgb(145, 128, 140);
        _lblGridCount.Location = new Point(894, 0);
        _lblGridCount.Name = "_lblGridCount";
        _lblGridCount.Size = new Size(343, 48);
        _lblGridCount.TabIndex = 1;
        _lblGridCount.Text = "0 thẻ thành viên";
        _lblGridCount.TextAlign = ContentAlignment.MiddleRight;
        _lblGridCount.UseMnemonic = false;
        // 
        // CustomerMembershipView
        // 
        AutoScaleDimensions = new SizeF(8F, 19F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_cardGrid);
        Controls.Add(_spacerMid);
        Controls.Add(_summaryGrid);
        Controls.Add(_spacerTop);
        Controls.Add(_toolbar);
        Margin = new Padding(3, 4, 3, 4);
        Name = "CustomerMembershipView";
        Size = new Size(1257, 861);
        Load += CustomerMembershipView_Load;
        _toolbar.ResumeLayout(false);
        _toolbar.PerformLayout();
        _toolbarLayout.ResumeLayout(false);
        _toolbarLayout.PerformLayout();
        _filterGrid.ResumeLayout(false);
        _filterGrid.PerformLayout();
        _summaryGrid.ResumeLayout(false);
        _cardTotalCards.ResumeLayout(false);
        _cardActiveCards.ResumeLayout(false);
        _cardTotalPoints.ResumeLayout(false);
        _cardGrid.ResumeLayout(false);
        _pnlEmptyState.ResumeLayout(false);
        _emptyLayout.ResumeLayout(false);
        _emptyLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        _pnlGridFooter.ResumeLayout(false);
        _pnlGridHeader.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }
}

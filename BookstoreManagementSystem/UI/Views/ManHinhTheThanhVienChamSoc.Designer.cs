#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class CustomerMembershipView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.TableLayoutPanel _toolbarLayout = null!;
    private System.Windows.Forms.TableLayoutPanel _filterGrid = null!;
    private System.Windows.Forms.Label _lblTitle = null!;
    private System.Windows.Forms.Label _lblSubtitle = null!;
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
        System.Windows.Forms.DataGridViewCellStyle altCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle headerCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle defaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle();

        this._toolbar = new System.Windows.Forms.Panel();
        this._toolbarLayout = new System.Windows.Forms.TableLayoutPanel();
        this._filterGrid = new System.Windows.Forms.TableLayoutPanel();
        this._lblTitle = new System.Windows.Forms.Label();
        this._lblSubtitle = new System.Windows.Forms.Label();
        this._lblSearch = new System.Windows.Forms.Label();
        this._txtSearch = new System.Windows.Forms.TextBox();
        this._lblTier = new System.Windows.Forms.Label();
        this._cboTier = new System.Windows.Forms.ComboBox();
        this._btnRefresh = new System.Windows.Forms.Button();
        this._spacerTop = new System.Windows.Forms.Panel();
        this._summaryGrid = new System.Windows.Forms.TableLayoutPanel();
        this._cardTotalCards = new System.Windows.Forms.Panel();
        this._cardTotalCardsAccent = new System.Windows.Forms.Panel();
        this._lblTotalCardsTitle = new System.Windows.Forms.Label();
        this._lblTotalCardsValue = new System.Windows.Forms.Label();
        this._cardActiveCards = new System.Windows.Forms.Panel();
        this._cardActiveCardsAccent = new System.Windows.Forms.Panel();
        this._lblActiveCardsTitle = new System.Windows.Forms.Label();
        this._lblActiveCardsValue = new System.Windows.Forms.Label();
        this._cardTotalPoints = new System.Windows.Forms.Panel();
        this._cardTotalPointsAccent = new System.Windows.Forms.Panel();
        this._lblTotalPointsTitle = new System.Windows.Forms.Label();
        this._lblTotalPointsValue = new System.Windows.Forms.Label();
        this._spacerMid = new System.Windows.Forms.Panel();
        this._cardGrid = new System.Windows.Forms.Panel();
        this._pnlGridHeader = new System.Windows.Forms.Panel();
        this._lblGridSection = new System.Windows.Forms.Label();
        this._lblGridCount = new System.Windows.Forms.Label();
        this._pnlGridFooter = new System.Windows.Forms.Panel();
        this._lblGridFooter = new System.Windows.Forms.Label();
        this._grid = new System.Windows.Forms.DataGridView();
        this._pnlEmptyState = new System.Windows.Forms.Panel();
        this._emptyLayout = new System.Windows.Forms.TableLayoutPanel();
        this._lblEmptyTitle = new System.Windows.Forms.Label();
        this._lblEmptyDesc = new System.Windows.Forms.Label();

        this._toolbar.SuspendLayout();
        this._toolbarLayout.SuspendLayout();
        this._filterGrid.SuspendLayout();
        this._summaryGrid.SuspendLayout();
        this._cardTotalCards.SuspendLayout();
        this._cardActiveCards.SuspendLayout();
        this._cardTotalPoints.SuspendLayout();
        this._cardGrid.SuspendLayout();
        this._pnlGridHeader.SuspendLayout();
        this._pnlGridFooter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
        this._pnlEmptyState.SuspendLayout();
        this._emptyLayout.SuspendLayout();
        this.SuspendLayout();

        // 
        // _lblTitle
        // 
        this._lblTitle.AutoSize = true;
        this._lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this._lblTitle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblTitle.Location = new System.Drawing.Point(0, 0);
        this._lblTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
        this._lblTitle.Name = "_lblTitle";
        this._lblTitle.Size = new System.Drawing.Size(274, 25);
        this._lblTitle.TabIndex = 0;
        this._lblTitle.Text = "Thẻ thành viên & Hạng tích điểm";
        this._lblTitle.UseMnemonic = false;

        // 
        // _lblSubtitle
        // 
        this._lblSubtitle.AutoSize = true;
        this._lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
        this._lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblSubtitle.Location = new System.Drawing.Point(0, 27);
        this._lblSubtitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
        this._lblSubtitle.Name = "_lblSubtitle";
        this._lblSubtitle.Size = new System.Drawing.Size(420, 15);
        this._lblSubtitle.TabIndex = 1;
        this._lblSubtitle.Text = "Theo dõi điểm tích lũy, hạng thẻ và trạng thái thẻ thành viên của khách hàng";
        this._lblSubtitle.UseMnemonic = false;

        // 
        // _lblSearch
        // 
        this._lblSearch.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this._lblSearch.AutoSize = true;
        this._lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblSearch.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblSearch.Location = new System.Drawing.Point(0, 9);
        this._lblSearch.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
        this._lblSearch.Name = "_lblSearch";
        this._lblSearch.Size = new System.Drawing.Size(68, 17);
        this._lblSearch.TabIndex = 0;
        this._lblSearch.Text = "Tìm kiếm:";
        this._lblSearch.UseMnemonic = false;

        // 
        // _txtSearch
        // 
        this._txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
        this._txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtSearch.Location = new System.Drawing.Point(78, 5);
        this._txtSearch.Margin = new System.Windows.Forms.Padding(0, 4, 18, 4);
        this._txtSearch.MaximumSize = new System.Drawing.Size(520, 30);
        this._txtSearch.Name = "_txtSearch";
        this._txtSearch.PlaceholderText = "Tìm theo mã thẻ, họ tên hoặc số điện thoại...";
        this._txtSearch.Size = new System.Drawing.Size(520, 25);
        this._txtSearch.TabIndex = 1;
        this._txtSearch.TextChanged += new System.EventHandler(this.FilterChanged);

        // 
        // _lblTier
        // 
        this._lblTier.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this._lblTier.AutoSize = true;
        this._lblTier.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblTier.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblTier.Location = new System.Drawing.Point(674, 9);
        this._lblTier.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
        this._lblTier.Name = "_lblTier";
        this._lblTier.Size = new System.Drawing.Size(68, 17);
        this._lblTier.TabIndex = 2;
        this._lblTier.Text = "Hạng thẻ:";
        this._lblTier.UseMnemonic = false;

        // 
        // _cboTier
        // 
        this._cboTier.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
        this._cboTier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboTier.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._cboTier.FormattingEnabled = true;
        this._cboTier.Items.AddRange(new object[] { "Tất cả hạng thẻ", "Đồng", "Bạc", "Vàng", "Kim cương" });
        this._cboTier.Location = new System.Drawing.Point(752, 5);
        this._cboTier.Margin = new System.Windows.Forms.Padding(0, 3, 14, 3);
        this._cboTier.Name = "_cboTier";
        this._cboTier.Size = new System.Drawing.Size(190, 25);
        this._cboTier.TabIndex = 3;
        this._cboTier.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);

        // 
        // _btnRefresh
        // 
        this._btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this._btnRefresh.BackColor = System.Drawing.Color.White;
        this._btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnRefresh.FlatAppearance.BorderSize = 1;
        this._btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnRefresh.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnRefresh.Location = new System.Drawing.Point(956, 2);
        this._btnRefresh.Margin = new System.Windows.Forms.Padding(0);
        this._btnRefresh.Name = "_btnRefresh";
        this._btnRefresh.Size = new System.Drawing.Size(108, 32);
        this._btnRefresh.TabIndex = 4;
        this._btnRefresh.Text = "Làm mới";
        this._btnRefresh.UseMnemonic = false;
        this._btnRefresh.UseVisualStyleBackColor = false;
        this._btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

        // 
        // _filterGrid
        // 
        this._filterGrid.AutoSize = true;
        this._filterGrid.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this._filterGrid.ColumnCount = 5;
        this._filterGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this._filterGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this._filterGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this._filterGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 204F));
        this._filterGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this._filterGrid.Controls.Add(this._lblSearch, 0, 0);
        this._filterGrid.Controls.Add(this._txtSearch, 1, 0);
        this._filterGrid.Controls.Add(this._lblTier, 2, 0);
        this._filterGrid.Controls.Add(this._cboTier, 3, 0);
        this._filterGrid.Controls.Add(this._btnRefresh, 4, 0);
        this._filterGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        this._filterGrid.Location = new System.Drawing.Point(0, 52);
        this._filterGrid.Margin = new System.Windows.Forms.Padding(0);
        this._filterGrid.Name = "_filterGrid";
        this._filterGrid.RowCount = 1;
        this._filterGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this._filterGrid.Size = new System.Drawing.Size(1068, 36);
        this._filterGrid.TabIndex = 2;

        // 
        // _toolbarLayout
        // 
        this._toolbarLayout.AutoSize = true;
        this._toolbarLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this._toolbarLayout.ColumnCount = 1;
        this._toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this._toolbarLayout.Controls.Add(this._lblTitle, 0, 0);
        this._toolbarLayout.Controls.Add(this._lblSubtitle, 0, 1);
        this._toolbarLayout.Controls.Add(this._filterGrid, 0, 2);
        this._toolbarLayout.Dock = System.Windows.Forms.DockStyle.Top;
        this._toolbarLayout.Location = new System.Drawing.Point(16, 14);
        this._toolbarLayout.Name = "_toolbarLayout";
        this._toolbarLayout.RowCount = 3;
        this._toolbarLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this._toolbarLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this._toolbarLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this._toolbarLayout.Size = new System.Drawing.Size(1068, 88);
        this._toolbarLayout.TabIndex = 0;

        // 
        // _toolbar
        // 
        this._toolbar.AutoSize = true;
        this._toolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this._toolbar.BackColor = System.Drawing.Color.White;
        this._toolbar.Controls.Add(this._toolbarLayout);
        this._toolbar.Dock = System.Windows.Forms.DockStyle.Top;
        this._toolbar.Location = new System.Drawing.Point(0, 0);
        this._toolbar.Name = "_toolbar";
        this._toolbar.Padding = new System.Windows.Forms.Padding(16, 14, 16, 14);
        this._toolbar.Size = new System.Drawing.Size(1100, 116);
        this._toolbar.TabIndex = 0;
        this._toolbar.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);

        // 
        // _spacerTop
        // 
        this._spacerTop.Dock = System.Windows.Forms.DockStyle.Top;
        this._spacerTop.Location = new System.Drawing.Point(0, 116);
        this._spacerTop.Name = "_spacerTop";
        this._spacerTop.Size = new System.Drawing.Size(1100, 12);
        this._spacerTop.TabIndex = 1;

        // 
        // _cardTotalCardsAccent
        // 
        this._cardTotalCardsAccent.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._cardTotalCardsAccent.Dock = System.Windows.Forms.DockStyle.Top;
        this._cardTotalCardsAccent.Location = new System.Drawing.Point(16, 10);
        this._cardTotalCardsAccent.Name = "_cardTotalCardsAccent";
        this._cardTotalCardsAccent.Size = new System.Drawing.Size(326, 3);
        this._cardTotalCardsAccent.TabIndex = 0;

        // 
        // _lblTotalCardsTitle
        // 
        this._lblTotalCardsTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblTotalCardsTitle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
        this._lblTotalCardsTitle.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblTotalCardsTitle.Location = new System.Drawing.Point(16, 13);
        this._lblTotalCardsTitle.Name = "_lblTotalCardsTitle";
        this._lblTotalCardsTitle.Size = new System.Drawing.Size(326, 22);
        this._lblTotalCardsTitle.TabIndex = 1;
        this._lblTotalCardsTitle.Text = "Tổng số thẻ thành viên";
        this._lblTotalCardsTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
        this._lblTotalCardsTitle.UseMnemonic = false;

        // 
        // _lblTotalCardsValue
        // 
        this._lblTotalCardsValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblTotalCardsValue.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
        this._lblTotalCardsValue.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblTotalCardsValue.Location = new System.Drawing.Point(16, 35);
        this._lblTotalCardsValue.Name = "_lblTotalCardsValue";
        this._lblTotalCardsValue.Size = new System.Drawing.Size(326, 41);
        this._lblTotalCardsValue.TabIndex = 2;
        this._lblTotalCardsValue.Text = "0 thẻ";
        this._lblTotalCardsValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblTotalCardsValue.UseMnemonic = false;

        // 
        // _cardTotalCards
        // 
        this._cardTotalCards.BackColor = System.Drawing.Color.White;
        this._cardTotalCards.Controls.Add(this._lblTotalCardsValue);
        this._cardTotalCards.Controls.Add(this._lblTotalCardsTitle);
        this._cardTotalCards.Controls.Add(this._cardTotalCardsAccent);
        this._cardTotalCards.Dock = System.Windows.Forms.DockStyle.Fill;
        this._cardTotalCards.Location = new System.Drawing.Point(0, 0);
        this._cardTotalCards.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
        this._cardTotalCards.Name = "_cardTotalCards";
        this._cardTotalCards.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
        this._cardTotalCards.Size = new System.Drawing.Size(358, 86);
        this._cardTotalCards.TabIndex = 0;
        this._cardTotalCards.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);

        // 
        // _cardActiveCardsAccent
        // 
        this._cardActiveCardsAccent.BackColor = System.Drawing.Color.FromArgb(34, 150, 100);
        this._cardActiveCardsAccent.Dock = System.Windows.Forms.DockStyle.Top;
        this._cardActiveCardsAccent.Location = new System.Drawing.Point(16, 10);
        this._cardActiveCardsAccent.Name = "_cardActiveCardsAccent";
        this._cardActiveCardsAccent.Size = new System.Drawing.Size(326, 3);
        this._cardActiveCardsAccent.TabIndex = 0;

        // 
        // _lblActiveCardsTitle
        // 
        this._lblActiveCardsTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblActiveCardsTitle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
        this._lblActiveCardsTitle.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblActiveCardsTitle.Location = new System.Drawing.Point(16, 13);
        this._lblActiveCardsTitle.Name = "_lblActiveCardsTitle";
        this._lblActiveCardsTitle.Size = new System.Drawing.Size(326, 22);
        this._lblActiveCardsTitle.TabIndex = 1;
        this._lblActiveCardsTitle.Text = "Thẻ đang hoạt động";
        this._lblActiveCardsTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
        this._lblActiveCardsTitle.UseMnemonic = false;

        // 
        // _lblActiveCardsValue
        // 
        this._lblActiveCardsValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblActiveCardsValue.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
        this._lblActiveCardsValue.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblActiveCardsValue.Location = new System.Drawing.Point(16, 35);
        this._lblActiveCardsValue.Name = "_lblActiveCardsValue";
        this._lblActiveCardsValue.Size = new System.Drawing.Size(326, 41);
        this._lblActiveCardsValue.TabIndex = 2;
        this._lblActiveCardsValue.Text = "0 thẻ";
        this._lblActiveCardsValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblActiveCardsValue.UseMnemonic = false;

        // 
        // _cardActiveCards
        // 
        this._cardActiveCards.BackColor = System.Drawing.Color.White;
        this._cardActiveCards.Controls.Add(this._lblActiveCardsValue);
        this._cardActiveCards.Controls.Add(this._lblActiveCardsTitle);
        this._cardActiveCards.Controls.Add(this._cardActiveCardsAccent);
        this._cardActiveCards.Dock = System.Windows.Forms.DockStyle.Fill;
        this._cardActiveCards.Location = new System.Drawing.Point(370, 0);
        this._cardActiveCards.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
        this._cardActiveCards.Name = "_cardActiveCards";
        this._cardActiveCards.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
        this._cardActiveCards.Size = new System.Drawing.Size(358, 86);
        this._cardActiveCards.TabIndex = 1;
        this._cardActiveCards.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);

        // 
        // _cardTotalPointsAccent
        // 
        this._cardTotalPointsAccent.BackColor = System.Drawing.Color.FromArgb(132, 102, 196);
        this._cardTotalPointsAccent.Dock = System.Windows.Forms.DockStyle.Top;
        this._cardTotalPointsAccent.Location = new System.Drawing.Point(16, 10);
        this._cardTotalPointsAccent.Name = "_cardTotalPointsAccent";
        this._cardTotalPointsAccent.Size = new System.Drawing.Size(328, 3);
        this._cardTotalPointsAccent.TabIndex = 0;

        // 
        // _lblTotalPointsTitle
        // 
        this._lblTotalPointsTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblTotalPointsTitle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
        this._lblTotalPointsTitle.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblTotalPointsTitle.Location = new System.Drawing.Point(16, 13);
        this._lblTotalPointsTitle.Name = "_lblTotalPointsTitle";
        this._lblTotalPointsTitle.Size = new System.Drawing.Size(328, 22);
        this._lblTotalPointsTitle.TabIndex = 1;
        this._lblTotalPointsTitle.Text = "Tổng điểm tích lũy";
        this._lblTotalPointsTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
        this._lblTotalPointsTitle.UseMnemonic = false;

        // 
        // _lblTotalPointsValue
        // 
        this._lblTotalPointsValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblTotalPointsValue.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
        this._lblTotalPointsValue.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblTotalPointsValue.Location = new System.Drawing.Point(16, 35);
        this._lblTotalPointsValue.Name = "_lblTotalPointsValue";
        this._lblTotalPointsValue.Size = new System.Drawing.Size(328, 41);
        this._lblTotalPointsValue.TabIndex = 2;
        this._lblTotalPointsValue.Text = "0 điểm";
        this._lblTotalPointsValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblTotalPointsValue.UseMnemonic = false;

        // 
        // _cardTotalPoints
        // 
        this._cardTotalPoints.BackColor = System.Drawing.Color.White;
        this._cardTotalPoints.Controls.Add(this._lblTotalPointsValue);
        this._cardTotalPoints.Controls.Add(this._lblTotalPointsTitle);
        this._cardTotalPoints.Controls.Add(this._cardTotalPointsAccent);
        this._cardTotalPoints.Dock = System.Windows.Forms.DockStyle.Fill;
        this._cardTotalPoints.Location = new System.Drawing.Point(740, 0);
        this._cardTotalPoints.Margin = new System.Windows.Forms.Padding(0);
        this._cardTotalPoints.Name = "_cardTotalPoints";
        this._cardTotalPoints.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
        this._cardTotalPoints.Size = new System.Drawing.Size(360, 86);
        this._cardTotalPoints.TabIndex = 2;
        this._cardTotalPoints.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);

        // 
        // _summaryGrid
        // 
        this._summaryGrid.ColumnCount = 3;
        this._summaryGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
        this._summaryGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
        this._summaryGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3334F));
        this._summaryGrid.Controls.Add(this._cardTotalCards, 0, 0);
        this._summaryGrid.Controls.Add(this._cardActiveCards, 1, 0);
        this._summaryGrid.Controls.Add(this._cardTotalPoints, 2, 0);
        this._summaryGrid.Dock = System.Windows.Forms.DockStyle.Top;
        this._summaryGrid.Location = new System.Drawing.Point(0, 128);
        this._summaryGrid.Name = "_summaryGrid";
        this._summaryGrid.RowCount = 1;
        this._summaryGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this._summaryGrid.Size = new System.Drawing.Size(1100, 86);
        this._summaryGrid.TabIndex = 2;

        // 
        // _spacerMid
        // 
        this._spacerMid.Dock = System.Windows.Forms.DockStyle.Top;
        this._spacerMid.Location = new System.Drawing.Point(0, 214);
        this._spacerMid.Name = "_spacerMid";
        this._spacerMid.Size = new System.Drawing.Size(1100, 12);
        this._spacerMid.TabIndex = 3;

        // 
        // _lblGridSection
        // 
        this._lblGridSection.Dock = System.Windows.Forms.DockStyle.Left;
        this._lblGridSection.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this._lblGridSection.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblGridSection.Location = new System.Drawing.Point(16, 0);
        this._lblGridSection.Name = "_lblGridSection";
        this._lblGridSection.Size = new System.Drawing.Size(340, 38);
        this._lblGridSection.TabIndex = 0;
        this._lblGridSection.Text = "Danh sách thẻ thành viên";
        this._lblGridSection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblGridSection.UseMnemonic = false;

        // 
        // _lblGridCount
        // 
        this._lblGridCount.Dock = System.Windows.Forms.DockStyle.Right;
        this._lblGridCount.Font = new System.Drawing.Font("Segoe UI", 8.75F);
        this._lblGridCount.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblGridCount.Location = new System.Drawing.Point(782, 0);
        this._lblGridCount.Name = "_lblGridCount";
        this._lblGridCount.Size = new System.Drawing.Size(300, 38);
        this._lblGridCount.TabIndex = 1;
        this._lblGridCount.Text = "0 thẻ thành viên";
        this._lblGridCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this._lblGridCount.UseMnemonic = false;

        // 
        // _pnlGridHeader
        // 
        this._pnlGridHeader.BackColor = System.Drawing.Color.White;
        this._pnlGridHeader.Controls.Add(this._lblGridSection);
        this._pnlGridHeader.Controls.Add(this._lblGridCount);
        this._pnlGridHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this._pnlGridHeader.Location = new System.Drawing.Point(1, 1);
        this._pnlGridHeader.Name = "_pnlGridHeader";
        this._pnlGridHeader.Padding = new System.Windows.Forms.Padding(16, 0, 16, 1);
        this._pnlGridHeader.Size = new System.Drawing.Size(1098, 39);
        this._pnlGridHeader.TabIndex = 0;
        this._pnlGridHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.GridHeaderPanel_Paint);

        // 
        // _lblGridFooter
        // 
        this._lblGridFooter.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblGridFooter.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this._lblGridFooter.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblGridFooter.Location = new System.Drawing.Point(16, 1);
        this._lblGridFooter.Name = "_lblGridFooter";
        this._lblGridFooter.Size = new System.Drawing.Size(1066, 31);
        this._lblGridFooter.TabIndex = 0;
        this._lblGridFooter.Text = "Dữ liệu thẻ thành viên cập nhật theo giao dịch thực tế";
        this._lblGridFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblGridFooter.UseMnemonic = false;

        // 
        // _pnlGridFooter
        // 
        this._pnlGridFooter.BackColor = System.Drawing.Color.FromArgb(255, 250, 252);
        this._pnlGridFooter.Controls.Add(this._lblGridFooter);
        this._pnlGridFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._pnlGridFooter.Location = new System.Drawing.Point(1, 421);
        this._pnlGridFooter.Name = "_pnlGridFooter";
        this._pnlGridFooter.Padding = new System.Windows.Forms.Padding(16, 1, 16, 0);
        this._pnlGridFooter.Size = new System.Drawing.Size(1098, 32);
        this._pnlGridFooter.TabIndex = 2;
        this._pnlGridFooter.Paint += new System.Windows.Forms.PaintEventHandler(this.GridFooterPanel_Paint);

        // 
        // _grid
        // 
        this._grid.AllowUserToAddRows = false;
        this._grid.AllowUserToDeleteRows = false;
        this._grid.AllowUserToResizeRows = false;
        altCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 250, 252);
        this._grid.AlternatingRowsDefaultCellStyle = altCellStyle;
        this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this._grid.BackgroundColor = System.Drawing.Color.White;
        this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this._grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this._grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        headerCellStyle.BackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        headerCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        headerCellStyle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        headerCellStyle.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
        headerCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        this._grid.ColumnHeadersDefaultCellStyle = headerCellStyle;
        this._grid.ColumnHeadersHeight = 44;
        this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        defaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        defaultCellStyle.BackColor = System.Drawing.Color.White;
        defaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        defaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        defaultCellStyle.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
        defaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(252, 229, 239);
        defaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        defaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        this._grid.DefaultCellStyle = defaultCellStyle;
        this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
        this._grid.EnableHeadersVisualStyles = false;
        this._grid.GridColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._grid.Location = new System.Drawing.Point(1, 40);
        this._grid.MultiSelect = false;
        this._grid.Name = "_grid";
        this._grid.ReadOnly = true;
        this._grid.RowHeadersVisible = false;
        this._grid.RowTemplate.Height = 42;
        this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this._grid.Size = new System.Drawing.Size(1098, 381);
        this._grid.TabIndex = 1;

        // 
        // _lblEmptyTitle
        // 
        this._lblEmptyTitle.AutoSize = true;
        this._lblEmptyTitle.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblEmptyTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this._lblEmptyTitle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblEmptyTitle.Location = new System.Drawing.Point(3, 158);
        this._lblEmptyTitle.Name = "_lblEmptyTitle";
        this._lblEmptyTitle.Size = new System.Drawing.Size(1092, 21);
        this._lblEmptyTitle.TabIndex = 0;
        this._lblEmptyTitle.Text = "Không tìm thấy thẻ thành viên phù hợp";
        this._lblEmptyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        // 
        // _lblEmptyDesc
        // 
        this._lblEmptyDesc.AutoSize = true;
        this._lblEmptyDesc.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblEmptyDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._lblEmptyDesc.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblEmptyDesc.Location = new System.Drawing.Point(3, 179);
        this._lblEmptyDesc.Name = "_lblEmptyDesc";
        this._lblEmptyDesc.Padding = new System.Windows.Forms.Padding(24, 6, 24, 0);
        this._lblEmptyDesc.Size = new System.Drawing.Size(1092, 23);
        this._lblEmptyDesc.TabIndex = 1;
        this._lblEmptyDesc.Text = "Thử thay đổi từ khóa tìm kiếm hoặc bộ lọc hạng thẻ.";
        this._lblEmptyDesc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        // 
        // _emptyLayout
        // 
        this._emptyLayout.ColumnCount = 1;
        this._emptyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this._emptyLayout.Controls.Add(this._lblEmptyTitle, 0, 1);
        this._emptyLayout.Controls.Add(this._lblEmptyDesc, 0, 2);
        this._emptyLayout.Dock = System.Windows.Forms.DockStyle.Fill;
        this._emptyLayout.Location = new System.Drawing.Point(0, 0);
        this._emptyLayout.Name = "_emptyLayout";
        this._emptyLayout.RowCount = 4;
        this._emptyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
        this._emptyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this._emptyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this._emptyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
        this._emptyLayout.Size = new System.Drawing.Size(1098, 381);
        this._emptyLayout.TabIndex = 0;

        // 
        // _pnlEmptyState
        // 
        this._pnlEmptyState.BackColor = System.Drawing.Color.FromArgb(255, 251, 253);
        this._pnlEmptyState.Controls.Add(this._emptyLayout);
        this._pnlEmptyState.Dock = System.Windows.Forms.DockStyle.Fill;
        this._pnlEmptyState.Location = new System.Drawing.Point(1, 40);
        this._pnlEmptyState.Name = "_pnlEmptyState";
        this._pnlEmptyState.Size = new System.Drawing.Size(1098, 381);
        this._pnlEmptyState.TabIndex = 3;
        this._pnlEmptyState.Visible = false;

        // 
        // _cardGrid
        // 
        this._cardGrid.BackColor = System.Drawing.Color.White;
        this._cardGrid.Controls.Add(this._pnlEmptyState);
        this._cardGrid.Controls.Add(this._grid);
        this._cardGrid.Controls.Add(this._pnlGridFooter);
        this._cardGrid.Controls.Add(this._pnlGridHeader);
        this._cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        this._cardGrid.Location = new System.Drawing.Point(0, 226);
        this._cardGrid.Name = "_cardGrid";
        this._cardGrid.Padding = new System.Windows.Forms.Padding(1);
        this._cardGrid.Size = new System.Drawing.Size(1100, 454);
        this._cardGrid.TabIndex = 4;
        this._cardGrid.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);

        // 
        // CustomerMembershipView
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.Controls.Add(this._cardGrid);
        this.Controls.Add(this._spacerMid);
        this.Controls.Add(this._summaryGrid);
        this.Controls.Add(this._spacerTop);
        this.Controls.Add(this._toolbar);
        this.Name = "CustomerMembershipView";
        this.Size = new System.Drawing.Size(1100, 680);
        this.Load += new System.EventHandler(this.CustomerMembershipView_Load);

        this._toolbar.ResumeLayout(false);
        this._toolbar.PerformLayout();
        this._toolbarLayout.ResumeLayout(false);
        this._toolbarLayout.PerformLayout();
        this._filterGrid.ResumeLayout(false);
        this._filterGrid.PerformLayout();
        this._summaryGrid.ResumeLayout(false);
        this._cardTotalCards.ResumeLayout(false);
        this._cardActiveCards.ResumeLayout(false);
        this._cardTotalPoints.ResumeLayout(false);
        this._cardGrid.ResumeLayout(false);
        this._pnlGridHeader.ResumeLayout(false);
        this._pnlGridFooter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
        this._pnlEmptyState.ResumeLayout(false);
        this._emptyLayout.ResumeLayout(false);
        this._emptyLayout.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}

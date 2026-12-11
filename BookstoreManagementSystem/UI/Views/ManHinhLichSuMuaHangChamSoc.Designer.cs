#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class CustomerPurchaseHistoryView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _pnlCustomerSelect = null!;
    private System.Windows.Forms.TableLayoutPanel _topLayout = null!;
    private System.Windows.Forms.TableLayoutPanel _selectRowGrid = null!;
    private System.Windows.Forms.Label _lblScreenTitle = null!;
    private System.Windows.Forms.Label _lblScreenSubtitle = null!;
    private System.Windows.Forms.Label _lblSelectCustomer = null!;
    private System.Windows.Forms.ComboBox _cboCustomer = null!;
    private System.Windows.Forms.TextBox _txtQuickSearch = null!;
    private System.Windows.Forms.Button _btnRefresh = null!;
    private System.Windows.Forms.Label _lblCustomerMeta = null!;
    private System.Windows.Forms.Panel _spacerTop = null!;
    private System.Windows.Forms.TableLayoutPanel _summaryGrid = null!;
    private System.Windows.Forms.Panel _cardTotalOrders = null!;
    private System.Windows.Forms.Panel _cardTotalOrdersAccent = null!;
    private System.Windows.Forms.Label _lblTotalOrdersTitle = null!;
    private System.Windows.Forms.Label _lblTotalOrdersValue = null!;
    private System.Windows.Forms.Panel _cardTotalSpent = null!;
    private System.Windows.Forms.Panel _cardTotalSpentAccent = null!;
    private System.Windows.Forms.Label _lblTotalSpentTitle = null!;
    private System.Windows.Forms.Label _lblTotalSpentValue = null!;
    private System.Windows.Forms.Panel _cardTotalBooks = null!;
    private System.Windows.Forms.Panel _cardTotalBooksAccent = null!;
    private System.Windows.Forms.Label _lblTotalBooksTitle = null!;
    private System.Windows.Forms.Label _lblTotalBooksValue = null!;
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

        this._pnlCustomerSelect = new System.Windows.Forms.Panel();
        this._topLayout = new System.Windows.Forms.TableLayoutPanel();
        this._selectRowGrid = new System.Windows.Forms.TableLayoutPanel();
        this._lblScreenTitle = new System.Windows.Forms.Label();
        this._lblScreenSubtitle = new System.Windows.Forms.Label();
        this._lblSelectCustomer = new System.Windows.Forms.Label();
        this._cboCustomer = new System.Windows.Forms.ComboBox();
        this._txtQuickSearch = new System.Windows.Forms.TextBox();
        this._btnRefresh = new System.Windows.Forms.Button();
        this._lblCustomerMeta = new System.Windows.Forms.Label();
        this._spacerTop = new System.Windows.Forms.Panel();
        this._summaryGrid = new System.Windows.Forms.TableLayoutPanel();
        this._cardTotalOrders = new System.Windows.Forms.Panel();
        this._cardTotalOrdersAccent = new System.Windows.Forms.Panel();
        this._lblTotalOrdersTitle = new System.Windows.Forms.Label();
        this._lblTotalOrdersValue = new System.Windows.Forms.Label();
        this._cardTotalSpent = new System.Windows.Forms.Panel();
        this._cardTotalSpentAccent = new System.Windows.Forms.Panel();
        this._lblTotalSpentTitle = new System.Windows.Forms.Label();
        this._lblTotalSpentValue = new System.Windows.Forms.Label();
        this._cardTotalBooks = new System.Windows.Forms.Panel();
        this._cardTotalBooksAccent = new System.Windows.Forms.Panel();
        this._lblTotalBooksTitle = new System.Windows.Forms.Label();
        this._lblTotalBooksValue = new System.Windows.Forms.Label();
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

        this._pnlCustomerSelect.SuspendLayout();
        this._topLayout.SuspendLayout();
        this._selectRowGrid.SuspendLayout();
        this._summaryGrid.SuspendLayout();
        this._cardTotalOrders.SuspendLayout();
        this._cardTotalSpent.SuspendLayout();
        this._cardTotalBooks.SuspendLayout();
        this._cardGrid.SuspendLayout();
        this._pnlGridHeader.SuspendLayout();
        this._pnlGridFooter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
        this._pnlEmptyState.SuspendLayout();
        this._emptyLayout.SuspendLayout();
        this.SuspendLayout();

        // 
        // _lblScreenTitle
        // 
        this._lblScreenTitle.AutoSize = true;
        this._lblScreenTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this._lblScreenTitle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblScreenTitle.Location = new System.Drawing.Point(0, 0);
        this._lblScreenTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
        this._lblScreenTitle.Name = "_lblScreenTitle";
        this._lblScreenTitle.Size = new System.Drawing.Size(276, 25);
        this._lblScreenTitle.TabIndex = 0;
        this._lblScreenTitle.Text = "Lịch sử mua hàng của khách hàng";
        this._lblScreenTitle.UseMnemonic = false;

        // 
        // _lblScreenSubtitle
        // 
        this._lblScreenSubtitle.AutoSize = true;
        this._lblScreenSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
        this._lblScreenSubtitle.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblScreenSubtitle.Location = new System.Drawing.Point(0, 27);
        this._lblScreenSubtitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
        this._lblScreenSubtitle.Name = "_lblScreenSubtitle";
        this._lblScreenSubtitle.Size = new System.Drawing.Size(360, 15);
        this._lblScreenSubtitle.TabIndex = 1;
        this._lblScreenSubtitle.Text = "Tìm kiếm hoặc chọn khách hàng để xem chi tiết hóa đơn đã mua";
        this._lblScreenSubtitle.UseMnemonic = false;

        // 
        // _lblSelectCustomer
        // 
        this._lblSelectCustomer.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this._lblSelectCustomer.AutoSize = true;
        this._lblSelectCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblSelectCustomer.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblSelectCustomer.Location = new System.Drawing.Point(0, 9);
        this._lblSelectCustomer.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
        this._lblSelectCustomer.Name = "_lblSelectCustomer";
        this._lblSelectCustomer.Size = new System.Drawing.Size(115, 17);
        this._lblSelectCustomer.TabIndex = 0;
        this._lblSelectCustomer.Text = "Chọn khách hàng:";
        this._lblSelectCustomer.UseMnemonic = false;

        // 
        // _cboCustomer
        // 
        this._cboCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
        this._cboCustomer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
        this._cboCustomer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
        this._cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
        this._cboCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._cboCustomer.FormattingEnabled = true;
        this._cboCustomer.Location = new System.Drawing.Point(125, 5);
        this._cboCustomer.Margin = new System.Windows.Forms.Padding(0, 3, 14, 3);
        this._cboCustomer.MaximumSize = new System.Drawing.Size(420, 30);
        this._cboCustomer.MinimumSize = new System.Drawing.Size(200, 0);
        this._cboCustomer.Name = "_cboCustomer";
        this._cboCustomer.Size = new System.Drawing.Size(420, 25);
        this._cboCustomer.TabIndex = 1;
        this._cboCustomer.SelectedIndexChanged += new System.EventHandler(this.CboCustomer_SelectedIndexChanged);

        // 
        // _txtQuickSearch
        // 
        this._txtQuickSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
        this._txtQuickSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtQuickSearch.Location = new System.Drawing.Point(577, 5);
        this._txtQuickSearch.Margin = new System.Windows.Forms.Padding(0, 4, 14, 4);
        this._txtQuickSearch.MaximumSize = new System.Drawing.Size(380, 30);
        this._txtQuickSearch.MinimumSize = new System.Drawing.Size(180, 0);
        this._txtQuickSearch.Name = "_txtQuickSearch";
        this._txtQuickSearch.PlaceholderText = "Lọc nhanh theo tên, mã KH, SĐT...";
        this._txtQuickSearch.Size = new System.Drawing.Size(369, 25);
        this._txtQuickSearch.TabIndex = 2;
        this._txtQuickSearch.TextChanged += new System.EventHandler(this.TxtQuickSearch_TextChanged);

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
        this._btnRefresh.Location = new System.Drawing.Point(960, 2);
        this._btnRefresh.Margin = new System.Windows.Forms.Padding(0);
        this._btnRefresh.Name = "_btnRefresh";
        this._btnRefresh.Size = new System.Drawing.Size(108, 32);
        this._btnRefresh.TabIndex = 3;
        this._btnRefresh.Text = "Làm mới";
        this._btnRefresh.UseMnemonic = false;
        this._btnRefresh.UseVisualStyleBackColor = false;
        this._btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

        // 
        // _selectRowGrid
        // 
        this._selectRowGrid.AutoSize = true;
        this._selectRowGrid.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this._selectRowGrid.ColumnCount = 4;
        this._selectRowGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this._selectRowGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54F));
        this._selectRowGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46F));
        this._selectRowGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this._selectRowGrid.Controls.Add(this._lblSelectCustomer, 0, 0);
        this._selectRowGrid.Controls.Add(this._cboCustomer, 1, 0);
        this._selectRowGrid.Controls.Add(this._txtQuickSearch, 2, 0);
        this._selectRowGrid.Controls.Add(this._btnRefresh, 3, 0);
        this._selectRowGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        this._selectRowGrid.Location = new System.Drawing.Point(0, 52);
        this._selectRowGrid.Margin = new System.Windows.Forms.Padding(0);
        this._selectRowGrid.Name = "_selectRowGrid";
        this._selectRowGrid.RowCount = 1;
        this._selectRowGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this._selectRowGrid.Size = new System.Drawing.Size(1068, 36);
        this._selectRowGrid.TabIndex = 2;

        // 
        // _lblCustomerMeta
        // 
        this._lblCustomerMeta.AutoEllipsis = true;
        this._lblCustomerMeta.AutoSize = true;
        this._lblCustomerMeta.Font = new System.Drawing.Font("Segoe UI", 9F);
        this._lblCustomerMeta.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblCustomerMeta.Location = new System.Drawing.Point(0, 95);
        this._lblCustomerMeta.Margin = new System.Windows.Forms.Padding(0, 7, 0, 0);
        this._lblCustomerMeta.Name = "_lblCustomerMeta";
        this._lblCustomerMeta.Size = new System.Drawing.Size(280, 15);
        this._lblCustomerMeta.TabIndex = 3;
        this._lblCustomerMeta.Text = "Thông tin khách hàng sẽ hiển thị sau khi chọn";
        this._lblCustomerMeta.UseMnemonic = false;

        // 
        // _topLayout
        // 
        this._topLayout.AutoSize = true;
        this._topLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this._topLayout.ColumnCount = 1;
        this._topLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this._topLayout.Controls.Add(this._lblScreenTitle, 0, 0);
        this._topLayout.Controls.Add(this._lblScreenSubtitle, 0, 1);
        this._topLayout.Controls.Add(this._selectRowGrid, 0, 2);
        this._topLayout.Controls.Add(this._lblCustomerMeta, 0, 3);
        this._topLayout.Dock = System.Windows.Forms.DockStyle.Top;
        this._topLayout.Location = new System.Drawing.Point(16, 14);
        this._topLayout.Name = "_topLayout";
        this._topLayout.RowCount = 4;
        this._topLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this._topLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this._topLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this._topLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this._topLayout.Size = new System.Drawing.Size(1068, 110);
        this._topLayout.TabIndex = 0;

        // 
        // _pnlCustomerSelect
        // 
        this._pnlCustomerSelect.AutoSize = true;
        this._pnlCustomerSelect.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this._pnlCustomerSelect.BackColor = System.Drawing.Color.White;
        this._pnlCustomerSelect.Controls.Add(this._topLayout);
        this._pnlCustomerSelect.Dock = System.Windows.Forms.DockStyle.Top;
        this._pnlCustomerSelect.Location = new System.Drawing.Point(0, 0);
        this._pnlCustomerSelect.Name = "_pnlCustomerSelect";
        this._pnlCustomerSelect.Padding = new System.Windows.Forms.Padding(16, 14, 16, 12);
        this._pnlCustomerSelect.Size = new System.Drawing.Size(1100, 136);
        this._pnlCustomerSelect.TabIndex = 0;
        this._pnlCustomerSelect.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);

        // 
        // _spacerTop
        // 
        this._spacerTop.Dock = System.Windows.Forms.DockStyle.Top;
        this._spacerTop.Location = new System.Drawing.Point(0, 136);
        this._spacerTop.Name = "_spacerTop";
        this._spacerTop.Size = new System.Drawing.Size(1100, 12);
        this._spacerTop.TabIndex = 1;

        // 
        // _cardTotalOrdersAccent
        // 
        this._cardTotalOrdersAccent.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._cardTotalOrdersAccent.Dock = System.Windows.Forms.DockStyle.Top;
        this._cardTotalOrdersAccent.Location = new System.Drawing.Point(16, 10);
        this._cardTotalOrdersAccent.Name = "_cardTotalOrdersAccent";
        this._cardTotalOrdersAccent.Size = new System.Drawing.Size(326, 3);
        this._cardTotalOrdersAccent.TabIndex = 0;

        // 
        // _lblTotalOrdersTitle
        // 
        this._lblTotalOrdersTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblTotalOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
        this._lblTotalOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblTotalOrdersTitle.Location = new System.Drawing.Point(16, 13);
        this._lblTotalOrdersTitle.Name = "_lblTotalOrdersTitle";
        this._lblTotalOrdersTitle.Size = new System.Drawing.Size(326, 22);
        this._lblTotalOrdersTitle.TabIndex = 1;
        this._lblTotalOrdersTitle.Text = "Tổng số hóa đơn";
        this._lblTotalOrdersTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
        this._lblTotalOrdersTitle.UseMnemonic = false;

        // 
        // _lblTotalOrdersValue
        // 
        this._lblTotalOrdersValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblTotalOrdersValue.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
        this._lblTotalOrdersValue.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblTotalOrdersValue.Location = new System.Drawing.Point(16, 35);
        this._lblTotalOrdersValue.Name = "_lblTotalOrdersValue";
        this._lblTotalOrdersValue.Size = new System.Drawing.Size(326, 41);
        this._lblTotalOrdersValue.TabIndex = 2;
        this._lblTotalOrdersValue.Text = "0 đơn";
        this._lblTotalOrdersValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblTotalOrdersValue.UseMnemonic = false;

        // 
        // _cardTotalOrders
        // 
        this._cardTotalOrders.BackColor = System.Drawing.Color.White;
        this._cardTotalOrders.Controls.Add(this._lblTotalOrdersValue);
        this._cardTotalOrders.Controls.Add(this._lblTotalOrdersTitle);
        this._cardTotalOrders.Controls.Add(this._cardTotalOrdersAccent);
        this._cardTotalOrders.Dock = System.Windows.Forms.DockStyle.Fill;
        this._cardTotalOrders.Location = new System.Drawing.Point(0, 0);
        this._cardTotalOrders.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
        this._cardTotalOrders.Name = "_cardTotalOrders";
        this._cardTotalOrders.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
        this._cardTotalOrders.Size = new System.Drawing.Size(358, 86);
        this._cardTotalOrders.TabIndex = 0;
        this._cardTotalOrders.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);

        // 
        // _cardTotalSpentAccent
        // 
        this._cardTotalSpentAccent.BackColor = System.Drawing.Color.FromArgb(34, 150, 100);
        this._cardTotalSpentAccent.Dock = System.Windows.Forms.DockStyle.Top;
        this._cardTotalSpentAccent.Location = new System.Drawing.Point(16, 10);
        this._cardTotalSpentAccent.Name = "_cardTotalSpentAccent";
        this._cardTotalSpentAccent.Size = new System.Drawing.Size(326, 3);
        this._cardTotalSpentAccent.TabIndex = 0;

        // 
        // _lblTotalSpentTitle
        // 
        this._lblTotalSpentTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblTotalSpentTitle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
        this._lblTotalSpentTitle.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblTotalSpentTitle.Location = new System.Drawing.Point(16, 13);
        this._lblTotalSpentTitle.Name = "_lblTotalSpentTitle";
        this._lblTotalSpentTitle.Size = new System.Drawing.Size(326, 22);
        this._lblTotalSpentTitle.TabIndex = 1;
        this._lblTotalSpentTitle.Text = "Tổng tiền đã mua";
        this._lblTotalSpentTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
        this._lblTotalSpentTitle.UseMnemonic = false;

        // 
        // _lblTotalSpentValue
        // 
        this._lblTotalSpentValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblTotalSpentValue.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
        this._lblTotalSpentValue.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblTotalSpentValue.Location = new System.Drawing.Point(16, 35);
        this._lblTotalSpentValue.Name = "_lblTotalSpentValue";
        this._lblTotalSpentValue.Size = new System.Drawing.Size(326, 41);
        this._lblTotalSpentValue.TabIndex = 2;
        this._lblTotalSpentValue.Text = "0 ₫";
        this._lblTotalSpentValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblTotalSpentValue.UseMnemonic = false;

        // 
        // _cardTotalSpent
        // 
        this._cardTotalSpent.BackColor = System.Drawing.Color.White;
        this._cardTotalSpent.Controls.Add(this._lblTotalSpentValue);
        this._cardTotalSpent.Controls.Add(this._lblTotalSpentTitle);
        this._cardTotalSpent.Controls.Add(this._cardTotalSpentAccent);
        this._cardTotalSpent.Dock = System.Windows.Forms.DockStyle.Fill;
        this._cardTotalSpent.Location = new System.Drawing.Point(370, 0);
        this._cardTotalSpent.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
        this._cardTotalSpent.Name = "_cardTotalSpent";
        this._cardTotalSpent.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
        this._cardTotalSpent.Size = new System.Drawing.Size(358, 86);
        this._cardTotalSpent.TabIndex = 1;
        this._cardTotalSpent.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);

        // 
        // _cardTotalBooksAccent
        // 
        this._cardTotalBooksAccent.BackColor = System.Drawing.Color.FromArgb(52, 128, 205);
        this._cardTotalBooksAccent.Dock = System.Windows.Forms.DockStyle.Top;
        this._cardTotalBooksAccent.Location = new System.Drawing.Point(16, 10);
        this._cardTotalBooksAccent.Name = "_cardTotalBooksAccent";
        this._cardTotalBooksAccent.Size = new System.Drawing.Size(328, 3);
        this._cardTotalBooksAccent.TabIndex = 0;

        // 
        // _lblTotalBooksTitle
        // 
        this._lblTotalBooksTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblTotalBooksTitle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
        this._lblTotalBooksTitle.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblTotalBooksTitle.Location = new System.Drawing.Point(16, 13);
        this._lblTotalBooksTitle.Name = "_lblTotalBooksTitle";
        this._lblTotalBooksTitle.Size = new System.Drawing.Size(328, 22);
        this._lblTotalBooksTitle.TabIndex = 1;
        this._lblTotalBooksTitle.Text = "Tổng số sách đã mua";
        this._lblTotalBooksTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
        this._lblTotalBooksTitle.UseMnemonic = false;

        // 
        // _lblTotalBooksValue
        // 
        this._lblTotalBooksValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblTotalBooksValue.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
        this._lblTotalBooksValue.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblTotalBooksValue.Location = new System.Drawing.Point(16, 35);
        this._lblTotalBooksValue.Name = "_lblTotalBooksValue";
        this._lblTotalBooksValue.Size = new System.Drawing.Size(328, 41);
        this._lblTotalBooksValue.TabIndex = 2;
        this._lblTotalBooksValue.Text = "0 cuốn";
        this._lblTotalBooksValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblTotalBooksValue.UseMnemonic = false;

        // 
        // _cardTotalBooks
        // 
        this._cardTotalBooks.BackColor = System.Drawing.Color.White;
        this._cardTotalBooks.Controls.Add(this._lblTotalBooksValue);
        this._cardTotalBooks.Controls.Add(this._lblTotalBooksTitle);
        this._cardTotalBooks.Controls.Add(this._cardTotalBooksAccent);
        this._cardTotalBooks.Dock = System.Windows.Forms.DockStyle.Fill;
        this._cardTotalBooks.Location = new System.Drawing.Point(740, 0);
        this._cardTotalBooks.Margin = new System.Windows.Forms.Padding(0);
        this._cardTotalBooks.Name = "_cardTotalBooks";
        this._cardTotalBooks.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
        this._cardTotalBooks.Size = new System.Drawing.Size(360, 86);
        this._cardTotalBooks.TabIndex = 2;
        this._cardTotalBooks.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);

        // 
        // _summaryGrid
        // 
        this._summaryGrid.ColumnCount = 3;
        this._summaryGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
        this._summaryGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
        this._summaryGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3334F));
        this._summaryGrid.Controls.Add(this._cardTotalOrders, 0, 0);
        this._summaryGrid.Controls.Add(this._cardTotalSpent, 1, 0);
        this._summaryGrid.Controls.Add(this._cardTotalBooks, 2, 0);
        this._summaryGrid.Dock = System.Windows.Forms.DockStyle.Top;
        this._summaryGrid.Location = new System.Drawing.Point(0, 148);
        this._summaryGrid.Name = "_summaryGrid";
        this._summaryGrid.RowCount = 1;
        this._summaryGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this._summaryGrid.Size = new System.Drawing.Size(1100, 86);
        this._summaryGrid.TabIndex = 2;

        // 
        // _spacerMid
        // 
        this._spacerMid.Dock = System.Windows.Forms.DockStyle.Top;
        this._spacerMid.Location = new System.Drawing.Point(0, 234);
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
        this._lblGridSection.Text = "Danh sách hóa đơn đã mua";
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
        this._lblGridCount.Text = "0 hóa đơn";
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
        this._lblGridFooter.Text = "Chọn khách hàng để xem chi tiết lịch sử hóa đơn";
        this._lblGridFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblGridFooter.UseMnemonic = false;

        // 
        // _pnlGridFooter
        // 
        this._pnlGridFooter.BackColor = System.Drawing.Color.FromArgb(255, 250, 252);
        this._pnlGridFooter.Controls.Add(this._lblGridFooter);
        this._pnlGridFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._pnlGridFooter.Location = new System.Drawing.Point(1, 401);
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
        this._grid.Size = new System.Drawing.Size(1098, 361);
        this._grid.TabIndex = 1;

        // 
        // _lblEmptyTitle
        // 
        this._lblEmptyTitle.AutoSize = true;
        this._lblEmptyTitle.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblEmptyTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this._lblEmptyTitle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblEmptyTitle.Location = new System.Drawing.Point(3, 148);
        this._lblEmptyTitle.Name = "_lblEmptyTitle";
        this._lblEmptyTitle.Size = new System.Drawing.Size(1092, 21);
        this._lblEmptyTitle.TabIndex = 0;
        this._lblEmptyTitle.Text = "Khách hàng chưa có lịch sử mua hàng";
        this._lblEmptyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        // 
        // _lblEmptyDesc
        // 
        this._lblEmptyDesc.AutoSize = true;
        this._lblEmptyDesc.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblEmptyDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._lblEmptyDesc.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblEmptyDesc.Location = new System.Drawing.Point(3, 169);
        this._lblEmptyDesc.Name = "_lblEmptyDesc";
        this._lblEmptyDesc.Padding = new System.Windows.Forms.Padding(24, 6, 24, 0);
        this._lblEmptyDesc.Size = new System.Drawing.Size(1092, 23);
        this._lblEmptyDesc.TabIndex = 1;
        this._lblEmptyDesc.Text = "Các hóa đơn phát sinh tại quầy bán hàng sẽ tự động hiển thị tại đây.";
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
        this._emptyLayout.Size = new System.Drawing.Size(1098, 361);
        this._emptyLayout.TabIndex = 0;

        // 
        // _pnlEmptyState
        // 
        this._pnlEmptyState.BackColor = System.Drawing.Color.FromArgb(255, 251, 253);
        this._pnlEmptyState.Controls.Add(this._emptyLayout);
        this._pnlEmptyState.Dock = System.Windows.Forms.DockStyle.Fill;
        this._pnlEmptyState.Location = new System.Drawing.Point(1, 40);
        this._pnlEmptyState.Name = "_pnlEmptyState";
        this._pnlEmptyState.Size = new System.Drawing.Size(1098, 361);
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
        this._cardGrid.Location = new System.Drawing.Point(0, 246);
        this._cardGrid.Name = "_cardGrid";
        this._cardGrid.Padding = new System.Windows.Forms.Padding(1);
        this._cardGrid.Size = new System.Drawing.Size(1100, 434);
        this._cardGrid.TabIndex = 4;
        this._cardGrid.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);

        // 
        // CustomerPurchaseHistoryView
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.Controls.Add(this._cardGrid);
        this.Controls.Add(this._spacerMid);
        this.Controls.Add(this._summaryGrid);
        this.Controls.Add(this._spacerTop);
        this.Controls.Add(this._pnlCustomerSelect);
        this.Name = "CustomerPurchaseHistoryView";
        this.Size = new System.Drawing.Size(1100, 680);
        this.Load += new System.EventHandler(this.CustomerPurchaseHistoryView_Load);

        this._pnlCustomerSelect.ResumeLayout(false);
        this._pnlCustomerSelect.PerformLayout();
        this._topLayout.ResumeLayout(false);
        this._topLayout.PerformLayout();
        this._selectRowGrid.ResumeLayout(false);
        this._selectRowGrid.PerformLayout();
        this._summaryGrid.ResumeLayout(false);
        this._cardTotalOrders.ResumeLayout(false);
        this._cardTotalSpent.ResumeLayout(false);
        this._cardTotalBooks.ResumeLayout(false);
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

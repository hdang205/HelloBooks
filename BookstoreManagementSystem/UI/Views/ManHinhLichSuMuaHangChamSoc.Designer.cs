#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class CustomerPurchaseHistoryView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _pnlCustomerSelect = null!;
    private System.Windows.Forms.TableLayoutPanel _topLayout = null!;
    private System.Windows.Forms.TableLayoutPanel _selectRowGrid = null!;
    private System.Windows.Forms.Label _lblScreenTitle = null!;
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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        _pnlCustomerSelect = new Panel();
        _topLayout = new TableLayoutPanel();
        _lblScreenTitle = new Label();
        _selectRowGrid = new TableLayoutPanel();
        _lblSelectCustomer = new Label();
        _cboCustomer = new ComboBox();
        _txtQuickSearch = new TextBox();
        _btnRefresh = new Button();
        _lblCustomerMeta = new Label();
        _spacerTop = new Panel();
        _summaryGrid = new TableLayoutPanel();
        _cardTotalOrders = new Panel();
        _lblTotalOrdersValue = new Label();
        _lblTotalOrdersTitle = new Label();
        _cardTotalOrdersAccent = new Panel();
        _cardTotalSpent = new Panel();
        _lblTotalSpentValue = new Label();
        _lblTotalSpentTitle = new Label();
        _cardTotalSpentAccent = new Panel();
        _cardTotalBooks = new Panel();
        _lblTotalBooksValue = new Label();
        _lblTotalBooksTitle = new Label();
        _cardTotalBooksAccent = new Panel();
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
        _pnlCustomerSelect.SuspendLayout();
        _topLayout.SuspendLayout();
        _selectRowGrid.SuspendLayout();
        _summaryGrid.SuspendLayout();
        _cardTotalOrders.SuspendLayout();
        _cardTotalSpent.SuspendLayout();
        _cardTotalBooks.SuspendLayout();
        _cardGrid.SuspendLayout();
        _pnlEmptyState.SuspendLayout();
        _emptyLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
        _pnlGridFooter.SuspendLayout();
        _pnlGridHeader.SuspendLayout();
        SuspendLayout();
        // 
        // _pnlCustomerSelect
        // 
        _pnlCustomerSelect.AutoSize = true;
        _pnlCustomerSelect.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _pnlCustomerSelect.BackColor = Color.White;
        _pnlCustomerSelect.Controls.Add(_topLayout);
        _pnlCustomerSelect.Dock = DockStyle.Top;
        _pnlCustomerSelect.Location = new Point(0, 0);
        _pnlCustomerSelect.Margin = new Padding(3, 4, 3, 4);
        _pnlCustomerSelect.Name = "_pnlCustomerSelect";
        _pnlCustomerSelect.Padding = new Padding(18, 18, 18, 15);
        _pnlCustomerSelect.Size = new Size(1257, 141);
        _pnlCustomerSelect.TabIndex = 0;
        _pnlCustomerSelect.Paint += CardPanel_Paint;
        // 
        // _topLayout
        // 
        _topLayout.AutoSize = true;
        _topLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _topLayout.ColumnCount = 1;
        _topLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _topLayout.Controls.Add(_lblScreenTitle, 0, 0);
        _topLayout.Controls.Add(_selectRowGrid, 0, 2);
        _topLayout.Controls.Add(_lblCustomerMeta, 0, 3);
        _topLayout.Dock = DockStyle.Top;
        _topLayout.Location = new Point(18, 18);
        _topLayout.Margin = new Padding(3, 4, 3, 4);
        _topLayout.Name = "_topLayout";
        _topLayout.RowCount = 4;
        _topLayout.RowStyles.Add(new RowStyle());
        _topLayout.RowStyles.Add(new RowStyle());
        _topLayout.RowStyles.Add(new RowStyle());
        _topLayout.RowStyles.Add(new RowStyle());
        _topLayout.Size = new Size(1221, 108);
        _topLayout.TabIndex = 0;
        // 
        // _lblScreenTitle
        // 
        _lblScreenTitle.AutoSize = true;
        _lblScreenTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        _lblScreenTitle.ForeColor = Color.FromArgb(73, 59, 70);
        _lblScreenTitle.Location = new Point(0, 0);
        _lblScreenTitle.Margin = new Padding(0, 0, 0, 3);
        _lblScreenTitle.Name = "_lblScreenTitle";
        _lblScreenTitle.Size = new Size(348, 30);
        _lblScreenTitle.TabIndex = 0;
        _lblScreenTitle.Text = "Lịch sử mua hàng của khách hàng";
        _lblScreenTitle.UseMnemonic = false;
        // 
        // _selectRowGrid
        // 
        _selectRowGrid.AutoSize = true;
        _selectRowGrid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _selectRowGrid.ColumnCount = 4;
        _selectRowGrid.ColumnStyles.Add(new ColumnStyle());
        _selectRowGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
        _selectRowGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
        _selectRowGrid.ColumnStyles.Add(new ColumnStyle());
        _selectRowGrid.Controls.Add(_lblSelectCustomer, 0, 0);
        _selectRowGrid.Controls.Add(_cboCustomer, 1, 0);
        _selectRowGrid.Controls.Add(_txtQuickSearch, 2, 0);
        _selectRowGrid.Controls.Add(_btnRefresh, 3, 0);
        _selectRowGrid.Dock = DockStyle.Fill;
        _selectRowGrid.Location = new Point(0, 33);
        _selectRowGrid.Margin = new Padding(0);
        _selectRowGrid.Name = "_selectRowGrid";
        _selectRowGrid.RowCount = 1;
        _selectRowGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        _selectRowGrid.Size = new Size(1221, 46);
        _selectRowGrid.TabIndex = 2;
        // 
        // _lblSelectCustomer
        // 
        _lblSelectCustomer.Anchor = AnchorStyles.Left;
        _lblSelectCustomer.AutoSize = true;
        _lblSelectCustomer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblSelectCustomer.ForeColor = Color.FromArgb(73, 59, 70);
        _lblSelectCustomer.Location = new Point(0, 12);
        _lblSelectCustomer.Margin = new Padding(0, 0, 11, 0);
        _lblSelectCustomer.Name = "_lblSelectCustomer";
        _lblSelectCustomer.Size = new Size(147, 21);
        _lblSelectCustomer.TabIndex = 0;
        _lblSelectCustomer.Text = "Chọn khách hàng:";
        _lblSelectCustomer.UseMnemonic = false;
        // 
        // _cboCustomer
        // 
        _cboCustomer.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _cboCustomer.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        _cboCustomer.AutoCompleteSource = AutoCompleteSource.ListItems;
        _cboCustomer.Font = new Font("Segoe UI", 9.5F);
        _cboCustomer.FormattingEnabled = true;
        _cboCustomer.Location = new Point(158, 8);
        _cboCustomer.Margin = new Padding(0, 4, 16, 4);
        _cboCustomer.MaximumSize = new Size(479, 0);
        _cboCustomer.MinimumSize = new Size(228, 0);
        _cboCustomer.Name = "_cboCustomer";
        _cboCustomer.Size = new Size(479, 28);
        _cboCustomer.TabIndex = 1;
        _cboCustomer.SelectedIndexChanged += CboCustomer_SelectedIndexChanged;
        // 
        // _txtQuickSearch
        // 
        _txtQuickSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _txtQuickSearch.Font = new Font("Segoe UI", 9.5F);
        _txtQuickSearch.Location = new Point(665, 9);
        _txtQuickSearch.Margin = new Padding(0, 5, 16, 5);
        _txtQuickSearch.MaximumSize = new Size(434, 30);
        _txtQuickSearch.MinimumSize = new Size(205, 4);
        _txtQuickSearch.Name = "_txtQuickSearch";
        _txtQuickSearch.PlaceholderText = "Lọc nhanh theo tên, mã KH, SĐT...";
        _txtQuickSearch.Size = new Size(416, 28);
        _txtQuickSearch.TabIndex = 2;
        _txtQuickSearch.TextChanged += TxtQuickSearch_TextChanged;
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
        _btnRefresh.Location = new Point(1097, 2);
        _btnRefresh.Margin = new Padding(0);
        _btnRefresh.Name = "_btnRefresh";
        _btnRefresh.Size = new Size(123, 41);
        _btnRefresh.TabIndex = 3;
        _btnRefresh.Text = "Làm mới";
        _btnRefresh.UseMnemonic = false;
        _btnRefresh.UseVisualStyleBackColor = false;
        _btnRefresh.Click += BtnRefresh_Click;
        // 
        // _lblCustomerMeta
        // 
        _lblCustomerMeta.AutoEllipsis = true;
        _lblCustomerMeta.AutoSize = true;
        _lblCustomerMeta.Font = new Font("Segoe UI", 9F);
        _lblCustomerMeta.ForeColor = Color.FromArgb(145, 128, 140);
        _lblCustomerMeta.Location = new Point(0, 88);
        _lblCustomerMeta.Margin = new Padding(0, 9, 0, 0);
        _lblCustomerMeta.Name = "_lblCustomerMeta";
        _lblCustomerMeta.Size = new Size(307, 20);
        _lblCustomerMeta.TabIndex = 3;
        _lblCustomerMeta.Text = "Thông tin khách hàng sẽ hiển thị sau khi chọn";
        _lblCustomerMeta.UseMnemonic = false;
        // 
        // _spacerTop
        // 
        _spacerTop.Dock = DockStyle.Top;
        _spacerTop.Location = new Point(0, 141);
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
        _summaryGrid.Controls.Add(_cardTotalOrders, 0, 0);
        _summaryGrid.Controls.Add(_cardTotalSpent, 1, 0);
        _summaryGrid.Controls.Add(_cardTotalBooks, 2, 0);
        _summaryGrid.Dock = DockStyle.Top;
        _summaryGrid.Location = new Point(0, 156);
        _summaryGrid.Margin = new Padding(3, 4, 3, 4);
        _summaryGrid.Name = "_summaryGrid";
        _summaryGrid.RowCount = 1;
        _summaryGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _summaryGrid.Size = new Size(1257, 109);
        _summaryGrid.TabIndex = 2;
        // 
        // _cardTotalOrders
        // 
        _cardTotalOrders.BackColor = Color.White;
        _cardTotalOrders.Controls.Add(_lblTotalOrdersValue);
        _cardTotalOrders.Controls.Add(_lblTotalOrdersTitle);
        _cardTotalOrders.Controls.Add(_cardTotalOrdersAccent);
        _cardTotalOrders.Dock = DockStyle.Fill;
        _cardTotalOrders.Location = new Point(0, 0);
        _cardTotalOrders.Margin = new Padding(0, 0, 14, 0);
        _cardTotalOrders.Name = "_cardTotalOrders";
        _cardTotalOrders.Padding = new Padding(18, 13, 18, 13);
        _cardTotalOrders.Size = new Size(404, 109);
        _cardTotalOrders.TabIndex = 0;
        _cardTotalOrders.Paint += CardPanel_Paint;
        // 
        // _lblTotalOrdersValue
        // 
        _lblTotalOrdersValue.Dock = DockStyle.Fill;
        _lblTotalOrdersValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _lblTotalOrdersValue.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTotalOrdersValue.Location = new Point(18, 45);
        _lblTotalOrdersValue.Name = "_lblTotalOrdersValue";
        _lblTotalOrdersValue.Size = new Size(368, 51);
        _lblTotalOrdersValue.TabIndex = 2;
        _lblTotalOrdersValue.Text = "0 đơn";
        _lblTotalOrdersValue.TextAlign = ContentAlignment.MiddleLeft;
        _lblTotalOrdersValue.UseMnemonic = false;
        // 
        // _lblTotalOrdersTitle
        // 
        _lblTotalOrdersTitle.Dock = DockStyle.Top;
        _lblTotalOrdersTitle.Font = new Font("Segoe UI", 8.75F);
        _lblTotalOrdersTitle.ForeColor = Color.FromArgb(145, 128, 140);
        _lblTotalOrdersTitle.Location = new Point(18, 17);
        _lblTotalOrdersTitle.Name = "_lblTotalOrdersTitle";
        _lblTotalOrdersTitle.Size = new Size(368, 28);
        _lblTotalOrdersTitle.TabIndex = 1;
        _lblTotalOrdersTitle.Text = "Tổng số hóa đơn";
        _lblTotalOrdersTitle.TextAlign = ContentAlignment.BottomLeft;
        _lblTotalOrdersTitle.UseMnemonic = false;
        // 
        // _cardTotalOrdersAccent
        // 
        _cardTotalOrdersAccent.BackColor = Color.FromArgb(239, 190, 208);
        _cardTotalOrdersAccent.Dock = DockStyle.Top;
        _cardTotalOrdersAccent.Location = new Point(18, 13);
        _cardTotalOrdersAccent.Margin = new Padding(3, 4, 3, 4);
        _cardTotalOrdersAccent.Name = "_cardTotalOrdersAccent";
        _cardTotalOrdersAccent.Size = new Size(368, 4);
        _cardTotalOrdersAccent.TabIndex = 0;
        // 
        // _cardTotalSpent
        // 
        _cardTotalSpent.BackColor = Color.White;
        _cardTotalSpent.Controls.Add(_lblTotalSpentValue);
        _cardTotalSpent.Controls.Add(_lblTotalSpentTitle);
        _cardTotalSpent.Controls.Add(_cardTotalSpentAccent);
        _cardTotalSpent.Dock = DockStyle.Fill;
        _cardTotalSpent.Location = new Point(418, 0);
        _cardTotalSpent.Margin = new Padding(0, 0, 14, 0);
        _cardTotalSpent.Name = "_cardTotalSpent";
        _cardTotalSpent.Padding = new Padding(18, 13, 18, 13);
        _cardTotalSpent.Size = new Size(404, 109);
        _cardTotalSpent.TabIndex = 1;
        _cardTotalSpent.Paint += CardPanel_Paint;
        // 
        // _lblTotalSpentValue
        // 
        _lblTotalSpentValue.Dock = DockStyle.Fill;
        _lblTotalSpentValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _lblTotalSpentValue.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTotalSpentValue.Location = new Point(18, 45);
        _lblTotalSpentValue.Name = "_lblTotalSpentValue";
        _lblTotalSpentValue.Size = new Size(368, 51);
        _lblTotalSpentValue.TabIndex = 2;
        _lblTotalSpentValue.Text = "0 ₫";
        _lblTotalSpentValue.TextAlign = ContentAlignment.MiddleLeft;
        _lblTotalSpentValue.UseMnemonic = false;
        // 
        // _lblTotalSpentTitle
        // 
        _lblTotalSpentTitle.Dock = DockStyle.Top;
        _lblTotalSpentTitle.Font = new Font("Segoe UI", 8.75F);
        _lblTotalSpentTitle.ForeColor = Color.FromArgb(145, 128, 140);
        _lblTotalSpentTitle.Location = new Point(18, 17);
        _lblTotalSpentTitle.Name = "_lblTotalSpentTitle";
        _lblTotalSpentTitle.Size = new Size(368, 28);
        _lblTotalSpentTitle.TabIndex = 1;
        _lblTotalSpentTitle.Text = "Tổng tiền đã mua";
        _lblTotalSpentTitle.TextAlign = ContentAlignment.BottomLeft;
        _lblTotalSpentTitle.UseMnemonic = false;
        // 
        // _cardTotalSpentAccent
        // 
        _cardTotalSpentAccent.BackColor = Color.FromArgb(34, 150, 100);
        _cardTotalSpentAccent.Dock = DockStyle.Top;
        _cardTotalSpentAccent.Location = new Point(18, 13);
        _cardTotalSpentAccent.Margin = new Padding(3, 4, 3, 4);
        _cardTotalSpentAccent.Name = "_cardTotalSpentAccent";
        _cardTotalSpentAccent.Size = new Size(368, 4);
        _cardTotalSpentAccent.TabIndex = 0;
        // 
        // _cardTotalBooks
        // 
        _cardTotalBooks.BackColor = Color.White;
        _cardTotalBooks.Controls.Add(_lblTotalBooksValue);
        _cardTotalBooks.Controls.Add(_lblTotalBooksTitle);
        _cardTotalBooks.Controls.Add(_cardTotalBooksAccent);
        _cardTotalBooks.Dock = DockStyle.Fill;
        _cardTotalBooks.Location = new Point(836, 0);
        _cardTotalBooks.Margin = new Padding(0);
        _cardTotalBooks.Name = "_cardTotalBooks";
        _cardTotalBooks.Padding = new Padding(18, 13, 18, 13);
        _cardTotalBooks.Size = new Size(421, 109);
        _cardTotalBooks.TabIndex = 2;
        _cardTotalBooks.Paint += CardPanel_Paint;
        // 
        // _lblTotalBooksValue
        // 
        _lblTotalBooksValue.Dock = DockStyle.Fill;
        _lblTotalBooksValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _lblTotalBooksValue.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTotalBooksValue.Location = new Point(18, 45);
        _lblTotalBooksValue.Name = "_lblTotalBooksValue";
        _lblTotalBooksValue.Size = new Size(385, 51);
        _lblTotalBooksValue.TabIndex = 2;
        _lblTotalBooksValue.Text = "0 cuốn";
        _lblTotalBooksValue.TextAlign = ContentAlignment.MiddleLeft;
        _lblTotalBooksValue.UseMnemonic = false;
        // 
        // _lblTotalBooksTitle
        // 
        _lblTotalBooksTitle.Dock = DockStyle.Top;
        _lblTotalBooksTitle.Font = new Font("Segoe UI", 8.75F);
        _lblTotalBooksTitle.ForeColor = Color.FromArgb(145, 128, 140);
        _lblTotalBooksTitle.Location = new Point(18, 17);
        _lblTotalBooksTitle.Name = "_lblTotalBooksTitle";
        _lblTotalBooksTitle.Size = new Size(385, 28);
        _lblTotalBooksTitle.TabIndex = 1;
        _lblTotalBooksTitle.Text = "Tổng số sách đã mua";
        _lblTotalBooksTitle.TextAlign = ContentAlignment.BottomLeft;
        _lblTotalBooksTitle.UseMnemonic = false;
        // 
        // _cardTotalBooksAccent
        // 
        _cardTotalBooksAccent.BackColor = Color.FromArgb(52, 128, 205);
        _cardTotalBooksAccent.Dock = DockStyle.Top;
        _cardTotalBooksAccent.Location = new Point(18, 13);
        _cardTotalBooksAccent.Margin = new Padding(3, 4, 3, 4);
        _cardTotalBooksAccent.Name = "_cardTotalBooksAccent";
        _cardTotalBooksAccent.Size = new Size(385, 4);
        _cardTotalBooksAccent.TabIndex = 0;
        // 
        // _spacerMid
        // 
        _spacerMid.Dock = DockStyle.Top;
        _spacerMid.Location = new Point(0, 265);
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
        _cardGrid.Location = new Point(0, 280);
        _cardGrid.Margin = new Padding(3, 4, 3, 4);
        _cardGrid.Name = "_cardGrid";
        _cardGrid.Padding = new Padding(1);
        _cardGrid.Size = new Size(1257, 581);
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
        _pnlEmptyState.Size = new Size(1255, 489);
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
        _emptyLayout.Size = new Size(1255, 489);
        _emptyLayout.TabIndex = 0;
        // 
        // _lblEmptyTitle
        // 
        _lblEmptyTitle.AutoSize = true;
        _lblEmptyTitle.Dock = DockStyle.Fill;
        _lblEmptyTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _lblEmptyTitle.ForeColor = Color.FromArgb(73, 59, 70);
        _lblEmptyTitle.Location = new Point(3, 194);
        _lblEmptyTitle.Name = "_lblEmptyTitle";
        _lblEmptyTitle.Size = new Size(1249, 28);
        _lblEmptyTitle.TabIndex = 0;
        _lblEmptyTitle.Text = "Khách hàng chưa có lịch sử mua hàng";
        _lblEmptyTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // _lblEmptyDesc
        // 
        _lblEmptyDesc.AutoSize = true;
        _lblEmptyDesc.Dock = DockStyle.Fill;
        _lblEmptyDesc.Font = new Font("Segoe UI", 9.5F);
        _lblEmptyDesc.ForeColor = Color.FromArgb(145, 128, 140);
        _lblEmptyDesc.Location = new Point(3, 222);
        _lblEmptyDesc.Name = "_lblEmptyDesc";
        _lblEmptyDesc.Padding = new Padding(27, 8, 27, 0);
        _lblEmptyDesc.Size = new Size(1249, 29);
        _lblEmptyDesc.TabIndex = 1;
        _lblEmptyDesc.Text = "Các hóa đơn phát sinh tại quầy bán hàng sẽ tự động hiển thị tại đây.";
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
        _grid.Size = new Size(1255, 489);
        _grid.TabIndex = 1;
        // 
        // _pnlGridFooter
        // 
        _pnlGridFooter.BackColor = Color.FromArgb(255, 250, 252);
        _pnlGridFooter.Controls.Add(_lblGridFooter);
        _pnlGridFooter.Dock = DockStyle.Bottom;
        _pnlGridFooter.Location = new Point(1, 539);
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
        _lblGridFooter.Text = "Chọn khách hàng để xem chi tiết lịch sử hóa đơn";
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
        _lblGridSection.Text = "Danh sách hóa đơn đã mua";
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
        _lblGridCount.Text = "0 hóa đơn";
        _lblGridCount.TextAlign = ContentAlignment.MiddleRight;
        _lblGridCount.UseMnemonic = false;
        // 
        // CustomerPurchaseHistoryView
        // 
        AutoScaleDimensions = new SizeF(8F, 19F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_cardGrid);
        Controls.Add(_spacerMid);
        Controls.Add(_summaryGrid);
        Controls.Add(_spacerTop);
        Controls.Add(_pnlCustomerSelect);
        Margin = new Padding(3, 4, 3, 4);
        Name = "CustomerPurchaseHistoryView";
        Size = new Size(1257, 861);
        Load += CustomerPurchaseHistoryView_Load;
        _pnlCustomerSelect.ResumeLayout(false);
        _pnlCustomerSelect.PerformLayout();
        _topLayout.ResumeLayout(false);
        _topLayout.PerformLayout();
        _selectRowGrid.ResumeLayout(false);
        _selectRowGrid.PerformLayout();
        _summaryGrid.ResumeLayout(false);
        _cardTotalOrders.ResumeLayout(false);
        _cardTotalSpent.ResumeLayout(false);
        _cardTotalBooks.ResumeLayout(false);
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

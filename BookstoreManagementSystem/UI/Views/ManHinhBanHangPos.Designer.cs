#nullable enable
namespace BookstoreManagementSystem.UI.Views;

public sealed partial class SalesView
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.TableLayoutPanel _mainLayout = null!;
    private System.Windows.Forms.Panel _leftCard = null!;
    private System.Windows.Forms.TableLayoutPanel _leftTop = null!;
    private System.Windows.Forms.Label _lblLeft = null!;
    private System.Windows.Forms.TextBox _txtBookSearch = null!;
    private System.Windows.Forms.ComboBox _cboCategory = null!;
    private System.Windows.Forms.FlowLayoutPanel _bookCardsPanel = null!;
    private System.Windows.Forms.Panel _rightCard = null!;
    private System.Windows.Forms.Panel _rightTop = null!;
    private System.Windows.Forms.TableLayoutPanel _custRowLayout = null!;
    private System.Windows.Forms.Label _lblCustomerTitle = null!;
    private System.Windows.Forms.TextBox _txtCustomerSearch = null!;
    private System.Windows.Forms.ComboBox _cboCustomer = null!;
    private System.Windows.Forms.Button _btnNewCard = null!;
    private System.Windows.Forms.TableLayoutPanel _pointRowLayout = null!;
    private System.Windows.Forms.CheckBox _chkUsePoints = null!;
    private System.Windows.Forms.Label _lblCustomerPoints = null!;
    private System.Windows.Forms.FlowLayoutPanel _noteFlow = null!;
    private System.Windows.Forms.TextBox _txtNotes = null!;
    private System.Windows.Forms.Button _btnDecreaseQty = null!;
    private System.Windows.Forms.Button _btnIncreaseQty = null!;
    private System.Windows.Forms.Button _btnRemoveItem = null!;
    private System.Windows.Forms.Label _lblSelectedBookStock = null!;
    private System.Windows.Forms.DataGridView _gridCart = null!;
    private System.Windows.Forms.Panel _rightBottom = null!;
    private System.Windows.Forms.FlowLayoutPanel _totalFlow = null!;
    private System.Windows.Forms.Label _lblTotalAmount = null!;
    private System.Windows.Forms.Label _lblDiscount = null!;
    private System.Windows.Forms.Label _lblFinalAmount = null!;
    private System.Windows.Forms.Button _btnCheckout = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        _mainLayout = new TableLayoutPanel();
        _leftCard = new Panel();
        _bookCardsPanel = new FlowLayoutPanel();
        _leftTop = new TableLayoutPanel();
        _lblLeft = new Label();
        _txtBookSearch = new TextBox();
        _cboCategory = new ComboBox();
        _rightCard = new Panel();
        _gridCart = new DataGridView();
        _rightBottom = new Panel();
        _btnCheckout = new Button();
        _totalFlow = new FlowLayoutPanel();
        _lblTotalAmount = new Label();
        _lblDiscount = new Label();
        _lblFinalAmount = new Label();
        _rightTop = new Panel();
        _lblSelectedBookStock = new Label();
        _noteFlow = new FlowLayoutPanel();
        _txtNotes = new TextBox();
        _btnDecreaseQty = new Button();
        _btnIncreaseQty = new Button();
        _btnRemoveItem = new Button();
        _pointRowLayout = new TableLayoutPanel();
        _chkUsePoints = new CheckBox();
        _lblCustomerPoints = new Label();
        _custRowLayout = new TableLayoutPanel();
        _lblCustomerTitle = new Label();
        _txtCustomerSearch = new TextBox();
        _cboCustomer = new ComboBox();
        _btnNewCard = new Button();
        _mainLayout.SuspendLayout();
        _leftCard.SuspendLayout();
        _leftTop.SuspendLayout();
        _rightCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_gridCart).BeginInit();
        _rightBottom.SuspendLayout();
        _totalFlow.SuspendLayout();
        _rightTop.SuspendLayout();
        _noteFlow.SuspendLayout();
        _pointRowLayout.SuspendLayout();
        _custRowLayout.SuspendLayout();
        SuspendLayout();
        // 
        // _mainLayout
        // 
        _mainLayout.ColumnCount = 2;
        _mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        _mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        _mainLayout.Controls.Add(_leftCard, 0, 0);
        _mainLayout.Controls.Add(_rightCard, 1, 0);
        _mainLayout.Dock = DockStyle.Fill;
        _mainLayout.Location = new Point(0, 0);
        _mainLayout.Name = "_mainLayout";
        _mainLayout.RowCount = 1;
        _mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _mainLayout.Size = new Size(1160, 680);
        _mainLayout.TabIndex = 0;
        // 
        // _leftCard
        // 
        _leftCard.BackColor = Color.White;
        _leftCard.Controls.Add(_bookCardsPanel);
        _leftCard.Controls.Add(_leftTop);
        _leftCard.Dock = DockStyle.Fill;
        _leftCard.Location = new Point(0, 0);
        _leftCard.Margin = new Padding(0, 0, 10, 0);
        _leftCard.Name = "_leftCard";
        _leftCard.Padding = new Padding(16);
        _leftCard.Size = new Size(628, 680);
        _leftCard.TabIndex = 0;
        _leftCard.Paint += CardPanel_Paint;
        // 
        // _bookCardsPanel
        // 
        _bookCardsPanel.AutoScroll = true;
        _bookCardsPanel.BackColor = Color.FromArgb(255, 247, 250);
        _bookCardsPanel.Dock = DockStyle.Fill;
        _bookCardsPanel.Location = new Point(16, 60);
        _bookCardsPanel.Name = "_bookCardsPanel";
        _bookCardsPanel.Padding = new Padding(8);
        _bookCardsPanel.Size = new Size(596, 604);
        _bookCardsPanel.TabIndex = 1;
        // 
        // _leftTop
        // 
        _leftTop.ColumnCount = 3;
        _leftTop.ColumnStyles.Add(new ColumnStyle());
        _leftTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _leftTop.ColumnStyles.Add(new ColumnStyle());
        _leftTop.Controls.Add(_lblLeft, 0, 0);
        _leftTop.Controls.Add(_txtBookSearch, 1, 0);
        _leftTop.Controls.Add(_cboCategory, 2, 0);
        _leftTop.Dock = DockStyle.Top;
        _leftTop.Location = new Point(16, 16);
        _leftTop.Name = "_leftTop";
        _leftTop.RowCount = 1;
        _leftTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _leftTop.Size = new Size(596, 44);
        _leftTop.TabIndex = 0;
        // 
        // _lblLeft
        // 
        _lblLeft.Anchor = AnchorStyles.Left;
        _lblLeft.AutoSize = true;
        _lblLeft.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblLeft.ForeColor = Color.FromArgb(73, 59, 70);
        _lblLeft.Location = new Point(0, 13);
        _lblLeft.Margin = new Padding(0, 8, 12, 0);
        _lblLeft.Name = "_lblLeft";
        _lblLeft.Size = new Size(184, 25);
        _lblLeft.TabIndex = 0;
        _lblLeft.Text = "Chọn sách bán hàng";
        // 
        // _txtBookSearch
        // 
        _txtBookSearch.Dock = DockStyle.Fill;
        _txtBookSearch.Location = new Point(196, 6);
        _txtBookSearch.Margin = new Padding(0, 6, 8, 0);
        _txtBookSearch.Name = "_txtBookSearch";
        _txtBookSearch.PlaceholderText = "Tìm tên, mã sách, ISBN...";
        _txtBookSearch.Size = new Size(237, 26);
        _txtBookSearch.TabIndex = 1;
        _txtBookSearch.TextChanged += BookFilter_Changed;
        // 
        // _cboCategory
        // 
        _cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboCategory.FormattingEnabled = true;
        _cboCategory.Location = new Point(441, 6);
        _cboCategory.Margin = new Padding(0, 6, 0, 0);
        _cboCategory.Name = "_cboCategory";
        _cboCategory.Size = new Size(155, 27);
        _cboCategory.TabIndex = 2;
        _cboCategory.SelectedIndexChanged += BookFilter_Changed;
        // 
        // _rightCard
        // 
        _rightCard.BackColor = Color.White;
        _rightCard.Controls.Add(_gridCart);
        _rightCard.Controls.Add(_rightBottom);
        _rightCard.Controls.Add(_rightTop);
        _rightCard.Dock = DockStyle.Fill;
        _rightCard.Location = new Point(638, 0);
        _rightCard.Margin = new Padding(0);
        _rightCard.Name = "_rightCard";
        _rightCard.Padding = new Padding(16);
        _rightCard.Size = new Size(522, 680);
        _rightCard.TabIndex = 1;
        _rightCard.Paint += CardPanel_Paint;
        // 
        // _gridCart
        // 
        _gridCart.AllowUserToAddRows = false;
        _gridCart.AllowUserToDeleteRows = false;
        _gridCart.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 250, 252);
        _gridCart.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        _gridCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _gridCart.BackgroundColor = Color.White;
        _gridCart.BorderStyle = BorderStyle.None;
        _gridCart.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _gridCart.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle2.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        _gridCart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        _gridCart.ColumnHeadersHeight = 42;
        _gridCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle3.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(252, 229, 239);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        _gridCart.DefaultCellStyle = dataGridViewCellStyle3;
        _gridCart.Dock = DockStyle.Fill;
        _gridCart.EnableHeadersVisualStyles = false;
        _gridCart.GridColor = Color.FromArgb(242, 220, 230);
        _gridCart.Location = new Point(16, 162);
        _gridCart.Name = "_gridCart";
        _gridCart.RowHeadersVisible = false;
        _gridCart.RowHeadersWidth = 49;
        _gridCart.RowTemplate.Height = 38;
        _gridCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _gridCart.Size = new Size(490, 384);
        _gridCart.TabIndex = 1;
        _gridCart.CellEndEdit += GridCart_CellEndEdit;
        _gridCart.DataError += GridCart_DataError;
        _gridCart.SelectionChanged += GridCart_SelectionChanged;
        // 
        // _rightBottom
        // 
        _rightBottom.Controls.Add(_btnCheckout);
        _rightBottom.Controls.Add(_totalFlow);
        _rightBottom.Dock = DockStyle.Bottom;
        _rightBottom.Location = new Point(16, 546);
        _rightBottom.Name = "_rightBottom";
        _rightBottom.Padding = new Padding(8);
        _rightBottom.Size = new Size(490, 118);
        _rightBottom.TabIndex = 2;
        // 
        // _btnCheckout
        // 
        _btnCheckout.BackColor = Color.FromArgb(239, 190, 208);
        _btnCheckout.Cursor = Cursors.Hand;
        _btnCheckout.Dock = DockStyle.Right;
        _btnCheckout.FlatAppearance.BorderSize = 0;
        _btnCheckout.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 171, 192);
        _btnCheckout.FlatStyle = FlatStyle.Flat;
        _btnCheckout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnCheckout.ForeColor = Color.White;
        _btnCheckout.Location = new Point(302, 80);
        _btnCheckout.Name = "_btnCheckout";
        _btnCheckout.Size = new Size(180, 30);
        _btnCheckout.TabIndex = 1;
        _btnCheckout.Text = "Thanh toán & In hóa đơn";
        _btnCheckout.UseMnemonic = false;
        _btnCheckout.UseVisualStyleBackColor = false;
        _btnCheckout.Click += BtnCheckout_Click;
        // 
        // _totalFlow
        // 
        _totalFlow.Controls.Add(_lblTotalAmount);
        _totalFlow.Controls.Add(_lblDiscount);
        _totalFlow.Controls.Add(_lblFinalAmount);
        _totalFlow.Dock = DockStyle.Top;
        _totalFlow.FlowDirection = FlowDirection.TopDown;
        _totalFlow.Location = new Point(8, 8);
        _totalFlow.Name = "_totalFlow";
        _totalFlow.Size = new Size(474, 72);
        _totalFlow.TabIndex = 0;
        _totalFlow.WrapContents = false;
        // 
        // _lblTotalAmount
        // 
        _lblTotalAmount.AutoSize = true;
        _lblTotalAmount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblTotalAmount.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTotalAmount.Location = new Point(3, 0);
        _lblTotalAmount.Name = "_lblTotalAmount";
        _lblTotalAmount.Size = new Size(157, 21);
        _lblTotalAmount.TabIndex = 0;
        _lblTotalAmount.Text = "Tổng tiền hàng: 0 đ";
        // 
        // _lblDiscount
        // 
        _lblDiscount.AutoSize = true;
        _lblDiscount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblDiscount.ForeColor = Color.FromArgb(208, 78, 92);
        _lblDiscount.Location = new Point(3, 21);
        _lblDiscount.Name = "_lblDiscount";
        _lblDiscount.Size = new Size(109, 21);
        _lblDiscount.TabIndex = 1;
        _lblDiscount.Text = "Giảm giá: 0 đ";
        // 
        // _lblFinalAmount
        // 
        _lblFinalAmount.AutoSize = true;
        _lblFinalAmount.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        _lblFinalAmount.ForeColor = Color.FromArgb(73, 59, 70);
        _lblFinalAmount.Location = new Point(3, 42);
        _lblFinalAmount.Name = "_lblFinalAmount";
        _lblFinalAmount.Size = new Size(207, 36);
        _lblFinalAmount.TabIndex = 2;
        _lblFinalAmount.Text = "Thanh toán: 0 đ";
        // 
        // _rightTop
        // 
        _rightTop.Controls.Add(_lblSelectedBookStock);
        _rightTop.Controls.Add(_noteFlow);
        _rightTop.Controls.Add(_pointRowLayout);
        _rightTop.Controls.Add(_custRowLayout);
        _rightTop.Dock = DockStyle.Top;
        _rightTop.Location = new Point(16, 16);
        _rightTop.Name = "_rightTop";
        _rightTop.Padding = new Padding(4);
        _rightTop.Size = new Size(490, 146);
        _rightTop.TabIndex = 0;
        // 
        // _lblSelectedBookStock
        // 
        _lblSelectedBookStock.AutoEllipsis = true;
        _lblSelectedBookStock.BackColor = Color.FromArgb(255, 250, 252);
        _lblSelectedBookStock.Dock = DockStyle.Top;
        _lblSelectedBookStock.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
        _lblSelectedBookStock.ForeColor = Color.FromArgb(73, 59, 70);
        _lblSelectedBookStock.Location = new Point(4, 112);
        _lblSelectedBookStock.Name = "_lblSelectedBookStock";
        _lblSelectedBookStock.Padding = new Padding(6, 0, 6, 0);
        _lblSelectedBookStock.Size = new Size(482, 26);
        _lblSelectedBookStock.TabIndex = 3;
        _lblSelectedBookStock.Text = "Tồn kho sản phẩm đang chọn: Chưa chọn sản phẩm";
        _lblSelectedBookStock.TextAlign = ContentAlignment.MiddleLeft;
        _lblSelectedBookStock.UseMnemonic = false;
        // 
        // _noteFlow
        // 
        _noteFlow.Controls.Add(_txtNotes);
        _noteFlow.Controls.Add(_btnDecreaseQty);
        _noteFlow.Controls.Add(_btnIncreaseQty);
        _noteFlow.Controls.Add(_btnRemoveItem);
        _noteFlow.Dock = DockStyle.Top;
        _noteFlow.Location = new Point(4, 72);
        _noteFlow.Name = "_noteFlow";
        _noteFlow.Size = new Size(482, 40);
        _noteFlow.TabIndex = 2;
        // 
        // _txtNotes
        // 
        _txtNotes.Location = new Point(3, 3);
        _txtNotes.Name = "_txtNotes";
        _txtNotes.PlaceholderText = "Ghi chú đơn hàng...";
        _txtNotes.Size = new Size(175, 26);
        _txtNotes.TabIndex = 0;
        // 
        // _btnDecreaseQty
        // 
        _btnDecreaseQty.BackColor = Color.White;
        _btnDecreaseQty.Cursor = Cursors.Hand;
        _btnDecreaseQty.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnDecreaseQty.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnDecreaseQty.FlatStyle = FlatStyle.Flat;
        _btnDecreaseQty.Font = new Font("Segoe UI", 9.5F);
        _btnDecreaseQty.ForeColor = Color.FromArgb(73, 59, 70);
        _btnDecreaseQty.Location = new Point(184, 3);
        _btnDecreaseQty.Name = "_btnDecreaseQty";
        _btnDecreaseQty.Size = new Size(42, 30);
        _btnDecreaseQty.TabIndex = 1;
        _btnDecreaseQty.Text = "-1";
        _btnDecreaseQty.UseMnemonic = false;
        _btnDecreaseQty.UseVisualStyleBackColor = false;
        _btnDecreaseQty.Click += BtnDecreaseQty_Click;
        // 
        // _btnIncreaseQty
        // 
        _btnIncreaseQty.BackColor = Color.White;
        _btnIncreaseQty.Cursor = Cursors.Hand;
        _btnIncreaseQty.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnIncreaseQty.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnIncreaseQty.FlatStyle = FlatStyle.Flat;
        _btnIncreaseQty.Font = new Font("Segoe UI", 9.5F);
        _btnIncreaseQty.ForeColor = Color.FromArgb(73, 59, 70);
        _btnIncreaseQty.Location = new Point(232, 3);
        _btnIncreaseQty.Name = "_btnIncreaseQty";
        _btnIncreaseQty.Size = new Size(42, 30);
        _btnIncreaseQty.TabIndex = 2;
        _btnIncreaseQty.Text = "+1";
        _btnIncreaseQty.UseMnemonic = false;
        _btnIncreaseQty.UseVisualStyleBackColor = false;
        _btnIncreaseQty.Click += BtnIncreaseQty_Click;
        // 
        // _btnRemoveItem
        // 
        _btnRemoveItem.BackColor = Color.White;
        _btnRemoveItem.Cursor = Cursors.Hand;
        _btnRemoveItem.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnRemoveItem.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnRemoveItem.FlatStyle = FlatStyle.Flat;
        _btnRemoveItem.Font = new Font("Segoe UI", 9.5F);
        _btnRemoveItem.ForeColor = Color.FromArgb(73, 59, 70);
        _btnRemoveItem.Location = new Point(280, 3);
        _btnRemoveItem.Name = "_btnRemoveItem";
        _btnRemoveItem.Size = new Size(92, 30);
        _btnRemoveItem.TabIndex = 3;
        _btnRemoveItem.Text = "Xóa sách";
        _btnRemoveItem.UseMnemonic = false;
        _btnRemoveItem.UseVisualStyleBackColor = false;
        _btnRemoveItem.Click += BtnRemoveItem_Click;
        // 
        // _pointRowLayout
        // 
        _pointRowLayout.ColumnCount = 2;
        _pointRowLayout.ColumnStyles.Add(new ColumnStyle());
        _pointRowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _pointRowLayout.Controls.Add(_chkUsePoints, 0, 0);
        _pointRowLayout.Controls.Add(_lblCustomerPoints, 1, 0);
        _pointRowLayout.Dock = DockStyle.Top;
        _pointRowLayout.Location = new Point(4, 40);
        _pointRowLayout.Name = "_pointRowLayout";
        _pointRowLayout.RowCount = 1;
        _pointRowLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        _pointRowLayout.Size = new Size(482, 32);
        _pointRowLayout.TabIndex = 1;
        // 
        // _chkUsePoints
        // 
        _chkUsePoints.Anchor = AnchorStyles.Left;
        _chkUsePoints.AutoSize = true;
        _chkUsePoints.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _chkUsePoints.ForeColor = Color.FromArgb(73, 59, 70);
        _chkUsePoints.Location = new Point(0, 3);
        _chkUsePoints.Margin = new Padding(0, 0, 10, 0);
        _chkUsePoints.Name = "_chkUsePoints";
        _chkUsePoints.Size = new Size(175, 25);
        _chkUsePoints.TabIndex = 0;
        _chkUsePoints.Text = "Dùng điểm tích lũy";
        _chkUsePoints.UseMnemonic = false;
        _chkUsePoints.CheckedChanged += ChkUsePoints_CheckedChanged;
        // 
        // _lblCustomerPoints
        // 
        _lblCustomerPoints.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _lblCustomerPoints.AutoEllipsis = true;
        _lblCustomerPoints.Font = new Font("Segoe UI", 8.75F);
        _lblCustomerPoints.ForeColor = Color.FromArgb(145, 128, 140);
        _lblCustomerPoints.Location = new Point(185, 5);
        _lblCustomerPoints.Margin = new Padding(0);
        _lblCustomerPoints.Name = "_lblCustomerPoints";
        _lblCustomerPoints.Size = new Size(297, 22);
        _lblCustomerPoints.TabIndex = 1;
        _lblCustomerPoints.Text = "Khách lẻ – Khách vãng lai | Không tích điểm";
        _lblCustomerPoints.TextAlign = ContentAlignment.MiddleLeft;
        _lblCustomerPoints.UseMnemonic = false;
        // 
        // _custRowLayout
        // 
        _custRowLayout.ColumnCount = 4;
        _custRowLayout.ColumnStyles.Add(new ColumnStyle());
        _custRowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        _custRowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        _custRowLayout.ColumnStyles.Add(new ColumnStyle());
        _custRowLayout.Controls.Add(_lblCustomerTitle, 0, 0);
        _custRowLayout.Controls.Add(_txtCustomerSearch, 1, 0);
        _custRowLayout.Controls.Add(_cboCustomer, 2, 0);
        _custRowLayout.Controls.Add(_btnNewCard, 3, 0);
        _custRowLayout.Dock = DockStyle.Top;
        _custRowLayout.Location = new Point(4, 4);
        _custRowLayout.Name = "_custRowLayout";
        _custRowLayout.RowCount = 1;
        _custRowLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        _custRowLayout.Size = new Size(482, 36);
        _custRowLayout.TabIndex = 0;
        // 
        // _lblCustomerTitle
        // 
        _lblCustomerTitle.Anchor = AnchorStyles.Left;
        _lblCustomerTitle.AutoSize = true;
        _lblCustomerTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblCustomerTitle.ForeColor = Color.FromArgb(73, 59, 70);
        _lblCustomerTitle.Location = new Point(0, 7);
        _lblCustomerTitle.Margin = new Padding(0, 0, 6, 0);
        _lblCustomerTitle.Name = "_lblCustomerTitle";
        _lblCustomerTitle.Size = new Size(104, 21);
        _lblCustomerTitle.TabIndex = 0;
        _lblCustomerTitle.Text = "Khách hàng:";
        _lblCustomerTitle.UseMnemonic = false;
        // 
        // _txtCustomerSearch
        // 
        _txtCustomerSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _txtCustomerSearch.Font = new Font("Segoe UI", 9F);
        _txtCustomerSearch.Location = new Point(110, 4);
        _txtCustomerSearch.Margin = new Padding(0, 4, 6, 4);
        _txtCustomerSearch.Name = "_txtCustomerSearch";
        _txtCustomerSearch.PlaceholderText = "Tìm tên / SĐT...";
        _txtCustomerSearch.Size = new Size(112, 27);
        _txtCustomerSearch.TabIndex = 1;
        _txtCustomerSearch.TextChanged += TxtCustomerSearch_TextChanged;
        // 
        // _cboCustomer
        // 
        _cboCustomer.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboCustomer.Font = new Font("Segoe UI", 9F);
        _cboCustomer.FormattingEnabled = true;
        _cboCustomer.Location = new Point(228, 4);
        _cboCustomer.Margin = new Padding(0, 3, 6, 3);
        _cboCustomer.Name = "_cboCustomer";
        _cboCustomer.Size = new Size(171, 27);
        _cboCustomer.TabIndex = 2;
        _cboCustomer.SelectedIndexChanged += CboCustomer_SelectedIndexChanged;
        // 
        // _btnNewCard
        // 
        _btnNewCard.Anchor = AnchorStyles.Left;
        _btnNewCard.BackColor = Color.White;
        _btnNewCard.Cursor = Cursors.Hand;
        _btnNewCard.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnNewCard.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnNewCard.FlatStyle = FlatStyle.Flat;
        _btnNewCard.Font = new Font("Segoe UI", 9F);
        _btnNewCard.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNewCard.Location = new Point(405, 3);
        _btnNewCard.Margin = new Padding(0);
        _btnNewCard.Name = "_btnNewCard";
        _btnNewCard.Size = new Size(76, 30);
        _btnNewCard.TabIndex = 3;
        _btnNewCard.Text = "+ Mở thẻ";
        _btnNewCard.UseMnemonic = false;
        _btnNewCard.UseVisualStyleBackColor = false;
        _btnNewCard.Click += BtnQuickNewCustomerCard_Click;
        // 
        // SalesView
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_mainLayout);
        Name = "SalesView";
        Size = new Size(1160, 680);
        Load += SalesView_Load;
        Disposed += SalesView_Disposed;
        _mainLayout.ResumeLayout(false);
        _leftCard.ResumeLayout(false);
        _leftTop.ResumeLayout(false);
        _leftTop.PerformLayout();
        _rightCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_gridCart).EndInit();
        _rightBottom.ResumeLayout(false);
        _totalFlow.ResumeLayout(false);
        _totalFlow.PerformLayout();
        _rightTop.ResumeLayout(false);
        _noteFlow.ResumeLayout(false);
        _noteFlow.PerformLayout();
        _pointRowLayout.ResumeLayout(false);
        _pointRowLayout.PerformLayout();
        _custRowLayout.ResumeLayout(false);
        _custRowLayout.PerformLayout();
        ResumeLayout(false);
    }
}

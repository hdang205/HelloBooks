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
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();

        this._mainLayout = new System.Windows.Forms.TableLayoutPanel();
        this._leftCard = new System.Windows.Forms.Panel();
        this._bookCardsPanel = new System.Windows.Forms.FlowLayoutPanel();
        this._leftTop = new System.Windows.Forms.TableLayoutPanel();
        this._lblLeft = new System.Windows.Forms.Label();
        this._txtBookSearch = new System.Windows.Forms.TextBox();
        this._cboCategory = new System.Windows.Forms.ComboBox();
        this._rightCard = new System.Windows.Forms.Panel();
        this._gridCart = new System.Windows.Forms.DataGridView();
        this._rightBottom = new System.Windows.Forms.Panel();
        this._btnCheckout = new System.Windows.Forms.Button();
        this._totalFlow = new System.Windows.Forms.FlowLayoutPanel();
        this._lblTotalAmount = new System.Windows.Forms.Label();
        this._lblDiscount = new System.Windows.Forms.Label();
        this._lblFinalAmount = new System.Windows.Forms.Label();
        this._rightTop = new System.Windows.Forms.Panel();
        this._lblSelectedBookStock = new System.Windows.Forms.Label();
        this._noteFlow = new System.Windows.Forms.FlowLayoutPanel();
        this._txtNotes = new System.Windows.Forms.TextBox();
        this._btnDecreaseQty = new System.Windows.Forms.Button();
        this._btnIncreaseQty = new System.Windows.Forms.Button();
        this._btnRemoveItem = new System.Windows.Forms.Button();
        this._pointRowLayout = new System.Windows.Forms.TableLayoutPanel();
        this._chkUsePoints = new System.Windows.Forms.CheckBox();
        this._lblCustomerPoints = new System.Windows.Forms.Label();
        this._custRowLayout = new System.Windows.Forms.TableLayoutPanel();
        this._lblCustomerTitle = new System.Windows.Forms.Label();
        this._txtCustomerSearch = new System.Windows.Forms.TextBox();
        this._cboCustomer = new System.Windows.Forms.ComboBox();
        this._btnNewCard = new System.Windows.Forms.Button();

        this._mainLayout.SuspendLayout();
        this._leftCard.SuspendLayout();
        this._leftTop.SuspendLayout();
        this._rightCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._gridCart)).BeginInit();
        this._rightBottom.SuspendLayout();
        this._totalFlow.SuspendLayout();
        this._rightTop.SuspendLayout();
        this._noteFlow.SuspendLayout();
        this._pointRowLayout.SuspendLayout();
        this._custRowLayout.SuspendLayout();
        this.SuspendLayout();

        // 
        // _mainLayout
        // 
        this._mainLayout.ColumnCount = 2;
        this._mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
        this._mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
        this._mainLayout.Controls.Add(this._leftCard, 0, 0);
        this._mainLayout.Controls.Add(this._rightCard, 1, 0);
        this._mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
        this._mainLayout.Location = new System.Drawing.Point(0, 0);
        this._mainLayout.Name = "_mainLayout";
        this._mainLayout.RowCount = 1;
        this._mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this._mainLayout.Size = new System.Drawing.Size(1160, 680);
        this._mainLayout.TabIndex = 0;

        // 
        // _leftCard
        // 
        this._leftCard.BackColor = System.Drawing.Color.White;
        this._leftCard.Controls.Add(this._bookCardsPanel);
        this._leftCard.Controls.Add(this._leftTop);
        this._leftCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this._leftCard.Location = new System.Drawing.Point(0, 0);
        this._leftCard.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
        this._leftCard.Name = "_leftCard";
        this._leftCard.Padding = new System.Windows.Forms.Padding(16);
        this._leftCard.Size = new System.Drawing.Size(628, 680);
        this._leftCard.TabIndex = 0;
        this._leftCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);

        // 
        // _bookCardsPanel
        // 
        this._bookCardsPanel.AutoScroll = true;
        this._bookCardsPanel.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this._bookCardsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this._bookCardsPanel.Location = new System.Drawing.Point(16, 60);
        this._bookCardsPanel.Name = "_bookCardsPanel";
        this._bookCardsPanel.Padding = new System.Windows.Forms.Padding(8);
        this._bookCardsPanel.Size = new System.Drawing.Size(596, 604);
        this._bookCardsPanel.TabIndex = 1;

        // 
        // _leftTop
        // 
        this._leftTop.ColumnCount = 3;
        this._leftTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        this._leftTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this._leftTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
        this._leftTop.Controls.Add(this._lblLeft, 0, 0);
        this._leftTop.Controls.Add(this._txtBookSearch, 1, 0);
        this._leftTop.Controls.Add(this._cboCategory, 2, 0);
        this._leftTop.Dock = System.Windows.Forms.DockStyle.Top;
        this._leftTop.Location = new System.Drawing.Point(16, 16);
        this._leftTop.Name = "_leftTop";
        this._leftTop.RowCount = 1;
        this._leftTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this._leftTop.Size = new System.Drawing.Size(596, 44);
        this._leftTop.TabIndex = 0;

        // 
        // _lblLeft
        // 
        this._lblLeft.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this._lblLeft.AutoSize = true;
        this._lblLeft.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this._lblLeft.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblLeft.Location = new System.Drawing.Point(0, 13);
        this._lblLeft.Margin = new System.Windows.Forms.Padding(0, 8, 12, 0);
        this._lblLeft.Name = "_lblLeft";
        this._lblLeft.Size = new System.Drawing.Size(184, 25);
        this._lblLeft.TabIndex = 0;
        this._lblLeft.Text = "Chọn sách bán hàng";

        // 
        // _txtBookSearch
        // 
        this._txtBookSearch.Dock = System.Windows.Forms.DockStyle.Fill;
        this._txtBookSearch.Location = new System.Drawing.Point(196, 6);
        this._txtBookSearch.Margin = new System.Windows.Forms.Padding(0, 6, 8, 0);
        this._txtBookSearch.Name = "_txtBookSearch";
        this._txtBookSearch.PlaceholderText = "Tìm tên, mã sách, ISBN...";
        this._txtBookSearch.Size = new System.Drawing.Size(237, 26);
        this._txtBookSearch.TabIndex = 1;
        this._txtBookSearch.TextChanged += new System.EventHandler(this.BookFilter_Changed);

        // 
        // _cboCategory
        // 
        this._cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboCategory.FormattingEnabled = true;
        this._cboCategory.Location = new System.Drawing.Point(441, 6);
        this._cboCategory.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
        this._cboCategory.Name = "_cboCategory";
        this._cboCategory.Size = new System.Drawing.Size(155, 27);
        this._cboCategory.TabIndex = 2;
        this._cboCategory.SelectedIndexChanged += new System.EventHandler(this.BookFilter_Changed);

        // 
        // _rightCard
        // 
        this._rightCard.BackColor = System.Drawing.Color.White;
        this._rightCard.Controls.Add(this._gridCart);
        this._rightCard.Controls.Add(this._rightBottom);
        this._rightCard.Controls.Add(this._rightTop);
        this._rightCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this._rightCard.Location = new System.Drawing.Point(638, 0);
        this._rightCard.Margin = new System.Windows.Forms.Padding(0);
        this._rightCard.Name = "_rightCard";
        this._rightCard.Padding = new System.Windows.Forms.Padding(16);
        this._rightCard.Size = new System.Drawing.Size(522, 680);
        this._rightCard.TabIndex = 1;
        this._rightCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);

        // 
        // _gridCart
        // 
        this._gridCart.AllowUserToAddRows = false;
        this._gridCart.AllowUserToDeleteRows = false;
        this._gridCart.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(255, 250, 252);
        this._gridCart.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        this._gridCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this._gridCart.BackgroundColor = System.Drawing.Color.White;
        this._gridCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this._gridCart.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this._gridCart.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        this._gridCart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        this._gridCart.ColumnHeadersHeight = 42;
        this._gridCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
        dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
        dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(252, 229, 239);
        dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        this._gridCart.DefaultCellStyle = dataGridViewCellStyle3;
        this._gridCart.Dock = System.Windows.Forms.DockStyle.Fill;
        this._gridCart.EnableHeadersVisualStyles = false;
        this._gridCart.GridColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._gridCart.Location = new System.Drawing.Point(16, 166);
        this._gridCart.Name = "_gridCart";
        this._gridCart.RowHeadersVisible = false;
        this._gridCart.RowHeadersWidth = 49;
        this._gridCart.RowTemplate.Height = 38;
        this._gridCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this._gridCart.Size = new System.Drawing.Size(490, 380);
        this._gridCart.TabIndex = 1;
        this._gridCart.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.GridCart_CellEndEdit);
        this._gridCart.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.GridCart_DataError);
        this._gridCart.SelectionChanged += new System.EventHandler(this.GridCart_SelectionChanged);

        // 
        // _rightBottom
        // 
        this._rightBottom.Controls.Add(this._btnCheckout);
        this._rightBottom.Controls.Add(this._totalFlow);
        this._rightBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._rightBottom.Location = new System.Drawing.Point(16, 546);
        this._rightBottom.Name = "_rightBottom";
        this._rightBottom.Padding = new System.Windows.Forms.Padding(8);
        this._rightBottom.Size = new System.Drawing.Size(490, 118);
        this._rightBottom.TabIndex = 2;

        // 
        // _btnCheckout
        // 
        this._btnCheckout.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnCheckout.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnCheckout.Dock = System.Windows.Forms.DockStyle.Right;
        this._btnCheckout.FlatAppearance.BorderSize = 0;
        this._btnCheckout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(229, 171, 192);
        this._btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnCheckout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnCheckout.ForeColor = System.Drawing.Color.White;
        this._btnCheckout.Location = new System.Drawing.Point(302, 80);
        this._btnCheckout.Name = "_btnCheckout";
        this._btnCheckout.Size = new System.Drawing.Size(180, 30);
        this._btnCheckout.TabIndex = 1;
        this._btnCheckout.Text = "Thanh toán & In hóa đơn";
        this._btnCheckout.UseMnemonic = false;
        this._btnCheckout.UseVisualStyleBackColor = false;
        this._btnCheckout.Click += new System.EventHandler(this.BtnCheckout_Click);

        // 
        // _totalFlow
        // 
        this._totalFlow.Controls.Add(this._lblTotalAmount);
        this._totalFlow.Controls.Add(this._lblDiscount);
        this._totalFlow.Controls.Add(this._lblFinalAmount);
        this._totalFlow.Dock = System.Windows.Forms.DockStyle.Top;
        this._totalFlow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this._totalFlow.Location = new System.Drawing.Point(8, 8);
        this._totalFlow.Name = "_totalFlow";
        this._totalFlow.Size = new System.Drawing.Size(474, 72);
        this._totalFlow.TabIndex = 0;
        this._totalFlow.WrapContents = false;

        // 
        // _lblTotalAmount
        // 
        this._lblTotalAmount.AutoSize = true;
        this._lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblTotalAmount.Location = new System.Drawing.Point(3, 0);
        this._lblTotalAmount.Name = "_lblTotalAmount";
        this._lblTotalAmount.Size = new System.Drawing.Size(157, 21);
        this._lblTotalAmount.TabIndex = 0;
        this._lblTotalAmount.Text = "Tổng tiền hàng: 0 đ";

        // 
        // _lblDiscount
        // 
        this._lblDiscount.AutoSize = true;
        this._lblDiscount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblDiscount.ForeColor = System.Drawing.Color.FromArgb(208, 78, 92);
        this._lblDiscount.Location = new System.Drawing.Point(3, 21);
        this._lblDiscount.Name = "_lblDiscount";
        this._lblDiscount.Size = new System.Drawing.Size(109, 21);
        this._lblDiscount.TabIndex = 1;
        this._lblDiscount.Text = "Giảm giá: 0 đ";

        // 
        // _lblFinalAmount
        // 
        this._lblFinalAmount.AutoSize = true;
        this._lblFinalAmount.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this._lblFinalAmount.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblFinalAmount.Location = new System.Drawing.Point(3, 42);
        this._lblFinalAmount.Name = "_lblFinalAmount";
        this._lblFinalAmount.Size = new System.Drawing.Size(207, 36);
        this._lblFinalAmount.TabIndex = 2;
        this._lblFinalAmount.Text = "Thanh toán: 0 đ";

        // 
        // _lblCustomerTitle
        // 
        this._lblCustomerTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this._lblCustomerTitle.AutoSize = true;
        this._lblCustomerTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblCustomerTitle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblCustomerTitle.Location = new System.Drawing.Point(0, 9);
        this._lblCustomerTitle.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
        this._lblCustomerTitle.Name = "_lblCustomerTitle";
        this._lblCustomerTitle.Size = new System.Drawing.Size(80, 17);
        this._lblCustomerTitle.TabIndex = 0;
        this._lblCustomerTitle.Text = "Khách hàng:";
        this._lblCustomerTitle.UseMnemonic = false;

        // 
        // _txtCustomerSearch
        // 
        this._txtCustomerSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
        this._txtCustomerSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
        this._txtCustomerSearch.Location = new System.Drawing.Point(86, 5);
        this._txtCustomerSearch.Margin = new System.Windows.Forms.Padding(0, 4, 6, 4);
        this._txtCustomerSearch.Name = "_txtCustomerSearch";
        this._txtCustomerSearch.PlaceholderText = "Tìm tên / SĐT...";
        this._txtCustomerSearch.Size = new System.Drawing.Size(124, 23);
        this._txtCustomerSearch.TabIndex = 1;
        this._txtCustomerSearch.TextChanged += new System.EventHandler(this.TxtCustomerSearch_TextChanged);

        // 
        // _cboCustomer
        // 
        this._cboCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
        this._cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboCustomer.Font = new System.Drawing.Font("Segoe UI", 9F);
        this._cboCustomer.FormattingEnabled = true;
        this._cboCustomer.Location = new System.Drawing.Point(216, 4);
        this._cboCustomer.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
        this._cboCustomer.Name = "_cboCustomer";
        this._cboCustomer.Size = new System.Drawing.Size(184, 23);
        this._cboCustomer.TabIndex = 2;
        this._cboCustomer.SelectedIndexChanged += new System.EventHandler(this.CboCustomer_SelectedIndexChanged);

        // 
        // _btnNewCard
        // 
        this._btnNewCard.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this._btnNewCard.BackColor = System.Drawing.Color.White;
        this._btnNewCard.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNewCard.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnNewCard.FlatAppearance.BorderSize = 1;
        this._btnNewCard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._btnNewCard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNewCard.Font = new System.Drawing.Font("Segoe UI", 9F);
        this._btnNewCard.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNewCard.Location = new System.Drawing.Point(406, 2);
        this._btnNewCard.Margin = new System.Windows.Forms.Padding(0);
        this._btnNewCard.Name = "_btnNewCard";
        this._btnNewCard.Size = new System.Drawing.Size(76, 30);
        this._btnNewCard.TabIndex = 3;
        this._btnNewCard.Text = "+ Mở thẻ";
        this._btnNewCard.UseMnemonic = false;
        this._btnNewCard.UseVisualStyleBackColor = false;
        this._btnNewCard.Click += new System.EventHandler(this.BtnQuickNewCustomerCard_Click);

        // 
        // _custRowLayout
        // 
        this._custRowLayout.ColumnCount = 4;
        this._custRowLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this._custRowLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
        this._custRowLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
        this._custRowLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this._custRowLayout.Controls.Add(this._lblCustomerTitle, 0, 0);
        this._custRowLayout.Controls.Add(this._txtCustomerSearch, 1, 0);
        this._custRowLayout.Controls.Add(this._cboCustomer, 2, 0);
        this._custRowLayout.Controls.Add(this._btnNewCard, 3, 0);
        this._custRowLayout.Dock = System.Windows.Forms.DockStyle.Top;
        this._custRowLayout.Location = new System.Drawing.Point(4, 4);
        this._custRowLayout.Name = "_custRowLayout";
        this._custRowLayout.RowCount = 1;
        this._custRowLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this._custRowLayout.Size = new System.Drawing.Size(482, 36);
        this._custRowLayout.TabIndex = 0;

        // 
        // _chkUsePoints
        // 
        this._chkUsePoints.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this._chkUsePoints.AutoSize = true;
        this._chkUsePoints.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._chkUsePoints.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._chkUsePoints.Location = new System.Drawing.Point(0, 5);
        this._chkUsePoints.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
        this._chkUsePoints.Name = "_chkUsePoints";
        this._chkUsePoints.Size = new System.Drawing.Size(145, 21);
        this._chkUsePoints.TabIndex = 0;
        this._chkUsePoints.Text = "Dùng điểm tích lũy";
        this._chkUsePoints.UseMnemonic = false;
        this._chkUsePoints.CheckedChanged += new System.EventHandler(this.ChkUsePoints_CheckedChanged);

        // 
        // _lblCustomerPoints
        // 
        this._lblCustomerPoints.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
        this._lblCustomerPoints.AutoEllipsis = true;
        this._lblCustomerPoints.Font = new System.Drawing.Font("Segoe UI", 8.75F);
        this._lblCustomerPoints.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblCustomerPoints.Location = new System.Drawing.Point(155, 5);
        this._lblCustomerPoints.Margin = new System.Windows.Forms.Padding(0);
        this._lblCustomerPoints.Name = "_lblCustomerPoints";
        this._lblCustomerPoints.Size = new System.Drawing.Size(327, 22);
        this._lblCustomerPoints.TabIndex = 1;
        this._lblCustomerPoints.Text = "Khách lẻ – Khách vãng lai | Không tích điểm";
        this._lblCustomerPoints.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblCustomerPoints.UseMnemonic = false;

        // 
        // _pointRowLayout
        // 
        this._pointRowLayout.ColumnCount = 2;
        this._pointRowLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this._pointRowLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this._pointRowLayout.Controls.Add(this._chkUsePoints, 0, 0);
        this._pointRowLayout.Controls.Add(this._lblCustomerPoints, 1, 0);
        this._pointRowLayout.Dock = System.Windows.Forms.DockStyle.Top;
        this._pointRowLayout.Location = new System.Drawing.Point(4, 40);
        this._pointRowLayout.Name = "_pointRowLayout";
        this._pointRowLayout.RowCount = 1;
        this._pointRowLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
        this._pointRowLayout.Size = new System.Drawing.Size(482, 32);
        this._pointRowLayout.TabIndex = 1;

        // 
        // _txtNotes
        // 
        this._txtNotes.Location = new System.Drawing.Point(3, 3);
        this._txtNotes.Name = "_txtNotes";
        this._txtNotes.PlaceholderText = "Ghi chú đơn hàng...";
        this._txtNotes.Size = new System.Drawing.Size(175, 26);
        this._txtNotes.TabIndex = 0;

        // 
        // _btnDecreaseQty
        // 
        this._btnDecreaseQty.BackColor = System.Drawing.Color.White;
        this._btnDecreaseQty.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnDecreaseQty.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnDecreaseQty.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._btnDecreaseQty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnDecreaseQty.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnDecreaseQty.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnDecreaseQty.Location = new System.Drawing.Point(184, 3);
        this._btnDecreaseQty.Name = "_btnDecreaseQty";
        this._btnDecreaseQty.Size = new System.Drawing.Size(42, 30);
        this._btnDecreaseQty.TabIndex = 1;
        this._btnDecreaseQty.Text = "-1";
        this._btnDecreaseQty.UseMnemonic = false;
        this._btnDecreaseQty.UseVisualStyleBackColor = false;
        this._btnDecreaseQty.Click += new System.EventHandler(this.BtnDecreaseQty_Click);

        // 
        // _btnIncreaseQty
        // 
        this._btnIncreaseQty.BackColor = System.Drawing.Color.White;
        this._btnIncreaseQty.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnIncreaseQty.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnIncreaseQty.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._btnIncreaseQty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnIncreaseQty.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnIncreaseQty.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnIncreaseQty.Location = new System.Drawing.Point(232, 3);
        this._btnIncreaseQty.Name = "_btnIncreaseQty";
        this._btnIncreaseQty.Size = new System.Drawing.Size(42, 30);
        this._btnIncreaseQty.TabIndex = 2;
        this._btnIncreaseQty.Text = "+1";
        this._btnIncreaseQty.UseMnemonic = false;
        this._btnIncreaseQty.UseVisualStyleBackColor = false;
        this._btnIncreaseQty.Click += new System.EventHandler(this.BtnIncreaseQty_Click);

        // 
        // _btnRemoveItem
        // 
        this._btnRemoveItem.BackColor = System.Drawing.Color.White;
        this._btnRemoveItem.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnRemoveItem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnRemoveItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnRemoveItem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._btnRemoveItem.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnRemoveItem.Location = new System.Drawing.Point(280, 3);
        this._btnRemoveItem.Name = "_btnRemoveItem";
        this._btnRemoveItem.Size = new System.Drawing.Size(92, 30);
        this._btnRemoveItem.TabIndex = 3;
        this._btnRemoveItem.Text = "Xóa sách";
        this._btnRemoveItem.UseMnemonic = false;
        this._btnRemoveItem.UseVisualStyleBackColor = false;
        this._btnRemoveItem.Click += new System.EventHandler(this.BtnRemoveItem_Click);

        // 
        // _noteFlow
        // 
        this._noteFlow.Controls.Add(this._txtNotes);
        this._noteFlow.Controls.Add(this._btnDecreaseQty);
        this._noteFlow.Controls.Add(this._btnIncreaseQty);
        this._noteFlow.Controls.Add(this._btnRemoveItem);
        this._noteFlow.Dock = System.Windows.Forms.DockStyle.Top;
        this._noteFlow.Location = new System.Drawing.Point(4, 72);
        this._noteFlow.Name = "_noteFlow";
        this._noteFlow.Size = new System.Drawing.Size(482, 40);
        this._noteFlow.TabIndex = 2;

        // 
        // _lblSelectedBookStock
        // 
        this._lblSelectedBookStock.AutoEllipsis = true;
        this._lblSelectedBookStock.BackColor = System.Drawing.Color.FromArgb(255, 250, 252);
        this._lblSelectedBookStock.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblSelectedBookStock.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
        this._lblSelectedBookStock.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblSelectedBookStock.Location = new System.Drawing.Point(4, 112);
        this._lblSelectedBookStock.Name = "_lblSelectedBookStock";
        this._lblSelectedBookStock.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
        this._lblSelectedBookStock.Size = new System.Drawing.Size(482, 26);
        this._lblSelectedBookStock.TabIndex = 3;
        this._lblSelectedBookStock.Text = "Tồn kho sản phẩm đang chọn: Chưa chọn sản phẩm";
        this._lblSelectedBookStock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblSelectedBookStock.UseMnemonic = false;

        // 
        // _rightTop
        // 
        this._rightTop.Controls.Add(this._lblSelectedBookStock);
        this._rightTop.Controls.Add(this._noteFlow);
        this._rightTop.Controls.Add(this._pointRowLayout);
        this._rightTop.Controls.Add(this._custRowLayout);
        this._rightTop.Dock = System.Windows.Forms.DockStyle.Top;
        this._rightTop.Location = new System.Drawing.Point(16, 16);
        this._rightTop.Name = "_rightTop";
        this._rightTop.Padding = new System.Windows.Forms.Padding(4);
        this._rightTop.Size = new System.Drawing.Size(490, 146);
        this._rightTop.TabIndex = 0;

        // 
        // SalesView
        // 
        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.Controls.Add(this._mainLayout);
        this.Name = "SalesView";
        this.Size = new System.Drawing.Size(1160, 680);
        this.Load += new System.EventHandler(this.SalesView_Load);
        this.Disposed += new System.EventHandler(this.SalesView_Disposed);

        this._mainLayout.ResumeLayout(false);
        this._leftCard.ResumeLayout(false);
        this._leftTop.ResumeLayout(false);
        this._leftTop.PerformLayout();
        this._rightCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._gridCart)).EndInit();
        this._rightBottom.ResumeLayout(false);
        this._totalFlow.ResumeLayout(false);
        this._totalFlow.PerformLayout();
        this._rightTop.ResumeLayout(false);
        this._noteFlow.ResumeLayout(false);
        this._noteFlow.PerformLayout();
        this._pointRowLayout.ResumeLayout(false);
        this._pointRowLayout.PerformLayout();
        this._custRowLayout.ResumeLayout(false);
        this._custRowLayout.PerformLayout();
        this.ResumeLayout(false);
    }
}

#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class ManagerDashboardView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _stackPanel = null!;
    private System.Windows.Forms.Panel _filterBar = null!;
    private System.Windows.Forms.FlowLayoutPanel _filterFlow = null!;
    private System.Windows.Forms.Label _lblPreset = null!;
    private System.Windows.Forms.ComboBox _cboPreset = null!;
    private System.Windows.Forms.Label _lblFrom = null!;
    private System.Windows.Forms.DateTimePicker _dtpFrom = null!;
    private System.Windows.Forms.Label _lblTo = null!;
    private System.Windows.Forms.DateTimePicker _dtpTo = null!;
    private System.Windows.Forms.Button _btnApply = null!;

    private System.Windows.Forms.Panel _spacer1 = null!;
    private System.Windows.Forms.Panel _spacer2 = null!;
    private System.Windows.Forms.Panel _spacer3 = null!;
    private System.Windows.Forms.Panel _spacer4 = null!;
    private System.Windows.Forms.Panel _spacer5 = null!;

    private System.Windows.Forms.Panel _secSales = null!;
    private System.Windows.Forms.Label _lblSecSales = null!;
    private System.Windows.Forms.TableLayoutPanel _gridSales = null!;

    private System.Windows.Forms.Panel _secKho = null!;
    private System.Windows.Forms.Label _lblSecKho = null!;
    private System.Windows.Forms.TableLayoutPanel _gridKho = null!;

    private System.Windows.Forms.Panel _secAcc = null!;
    private System.Windows.Forms.Label _lblSecAcc = null!;
    private System.Windows.Forms.TableLayoutPanel _gridAcc = null!;

    private System.Windows.Forms.Panel _secHr = null!;
    private System.Windows.Forms.Label _lblSecHr = null!;
    private System.Windows.Forms.TableLayoutPanel _gridHr = null!;

    private System.Windows.Forms.TableLayoutPanel _chartsPanel = null!;
    private System.Windows.Forms.Panel _chartRevenue = null!;
    private System.Windows.Forms.Panel _chartTopBooks = null!;

    private System.Windows.Forms.Panel _kpiSalesToday = null!;
    private System.Windows.Forms.Label _lblValSalesToday = null!;
    private System.Windows.Forms.Label _lblSubSalesToday = null!;
    private System.Windows.Forms.Panel _kpiSalesMonth = null!;
    private System.Windows.Forms.Label _lblValSalesMonth = null!;
    private System.Windows.Forms.Label _lblSubSalesMonth = null!;
    private System.Windows.Forms.Panel _kpiTotalOrders = null!;
    private System.Windows.Forms.Label _lblValTotalOrders = null!;
    private System.Windows.Forms.Label _lblSubTotalOrders = null!;
    private System.Windows.Forms.Panel _kpiBooksSold = null!;
    private System.Windows.Forms.Label _lblValBooksSold = null!;
    private System.Windows.Forms.Label _lblSubBooksSold = null!;
    private System.Windows.Forms.Panel _kpiCash = null!;
    private System.Windows.Forms.Label _lblValCash = null!;
    private System.Windows.Forms.Label _lblSubCash = null!;
    private System.Windows.Forms.Panel _kpiTransfer = null!;
    private System.Windows.Forms.Label _lblValTransfer = null!;
    private System.Windows.Forms.Label _lblSubTransfer = null!;
    private System.Windows.Forms.Panel _kpiPaidOrders = null!;
    private System.Windows.Forms.Label _lblValPaidOrders = null!;
    private System.Windows.Forms.Label _lblSubPaidOrders = null!;

    private System.Windows.Forms.Panel _kpiTitles = null!;
    private System.Windows.Forms.Label _lblValTitles = null!;
    private System.Windows.Forms.Label _lblSubTitles = null!;
    private System.Windows.Forms.Panel _kpiStockQty = null!;
    private System.Windows.Forms.Label _lblValStockQty = null!;
    private System.Windows.Forms.Label _lblSubStockQty = null!;
    private System.Windows.Forms.Panel _kpiLowStock = null!;
    private System.Windows.Forms.Label _lblValLowStock = null!;
    private System.Windows.Forms.Label _lblSubLowStock = null!;
    private System.Windows.Forms.Panel _kpiOutStock = null!;
    private System.Windows.Forms.Label _lblValOutStock = null!;
    private System.Windows.Forms.Label _lblSubOutStock = null!;
    private System.Windows.Forms.Panel _kpiStockValue = null!;
    private System.Windows.Forms.Label _lblValStockValue = null!;
    private System.Windows.Forms.Label _lblSubStockValue = null!;
    private System.Windows.Forms.Panel _kpiImports = null!;
    private System.Windows.Forms.Label _lblValImports = null!;
    private System.Windows.Forms.Label _lblSubImports = null!;
    private System.Windows.Forms.Panel _kpiExports = null!;
    private System.Windows.Forms.Label _lblValExports = null!;
    private System.Windows.Forms.Label _lblSubExports = null!;
    private System.Windows.Forms.Panel _kpiAudits = null!;
    private System.Windows.Forms.Label _lblValAudits = null!;
    private System.Windows.Forms.Label _lblSubAudits = null!;

    private System.Windows.Forms.Panel _kpiReceipts = null!;
    private System.Windows.Forms.Label _lblValReceipts = null!;
    private System.Windows.Forms.Label _lblSubReceipts = null!;
    private System.Windows.Forms.Panel _kpiPayments = null!;
    private System.Windows.Forms.Label _lblValPayments = null!;
    private System.Windows.Forms.Label _lblSubPayments = null!;
    private System.Windows.Forms.Panel _kpiAp = null!;
    private System.Windows.Forms.Label _lblValAp = null!;
    private System.Windows.Forms.Label _lblSubAp = null!;
    private System.Windows.Forms.Panel _kpiAr = null!;
    private System.Windows.Forms.Label _lblValAr = null!;
    private System.Windows.Forms.Label _lblSubAr = null!;
    private System.Windows.Forms.Panel _kpiOpExp = null!;
    private System.Windows.Forms.Label _lblValOpExp = null!;
    private System.Windows.Forms.Label _lblSubOpExp = null!;
    private System.Windows.Forms.Panel _kpiProfit = null!;
    private System.Windows.Forms.Label _lblValProfit = null!;
    private System.Windows.Forms.Label _lblSubProfit = null!;

    private System.Windows.Forms.Panel _kpiStaffTotal = null!;
    private System.Windows.Forms.Label _lblValStaffTotal = null!;
    private System.Windows.Forms.Label _lblSubStaffTotal = null!;
    private System.Windows.Forms.Panel _kpiAccActive = null!;
    private System.Windows.Forms.Label _lblValAccActive = null!;
    private System.Windows.Forms.Label _lblSubAccActive = null!;
    private System.Windows.Forms.Panel _kpiSalesAcc = null!;
    private System.Windows.Forms.Label _lblValSalesAcc = null!;
    private System.Windows.Forms.Label _lblSubSalesAcc = null!;
    private System.Windows.Forms.Panel _kpiKhoAcc = null!;
    private System.Windows.Forms.Label _lblValKhoAcc = null!;
    private System.Windows.Forms.Label _lblSubKhoAcc = null!;
    private System.Windows.Forms.Panel _kpiKtAcc = null!;
    private System.Windows.Forms.Label _lblValKtAcc = null!;
    private System.Windows.Forms.Label _lblSubKtAcc = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _stackPanel = new Panel();
        _chartsPanel = new TableLayoutPanel();
        _chartRevenue = new Panel();
        _chartTopBooks = new Panel();
        _spacer5 = new Panel();
        _secHr = new Panel();
        _gridHr = new TableLayoutPanel();
        _kpiStaffTotal = new Panel();
        _lblValStaffTotal = new Label();
        _lblSubStaffTotal = new Label();
        _kpiStaffTotal_title = new Label();
        _kpiStaffTotal_accent = new Panel();
        _kpiAccActive = new Panel();
        _lblValAccActive = new Label();
        _lblSubAccActive = new Label();
        _kpiAccActive_title = new Label();
        _kpiAccActive_accent = new Panel();
        _kpiSalesAcc = new Panel();
        _lblValSalesAcc = new Label();
        _lblSubSalesAcc = new Label();
        _kpiSalesAcc_title = new Label();
        _kpiSalesAcc_accent = new Panel();
        _kpiKhoAcc = new Panel();
        _lblValKhoAcc = new Label();
        _lblSubKhoAcc = new Label();
        _kpiKhoAcc_title = new Label();
        _kpiKhoAcc_accent = new Panel();
        _kpiKtAcc = new Panel();
        _lblValKtAcc = new Label();
        _lblSubKtAcc = new Label();
        _kpiKtAcc_title = new Label();
        _kpiKtAcc_accent = new Panel();
        _lblSecHr = new Label();
        _spacer4 = new Panel();
        _secAcc = new Panel();
        _gridAcc = new TableLayoutPanel();
        _kpiReceipts = new Panel();
        _lblValReceipts = new Label();
        _lblSubReceipts = new Label();
        _kpiReceipts_title = new Label();
        _kpiReceipts_accent = new Panel();
        _kpiPayments = new Panel();
        _lblValPayments = new Label();
        _lblSubPayments = new Label();
        _kpiPayments_title = new Label();
        _kpiPayments_accent = new Panel();
        _kpiAp = new Panel();
        _lblValAp = new Label();
        _lblSubAp = new Label();
        _kpiAp_title = new Label();
        _kpiAp_accent = new Panel();
        _kpiAr = new Panel();
        _lblValAr = new Label();
        _lblSubAr = new Label();
        _kpiAr_title = new Label();
        _kpiAr_accent = new Panel();
        _kpiOpExp = new Panel();
        _lblValOpExp = new Label();
        _lblSubOpExp = new Label();
        _kpiOpExp_title = new Label();
        _kpiOpExp_accent = new Panel();
        _kpiProfit = new Panel();
        _lblValProfit = new Label();
        _lblSubProfit = new Label();
        _kpiProfit_title = new Label();
        _kpiProfit_accent = new Panel();
        _lblSecAcc = new Label();
        _spacer3 = new Panel();
        _secKho = new Panel();
        _gridKho = new TableLayoutPanel();
        _kpiTitles = new Panel();
        _lblValTitles = new Label();
        _lblSubTitles = new Label();
        _kpiTitles_title = new Label();
        _kpiTitles_accent = new Panel();
        _kpiStockQty = new Panel();
        _lblValStockQty = new Label();
        _lblSubStockQty = new Label();
        _kpiStockQty_title = new Label();
        _kpiStockQty_accent = new Panel();
        _kpiLowStock = new Panel();
        _lblValLowStock = new Label();
        _lblSubLowStock = new Label();
        _kpiLowStock_title = new Label();
        _kpiLowStock_accent = new Panel();
        _kpiOutStock = new Panel();
        _lblValOutStock = new Label();
        _lblSubOutStock = new Label();
        _kpiOutStock_title = new Label();
        _kpiOutStock_accent = new Panel();
        _kpiStockValue = new Panel();
        _lblValStockValue = new Label();
        _lblSubStockValue = new Label();
        _kpiStockValue_title = new Label();
        _kpiStockValue_accent = new Panel();
        _kpiImports = new Panel();
        _lblValImports = new Label();
        _lblSubImports = new Label();
        _kpiImports_title = new Label();
        _kpiImports_accent = new Panel();
        _kpiExports = new Panel();
        _lblValExports = new Label();
        _lblSubExports = new Label();
        _kpiExports_title = new Label();
        _kpiExports_accent = new Panel();
        _kpiAudits = new Panel();
        _lblValAudits = new Label();
        _lblSubAudits = new Label();
        _kpiAudits_title = new Label();
        _kpiAudits_accent = new Panel();
        _lblSecKho = new Label();
        _spacer2 = new Panel();
        _secSales = new Panel();
        _gridSales = new TableLayoutPanel();
        _kpiSalesToday = new Panel();
        _lblValSalesToday = new Label();
        _lblSubSalesToday = new Label();
        _kpiSalesToday_title = new Label();
        _kpiSalesToday_accent = new Panel();
        _kpiSalesMonth = new Panel();
        _lblValSalesMonth = new Label();
        _lblSubSalesMonth = new Label();
        _kpiSalesMonth_title = new Label();
        _kpiSalesMonth_accent = new Panel();
        _kpiTotalOrders = new Panel();
        _lblValTotalOrders = new Label();
        _lblSubTotalOrders = new Label();
        _kpiTotalOrders_title = new Label();
        _kpiTotalOrders_accent = new Panel();
        _kpiBooksSold = new Panel();
        _lblValBooksSold = new Label();
        _lblSubBooksSold = new Label();
        _kpiBooksSold_title = new Label();
        _kpiBooksSold_accent = new Panel();
        _kpiCash = new Panel();
        _lblValCash = new Label();
        _lblSubCash = new Label();
        _kpiCash_title = new Label();
        _kpiCash_accent = new Panel();
        _kpiTransfer = new Panel();
        _lblValTransfer = new Label();
        _lblSubTransfer = new Label();
        _kpiTransfer_title = new Label();
        _kpiTransfer_accent = new Panel();
        _kpiPaidOrders = new Panel();
        _lblValPaidOrders = new Label();
        _lblSubPaidOrders = new Label();
        _kpiPaidOrders_title = new Label();
        _kpiPaidOrders_accent = new Panel();
        _lblSecSales = new Label();
        _spacer1 = new Panel();
        _filterBar = new Panel();
        _filterFlow = new FlowLayoutPanel();
        _lblPreset = new Label();
        _cboPreset = new ComboBox();
        _lblFrom = new Label();
        _dtpFrom = new DateTimePicker();
        _lblTo = new Label();
        _dtpTo = new DateTimePicker();
        _btnApply = new Button();
        _stackPanel.SuspendLayout();
        _chartsPanel.SuspendLayout();
        _secHr.SuspendLayout();
        _gridHr.SuspendLayout();
        _kpiStaffTotal.SuspendLayout();
        _kpiAccActive.SuspendLayout();
        _kpiSalesAcc.SuspendLayout();
        _kpiKhoAcc.SuspendLayout();
        _kpiKtAcc.SuspendLayout();
        _secAcc.SuspendLayout();
        _gridAcc.SuspendLayout();
        _kpiReceipts.SuspendLayout();
        _kpiPayments.SuspendLayout();
        _kpiAp.SuspendLayout();
        _kpiAr.SuspendLayout();
        _kpiOpExp.SuspendLayout();
        _kpiProfit.SuspendLayout();
        _secKho.SuspendLayout();
        _gridKho.SuspendLayout();
        _kpiTitles.SuspendLayout();
        _kpiStockQty.SuspendLayout();
        _kpiLowStock.SuspendLayout();
        _kpiOutStock.SuspendLayout();
        _kpiStockValue.SuspendLayout();
        _kpiImports.SuspendLayout();
        _kpiExports.SuspendLayout();
        _kpiAudits.SuspendLayout();
        _secSales.SuspendLayout();
        _gridSales.SuspendLayout();
        _kpiSalesToday.SuspendLayout();
        _kpiSalesMonth.SuspendLayout();
        _kpiTotalOrders.SuspendLayout();
        _kpiBooksSold.SuspendLayout();
        _kpiCash.SuspendLayout();
        _kpiTransfer.SuspendLayout();
        _kpiPaidOrders.SuspendLayout();
        _filterBar.SuspendLayout();
        _filterFlow.SuspendLayout();
        SuspendLayout();
        // 
        // _stackPanel
        // 
        _stackPanel.AutoSize = true;
        _stackPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _stackPanel.Controls.Add(_chartsPanel);
        _stackPanel.Controls.Add(_spacer5);
        _stackPanel.Controls.Add(_secHr);
        _stackPanel.Controls.Add(_spacer4);
        _stackPanel.Controls.Add(_secAcc);
        _stackPanel.Controls.Add(_spacer3);
        _stackPanel.Controls.Add(_secKho);
        _stackPanel.Controls.Add(_spacer2);
        _stackPanel.Controls.Add(_secSales);
        _stackPanel.Controls.Add(_spacer1);
        _stackPanel.Controls.Add(_filterBar);
        _stackPanel.Dock = DockStyle.Top;
        _stackPanel.Location = new Point(0, 0);
        _stackPanel.Name = "_stackPanel";
        _stackPanel.Padding = new Padding(0, 0, 14, 10);
        _stackPanel.Size = new Size(1280, 1085);
        _stackPanel.TabIndex = 0;
        // 
        // _chartsPanel
        // 
        _chartsPanel.ColumnCount = 2;
        _chartsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        _chartsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        _chartsPanel.Controls.Add(_chartRevenue, 0, 0);
        _chartsPanel.Controls.Add(_chartTopBooks, 1, 0);
        _chartsPanel.Dock = DockStyle.Top;
        _chartsPanel.Location = new Point(0, 819);
        _chartsPanel.Name = "_chartsPanel";
        _chartsPanel.RowCount = 1;
        _chartsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _chartsPanel.Size = new Size(1266, 256);
        _chartsPanel.TabIndex = 0;
        // 
        // _chartRevenue
        // 
        _chartRevenue.BackColor = Color.White;
        _chartRevenue.BorderStyle = BorderStyle.FixedSingle;
        _chartRevenue.Dock = DockStyle.Fill;
        _chartRevenue.Location = new Point(0, 0);
        _chartRevenue.Margin = new Padding(0, 0, 10, 0);
        _chartRevenue.Name = "_chartRevenue";
        _chartRevenue.Size = new Size(724, 256);
        _chartRevenue.TabIndex = 0;
        _chartRevenue.Paint += _chartRevenue_Paint;
        // 
        // _chartTopBooks
        // 
        _chartTopBooks.BackColor = Color.White;
        _chartTopBooks.BorderStyle = BorderStyle.FixedSingle;
        _chartTopBooks.Dock = DockStyle.Fill;
        _chartTopBooks.Location = new Point(737, 3);
        _chartTopBooks.Name = "_chartTopBooks";
        _chartTopBooks.Size = new Size(526, 250);
        _chartTopBooks.TabIndex = 1;
        _chartTopBooks.Paint += _chartTopBooks_Paint;
        // 
        // _spacer5
        // 
        _spacer5.Dock = DockStyle.Top;
        _spacer5.Location = new Point(0, 811);
        _spacer5.Name = "_spacer5";
        _spacer5.Size = new Size(1266, 8);
        _spacer5.TabIndex = 1;
        // 
        // _secHr
        // 
        _secHr.BackColor = Color.White;
        _secHr.BorderStyle = BorderStyle.FixedSingle;
        _secHr.Controls.Add(_gridHr);
        _secHr.Controls.Add(_lblSecHr);
        _secHr.Dock = DockStyle.Top;
        _secHr.Location = new Point(0, 691);
        _secHr.Name = "_secHr";
        _secHr.Padding = new Padding(12, 8, 12, 10);
        _secHr.Size = new Size(1266, 120);
        _secHr.TabIndex = 2;
        // 
        // _gridHr
        // 
        _gridHr.ColumnCount = 5;
        _gridHr.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        _gridHr.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        _gridHr.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        _gridHr.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        _gridHr.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        _gridHr.Controls.Add(_kpiStaffTotal, 0, 0);
        _gridHr.Controls.Add(_kpiAccActive, 1, 0);
        _gridHr.Controls.Add(_kpiSalesAcc, 2, 0);
        _gridHr.Controls.Add(_kpiKhoAcc, 3, 0);
        _gridHr.Controls.Add(_kpiKtAcc, 4, 0);
        _gridHr.Dock = DockStyle.Fill;
        _gridHr.Location = new Point(12, 30);
        _gridHr.Name = "_gridHr";
        _gridHr.RowCount = 1;
        _gridHr.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        _gridHr.Size = new Size(1240, 78);
        _gridHr.TabIndex = 0;
        // 
        // _kpiStaffTotal
        // 
        _kpiStaffTotal.BackColor = Color.White;
        _kpiStaffTotal.BorderStyle = BorderStyle.FixedSingle;
        _kpiStaffTotal.Controls.Add(_lblValStaffTotal);
        _kpiStaffTotal.Controls.Add(_lblSubStaffTotal);
        _kpiStaffTotal.Controls.Add(_kpiStaffTotal_title);
        _kpiStaffTotal.Controls.Add(_kpiStaffTotal_accent);
        _kpiStaffTotal.Dock = DockStyle.Fill;
        _kpiStaffTotal.Location = new Point(0, 0);
        _kpiStaffTotal.Margin = new Padding(0, 0, 8, 8);
        _kpiStaffTotal.Name = "_kpiStaffTotal";
        _kpiStaffTotal.Padding = new Padding(10, 6, 10, 6);
        _kpiStaffTotal.Size = new Size(240, 70);
        _kpiStaffTotal.TabIndex = 0;
        // 
        // _lblValStaffTotal
        // 
        _lblValStaffTotal.Dock = DockStyle.Fill;
        _lblValStaffTotal.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValStaffTotal.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValStaffTotal.Location = new Point(10, 27);
        _lblValStaffTotal.Name = "_lblValStaffTotal";
        _lblValStaffTotal.Size = new Size(218, 20);
        _lblValStaffTotal.TabIndex = 0;
        _lblValStaffTotal.Text = "0";
        _lblValStaffTotal.TextAlign = ContentAlignment.MiddleLeft;
        _lblValStaffTotal.UseMnemonic = false;
        // 
        // _lblSubStaffTotal
        // 
        _lblSubStaffTotal.Dock = DockStyle.Bottom;
        _lblSubStaffTotal.Font = new Font("Segoe UI", 8F);
        _lblSubStaffTotal.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubStaffTotal.Location = new Point(10, 47);
        _lblSubStaffTotal.Name = "_lblSubStaffTotal";
        _lblSubStaffTotal.Size = new Size(218, 15);
        _lblSubStaffTotal.TabIndex = 1;
        _lblSubStaffTotal.UseMnemonic = false;
        _lblSubStaffTotal.Visible = false;
        // 
        // _kpiStaffTotal_title
        // 
        _kpiStaffTotal_title.Dock = DockStyle.Top;
        _kpiStaffTotal_title.Font = new Font("Segoe UI", 8.5F);
        _kpiStaffTotal_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiStaffTotal_title.Location = new Point(10, 9);
        _kpiStaffTotal_title.Name = "_kpiStaffTotal_title";
        _kpiStaffTotal_title.Size = new Size(218, 18);
        _kpiStaffTotal_title.TabIndex = 2;
        _kpiStaffTotal_title.Text = "Tổng số nhân viên";
        _kpiStaffTotal_title.UseMnemonic = false;
        // 
        // _kpiStaffTotal_accent
        // 
        _kpiStaffTotal_accent.BackColor = Color.FromArgb(132, 102, 196);
        _kpiStaffTotal_accent.Dock = DockStyle.Top;
        _kpiStaffTotal_accent.Location = new Point(10, 6);
        _kpiStaffTotal_accent.Name = "_kpiStaffTotal_accent";
        _kpiStaffTotal_accent.Size = new Size(218, 3);
        _kpiStaffTotal_accent.TabIndex = 3;
        // 
        // _kpiAccActive
        // 
        _kpiAccActive.BackColor = Color.White;
        _kpiAccActive.BorderStyle = BorderStyle.FixedSingle;
        _kpiAccActive.Controls.Add(_lblValAccActive);
        _kpiAccActive.Controls.Add(_lblSubAccActive);
        _kpiAccActive.Controls.Add(_kpiAccActive_title);
        _kpiAccActive.Controls.Add(_kpiAccActive_accent);
        _kpiAccActive.Dock = DockStyle.Fill;
        _kpiAccActive.Location = new Point(248, 0);
        _kpiAccActive.Margin = new Padding(0, 0, 8, 8);
        _kpiAccActive.Name = "_kpiAccActive";
        _kpiAccActive.Padding = new Padding(10, 6, 10, 6);
        _kpiAccActive.Size = new Size(240, 70);
        _kpiAccActive.TabIndex = 1;
        // 
        // _lblValAccActive
        // 
        _lblValAccActive.Dock = DockStyle.Fill;
        _lblValAccActive.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValAccActive.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValAccActive.Location = new Point(10, 27);
        _lblValAccActive.Name = "_lblValAccActive";
        _lblValAccActive.Size = new Size(218, 20);
        _lblValAccActive.TabIndex = 0;
        _lblValAccActive.Text = "0";
        _lblValAccActive.TextAlign = ContentAlignment.MiddleLeft;
        _lblValAccActive.UseMnemonic = false;
        // 
        // _lblSubAccActive
        // 
        _lblSubAccActive.Dock = DockStyle.Bottom;
        _lblSubAccActive.Font = new Font("Segoe UI", 8F);
        _lblSubAccActive.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubAccActive.Location = new Point(10, 47);
        _lblSubAccActive.Name = "_lblSubAccActive";
        _lblSubAccActive.Size = new Size(218, 15);
        _lblSubAccActive.TabIndex = 1;
        _lblSubAccActive.UseMnemonic = false;
        _lblSubAccActive.Visible = false;
        // 
        // _kpiAccActive_title
        // 
        _kpiAccActive_title.Dock = DockStyle.Top;
        _kpiAccActive_title.Font = new Font("Segoe UI", 8.5F);
        _kpiAccActive_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiAccActive_title.Location = new Point(10, 9);
        _kpiAccActive_title.Name = "_kpiAccActive_title";
        _kpiAccActive_title.Size = new Size(218, 18);
        _kpiAccActive_title.TabIndex = 2;
        _kpiAccActive_title.Text = "Tài khoản hoạt động";
        _kpiAccActive_title.UseMnemonic = false;
        // 
        // _kpiAccActive_accent
        // 
        _kpiAccActive_accent.BackColor = Color.FromArgb(132, 102, 196);
        _kpiAccActive_accent.Dock = DockStyle.Top;
        _kpiAccActive_accent.Location = new Point(10, 6);
        _kpiAccActive_accent.Name = "_kpiAccActive_accent";
        _kpiAccActive_accent.Size = new Size(218, 3);
        _kpiAccActive_accent.TabIndex = 3;
        // 
        // _kpiSalesAcc
        // 
        _kpiSalesAcc.BackColor = Color.White;
        _kpiSalesAcc.BorderStyle = BorderStyle.FixedSingle;
        _kpiSalesAcc.Controls.Add(_lblValSalesAcc);
        _kpiSalesAcc.Controls.Add(_lblSubSalesAcc);
        _kpiSalesAcc.Controls.Add(_kpiSalesAcc_title);
        _kpiSalesAcc.Controls.Add(_kpiSalesAcc_accent);
        _kpiSalesAcc.Dock = DockStyle.Fill;
        _kpiSalesAcc.Location = new Point(496, 0);
        _kpiSalesAcc.Margin = new Padding(0, 0, 8, 8);
        _kpiSalesAcc.Name = "_kpiSalesAcc";
        _kpiSalesAcc.Padding = new Padding(10, 6, 10, 6);
        _kpiSalesAcc.Size = new Size(240, 70);
        _kpiSalesAcc.TabIndex = 2;
        // 
        // _lblValSalesAcc
        // 
        _lblValSalesAcc.Dock = DockStyle.Fill;
        _lblValSalesAcc.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValSalesAcc.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValSalesAcc.Location = new Point(10, 27);
        _lblValSalesAcc.Name = "_lblValSalesAcc";
        _lblValSalesAcc.Size = new Size(218, 20);
        _lblValSalesAcc.TabIndex = 0;
        _lblValSalesAcc.Text = "0";
        _lblValSalesAcc.TextAlign = ContentAlignment.MiddleLeft;
        _lblValSalesAcc.UseMnemonic = false;
        // 
        // _lblSubSalesAcc
        // 
        _lblSubSalesAcc.Dock = DockStyle.Bottom;
        _lblSubSalesAcc.Font = new Font("Segoe UI", 8F);
        _lblSubSalesAcc.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubSalesAcc.Location = new Point(10, 47);
        _lblSubSalesAcc.Name = "_lblSubSalesAcc";
        _lblSubSalesAcc.Size = new Size(218, 15);
        _lblSubSalesAcc.TabIndex = 1;
        _lblSubSalesAcc.UseMnemonic = false;
        _lblSubSalesAcc.Visible = false;
        // 
        // _kpiSalesAcc_title
        // 
        _kpiSalesAcc_title.Dock = DockStyle.Top;
        _kpiSalesAcc_title.Font = new Font("Segoe UI", 8.5F);
        _kpiSalesAcc_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiSalesAcc_title.Location = new Point(10, 9);
        _kpiSalesAcc_title.Name = "_kpiSalesAcc_title";
        _kpiSalesAcc_title.Size = new Size(218, 18);
        _kpiSalesAcc_title.TabIndex = 2;
        _kpiSalesAcc_title.Text = "Nhân viên bán hàng";
        _kpiSalesAcc_title.UseMnemonic = false;
        // 
        // _kpiSalesAcc_accent
        // 
        _kpiSalesAcc_accent.BackColor = Color.FromArgb(132, 102, 196);
        _kpiSalesAcc_accent.Dock = DockStyle.Top;
        _kpiSalesAcc_accent.Location = new Point(10, 6);
        _kpiSalesAcc_accent.Name = "_kpiSalesAcc_accent";
        _kpiSalesAcc_accent.Size = new Size(218, 3);
        _kpiSalesAcc_accent.TabIndex = 3;
        // 
        // _kpiKhoAcc
        // 
        _kpiKhoAcc.BackColor = Color.White;
        _kpiKhoAcc.BorderStyle = BorderStyle.FixedSingle;
        _kpiKhoAcc.Controls.Add(_lblValKhoAcc);
        _kpiKhoAcc.Controls.Add(_lblSubKhoAcc);
        _kpiKhoAcc.Controls.Add(_kpiKhoAcc_title);
        _kpiKhoAcc.Controls.Add(_kpiKhoAcc_accent);
        _kpiKhoAcc.Dock = DockStyle.Fill;
        _kpiKhoAcc.Location = new Point(744, 0);
        _kpiKhoAcc.Margin = new Padding(0, 0, 8, 8);
        _kpiKhoAcc.Name = "_kpiKhoAcc";
        _kpiKhoAcc.Padding = new Padding(10, 6, 10, 6);
        _kpiKhoAcc.Size = new Size(240, 70);
        _kpiKhoAcc.TabIndex = 3;
        // 
        // _lblValKhoAcc
        // 
        _lblValKhoAcc.Dock = DockStyle.Fill;
        _lblValKhoAcc.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValKhoAcc.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValKhoAcc.Location = new Point(10, 27);
        _lblValKhoAcc.Name = "_lblValKhoAcc";
        _lblValKhoAcc.Size = new Size(218, 20);
        _lblValKhoAcc.TabIndex = 0;
        _lblValKhoAcc.Text = "0";
        _lblValKhoAcc.TextAlign = ContentAlignment.MiddleLeft;
        _lblValKhoAcc.UseMnemonic = false;
        // 
        // _lblSubKhoAcc
        // 
        _lblSubKhoAcc.Dock = DockStyle.Bottom;
        _lblSubKhoAcc.Font = new Font("Segoe UI", 8F);
        _lblSubKhoAcc.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubKhoAcc.Location = new Point(10, 47);
        _lblSubKhoAcc.Name = "_lblSubKhoAcc";
        _lblSubKhoAcc.Size = new Size(218, 15);
        _lblSubKhoAcc.TabIndex = 1;
        _lblSubKhoAcc.UseMnemonic = false;
        _lblSubKhoAcc.Visible = false;
        // 
        // _kpiKhoAcc_title
        // 
        _kpiKhoAcc_title.Dock = DockStyle.Top;
        _kpiKhoAcc_title.Font = new Font("Segoe UI", 8.5F);
        _kpiKhoAcc_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiKhoAcc_title.Location = new Point(10, 9);
        _kpiKhoAcc_title.Name = "_kpiKhoAcc_title";
        _kpiKhoAcc_title.Size = new Size(218, 18);
        _kpiKhoAcc_title.TabIndex = 2;
        _kpiKhoAcc_title.Text = "Nhân viên kho";
        _kpiKhoAcc_title.UseMnemonic = false;
        // 
        // _kpiKhoAcc_accent
        // 
        _kpiKhoAcc_accent.BackColor = Color.FromArgb(132, 102, 196);
        _kpiKhoAcc_accent.Dock = DockStyle.Top;
        _kpiKhoAcc_accent.Location = new Point(10, 6);
        _kpiKhoAcc_accent.Name = "_kpiKhoAcc_accent";
        _kpiKhoAcc_accent.Size = new Size(218, 3);
        _kpiKhoAcc_accent.TabIndex = 3;
        // 
        // _kpiKtAcc
        // 
        _kpiKtAcc.BackColor = Color.White;
        _kpiKtAcc.BorderStyle = BorderStyle.FixedSingle;
        _kpiKtAcc.Controls.Add(_lblValKtAcc);
        _kpiKtAcc.Controls.Add(_lblSubKtAcc);
        _kpiKtAcc.Controls.Add(_kpiKtAcc_title);
        _kpiKtAcc.Controls.Add(_kpiKtAcc_accent);
        _kpiKtAcc.Dock = DockStyle.Fill;
        _kpiKtAcc.Location = new Point(992, 0);
        _kpiKtAcc.Margin = new Padding(0, 0, 8, 8);
        _kpiKtAcc.Name = "_kpiKtAcc";
        _kpiKtAcc.Padding = new Padding(10, 6, 10, 6);
        _kpiKtAcc.Size = new Size(240, 70);
        _kpiKtAcc.TabIndex = 4;
        // 
        // _lblValKtAcc
        // 
        _lblValKtAcc.Dock = DockStyle.Fill;
        _lblValKtAcc.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValKtAcc.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValKtAcc.Location = new Point(10, 27);
        _lblValKtAcc.Name = "_lblValKtAcc";
        _lblValKtAcc.Size = new Size(218, 20);
        _lblValKtAcc.TabIndex = 0;
        _lblValKtAcc.Text = "0";
        _lblValKtAcc.TextAlign = ContentAlignment.MiddleLeft;
        _lblValKtAcc.UseMnemonic = false;
        // 
        // _lblSubKtAcc
        // 
        _lblSubKtAcc.Dock = DockStyle.Bottom;
        _lblSubKtAcc.Font = new Font("Segoe UI", 8F);
        _lblSubKtAcc.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubKtAcc.Location = new Point(10, 47);
        _lblSubKtAcc.Name = "_lblSubKtAcc";
        _lblSubKtAcc.Size = new Size(218, 15);
        _lblSubKtAcc.TabIndex = 1;
        _lblSubKtAcc.UseMnemonic = false;
        _lblSubKtAcc.Visible = false;
        // 
        // _kpiKtAcc_title
        // 
        _kpiKtAcc_title.Dock = DockStyle.Top;
        _kpiKtAcc_title.Font = new Font("Segoe UI", 8.5F);
        _kpiKtAcc_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiKtAcc_title.Location = new Point(10, 9);
        _kpiKtAcc_title.Name = "_kpiKtAcc_title";
        _kpiKtAcc_title.Size = new Size(218, 18);
        _kpiKtAcc_title.TabIndex = 2;
        _kpiKtAcc_title.Text = "Nhân viên kế toán";
        _kpiKtAcc_title.UseMnemonic = false;
        // 
        // _kpiKtAcc_accent
        // 
        _kpiKtAcc_accent.BackColor = Color.FromArgb(132, 102, 196);
        _kpiKtAcc_accent.Dock = DockStyle.Top;
        _kpiKtAcc_accent.Location = new Point(10, 6);
        _kpiKtAcc_accent.Name = "_kpiKtAcc_accent";
        _kpiKtAcc_accent.Size = new Size(218, 3);
        _kpiKtAcc_accent.TabIndex = 3;
        // 
        // _lblSecHr
        // 
        _lblSecHr.Dock = DockStyle.Top;
        _lblSecHr.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblSecHr.ForeColor = Color.FromArgb(73, 59, 70);
        _lblSecHr.Location = new Point(12, 8);
        _lblSecHr.Name = "_lblSecHr";
        _lblSecHr.Size = new Size(1240, 22);
        _lblSecHr.TabIndex = 1;
        _lblSecHr.Text = "Nhân sự và tài khoản";
        _lblSecHr.UseMnemonic = false;
        // 
        // _spacer4
        // 
        _spacer4.Dock = DockStyle.Top;
        _spacer4.Location = new Point(0, 683);
        _spacer4.Name = "_spacer4";
        _spacer4.Size = new Size(1266, 8);
        _spacer4.TabIndex = 3;
        // 
        // _secAcc
        // 
        _secAcc.BackColor = Color.White;
        _secAcc.BorderStyle = BorderStyle.FixedSingle;
        _secAcc.Controls.Add(_gridAcc);
        _secAcc.Controls.Add(_lblSecAcc);
        _secAcc.Dock = DockStyle.Top;
        _secAcc.Location = new Point(0, 479);
        _secAcc.Name = "_secAcc";
        _secAcc.Padding = new Padding(12, 8, 12, 10);
        _secAcc.Size = new Size(1266, 204);
        _secAcc.TabIndex = 4;
        // 
        // _gridAcc
        // 
        _gridAcc.ColumnCount = 3;
        _gridAcc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
        _gridAcc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
        _gridAcc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
        _gridAcc.Controls.Add(_kpiReceipts, 0, 0);
        _gridAcc.Controls.Add(_kpiPayments, 1, 0);
        _gridAcc.Controls.Add(_kpiAp, 2, 0);
        _gridAcc.Controls.Add(_kpiAr, 0, 1);
        _gridAcc.Controls.Add(_kpiOpExp, 1, 1);
        _gridAcc.Controls.Add(_kpiProfit, 2, 1);
        _gridAcc.Dock = DockStyle.Fill;
        _gridAcc.Location = new Point(12, 30);
        _gridAcc.Name = "_gridAcc";
        _gridAcc.RowCount = 2;
        _gridAcc.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        _gridAcc.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        _gridAcc.Size = new Size(1240, 162);
        _gridAcc.TabIndex = 0;
        // 
        // _kpiReceipts
        // 
        _kpiReceipts.BackColor = Color.White;
        _kpiReceipts.BorderStyle = BorderStyle.FixedSingle;
        _kpiReceipts.Controls.Add(_lblValReceipts);
        _kpiReceipts.Controls.Add(_lblSubReceipts);
        _kpiReceipts.Controls.Add(_kpiReceipts_title);
        _kpiReceipts.Controls.Add(_kpiReceipts_accent);
        _kpiReceipts.Dock = DockStyle.Fill;
        _kpiReceipts.Location = new Point(0, 0);
        _kpiReceipts.Margin = new Padding(0, 0, 8, 8);
        _kpiReceipts.Name = "_kpiReceipts";
        _kpiReceipts.Padding = new Padding(10, 6, 10, 6);
        _kpiReceipts.Size = new Size(405, 76);
        _kpiReceipts.TabIndex = 0;
        // 
        // _lblValReceipts
        // 
        _lblValReceipts.Dock = DockStyle.Fill;
        _lblValReceipts.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValReceipts.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValReceipts.Location = new Point(10, 27);
        _lblValReceipts.Name = "_lblValReceipts";
        _lblValReceipts.Size = new Size(383, 26);
        _lblValReceipts.TabIndex = 0;
        _lblValReceipts.Text = "0 đ";
        _lblValReceipts.TextAlign = ContentAlignment.MiddleLeft;
        _lblValReceipts.UseMnemonic = false;
        // 
        // _lblSubReceipts
        // 
        _lblSubReceipts.Dock = DockStyle.Bottom;
        _lblSubReceipts.Font = new Font("Segoe UI", 8F);
        _lblSubReceipts.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubReceipts.Location = new Point(10, 53);
        _lblSubReceipts.Name = "_lblSubReceipts";
        _lblSubReceipts.Size = new Size(383, 15);
        _lblSubReceipts.TabIndex = 1;
        _lblSubReceipts.UseMnemonic = false;
        _lblSubReceipts.Visible = false;
        // 
        // _kpiReceipts_title
        // 
        _kpiReceipts_title.Dock = DockStyle.Top;
        _kpiReceipts_title.Font = new Font("Segoe UI", 8.5F);
        _kpiReceipts_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiReceipts_title.Location = new Point(10, 9);
        _kpiReceipts_title.Name = "_kpiReceipts_title";
        _kpiReceipts_title.Size = new Size(383, 18);
        _kpiReceipts_title.TabIndex = 2;
        _kpiReceipts_title.Text = "Tổng thu";
        _kpiReceipts_title.UseMnemonic = false;
        // 
        // _kpiReceipts_accent
        // 
        _kpiReceipts_accent.BackColor = Color.FromArgb(34, 150, 100);
        _kpiReceipts_accent.Dock = DockStyle.Top;
        _kpiReceipts_accent.Location = new Point(10, 6);
        _kpiReceipts_accent.Name = "_kpiReceipts_accent";
        _kpiReceipts_accent.Size = new Size(383, 3);
        _kpiReceipts_accent.TabIndex = 3;
        // 
        // _kpiPayments
        // 
        _kpiPayments.BackColor = Color.White;
        _kpiPayments.BorderStyle = BorderStyle.FixedSingle;
        _kpiPayments.Controls.Add(_lblValPayments);
        _kpiPayments.Controls.Add(_lblSubPayments);
        _kpiPayments.Controls.Add(_kpiPayments_title);
        _kpiPayments.Controls.Add(_kpiPayments_accent);
        _kpiPayments.Dock = DockStyle.Fill;
        _kpiPayments.Location = new Point(413, 0);
        _kpiPayments.Margin = new Padding(0, 0, 8, 8);
        _kpiPayments.Name = "_kpiPayments";
        _kpiPayments.Padding = new Padding(10, 6, 10, 6);
        _kpiPayments.Size = new Size(405, 76);
        _kpiPayments.TabIndex = 1;
        // 
        // _lblValPayments
        // 
        _lblValPayments.Dock = DockStyle.Fill;
        _lblValPayments.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValPayments.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValPayments.Location = new Point(10, 27);
        _lblValPayments.Name = "_lblValPayments";
        _lblValPayments.Size = new Size(383, 26);
        _lblValPayments.TabIndex = 0;
        _lblValPayments.Text = "0 đ";
        _lblValPayments.TextAlign = ContentAlignment.MiddleLeft;
        _lblValPayments.UseMnemonic = false;
        // 
        // _lblSubPayments
        // 
        _lblSubPayments.Dock = DockStyle.Bottom;
        _lblSubPayments.Font = new Font("Segoe UI", 8F);
        _lblSubPayments.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubPayments.Location = new Point(10, 53);
        _lblSubPayments.Name = "_lblSubPayments";
        _lblSubPayments.Size = new Size(383, 15);
        _lblSubPayments.TabIndex = 1;
        _lblSubPayments.UseMnemonic = false;
        _lblSubPayments.Visible = false;
        // 
        // _kpiPayments_title
        // 
        _kpiPayments_title.Dock = DockStyle.Top;
        _kpiPayments_title.Font = new Font("Segoe UI", 8.5F);
        _kpiPayments_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiPayments_title.Location = new Point(10, 9);
        _kpiPayments_title.Name = "_kpiPayments_title";
        _kpiPayments_title.Size = new Size(383, 18);
        _kpiPayments_title.TabIndex = 2;
        _kpiPayments_title.Text = "Tổng chi";
        _kpiPayments_title.UseMnemonic = false;
        // 
        // _kpiPayments_accent
        // 
        _kpiPayments_accent.BackColor = Color.FromArgb(217, 119, 46);
        _kpiPayments_accent.Dock = DockStyle.Top;
        _kpiPayments_accent.Location = new Point(10, 6);
        _kpiPayments_accent.Name = "_kpiPayments_accent";
        _kpiPayments_accent.Size = new Size(383, 3);
        _kpiPayments_accent.TabIndex = 3;
        // 
        // _kpiAp
        // 
        _kpiAp.BackColor = Color.White;
        _kpiAp.BorderStyle = BorderStyle.FixedSingle;
        _kpiAp.Controls.Add(_lblValAp);
        _kpiAp.Controls.Add(_lblSubAp);
        _kpiAp.Controls.Add(_kpiAp_title);
        _kpiAp.Controls.Add(_kpiAp_accent);
        _kpiAp.Dock = DockStyle.Fill;
        _kpiAp.Location = new Point(826, 0);
        _kpiAp.Margin = new Padding(0, 0, 8, 8);
        _kpiAp.Name = "_kpiAp";
        _kpiAp.Padding = new Padding(10, 6, 10, 6);
        _kpiAp.Size = new Size(406, 76);
        _kpiAp.TabIndex = 2;
        // 
        // _lblValAp
        // 
        _lblValAp.Dock = DockStyle.Fill;
        _lblValAp.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValAp.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValAp.Location = new Point(10, 27);
        _lblValAp.Name = "_lblValAp";
        _lblValAp.Size = new Size(384, 26);
        _lblValAp.TabIndex = 0;
        _lblValAp.Text = "0 đ";
        _lblValAp.TextAlign = ContentAlignment.MiddleLeft;
        _lblValAp.UseMnemonic = false;
        // 
        // _lblSubAp
        // 
        _lblSubAp.Dock = DockStyle.Bottom;
        _lblSubAp.Font = new Font("Segoe UI", 8F);
        _lblSubAp.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubAp.Location = new Point(10, 53);
        _lblSubAp.Name = "_lblSubAp";
        _lblSubAp.Size = new Size(384, 15);
        _lblSubAp.TabIndex = 1;
        _lblSubAp.Text = "Nhà cung cấp";
        _lblSubAp.UseMnemonic = false;
        // 
        // _kpiAp_title
        // 
        _kpiAp_title.Dock = DockStyle.Top;
        _kpiAp_title.Font = new Font("Segoe UI", 8.5F);
        _kpiAp_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiAp_title.Location = new Point(10, 9);
        _kpiAp_title.Name = "_kpiAp_title";
        _kpiAp_title.Size = new Size(384, 18);
        _kpiAp_title.TabIndex = 2;
        _kpiAp_title.Text = "Công nợ phải trả";
        _kpiAp_title.UseMnemonic = false;
        // 
        // _kpiAp_accent
        // 
        _kpiAp_accent.BackColor = Color.FromArgb(208, 78, 92);
        _kpiAp_accent.Dock = DockStyle.Top;
        _kpiAp_accent.Location = new Point(10, 6);
        _kpiAp_accent.Name = "_kpiAp_accent";
        _kpiAp_accent.Size = new Size(384, 3);
        _kpiAp_accent.TabIndex = 3;
        // 
        // _kpiAr
        // 
        _kpiAr.BackColor = Color.White;
        _kpiAr.BorderStyle = BorderStyle.FixedSingle;
        _kpiAr.Controls.Add(_lblValAr);
        _kpiAr.Controls.Add(_lblSubAr);
        _kpiAr.Controls.Add(_kpiAr_title);
        _kpiAr.Controls.Add(_kpiAr_accent);
        _kpiAr.Dock = DockStyle.Fill;
        _kpiAr.Location = new Point(0, 84);
        _kpiAr.Margin = new Padding(0, 0, 8, 8);
        _kpiAr.Name = "_kpiAr";
        _kpiAr.Padding = new Padding(10, 6, 10, 6);
        _kpiAr.Size = new Size(405, 70);
        _kpiAr.TabIndex = 3;
        // 
        // _lblValAr
        // 
        _lblValAr.Dock = DockStyle.Fill;
        _lblValAr.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValAr.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValAr.Location = new Point(10, 27);
        _lblValAr.Name = "_lblValAr";
        _lblValAr.Size = new Size(383, 20);
        _lblValAr.TabIndex = 0;
        _lblValAr.Text = "0 đ";
        _lblValAr.TextAlign = ContentAlignment.MiddleLeft;
        _lblValAr.UseMnemonic = false;
        // 
        // _lblSubAr
        // 
        _lblSubAr.Dock = DockStyle.Bottom;
        _lblSubAr.Font = new Font("Segoe UI", 8F);
        _lblSubAr.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubAr.Location = new Point(10, 47);
        _lblSubAr.Name = "_lblSubAr";
        _lblSubAr.Size = new Size(383, 15);
        _lblSubAr.TabIndex = 1;
        _lblSubAr.Text = "Khách hàng";
        _lblSubAr.UseMnemonic = false;
        // 
        // _kpiAr_title
        // 
        _kpiAr_title.Dock = DockStyle.Top;
        _kpiAr_title.Font = new Font("Segoe UI", 8.5F);
        _kpiAr_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiAr_title.Location = new Point(10, 9);
        _kpiAr_title.Name = "_kpiAr_title";
        _kpiAr_title.Size = new Size(383, 18);
        _kpiAr_title.TabIndex = 2;
        _kpiAr_title.Text = "Công nợ phải thu";
        _kpiAr_title.UseMnemonic = false;
        // 
        // _kpiAr_accent
        // 
        _kpiAr_accent.BackColor = Color.FromArgb(217, 119, 46);
        _kpiAr_accent.Dock = DockStyle.Top;
        _kpiAr_accent.Location = new Point(10, 6);
        _kpiAr_accent.Name = "_kpiAr_accent";
        _kpiAr_accent.Size = new Size(383, 3);
        _kpiAr_accent.TabIndex = 3;
        // 
        // _kpiOpExp
        // 
        _kpiOpExp.BackColor = Color.White;
        _kpiOpExp.BorderStyle = BorderStyle.FixedSingle;
        _kpiOpExp.Controls.Add(_lblValOpExp);
        _kpiOpExp.Controls.Add(_lblSubOpExp);
        _kpiOpExp.Controls.Add(_kpiOpExp_title);
        _kpiOpExp.Controls.Add(_kpiOpExp_accent);
        _kpiOpExp.Dock = DockStyle.Fill;
        _kpiOpExp.Location = new Point(413, 84);
        _kpiOpExp.Margin = new Padding(0, 0, 8, 8);
        _kpiOpExp.Name = "_kpiOpExp";
        _kpiOpExp.Padding = new Padding(10, 6, 10, 6);
        _kpiOpExp.Size = new Size(405, 70);
        _kpiOpExp.TabIndex = 4;
        // 
        // _lblValOpExp
        // 
        _lblValOpExp.Dock = DockStyle.Fill;
        _lblValOpExp.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValOpExp.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValOpExp.Location = new Point(10, 27);
        _lblValOpExp.Name = "_lblValOpExp";
        _lblValOpExp.Size = new Size(383, 20);
        _lblValOpExp.TabIndex = 0;
        _lblValOpExp.Text = "0 đ";
        _lblValOpExp.TextAlign = ContentAlignment.MiddleLeft;
        _lblValOpExp.UseMnemonic = false;
        // 
        // _lblSubOpExp
        // 
        _lblSubOpExp.Dock = DockStyle.Bottom;
        _lblSubOpExp.Font = new Font("Segoe UI", 8F);
        _lblSubOpExp.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubOpExp.Location = new Point(10, 47);
        _lblSubOpExp.Name = "_lblSubOpExp";
        _lblSubOpExp.Size = new Size(383, 15);
        _lblSubOpExp.TabIndex = 1;
        _lblSubOpExp.Text = "Chi phí vận hành";
        _lblSubOpExp.UseMnemonic = false;
        // 
        // _kpiOpExp_title
        // 
        _kpiOpExp_title.Dock = DockStyle.Top;
        _kpiOpExp_title.Font = new Font("Segoe UI", 8.5F);
        _kpiOpExp_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiOpExp_title.Location = new Point(10, 9);
        _kpiOpExp_title.Name = "_kpiOpExp_title";
        _kpiOpExp_title.Size = new Size(383, 18);
        _kpiOpExp_title.TabIndex = 2;
        _kpiOpExp_title.Text = "Chi phí hoạt động";
        _kpiOpExp_title.UseMnemonic = false;
        // 
        // _kpiOpExp_accent
        // 
        _kpiOpExp_accent.BackColor = Color.FromArgb(217, 119, 46);
        _kpiOpExp_accent.Dock = DockStyle.Top;
        _kpiOpExp_accent.Location = new Point(10, 6);
        _kpiOpExp_accent.Name = "_kpiOpExp_accent";
        _kpiOpExp_accent.Size = new Size(383, 3);
        _kpiOpExp_accent.TabIndex = 3;
        // 
        // _kpiProfit
        // 
        _kpiProfit.BackColor = Color.White;
        _kpiProfit.BorderStyle = BorderStyle.FixedSingle;
        _kpiProfit.Controls.Add(_lblValProfit);
        _kpiProfit.Controls.Add(_lblSubProfit);
        _kpiProfit.Controls.Add(_kpiProfit_title);
        _kpiProfit.Controls.Add(_kpiProfit_accent);
        _kpiProfit.Dock = DockStyle.Fill;
        _kpiProfit.Location = new Point(826, 84);
        _kpiProfit.Margin = new Padding(0, 0, 8, 8);
        _kpiProfit.Name = "_kpiProfit";
        _kpiProfit.Padding = new Padding(10, 6, 10, 6);
        _kpiProfit.Size = new Size(406, 70);
        _kpiProfit.TabIndex = 5;
        // 
        // _lblValProfit
        // 
        _lblValProfit.Dock = DockStyle.Fill;
        _lblValProfit.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValProfit.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValProfit.Location = new Point(10, 27);
        _lblValProfit.Name = "_lblValProfit";
        _lblValProfit.Size = new Size(384, 20);
        _lblValProfit.TabIndex = 0;
        _lblValProfit.Text = "0 đ";
        _lblValProfit.TextAlign = ContentAlignment.MiddleLeft;
        _lblValProfit.UseMnemonic = false;
        // 
        // _lblSubProfit
        // 
        _lblSubProfit.Dock = DockStyle.Bottom;
        _lblSubProfit.Font = new Font("Segoe UI", 8F);
        _lblSubProfit.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubProfit.Location = new Point(10, 47);
        _lblSubProfit.Name = "_lblSubProfit";
        _lblSubProfit.Size = new Size(384, 15);
        _lblSubProfit.TabIndex = 1;
        _lblSubProfit.Text = "Tạm tính";
        _lblSubProfit.UseMnemonic = false;
        // 
        // _kpiProfit_title
        // 
        _kpiProfit_title.Dock = DockStyle.Top;
        _kpiProfit_title.Font = new Font("Segoe UI", 8.5F);
        _kpiProfit_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiProfit_title.Location = new Point(10, 9);
        _kpiProfit_title.Name = "_kpiProfit_title";
        _kpiProfit_title.Size = new Size(384, 18);
        _kpiProfit_title.TabIndex = 2;
        _kpiProfit_title.Text = "Lợi nhuận ước tính";
        _kpiProfit_title.UseMnemonic = false;
        // 
        // _kpiProfit_accent
        // 
        _kpiProfit_accent.BackColor = Color.FromArgb(34, 150, 100);
        _kpiProfit_accent.Dock = DockStyle.Top;
        _kpiProfit_accent.Location = new Point(10, 6);
        _kpiProfit_accent.Name = "_kpiProfit_accent";
        _kpiProfit_accent.Size = new Size(384, 3);
        _kpiProfit_accent.TabIndex = 3;
        // 
        // _lblSecAcc
        // 
        _lblSecAcc.Dock = DockStyle.Top;
        _lblSecAcc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblSecAcc.ForeColor = Color.FromArgb(73, 59, 70);
        _lblSecAcc.Location = new Point(12, 8);
        _lblSecAcc.Name = "_lblSecAcc";
        _lblSecAcc.Size = new Size(1240, 22);
        _lblSecAcc.TabIndex = 1;
        _lblSecAcc.Text = "Hoạt động kế toán";
        _lblSecAcc.UseMnemonic = false;
        // 
        // _spacer3
        // 
        _spacer3.Dock = DockStyle.Top;
        _spacer3.Location = new Point(0, 471);
        _spacer3.Name = "_spacer3";
        _spacer3.Size = new Size(1266, 8);
        _spacer3.TabIndex = 5;
        // 
        // _secKho
        // 
        _secKho.BackColor = Color.White;
        _secKho.BorderStyle = BorderStyle.FixedSingle;
        _secKho.Controls.Add(_gridKho);
        _secKho.Controls.Add(_lblSecKho);
        _secKho.Dock = DockStyle.Top;
        _secKho.Location = new Point(0, 267);
        _secKho.Name = "_secKho";
        _secKho.Padding = new Padding(12, 8, 12, 10);
        _secKho.Size = new Size(1266, 204);
        _secKho.TabIndex = 6;
        // 
        // _gridKho
        // 
        _gridKho.ColumnCount = 4;
        _gridKho.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _gridKho.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _gridKho.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _gridKho.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _gridKho.Controls.Add(_kpiTitles, 0, 0);
        _gridKho.Controls.Add(_kpiStockQty, 1, 0);
        _gridKho.Controls.Add(_kpiLowStock, 2, 0);
        _gridKho.Controls.Add(_kpiOutStock, 3, 0);
        _gridKho.Controls.Add(_kpiStockValue, 0, 1);
        _gridKho.Controls.Add(_kpiImports, 1, 1);
        _gridKho.Controls.Add(_kpiExports, 2, 1);
        _gridKho.Controls.Add(_kpiAudits, 3, 1);
        _gridKho.Dock = DockStyle.Fill;
        _gridKho.Location = new Point(12, 30);
        _gridKho.Name = "_gridKho";
        _gridKho.RowCount = 2;
        _gridKho.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        _gridKho.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        _gridKho.Size = new Size(1240, 162);
        _gridKho.TabIndex = 0;
        // 
        // _kpiTitles
        // 
        _kpiTitles.BackColor = Color.White;
        _kpiTitles.BorderStyle = BorderStyle.FixedSingle;
        _kpiTitles.Controls.Add(_lblValTitles);
        _kpiTitles.Controls.Add(_lblSubTitles);
        _kpiTitles.Controls.Add(_kpiTitles_title);
        _kpiTitles.Controls.Add(_kpiTitles_accent);
        _kpiTitles.Dock = DockStyle.Fill;
        _kpiTitles.Location = new Point(0, 0);
        _kpiTitles.Margin = new Padding(0, 0, 8, 8);
        _kpiTitles.Name = "_kpiTitles";
        _kpiTitles.Padding = new Padding(10, 6, 10, 6);
        _kpiTitles.Size = new Size(302, 76);
        _kpiTitles.TabIndex = 0;
        // 
        // _lblValTitles
        // 
        _lblValTitles.Dock = DockStyle.Fill;
        _lblValTitles.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValTitles.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValTitles.Location = new Point(10, 27);
        _lblValTitles.Name = "_lblValTitles";
        _lblValTitles.Size = new Size(280, 26);
        _lblValTitles.TabIndex = 0;
        _lblValTitles.Text = "0";
        _lblValTitles.TextAlign = ContentAlignment.MiddleLeft;
        _lblValTitles.UseMnemonic = false;
        // 
        // _lblSubTitles
        // 
        _lblSubTitles.Dock = DockStyle.Bottom;
        _lblSubTitles.Font = new Font("Segoe UI", 8F);
        _lblSubTitles.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubTitles.Location = new Point(10, 53);
        _lblSubTitles.Name = "_lblSubTitles";
        _lblSubTitles.Size = new Size(280, 15);
        _lblSubTitles.TabIndex = 1;
        _lblSubTitles.UseMnemonic = false;
        _lblSubTitles.Visible = false;
        // 
        // _kpiTitles_title
        // 
        _kpiTitles_title.Dock = DockStyle.Top;
        _kpiTitles_title.Font = new Font("Segoe UI", 8.5F);
        _kpiTitles_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiTitles_title.Location = new Point(10, 9);
        _kpiTitles_title.Name = "_kpiTitles_title";
        _kpiTitles_title.Size = new Size(280, 18);
        _kpiTitles_title.TabIndex = 2;
        _kpiTitles_title.Text = "Tổng số đầu sách";
        _kpiTitles_title.UseMnemonic = false;
        // 
        // _kpiTitles_accent
        // 
        _kpiTitles_accent.BackColor = Color.FromArgb(52, 128, 205);
        _kpiTitles_accent.Dock = DockStyle.Top;
        _kpiTitles_accent.Location = new Point(10, 6);
        _kpiTitles_accent.Name = "_kpiTitles_accent";
        _kpiTitles_accent.Size = new Size(280, 3);
        _kpiTitles_accent.TabIndex = 3;
        // 
        // _kpiStockQty
        // 
        _kpiStockQty.BackColor = Color.White;
        _kpiStockQty.BorderStyle = BorderStyle.FixedSingle;
        _kpiStockQty.Controls.Add(_lblValStockQty);
        _kpiStockQty.Controls.Add(_lblSubStockQty);
        _kpiStockQty.Controls.Add(_kpiStockQty_title);
        _kpiStockQty.Controls.Add(_kpiStockQty_accent);
        _kpiStockQty.Dock = DockStyle.Fill;
        _kpiStockQty.Location = new Point(310, 0);
        _kpiStockQty.Margin = new Padding(0, 0, 8, 8);
        _kpiStockQty.Name = "_kpiStockQty";
        _kpiStockQty.Padding = new Padding(10, 6, 10, 6);
        _kpiStockQty.Size = new Size(302, 76);
        _kpiStockQty.TabIndex = 1;
        // 
        // _lblValStockQty
        // 
        _lblValStockQty.Dock = DockStyle.Fill;
        _lblValStockQty.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValStockQty.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValStockQty.Location = new Point(10, 27);
        _lblValStockQty.Name = "_lblValStockQty";
        _lblValStockQty.Size = new Size(280, 26);
        _lblValStockQty.TabIndex = 0;
        _lblValStockQty.Text = "0";
        _lblValStockQty.TextAlign = ContentAlignment.MiddleLeft;
        _lblValStockQty.UseMnemonic = false;
        // 
        // _lblSubStockQty
        // 
        _lblSubStockQty.Dock = DockStyle.Bottom;
        _lblSubStockQty.Font = new Font("Segoe UI", 8F);
        _lblSubStockQty.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubStockQty.Location = new Point(10, 53);
        _lblSubStockQty.Name = "_lblSubStockQty";
        _lblSubStockQty.Size = new Size(280, 15);
        _lblSubStockQty.TabIndex = 1;
        _lblSubStockQty.Text = "Sẵn sàng bán";
        _lblSubStockQty.UseMnemonic = false;
        // 
        // _kpiStockQty_title
        // 
        _kpiStockQty_title.Dock = DockStyle.Top;
        _kpiStockQty_title.Font = new Font("Segoe UI", 8.5F);
        _kpiStockQty_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiStockQty_title.Location = new Point(10, 9);
        _kpiStockQty_title.Name = "_kpiStockQty_title";
        _kpiStockQty_title.Size = new Size(280, 18);
        _kpiStockQty_title.TabIndex = 2;
        _kpiStockQty_title.Text = "Tổng số lượng tồn";
        _kpiStockQty_title.UseMnemonic = false;
        // 
        // _kpiStockQty_accent
        // 
        _kpiStockQty_accent.BackColor = Color.FromArgb(52, 128, 205);
        _kpiStockQty_accent.Dock = DockStyle.Top;
        _kpiStockQty_accent.Location = new Point(10, 6);
        _kpiStockQty_accent.Name = "_kpiStockQty_accent";
        _kpiStockQty_accent.Size = new Size(280, 3);
        _kpiStockQty_accent.TabIndex = 3;
        // 
        // _kpiLowStock
        // 
        _kpiLowStock.BackColor = Color.White;
        _kpiLowStock.BorderStyle = BorderStyle.FixedSingle;
        _kpiLowStock.Controls.Add(_lblValLowStock);
        _kpiLowStock.Controls.Add(_lblSubLowStock);
        _kpiLowStock.Controls.Add(_kpiLowStock_title);
        _kpiLowStock.Controls.Add(_kpiLowStock_accent);
        _kpiLowStock.Dock = DockStyle.Fill;
        _kpiLowStock.Location = new Point(620, 0);
        _kpiLowStock.Margin = new Padding(0, 0, 8, 8);
        _kpiLowStock.Name = "_kpiLowStock";
        _kpiLowStock.Padding = new Padding(10, 6, 10, 6);
        _kpiLowStock.Size = new Size(302, 76);
        _kpiLowStock.TabIndex = 2;
        // 
        // _lblValLowStock
        // 
        _lblValLowStock.Dock = DockStyle.Fill;
        _lblValLowStock.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValLowStock.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValLowStock.Location = new Point(10, 27);
        _lblValLowStock.Name = "_lblValLowStock";
        _lblValLowStock.Size = new Size(280, 26);
        _lblValLowStock.TabIndex = 0;
        _lblValLowStock.Text = "0";
        _lblValLowStock.TextAlign = ContentAlignment.MiddleLeft;
        _lblValLowStock.UseMnemonic = false;
        // 
        // _lblSubLowStock
        // 
        _lblSubLowStock.Dock = DockStyle.Bottom;
        _lblSubLowStock.Font = new Font("Segoe UI", 8F);
        _lblSubLowStock.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubLowStock.Location = new Point(10, 53);
        _lblSubLowStock.Name = "_lblSubLowStock";
        _lblSubLowStock.Size = new Size(280, 15);
        _lblSubLowStock.TabIndex = 1;
        _lblSubLowStock.Text = "Tồn 1 – 5 cuốn";
        _lblSubLowStock.UseMnemonic = false;
        // 
        // _kpiLowStock_title
        // 
        _kpiLowStock_title.Dock = DockStyle.Top;
        _kpiLowStock_title.Font = new Font("Segoe UI", 8.5F);
        _kpiLowStock_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiLowStock_title.Location = new Point(10, 9);
        _kpiLowStock_title.Name = "_kpiLowStock_title";
        _kpiLowStock_title.Size = new Size(280, 18);
        _kpiLowStock_title.TabIndex = 2;
        _kpiLowStock_title.Text = "Sách sắp hết hàng";
        _kpiLowStock_title.UseMnemonic = false;
        // 
        // _kpiLowStock_accent
        // 
        _kpiLowStock_accent.BackColor = Color.FromArgb(217, 119, 46);
        _kpiLowStock_accent.Dock = DockStyle.Top;
        _kpiLowStock_accent.Location = new Point(10, 6);
        _kpiLowStock_accent.Name = "_kpiLowStock_accent";
        _kpiLowStock_accent.Size = new Size(280, 3);
        _kpiLowStock_accent.TabIndex = 3;
        // 
        // _kpiOutStock
        // 
        _kpiOutStock.BackColor = Color.White;
        _kpiOutStock.BorderStyle = BorderStyle.FixedSingle;
        _kpiOutStock.Controls.Add(_lblValOutStock);
        _kpiOutStock.Controls.Add(_lblSubOutStock);
        _kpiOutStock.Controls.Add(_kpiOutStock_title);
        _kpiOutStock.Controls.Add(_kpiOutStock_accent);
        _kpiOutStock.Dock = DockStyle.Fill;
        _kpiOutStock.Location = new Point(930, 0);
        _kpiOutStock.Margin = new Padding(0, 0, 8, 8);
        _kpiOutStock.Name = "_kpiOutStock";
        _kpiOutStock.Padding = new Padding(10, 6, 10, 6);
        _kpiOutStock.Size = new Size(302, 76);
        _kpiOutStock.TabIndex = 3;
        // 
        // _lblValOutStock
        // 
        _lblValOutStock.Dock = DockStyle.Fill;
        _lblValOutStock.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValOutStock.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValOutStock.Location = new Point(10, 27);
        _lblValOutStock.Name = "_lblValOutStock";
        _lblValOutStock.Size = new Size(280, 26);
        _lblValOutStock.TabIndex = 0;
        _lblValOutStock.Text = "0";
        _lblValOutStock.TextAlign = ContentAlignment.MiddleLeft;
        _lblValOutStock.UseMnemonic = false;
        // 
        // _lblSubOutStock
        // 
        _lblSubOutStock.Dock = DockStyle.Bottom;
        _lblSubOutStock.Font = new Font("Segoe UI", 8F);
        _lblSubOutStock.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubOutStock.Location = new Point(10, 53);
        _lblSubOutStock.Name = "_lblSubOutStock";
        _lblSubOutStock.Size = new Size(280, 15);
        _lblSubOutStock.TabIndex = 1;
        _lblSubOutStock.Text = "Cần nhập thêm";
        _lblSubOutStock.UseMnemonic = false;
        // 
        // _kpiOutStock_title
        // 
        _kpiOutStock_title.Dock = DockStyle.Top;
        _kpiOutStock_title.Font = new Font("Segoe UI", 8.5F);
        _kpiOutStock_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiOutStock_title.Location = new Point(10, 9);
        _kpiOutStock_title.Name = "_kpiOutStock_title";
        _kpiOutStock_title.Size = new Size(280, 18);
        _kpiOutStock_title.TabIndex = 2;
        _kpiOutStock_title.Text = "Sách hết hàng";
        _kpiOutStock_title.UseMnemonic = false;
        // 
        // _kpiOutStock_accent
        // 
        _kpiOutStock_accent.BackColor = Color.FromArgb(208, 78, 92);
        _kpiOutStock_accent.Dock = DockStyle.Top;
        _kpiOutStock_accent.Location = new Point(10, 6);
        _kpiOutStock_accent.Name = "_kpiOutStock_accent";
        _kpiOutStock_accent.Size = new Size(280, 3);
        _kpiOutStock_accent.TabIndex = 3;
        // 
        // _kpiStockValue
        // 
        _kpiStockValue.BackColor = Color.White;
        _kpiStockValue.BorderStyle = BorderStyle.FixedSingle;
        _kpiStockValue.Controls.Add(_lblValStockValue);
        _kpiStockValue.Controls.Add(_lblSubStockValue);
        _kpiStockValue.Controls.Add(_kpiStockValue_title);
        _kpiStockValue.Controls.Add(_kpiStockValue_accent);
        _kpiStockValue.Dock = DockStyle.Fill;
        _kpiStockValue.Location = new Point(0, 84);
        _kpiStockValue.Margin = new Padding(0, 0, 8, 8);
        _kpiStockValue.Name = "_kpiStockValue";
        _kpiStockValue.Padding = new Padding(10, 6, 10, 6);
        _kpiStockValue.Size = new Size(302, 70);
        _kpiStockValue.TabIndex = 4;
        // 
        // _lblValStockValue
        // 
        _lblValStockValue.Dock = DockStyle.Fill;
        _lblValStockValue.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValStockValue.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValStockValue.Location = new Point(10, 27);
        _lblValStockValue.Name = "_lblValStockValue";
        _lblValStockValue.Size = new Size(280, 20);
        _lblValStockValue.TabIndex = 0;
        _lblValStockValue.Text = "0 đ";
        _lblValStockValue.TextAlign = ContentAlignment.MiddleLeft;
        _lblValStockValue.UseMnemonic = false;
        // 
        // _lblSubStockValue
        // 
        _lblSubStockValue.Dock = DockStyle.Bottom;
        _lblSubStockValue.Font = new Font("Segoe UI", 8F);
        _lblSubStockValue.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubStockValue.Location = new Point(10, 47);
        _lblSubStockValue.Name = "_lblSubStockValue";
        _lblSubStockValue.Size = new Size(280, 15);
        _lblSubStockValue.TabIndex = 1;
        _lblSubStockValue.UseMnemonic = false;
        _lblSubStockValue.Visible = false;
        // 
        // _kpiStockValue_title
        // 
        _kpiStockValue_title.Dock = DockStyle.Top;
        _kpiStockValue_title.Font = new Font("Segoe UI", 8.5F);
        _kpiStockValue_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiStockValue_title.Location = new Point(10, 9);
        _kpiStockValue_title.Name = "_kpiStockValue_title";
        _kpiStockValue_title.Size = new Size(280, 18);
        _kpiStockValue_title.TabIndex = 2;
        _kpiStockValue_title.Text = "Giá trị tồn kho";
        _kpiStockValue_title.UseMnemonic = false;
        // 
        // _kpiStockValue_accent
        // 
        _kpiStockValue_accent.BackColor = Color.FromArgb(52, 128, 205);
        _kpiStockValue_accent.Dock = DockStyle.Top;
        _kpiStockValue_accent.Location = new Point(10, 6);
        _kpiStockValue_accent.Name = "_kpiStockValue_accent";
        _kpiStockValue_accent.Size = new Size(280, 3);
        _kpiStockValue_accent.TabIndex = 3;
        // 
        // _kpiImports
        // 
        _kpiImports.BackColor = Color.White;
        _kpiImports.BorderStyle = BorderStyle.FixedSingle;
        _kpiImports.Controls.Add(_lblValImports);
        _kpiImports.Controls.Add(_lblSubImports);
        _kpiImports.Controls.Add(_kpiImports_title);
        _kpiImports.Controls.Add(_kpiImports_accent);
        _kpiImports.Dock = DockStyle.Fill;
        _kpiImports.Location = new Point(310, 84);
        _kpiImports.Margin = new Padding(0, 0, 8, 8);
        _kpiImports.Name = "_kpiImports";
        _kpiImports.Padding = new Padding(10, 6, 10, 6);
        _kpiImports.Size = new Size(302, 70);
        _kpiImports.TabIndex = 5;
        // 
        // _lblValImports
        // 
        _lblValImports.Dock = DockStyle.Fill;
        _lblValImports.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValImports.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValImports.Location = new Point(10, 27);
        _lblValImports.Name = "_lblValImports";
        _lblValImports.Size = new Size(280, 20);
        _lblValImports.TabIndex = 0;
        _lblValImports.Text = "0";
        _lblValImports.TextAlign = ContentAlignment.MiddleLeft;
        _lblValImports.UseMnemonic = false;
        // 
        // _lblSubImports
        // 
        _lblSubImports.Dock = DockStyle.Bottom;
        _lblSubImports.Font = new Font("Segoe UI", 8F);
        _lblSubImports.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubImports.Location = new Point(10, 47);
        _lblSubImports.Name = "_lblSubImports";
        _lblSubImports.Size = new Size(280, 15);
        _lblSubImports.TabIndex = 1;
        _lblSubImports.UseMnemonic = false;
        _lblSubImports.Visible = false;
        // 
        // _kpiImports_title
        // 
        _kpiImports_title.Dock = DockStyle.Top;
        _kpiImports_title.Font = new Font("Segoe UI", 8.5F);
        _kpiImports_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiImports_title.Location = new Point(10, 9);
        _kpiImports_title.Name = "_kpiImports_title";
        _kpiImports_title.Size = new Size(280, 18);
        _kpiImports_title.TabIndex = 2;
        _kpiImports_title.Text = "Số phiếu nhập";
        _kpiImports_title.UseMnemonic = false;
        // 
        // _kpiImports_accent
        // 
        _kpiImports_accent.BackColor = Color.FromArgb(52, 128, 205);
        _kpiImports_accent.Dock = DockStyle.Top;
        _kpiImports_accent.Location = new Point(10, 6);
        _kpiImports_accent.Name = "_kpiImports_accent";
        _kpiImports_accent.Size = new Size(280, 3);
        _kpiImports_accent.TabIndex = 3;
        // 
        // _kpiExports
        // 
        _kpiExports.BackColor = Color.White;
        _kpiExports.BorderStyle = BorderStyle.FixedSingle;
        _kpiExports.Controls.Add(_lblValExports);
        _kpiExports.Controls.Add(_lblSubExports);
        _kpiExports.Controls.Add(_kpiExports_title);
        _kpiExports.Controls.Add(_kpiExports_accent);
        _kpiExports.Dock = DockStyle.Fill;
        _kpiExports.Location = new Point(620, 84);
        _kpiExports.Margin = new Padding(0, 0, 8, 8);
        _kpiExports.Name = "_kpiExports";
        _kpiExports.Padding = new Padding(10, 6, 10, 6);
        _kpiExports.Size = new Size(302, 70);
        _kpiExports.TabIndex = 6;
        // 
        // _lblValExports
        // 
        _lblValExports.Dock = DockStyle.Fill;
        _lblValExports.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValExports.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValExports.Location = new Point(10, 27);
        _lblValExports.Name = "_lblValExports";
        _lblValExports.Size = new Size(280, 20);
        _lblValExports.TabIndex = 0;
        _lblValExports.Text = "0";
        _lblValExports.TextAlign = ContentAlignment.MiddleLeft;
        _lblValExports.UseMnemonic = false;
        // 
        // _lblSubExports
        // 
        _lblSubExports.Dock = DockStyle.Bottom;
        _lblSubExports.Font = new Font("Segoe UI", 8F);
        _lblSubExports.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubExports.Location = new Point(10, 47);
        _lblSubExports.Name = "_lblSubExports";
        _lblSubExports.Size = new Size(280, 15);
        _lblSubExports.TabIndex = 1;
        _lblSubExports.UseMnemonic = false;
        _lblSubExports.Visible = false;
        // 
        // _kpiExports_title
        // 
        _kpiExports_title.Dock = DockStyle.Top;
        _kpiExports_title.Font = new Font("Segoe UI", 8.5F);
        _kpiExports_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiExports_title.Location = new Point(10, 9);
        _kpiExports_title.Name = "_kpiExports_title";
        _kpiExports_title.Size = new Size(280, 18);
        _kpiExports_title.TabIndex = 2;
        _kpiExports_title.Text = "Số phiếu xuất";
        _kpiExports_title.UseMnemonic = false;
        // 
        // _kpiExports_accent
        // 
        _kpiExports_accent.BackColor = Color.FromArgb(52, 128, 205);
        _kpiExports_accent.Dock = DockStyle.Top;
        _kpiExports_accent.Location = new Point(10, 6);
        _kpiExports_accent.Name = "_kpiExports_accent";
        _kpiExports_accent.Size = new Size(280, 3);
        _kpiExports_accent.TabIndex = 3;
        // 
        // _kpiAudits
        // 
        _kpiAudits.BackColor = Color.White;
        _kpiAudits.BorderStyle = BorderStyle.FixedSingle;
        _kpiAudits.Controls.Add(_lblValAudits);
        _kpiAudits.Controls.Add(_lblSubAudits);
        _kpiAudits.Controls.Add(_kpiAudits_title);
        _kpiAudits.Controls.Add(_kpiAudits_accent);
        _kpiAudits.Dock = DockStyle.Fill;
        _kpiAudits.Location = new Point(930, 84);
        _kpiAudits.Margin = new Padding(0, 0, 8, 8);
        _kpiAudits.Name = "_kpiAudits";
        _kpiAudits.Padding = new Padding(10, 6, 10, 6);
        _kpiAudits.Size = new Size(302, 70);
        _kpiAudits.TabIndex = 7;
        // 
        // _lblValAudits
        // 
        _lblValAudits.Dock = DockStyle.Fill;
        _lblValAudits.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValAudits.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValAudits.Location = new Point(10, 27);
        _lblValAudits.Name = "_lblValAudits";
        _lblValAudits.Size = new Size(280, 20);
        _lblValAudits.TabIndex = 0;
        _lblValAudits.Text = "0";
        _lblValAudits.TextAlign = ContentAlignment.MiddleLeft;
        _lblValAudits.UseMnemonic = false;
        // 
        // _lblSubAudits
        // 
        _lblSubAudits.Dock = DockStyle.Bottom;
        _lblSubAudits.Font = new Font("Segoe UI", 8F);
        _lblSubAudits.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubAudits.Location = new Point(10, 47);
        _lblSubAudits.Name = "_lblSubAudits";
        _lblSubAudits.Size = new Size(280, 15);
        _lblSubAudits.TabIndex = 1;
        _lblSubAudits.UseMnemonic = false;
        _lblSubAudits.Visible = false;
        // 
        // _kpiAudits_title
        // 
        _kpiAudits_title.Dock = DockStyle.Top;
        _kpiAudits_title.Font = new Font("Segoe UI", 8.5F);
        _kpiAudits_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiAudits_title.Location = new Point(10, 9);
        _kpiAudits_title.Name = "_kpiAudits_title";
        _kpiAudits_title.Size = new Size(280, 18);
        _kpiAudits_title.TabIndex = 2;
        _kpiAudits_title.Text = "Số lần kiểm kê";
        _kpiAudits_title.UseMnemonic = false;
        // 
        // _kpiAudits_accent
        // 
        _kpiAudits_accent.BackColor = Color.FromArgb(52, 128, 205);
        _kpiAudits_accent.Dock = DockStyle.Top;
        _kpiAudits_accent.Location = new Point(10, 6);
        _kpiAudits_accent.Name = "_kpiAudits_accent";
        _kpiAudits_accent.Size = new Size(280, 3);
        _kpiAudits_accent.TabIndex = 3;
        // 
        // _lblSecKho
        // 
        _lblSecKho.Dock = DockStyle.Top;
        _lblSecKho.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblSecKho.ForeColor = Color.FromArgb(73, 59, 70);
        _lblSecKho.Location = new Point(12, 8);
        _lblSecKho.Name = "_lblSecKho";
        _lblSecKho.Size = new Size(1240, 22);
        _lblSecKho.TabIndex = 1;
        _lblSecKho.Text = "Hoạt động kho vận";
        _lblSecKho.UseMnemonic = false;
        // 
        // _spacer2
        // 
        _spacer2.Dock = DockStyle.Top;
        _spacer2.Location = new Point(0, 259);
        _spacer2.Name = "_spacer2";
        _spacer2.Size = new Size(1266, 8);
        _spacer2.TabIndex = 7;
        // 
        // _secSales
        // 
        _secSales.BackColor = Color.White;
        _secSales.BorderStyle = BorderStyle.FixedSingle;
        _secSales.Controls.Add(_gridSales);
        _secSales.Controls.Add(_lblSecSales);
        _secSales.Dock = DockStyle.Top;
        _secSales.Location = new Point(0, 55);
        _secSales.Name = "_secSales";
        _secSales.Padding = new Padding(12, 8, 12, 10);
        _secSales.Size = new Size(1266, 204);
        _secSales.TabIndex = 8;
        // 
        // _gridSales
        // 
        _gridSales.ColumnCount = 4;
        _gridSales.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _gridSales.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _gridSales.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _gridSales.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _gridSales.Controls.Add(_kpiSalesToday, 0, 0);
        _gridSales.Controls.Add(_kpiSalesMonth, 1, 0);
        _gridSales.Controls.Add(_kpiTotalOrders, 2, 0);
        _gridSales.Controls.Add(_kpiBooksSold, 3, 0);
        _gridSales.Controls.Add(_kpiCash, 0, 1);
        _gridSales.Controls.Add(_kpiTransfer, 1, 1);
        _gridSales.Controls.Add(_kpiPaidOrders, 2, 1);
        _gridSales.Dock = DockStyle.Fill;
        _gridSales.Location = new Point(12, 30);
        _gridSales.Name = "_gridSales";
        _gridSales.RowCount = 2;
        _gridSales.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        _gridSales.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        _gridSales.Size = new Size(1240, 162);
        _gridSales.TabIndex = 0;
        // 
        // _kpiSalesToday
        // 
        _kpiSalesToday.BackColor = Color.White;
        _kpiSalesToday.BorderStyle = BorderStyle.FixedSingle;
        _kpiSalesToday.Controls.Add(_lblValSalesToday);
        _kpiSalesToday.Controls.Add(_lblSubSalesToday);
        _kpiSalesToday.Controls.Add(_kpiSalesToday_title);
        _kpiSalesToday.Controls.Add(_kpiSalesToday_accent);
        _kpiSalesToday.Dock = DockStyle.Fill;
        _kpiSalesToday.Location = new Point(0, 0);
        _kpiSalesToday.Margin = new Padding(0, 0, 8, 8);
        _kpiSalesToday.Name = "_kpiSalesToday";
        _kpiSalesToday.Padding = new Padding(10, 6, 10, 6);
        _kpiSalesToday.Size = new Size(302, 76);
        _kpiSalesToday.TabIndex = 0;
        // 
        // _lblValSalesToday
        // 
        _lblValSalesToday.Dock = DockStyle.Fill;
        _lblValSalesToday.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValSalesToday.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValSalesToday.Location = new Point(10, 27);
        _lblValSalesToday.Name = "_lblValSalesToday";
        _lblValSalesToday.Size = new Size(280, 26);
        _lblValSalesToday.TabIndex = 0;
        _lblValSalesToday.Text = "0 đ";
        _lblValSalesToday.TextAlign = ContentAlignment.MiddleLeft;
        _lblValSalesToday.UseMnemonic = false;
        // 
        // _lblSubSalesToday
        // 
        _lblSubSalesToday.Dock = DockStyle.Bottom;
        _lblSubSalesToday.Font = new Font("Segoe UI", 8F);
        _lblSubSalesToday.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubSalesToday.Location = new Point(10, 53);
        _lblSubSalesToday.Name = "_lblSubSalesToday";
        _lblSubSalesToday.Size = new Size(280, 15);
        _lblSubSalesToday.TabIndex = 1;
        _lblSubSalesToday.UseMnemonic = false;
        _lblSubSalesToday.Visible = false;
        // 
        // _kpiSalesToday_title
        // 
        _kpiSalesToday_title.Dock = DockStyle.Top;
        _kpiSalesToday_title.Font = new Font("Segoe UI", 8.5F);
        _kpiSalesToday_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiSalesToday_title.Location = new Point(10, 9);
        _kpiSalesToday_title.Name = "_kpiSalesToday_title";
        _kpiSalesToday_title.Size = new Size(280, 18);
        _kpiSalesToday_title.TabIndex = 2;
        _kpiSalesToday_title.Text = "Doanh thu hôm nay";
        _kpiSalesToday_title.UseMnemonic = false;
        // 
        // _kpiSalesToday_accent
        // 
        _kpiSalesToday_accent.BackColor = Color.FromArgb(34, 150, 100);
        _kpiSalesToday_accent.Dock = DockStyle.Top;
        _kpiSalesToday_accent.Location = new Point(10, 6);
        _kpiSalesToday_accent.Name = "_kpiSalesToday_accent";
        _kpiSalesToday_accent.Size = new Size(280, 3);
        _kpiSalesToday_accent.TabIndex = 3;
        // 
        // _kpiSalesMonth
        // 
        _kpiSalesMonth.BackColor = Color.White;
        _kpiSalesMonth.BorderStyle = BorderStyle.FixedSingle;
        _kpiSalesMonth.Controls.Add(_lblValSalesMonth);
        _kpiSalesMonth.Controls.Add(_lblSubSalesMonth);
        _kpiSalesMonth.Controls.Add(_kpiSalesMonth_title);
        _kpiSalesMonth.Controls.Add(_kpiSalesMonth_accent);
        _kpiSalesMonth.Dock = DockStyle.Fill;
        _kpiSalesMonth.Location = new Point(310, 0);
        _kpiSalesMonth.Margin = new Padding(0, 0, 8, 8);
        _kpiSalesMonth.Name = "_kpiSalesMonth";
        _kpiSalesMonth.Padding = new Padding(10, 6, 10, 6);
        _kpiSalesMonth.Size = new Size(302, 76);
        _kpiSalesMonth.TabIndex = 1;
        // 
        // _lblValSalesMonth
        // 
        _lblValSalesMonth.Dock = DockStyle.Fill;
        _lblValSalesMonth.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValSalesMonth.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValSalesMonth.Location = new Point(10, 27);
        _lblValSalesMonth.Name = "_lblValSalesMonth";
        _lblValSalesMonth.Size = new Size(280, 26);
        _lblValSalesMonth.TabIndex = 0;
        _lblValSalesMonth.Text = "0 đ";
        _lblValSalesMonth.TextAlign = ContentAlignment.MiddleLeft;
        _lblValSalesMonth.UseMnemonic = false;
        // 
        // _lblSubSalesMonth
        // 
        _lblSubSalesMonth.Dock = DockStyle.Bottom;
        _lblSubSalesMonth.Font = new Font("Segoe UI", 8F);
        _lblSubSalesMonth.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubSalesMonth.Location = new Point(10, 53);
        _lblSubSalesMonth.Name = "_lblSubSalesMonth";
        _lblSubSalesMonth.Size = new Size(280, 15);
        _lblSubSalesMonth.TabIndex = 1;
        _lblSubSalesMonth.Text = "Sau hoàn trả";
        _lblSubSalesMonth.UseMnemonic = false;
        // 
        // _kpiSalesMonth_title
        // 
        _kpiSalesMonth_title.Dock = DockStyle.Top;
        _kpiSalesMonth_title.Font = new Font("Segoe UI", 8.5F);
        _kpiSalesMonth_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiSalesMonth_title.Location = new Point(10, 9);
        _kpiSalesMonth_title.Name = "_kpiSalesMonth_title";
        _kpiSalesMonth_title.Size = new Size(280, 18);
        _kpiSalesMonth_title.TabIndex = 2;
        _kpiSalesMonth_title.Text = "Doanh thu kỳ lọc";
        _kpiSalesMonth_title.UseMnemonic = false;
        // 
        // _kpiSalesMonth_accent
        // 
        _kpiSalesMonth_accent.BackColor = Color.FromArgb(34, 150, 100);
        _kpiSalesMonth_accent.Dock = DockStyle.Top;
        _kpiSalesMonth_accent.Location = new Point(10, 6);
        _kpiSalesMonth_accent.Name = "_kpiSalesMonth_accent";
        _kpiSalesMonth_accent.Size = new Size(280, 3);
        _kpiSalesMonth_accent.TabIndex = 3;
        // 
        // _kpiTotalOrders
        // 
        _kpiTotalOrders.BackColor = Color.White;
        _kpiTotalOrders.BorderStyle = BorderStyle.FixedSingle;
        _kpiTotalOrders.Controls.Add(_lblValTotalOrders);
        _kpiTotalOrders.Controls.Add(_lblSubTotalOrders);
        _kpiTotalOrders.Controls.Add(_kpiTotalOrders_title);
        _kpiTotalOrders.Controls.Add(_kpiTotalOrders_accent);
        _kpiTotalOrders.Dock = DockStyle.Fill;
        _kpiTotalOrders.Location = new Point(620, 0);
        _kpiTotalOrders.Margin = new Padding(0, 0, 8, 8);
        _kpiTotalOrders.Name = "_kpiTotalOrders";
        _kpiTotalOrders.Padding = new Padding(10, 6, 10, 6);
        _kpiTotalOrders.Size = new Size(302, 76);
        _kpiTotalOrders.TabIndex = 2;
        // 
        // _lblValTotalOrders
        // 
        _lblValTotalOrders.Dock = DockStyle.Fill;
        _lblValTotalOrders.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValTotalOrders.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValTotalOrders.Location = new Point(10, 27);
        _lblValTotalOrders.Name = "_lblValTotalOrders";
        _lblValTotalOrders.Size = new Size(280, 26);
        _lblValTotalOrders.TabIndex = 0;
        _lblValTotalOrders.Text = "0";
        _lblValTotalOrders.TextAlign = ContentAlignment.MiddleLeft;
        _lblValTotalOrders.UseMnemonic = false;
        // 
        // _lblSubTotalOrders
        // 
        _lblSubTotalOrders.Dock = DockStyle.Bottom;
        _lblSubTotalOrders.Font = new Font("Segoe UI", 8F);
        _lblSubTotalOrders.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubTotalOrders.Location = new Point(10, 53);
        _lblSubTotalOrders.Name = "_lblSubTotalOrders";
        _lblSubTotalOrders.Size = new Size(280, 15);
        _lblSubTotalOrders.TabIndex = 1;
        _lblSubTotalOrders.UseMnemonic = false;
        _lblSubTotalOrders.Visible = false;
        // 
        // _kpiTotalOrders_title
        // 
        _kpiTotalOrders_title.Dock = DockStyle.Top;
        _kpiTotalOrders_title.Font = new Font("Segoe UI", 8.5F);
        _kpiTotalOrders_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiTotalOrders_title.Location = new Point(10, 9);
        _kpiTotalOrders_title.Name = "_kpiTotalOrders_title";
        _kpiTotalOrders_title.Size = new Size(280, 18);
        _kpiTotalOrders_title.TabIndex = 2;
        _kpiTotalOrders_title.Text = "Tổng số hóa đơn";
        _kpiTotalOrders_title.UseMnemonic = false;
        // 
        // _kpiTotalOrders_accent
        // 
        _kpiTotalOrders_accent.BackColor = Color.FromArgb(52, 128, 205);
        _kpiTotalOrders_accent.Dock = DockStyle.Top;
        _kpiTotalOrders_accent.Location = new Point(10, 6);
        _kpiTotalOrders_accent.Name = "_kpiTotalOrders_accent";
        _kpiTotalOrders_accent.Size = new Size(280, 3);
        _kpiTotalOrders_accent.TabIndex = 3;
        // 
        // _kpiBooksSold
        // 
        _kpiBooksSold.BackColor = Color.White;
        _kpiBooksSold.BorderStyle = BorderStyle.FixedSingle;
        _kpiBooksSold.Controls.Add(_lblValBooksSold);
        _kpiBooksSold.Controls.Add(_lblSubBooksSold);
        _kpiBooksSold.Controls.Add(_kpiBooksSold_title);
        _kpiBooksSold.Controls.Add(_kpiBooksSold_accent);
        _kpiBooksSold.Dock = DockStyle.Fill;
        _kpiBooksSold.Location = new Point(930, 0);
        _kpiBooksSold.Margin = new Padding(0, 0, 8, 8);
        _kpiBooksSold.Name = "_kpiBooksSold";
        _kpiBooksSold.Padding = new Padding(10, 6, 10, 6);
        _kpiBooksSold.Size = new Size(302, 76);
        _kpiBooksSold.TabIndex = 3;
        // 
        // _lblValBooksSold
        // 
        _lblValBooksSold.Dock = DockStyle.Fill;
        _lblValBooksSold.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValBooksSold.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValBooksSold.Location = new Point(10, 27);
        _lblValBooksSold.Name = "_lblValBooksSold";
        _lblValBooksSold.Size = new Size(280, 26);
        _lblValBooksSold.TabIndex = 0;
        _lblValBooksSold.Text = "0";
        _lblValBooksSold.TextAlign = ContentAlignment.MiddleLeft;
        _lblValBooksSold.UseMnemonic = false;
        // 
        // _lblSubBooksSold
        // 
        _lblSubBooksSold.Dock = DockStyle.Bottom;
        _lblSubBooksSold.Font = new Font("Segoe UI", 8F);
        _lblSubBooksSold.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubBooksSold.Location = new Point(10, 53);
        _lblSubBooksSold.Name = "_lblSubBooksSold";
        _lblSubBooksSold.Size = new Size(280, 15);
        _lblSubBooksSold.TabIndex = 1;
        _lblSubBooksSold.UseMnemonic = false;
        _lblSubBooksSold.Visible = false;
        // 
        // _kpiBooksSold_title
        // 
        _kpiBooksSold_title.Dock = DockStyle.Top;
        _kpiBooksSold_title.Font = new Font("Segoe UI", 8.5F);
        _kpiBooksSold_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiBooksSold_title.Location = new Point(10, 9);
        _kpiBooksSold_title.Name = "_kpiBooksSold_title";
        _kpiBooksSold_title.Size = new Size(280, 18);
        _kpiBooksSold_title.TabIndex = 2;
        _kpiBooksSold_title.Text = "Số lượng sách bán ra";
        _kpiBooksSold_title.UseMnemonic = false;
        // 
        // _kpiBooksSold_accent
        // 
        _kpiBooksSold_accent.BackColor = Color.FromArgb(52, 128, 205);
        _kpiBooksSold_accent.Dock = DockStyle.Top;
        _kpiBooksSold_accent.Location = new Point(10, 6);
        _kpiBooksSold_accent.Name = "_kpiBooksSold_accent";
        _kpiBooksSold_accent.Size = new Size(280, 3);
        _kpiBooksSold_accent.TabIndex = 3;
        // 
        // _kpiCash
        // 
        _kpiCash.BackColor = Color.White;
        _kpiCash.BorderStyle = BorderStyle.FixedSingle;
        _kpiCash.Controls.Add(_lblValCash);
        _kpiCash.Controls.Add(_lblSubCash);
        _kpiCash.Controls.Add(_kpiCash_title);
        _kpiCash.Controls.Add(_kpiCash_accent);
        _kpiCash.Dock = DockStyle.Fill;
        _kpiCash.Location = new Point(0, 84);
        _kpiCash.Margin = new Padding(0, 0, 8, 8);
        _kpiCash.Name = "_kpiCash";
        _kpiCash.Padding = new Padding(10, 6, 10, 6);
        _kpiCash.Size = new Size(302, 70);
        _kpiCash.TabIndex = 4;
        // 
        // _lblValCash
        // 
        _lblValCash.Dock = DockStyle.Fill;
        _lblValCash.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValCash.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValCash.Location = new Point(10, 27);
        _lblValCash.Name = "_lblValCash";
        _lblValCash.Size = new Size(280, 20);
        _lblValCash.TabIndex = 0;
        _lblValCash.Text = "0 đ";
        _lblValCash.TextAlign = ContentAlignment.MiddleLeft;
        _lblValCash.UseMnemonic = false;
        // 
        // _lblSubCash
        // 
        _lblSubCash.Dock = DockStyle.Bottom;
        _lblSubCash.Font = new Font("Segoe UI", 8F);
        _lblSubCash.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubCash.Location = new Point(10, 47);
        _lblSubCash.Name = "_lblSubCash";
        _lblSubCash.Size = new Size(280, 15);
        _lblSubCash.TabIndex = 1;
        _lblSubCash.UseMnemonic = false;
        _lblSubCash.Visible = false;
        // 
        // _kpiCash_title
        // 
        _kpiCash_title.Dock = DockStyle.Top;
        _kpiCash_title.Font = new Font("Segoe UI", 8.5F);
        _kpiCash_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiCash_title.Location = new Point(10, 9);
        _kpiCash_title.Name = "_kpiCash_title";
        _kpiCash_title.Size = new Size(280, 18);
        _kpiCash_title.TabIndex = 2;
        _kpiCash_title.Text = "Tiền mặt thu được";
        _kpiCash_title.UseMnemonic = false;
        // 
        // _kpiCash_accent
        // 
        _kpiCash_accent.BackColor = Color.FromArgb(34, 150, 100);
        _kpiCash_accent.Dock = DockStyle.Top;
        _kpiCash_accent.Location = new Point(10, 6);
        _kpiCash_accent.Name = "_kpiCash_accent";
        _kpiCash_accent.Size = new Size(280, 3);
        _kpiCash_accent.TabIndex = 3;
        // 
        // _kpiTransfer
        // 
        _kpiTransfer.BackColor = Color.White;
        _kpiTransfer.BorderStyle = BorderStyle.FixedSingle;
        _kpiTransfer.Controls.Add(_lblValTransfer);
        _kpiTransfer.Controls.Add(_lblSubTransfer);
        _kpiTransfer.Controls.Add(_kpiTransfer_title);
        _kpiTransfer.Controls.Add(_kpiTransfer_accent);
        _kpiTransfer.Dock = DockStyle.Fill;
        _kpiTransfer.Location = new Point(310, 84);
        _kpiTransfer.Margin = new Padding(0, 0, 8, 8);
        _kpiTransfer.Name = "_kpiTransfer";
        _kpiTransfer.Padding = new Padding(10, 6, 10, 6);
        _kpiTransfer.Size = new Size(302, 70);
        _kpiTransfer.TabIndex = 5;
        // 
        // _lblValTransfer
        // 
        _lblValTransfer.Dock = DockStyle.Fill;
        _lblValTransfer.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValTransfer.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValTransfer.Location = new Point(10, 27);
        _lblValTransfer.Name = "_lblValTransfer";
        _lblValTransfer.Size = new Size(280, 20);
        _lblValTransfer.TabIndex = 0;
        _lblValTransfer.Text = "0 đ";
        _lblValTransfer.TextAlign = ContentAlignment.MiddleLeft;
        _lblValTransfer.UseMnemonic = false;
        // 
        // _lblSubTransfer
        // 
        _lblSubTransfer.Dock = DockStyle.Bottom;
        _lblSubTransfer.Font = new Font("Segoe UI", 8F);
        _lblSubTransfer.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubTransfer.Location = new Point(10, 47);
        _lblSubTransfer.Name = "_lblSubTransfer";
        _lblSubTransfer.Size = new Size(280, 15);
        _lblSubTransfer.TabIndex = 1;
        _lblSubTransfer.Text = "Quét mã QR";
        _lblSubTransfer.UseMnemonic = false;
        // 
        // _kpiTransfer_title
        // 
        _kpiTransfer_title.Dock = DockStyle.Top;
        _kpiTransfer_title.Font = new Font("Segoe UI", 8.5F);
        _kpiTransfer_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiTransfer_title.Location = new Point(10, 9);
        _kpiTransfer_title.Name = "_kpiTransfer_title";
        _kpiTransfer_title.Size = new Size(280, 18);
        _kpiTransfer_title.TabIndex = 2;
        _kpiTransfer_title.Text = "Tiền chuyển khoản";
        _kpiTransfer_title.UseMnemonic = false;
        // 
        // _kpiTransfer_accent
        // 
        _kpiTransfer_accent.BackColor = Color.FromArgb(52, 128, 205);
        _kpiTransfer_accent.Dock = DockStyle.Top;
        _kpiTransfer_accent.Location = new Point(10, 6);
        _kpiTransfer_accent.Name = "_kpiTransfer_accent";
        _kpiTransfer_accent.Size = new Size(280, 3);
        _kpiTransfer_accent.TabIndex = 3;
        // 
        // _kpiPaidOrders
        // 
        _kpiPaidOrders.BackColor = Color.White;
        _kpiPaidOrders.BorderStyle = BorderStyle.FixedSingle;
        _kpiPaidOrders.Controls.Add(_lblValPaidOrders);
        _kpiPaidOrders.Controls.Add(_lblSubPaidOrders);
        _kpiPaidOrders.Controls.Add(_kpiPaidOrders_title);
        _kpiPaidOrders.Controls.Add(_kpiPaidOrders_accent);
        _kpiPaidOrders.Dock = DockStyle.Fill;
        _kpiPaidOrders.Location = new Point(620, 84);
        _kpiPaidOrders.Margin = new Padding(0, 0, 8, 8);
        _kpiPaidOrders.Name = "_kpiPaidOrders";
        _kpiPaidOrders.Padding = new Padding(10, 6, 10, 6);
        _kpiPaidOrders.Size = new Size(302, 70);
        _kpiPaidOrders.TabIndex = 6;
        // 
        // _lblValPaidOrders
        // 
        _lblValPaidOrders.Dock = DockStyle.Fill;
        _lblValPaidOrders.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValPaidOrders.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValPaidOrders.Location = new Point(10, 27);
        _lblValPaidOrders.Name = "_lblValPaidOrders";
        _lblValPaidOrders.Size = new Size(280, 20);
        _lblValPaidOrders.TabIndex = 0;
        _lblValPaidOrders.Text = "0";
        _lblValPaidOrders.TextAlign = ContentAlignment.MiddleLeft;
        _lblValPaidOrders.UseMnemonic = false;
        // 
        // _lblSubPaidOrders
        // 
        _lblSubPaidOrders.Dock = DockStyle.Bottom;
        _lblSubPaidOrders.Font = new Font("Segoe UI", 8F);
        _lblSubPaidOrders.ForeColor = Color.FromArgb(145, 128, 140);
        _lblSubPaidOrders.Location = new Point(10, 47);
        _lblSubPaidOrders.Name = "_lblSubPaidOrders";
        _lblSubPaidOrders.Size = new Size(280, 15);
        _lblSubPaidOrders.TabIndex = 1;
        _lblSubPaidOrders.UseMnemonic = false;
        _lblSubPaidOrders.Visible = false;
        // 
        // _kpiPaidOrders_title
        // 
        _kpiPaidOrders_title.Dock = DockStyle.Top;
        _kpiPaidOrders_title.Font = new Font("Segoe UI", 8.5F);
        _kpiPaidOrders_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiPaidOrders_title.Location = new Point(10, 9);
        _kpiPaidOrders_title.Name = "_kpiPaidOrders_title";
        _kpiPaidOrders_title.Size = new Size(280, 18);
        _kpiPaidOrders_title.TabIndex = 2;
        _kpiPaidOrders_title.Text = "Đơn đã thanh toán";
        _kpiPaidOrders_title.UseMnemonic = false;
        // 
        // _kpiPaidOrders_accent
        // 
        _kpiPaidOrders_accent.BackColor = Color.FromArgb(52, 128, 205);
        _kpiPaidOrders_accent.Dock = DockStyle.Top;
        _kpiPaidOrders_accent.Location = new Point(10, 6);
        _kpiPaidOrders_accent.Name = "_kpiPaidOrders_accent";
        _kpiPaidOrders_accent.Size = new Size(280, 3);
        _kpiPaidOrders_accent.TabIndex = 3;
        // 
        // _lblSecSales
        // 
        _lblSecSales.Dock = DockStyle.Top;
        _lblSecSales.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblSecSales.ForeColor = Color.FromArgb(73, 59, 70);
        _lblSecSales.Location = new Point(12, 8);
        _lblSecSales.Name = "_lblSecSales";
        _lblSecSales.Size = new Size(1240, 22);
        _lblSecSales.TabIndex = 1;
        _lblSecSales.Text = "Hoạt động bán hàng";
        _lblSecSales.UseMnemonic = false;
        // 
        // _spacer1
        // 
        _spacer1.Dock = DockStyle.Top;
        _spacer1.Location = new Point(0, 47);
        _spacer1.Name = "_spacer1";
        _spacer1.Size = new Size(1266, 8);
        _spacer1.TabIndex = 9;
        // 
        // _filterBar
        // 
        _filterBar.AutoSize = true;
        _filterBar.BackColor = Color.White;
        _filterBar.BorderStyle = BorderStyle.FixedSingle;
        _filterBar.Controls.Add(_filterFlow);
        _filterBar.Dock = DockStyle.Top;
        _filterBar.Location = new Point(0, 0);
        _filterBar.MinimumSize = new Size(0, 44);
        _filterBar.Name = "_filterBar";
        _filterBar.Padding = new Padding(12, 6, 12, 6);
        _filterBar.Size = new Size(1266, 47);
        _filterBar.TabIndex = 0;
        // 
        // _filterFlow
        // 
        _filterFlow.AutoSize = true;
        _filterFlow.Controls.Add(_lblPreset);
        _filterFlow.Controls.Add(_cboPreset);
        _filterFlow.Controls.Add(_lblFrom);
        _filterFlow.Controls.Add(_dtpFrom);
        _filterFlow.Controls.Add(_lblTo);
        _filterFlow.Controls.Add(_dtpTo);
        _filterFlow.Controls.Add(_btnApply);
        _filterFlow.Dock = DockStyle.Fill;
        _filterFlow.Location = new Point(12, 6);
        _filterFlow.Name = "_filterFlow";
        _filterFlow.Size = new Size(1240, 33);
        _filterFlow.TabIndex = 0;
        // 
        // _lblPreset
        // 
        _lblPreset.AutoSize = true;
        _lblPreset.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblPreset.ForeColor = Color.FromArgb(73, 59, 70);
        _lblPreset.Location = new Point(3, 0);
        _lblPreset.Name = "_lblPreset";
        _lblPreset.Padding = new Padding(0, 6, 4, 0);
        _lblPreset.Size = new Size(104, 27);
        _lblPreset.TabIndex = 0;
        _lblPreset.Text = "Kỳ theo dõi:";
        // 
        // _cboPreset
        // 
        _cboPreset.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboPreset.Font = new Font("Segoe UI", 9.5F);
        _cboPreset.FormattingEnabled = true;
        _cboPreset.Items.AddRange(new object[] { "Hôm nay", "7 ngày gần nhất", "Tháng này", "Tháng trước", "Năm nay", "Khoảng thời gian tùy chỉnh" });
        _cboPreset.Location = new Point(110, 2);
        _cboPreset.Margin = new Padding(0, 2, 10, 2);
        _cboPreset.Name = "_cboPreset";
        _cboPreset.Size = new Size(165, 28);
        _cboPreset.TabIndex = 1;
        _cboPreset.SelectedIndexChanged += _cboPreset_SelectedIndexChanged;
        // 
        // _lblFrom
        // 
        _lblFrom.AutoSize = true;
        _lblFrom.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblFrom.ForeColor = Color.FromArgb(73, 59, 70);
        _lblFrom.Location = new Point(288, 0);
        _lblFrom.Name = "_lblFrom";
        _lblFrom.Padding = new Padding(0, 6, 4, 0);
        _lblFrom.Size = new Size(80, 27);
        _lblFrom.TabIndex = 2;
        _lblFrom.Text = "Từ ngày:";
        // 
        // _dtpFrom
        // 
        _dtpFrom.Font = new Font("Segoe UI", 9.5F);
        _dtpFrom.Format = DateTimePickerFormat.Short;
        _dtpFrom.Location = new Point(371, 2);
        _dtpFrom.Margin = new Padding(0, 2, 10, 2);
        _dtpFrom.Name = "_dtpFrom";
        _dtpFrom.Size = new Size(104, 28);
        _dtpFrom.TabIndex = 3;
        // 
        // _lblTo
        // 
        _lblTo.AutoSize = true;
        _lblTo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblTo.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTo.Location = new Point(488, 0);
        _lblTo.Name = "_lblTo";
        _lblTo.Padding = new Padding(0, 6, 4, 0);
        _lblTo.Size = new Size(91, 27);
        _lblTo.TabIndex = 4;
        _lblTo.Text = "Đến ngày:";
        // 
        // _dtpTo
        // 
        _dtpTo.Font = new Font("Segoe UI", 9.5F);
        _dtpTo.Format = DateTimePickerFormat.Short;
        _dtpTo.Location = new Point(582, 2);
        _dtpTo.Margin = new Padding(0, 2, 12, 2);
        _dtpTo.Name = "_dtpTo";
        _dtpTo.Size = new Size(104, 28);
        _dtpTo.TabIndex = 5;
        // 
        // _btnApply
        // 
        _btnApply.BackColor = Color.FromArgb(239, 190, 208);
        _btnApply.Cursor = Cursors.Hand;
        _btnApply.FlatAppearance.BorderSize = 0;
        _btnApply.FlatStyle = FlatStyle.Flat;
        _btnApply.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnApply.ForeColor = Color.White;
        _btnApply.Location = new Point(698, 1);
        _btnApply.Margin = new Padding(0, 1, 0, 1);
        _btnApply.Name = "_btnApply";
        _btnApply.Size = new Size(116, 29);
        _btnApply.TabIndex = 6;
        _btnApply.Text = "Xem tổng hợp";
        _btnApply.UseVisualStyleBackColor = false;
        _btnApply.Click += _btnApply_Click;
        // 
        // ManagerDashboardView
        // 
        AutoScroll = true;
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_stackPanel);
        Name = "ManagerDashboardView";
        Size = new Size(1280, 1080);
        _stackPanel.ResumeLayout(false);
        _stackPanel.PerformLayout();
        _chartsPanel.ResumeLayout(false);
        _secHr.ResumeLayout(false);
        _gridHr.ResumeLayout(false);
        _kpiStaffTotal.ResumeLayout(false);
        _kpiAccActive.ResumeLayout(false);
        _kpiSalesAcc.ResumeLayout(false);
        _kpiKhoAcc.ResumeLayout(false);
        _kpiKtAcc.ResumeLayout(false);
        _secAcc.ResumeLayout(false);
        _gridAcc.ResumeLayout(false);
        _kpiReceipts.ResumeLayout(false);
        _kpiPayments.ResumeLayout(false);
        _kpiAp.ResumeLayout(false);
        _kpiAr.ResumeLayout(false);
        _kpiOpExp.ResumeLayout(false);
        _kpiProfit.ResumeLayout(false);
        _secKho.ResumeLayout(false);
        _gridKho.ResumeLayout(false);
        _kpiTitles.ResumeLayout(false);
        _kpiStockQty.ResumeLayout(false);
        _kpiLowStock.ResumeLayout(false);
        _kpiOutStock.ResumeLayout(false);
        _kpiStockValue.ResumeLayout(false);
        _kpiImports.ResumeLayout(false);
        _kpiExports.ResumeLayout(false);
        _kpiAudits.ResumeLayout(false);
        _secSales.ResumeLayout(false);
        _gridSales.ResumeLayout(false);
        _kpiSalesToday.ResumeLayout(false);
        _kpiSalesMonth.ResumeLayout(false);
        _kpiTotalOrders.ResumeLayout(false);
        _kpiBooksSold.ResumeLayout(false);
        _kpiCash.ResumeLayout(false);
        _kpiTransfer.ResumeLayout(false);
        _kpiPaidOrders.ResumeLayout(false);
        _filterBar.ResumeLayout(false);
        _filterBar.PerformLayout();
        _filterFlow.ResumeLayout(false);
        _filterFlow.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
    private Label _kpiStaffTotal_title;
    private Panel _kpiStaffTotal_accent;
    private Label _kpiAccActive_title;
    private Panel _kpiAccActive_accent;
    private Label _kpiSalesAcc_title;
    private Panel _kpiSalesAcc_accent;
    private Label _kpiKhoAcc_title;
    private Panel _kpiKhoAcc_accent;
    private Label _kpiKtAcc_title;
    private Panel _kpiKtAcc_accent;
    private Label _kpiReceipts_title;
    private Panel _kpiReceipts_accent;
    private Label _kpiPayments_title;
    private Panel _kpiPayments_accent;
    private Label _kpiAp_title;
    private Panel _kpiAp_accent;
    private Label _kpiAr_title;
    private Panel _kpiAr_accent;
    private Label _kpiOpExp_title;
    private Panel _kpiOpExp_accent;
    private Label _kpiProfit_title;
    private Panel _kpiProfit_accent;
    private Label _kpiTitles_title;
    private Panel _kpiTitles_accent;
    private Label _kpiStockQty_title;
    private Panel _kpiStockQty_accent;
    private Label _kpiLowStock_title;
    private Panel _kpiLowStock_accent;
    private Label _kpiOutStock_title;
    private Panel _kpiOutStock_accent;
    private Label _kpiStockValue_title;
    private Panel _kpiStockValue_accent;
    private Label _kpiImports_title;
    private Panel _kpiImports_accent;
    private Label _kpiExports_title;
    private Panel _kpiExports_accent;
    private Label _kpiAudits_title;
    private Panel _kpiAudits_accent;
    private Label _kpiSalesToday_title;
    private Panel _kpiSalesToday_accent;
    private Label _kpiSalesMonth_title;
    private Panel _kpiSalesMonth_accent;
    private Label _kpiTotalOrders_title;
    private Panel _kpiTotalOrders_accent;
    private Label _kpiBooksSold_title;
    private Panel _kpiBooksSold_accent;
    private Label _kpiCash_title;
    private Panel _kpiCash_accent;
    private Label _kpiTransfer_title;
    private Panel _kpiTransfer_accent;
    private Label _kpiPaidOrders_title;
    private Panel _kpiPaidOrders_accent;
}

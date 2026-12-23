#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class WarehouseDashboardView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.TableLayoutPanel _kpiRow = null!;
    private System.Windows.Forms.Panel _kpiTitles = null!;
    private System.Windows.Forms.Label _lblValTitles = null!;
    private System.Windows.Forms.Panel _kpiCopies = null!;
    private System.Windows.Forms.Label _lblValCopies = null!;
    private System.Windows.Forms.Panel _kpiLow = null!;
    private System.Windows.Forms.Label _lblValLow = null!;
    private System.Windows.Forms.Panel _kpiOut = null!;
    private System.Windows.Forms.Label _lblValOut = null!;
    private System.Windows.Forms.Panel _kpiImpToday = null!;
    private System.Windows.Forms.Label _lblValImpToday = null!;
    private System.Windows.Forms.Panel _kpiExpToday = null!;
    private System.Windows.Forms.Label _lblValExpToday = null!;
    private System.Windows.Forms.Panel _kpiStockVal = null!;
    private System.Windows.Forms.Label _lblValStockVal = null!;
    private System.Windows.Forms.Panel _spacerTop = null!;
    private System.Windows.Forms.Panel _actionBar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.Button _btnImport = null!;
    private System.Windows.Forms.Button _btnExport = null!;
    private System.Windows.Forms.Button _btnAudit = null!;
    private System.Windows.Forms.Button _btnRefresh = null!;
    private System.Windows.Forms.Panel _spacerMid = null!;
    private System.Windows.Forms.SplitContainer _bodySplit = null!;
    private System.Windows.Forms.Panel _chartMovement = null!;
    private System.Windows.Forms.Panel _alertCard = null!;
    private System.Windows.Forms.Label _lblHeader = null!;
    private System.Windows.Forms.DataGridView _gridLowStock = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        _kpiRow = new TableLayoutPanel();
        _kpiTitles = new Panel();
        _lblValTitles = new Label();
        _kpiTitles_sub = new Label();
        _kpiTitles_title = new Label();
        _kpiCopies = new Panel();
        _lblValCopies = new Label();
        _kpiCopies_sub = new Label();
        _kpiCopies_title = new Label();
        _kpiLow = new Panel();
        _lblValLow = new Label();
        _kpiLow_sub = new Label();
        _kpiLow_title = new Label();
        _kpiOut = new Panel();
        _lblValOut = new Label();
        _kpiOut_sub = new Label();
        _kpiOut_title = new Label();
        _kpiImpToday = new Panel();
        _lblValImpToday = new Label();
        _kpiImpToday_sub = new Label();
        _kpiImpToday_title = new Label();
        _kpiExpToday = new Panel();
        _lblValExpToday = new Label();
        _kpiExpToday_sub = new Label();
        _kpiExpToday_title = new Label();
        _kpiStockVal = new Panel();
        _lblValStockVal = new Label();
        _kpiStockVal_sub = new Label();
        _kpiStockVal_title = new Label();
        _spacerTop = new Panel();
        _actionBar = new Panel();
        _flow = new FlowLayoutPanel();
        _btnImport = new Button();
        _btnExport = new Button();
        _btnAudit = new Button();
        _btnRefresh = new Button();
        _spacerMid = new Panel();
        _bodySplit = new SplitContainer();
        _chartMovement = new Panel();
        _alertCard = new Panel();
        _gridLowStock = new DataGridView();
        _lblHeader = new Label();
        _kpiRow.SuspendLayout();
        _kpiTitles.SuspendLayout();
        _kpiCopies.SuspendLayout();
        _kpiLow.SuspendLayout();
        _kpiOut.SuspendLayout();
        _kpiImpToday.SuspendLayout();
        _kpiExpToday.SuspendLayout();
        _kpiStockVal.SuspendLayout();
        _actionBar.SuspendLayout();
        _flow.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_bodySplit).BeginInit();
        _bodySplit.Panel1.SuspendLayout();
        _bodySplit.Panel2.SuspendLayout();
        _bodySplit.SuspendLayout();
        _alertCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_gridLowStock).BeginInit();
        SuspendLayout();
        // 
        // _kpiRow
        // 
        _kpiRow.ColumnCount = 7;
        _kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
        _kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
        _kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
        _kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
        _kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
        _kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
        _kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
        _kpiRow.Controls.Add(_kpiTitles, 0, 0);
        _kpiRow.Controls.Add(_kpiCopies, 1, 0);
        _kpiRow.Controls.Add(_kpiLow, 2, 0);
        _kpiRow.Controls.Add(_kpiOut, 3, 0);
        _kpiRow.Controls.Add(_kpiImpToday, 4, 0);
        _kpiRow.Controls.Add(_kpiExpToday, 5, 0);
        _kpiRow.Controls.Add(_kpiStockVal, 6, 0);
        _kpiRow.Dock = DockStyle.Top;
        _kpiRow.Location = new Point(0, 0);
        _kpiRow.Name = "_kpiRow";
        _kpiRow.RowCount = 1;
        _kpiRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _kpiRow.Size = new Size(1100, 115);
        _kpiRow.TabIndex = 0;
        // 
        // _kpiTitles
        // 
        _kpiTitles.BackColor = Color.White;
        _kpiTitles.BorderStyle = BorderStyle.FixedSingle;
        _kpiTitles.Controls.Add(_lblValTitles);
        _kpiTitles.Controls.Add(_kpiTitles_sub);
        _kpiTitles.Controls.Add(_kpiTitles_title);
        _kpiTitles.Dock = DockStyle.Fill;
        _kpiTitles.Location = new Point(0, 0);
        _kpiTitles.Margin = new Padding(0, 0, 8, 0);
        _kpiTitles.Name = "_kpiTitles";
        _kpiTitles.Padding = new Padding(10, 6, 10, 6);
        _kpiTitles.Size = new Size(149, 115);
        _kpiTitles.TabIndex = 0;
        // 
        // _lblValTitles
        // 
        _lblValTitles.Dock = DockStyle.Fill;
        _lblValTitles.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValTitles.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValTitles.Location = new Point(10, 26);
        _lblValTitles.Name = "_lblValTitles";
        _lblValTitles.Size = new Size(127, 65);
        _lblValTitles.TabIndex = 0;
        _lblValTitles.Text = "0";
        _lblValTitles.TextAlign = ContentAlignment.MiddleLeft;
        _lblValTitles.UseMnemonic = false;
        // 
        // _kpiTitles_sub
        // 
        _kpiTitles_sub.Dock = DockStyle.Bottom;
        _kpiTitles_sub.Font = new Font("Segoe UI", 8F);
        _kpiTitles_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiTitles_sub.Location = new Point(10, 91);
        _kpiTitles_sub.Name = "_kpiTitles_sub";
        _kpiTitles_sub.Size = new Size(127, 16);
        _kpiTitles_sub.TabIndex = 1;
        _kpiTitles_sub.Text = "Đầu sách trong kho";
        _kpiTitles_sub.UseMnemonic = false;
        // 
        // _kpiTitles_title
        // 
        _kpiTitles_title.Dock = DockStyle.Top;
        _kpiTitles_title.Font = new Font("Segoe UI", 8.5F);
        _kpiTitles_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiTitles_title.Location = new Point(10, 6);
        _kpiTitles_title.Name = "_kpiTitles_title";
        _kpiTitles_title.Size = new Size(127, 20);
        _kpiTitles_title.TabIndex = 2;
        _kpiTitles_title.Text = "Tổng số đầu sách";
        _kpiTitles_title.UseMnemonic = false;
        // 
        // _kpiCopies
        // 
        _kpiCopies.BackColor = Color.White;
        _kpiCopies.BorderStyle = BorderStyle.FixedSingle;
        _kpiCopies.Controls.Add(_lblValCopies);
        _kpiCopies.Controls.Add(_kpiCopies_sub);
        _kpiCopies.Controls.Add(_kpiCopies_title);
        _kpiCopies.Dock = DockStyle.Fill;
        _kpiCopies.Location = new Point(157, 0);
        _kpiCopies.Margin = new Padding(0, 0, 8, 0);
        _kpiCopies.Name = "_kpiCopies";
        _kpiCopies.Padding = new Padding(10, 6, 10, 6);
        _kpiCopies.Size = new Size(149, 115);
        _kpiCopies.TabIndex = 1;
        // 
        // _lblValCopies
        // 
        _lblValCopies.Dock = DockStyle.Fill;
        _lblValCopies.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValCopies.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValCopies.Location = new Point(10, 26);
        _lblValCopies.Name = "_lblValCopies";
        _lblValCopies.Size = new Size(127, 65);
        _lblValCopies.TabIndex = 0;
        _lblValCopies.Text = "0";
        _lblValCopies.TextAlign = ContentAlignment.MiddleLeft;
        _lblValCopies.UseMnemonic = false;
        // 
        // _kpiCopies_sub
        // 
        _kpiCopies_sub.Dock = DockStyle.Bottom;
        _kpiCopies_sub.Font = new Font("Segoe UI", 8F);
        _kpiCopies_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiCopies_sub.Location = new Point(10, 91);
        _kpiCopies_sub.Name = "_kpiCopies_sub";
        _kpiCopies_sub.Size = new Size(127, 16);
        _kpiCopies_sub.TabIndex = 1;
        _kpiCopies_sub.Text = "Sẵn sàng bán";
        _kpiCopies_sub.UseMnemonic = false;
        // 
        // _kpiCopies_title
        // 
        _kpiCopies_title.Dock = DockStyle.Top;
        _kpiCopies_title.Font = new Font("Segoe UI", 8.5F);
        _kpiCopies_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiCopies_title.Location = new Point(10, 6);
        _kpiCopies_title.Name = "_kpiCopies_title";
        _kpiCopies_title.Size = new Size(127, 20);
        _kpiCopies_title.TabIndex = 2;
        _kpiCopies_title.Text = "Tổng số lượng tồn";
        _kpiCopies_title.UseMnemonic = false;
        // 
        // _kpiLow
        // 
        _kpiLow.BackColor = Color.White;
        _kpiLow.BorderStyle = BorderStyle.FixedSingle;
        _kpiLow.Controls.Add(_lblValLow);
        _kpiLow.Controls.Add(_kpiLow_sub);
        _kpiLow.Controls.Add(_kpiLow_title);
        _kpiLow.Dock = DockStyle.Fill;
        _kpiLow.Location = new Point(314, 0);
        _kpiLow.Margin = new Padding(0, 0, 8, 0);
        _kpiLow.Name = "_kpiLow";
        _kpiLow.Padding = new Padding(10, 6, 10, 6);
        _kpiLow.Size = new Size(149, 115);
        _kpiLow.TabIndex = 2;
        // 
        // _lblValLow
        // 
        _lblValLow.Dock = DockStyle.Fill;
        _lblValLow.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValLow.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValLow.Location = new Point(10, 26);
        _lblValLow.Name = "_lblValLow";
        _lblValLow.Size = new Size(127, 65);
        _lblValLow.TabIndex = 0;
        _lblValLow.Text = "0";
        _lblValLow.TextAlign = ContentAlignment.MiddleLeft;
        _lblValLow.UseMnemonic = false;
        // 
        // _kpiLow_sub
        // 
        _kpiLow_sub.Dock = DockStyle.Bottom;
        _kpiLow_sub.Font = new Font("Segoe UI", 8F);
        _kpiLow_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiLow_sub.Location = new Point(10, 91);
        _kpiLow_sub.Name = "_kpiLow_sub";
        _kpiLow_sub.Size = new Size(127, 16);
        _kpiLow_sub.TabIndex = 1;
        _kpiLow_sub.Text = "Tồn 1 - 5 cuốn";
        _kpiLow_sub.UseMnemonic = false;
        // 
        // _kpiLow_title
        // 
        _kpiLow_title.Dock = DockStyle.Top;
        _kpiLow_title.Font = new Font("Segoe UI", 8.5F);
        _kpiLow_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiLow_title.Location = new Point(10, 6);
        _kpiLow_title.Name = "_kpiLow_title";
        _kpiLow_title.Size = new Size(127, 20);
        _kpiLow_title.TabIndex = 2;
        _kpiLow_title.Text = "Sách sắp hết";
        _kpiLow_title.UseMnemonic = false;
        // 
        // _kpiOut
        // 
        _kpiOut.BackColor = Color.White;
        _kpiOut.BorderStyle = BorderStyle.FixedSingle;
        _kpiOut.Controls.Add(_lblValOut);
        _kpiOut.Controls.Add(_kpiOut_sub);
        _kpiOut.Controls.Add(_kpiOut_title);
        _kpiOut.Dock = DockStyle.Fill;
        _kpiOut.Location = new Point(471, 0);
        _kpiOut.Margin = new Padding(0, 0, 8, 0);
        _kpiOut.Name = "_kpiOut";
        _kpiOut.Padding = new Padding(10, 6, 10, 6);
        _kpiOut.Size = new Size(149, 115);
        _kpiOut.TabIndex = 3;
        // 
        // _lblValOut
        // 
        _lblValOut.Dock = DockStyle.Fill;
        _lblValOut.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValOut.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValOut.Location = new Point(10, 26);
        _lblValOut.Name = "_lblValOut";
        _lblValOut.Size = new Size(127, 65);
        _lblValOut.TabIndex = 0;
        _lblValOut.Text = "0";
        _lblValOut.TextAlign = ContentAlignment.MiddleLeft;
        _lblValOut.UseMnemonic = false;
        // 
        // _kpiOut_sub
        // 
        _kpiOut_sub.Dock = DockStyle.Bottom;
        _kpiOut_sub.Font = new Font("Segoe UI", 8F);
        _kpiOut_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiOut_sub.Location = new Point(10, 91);
        _kpiOut_sub.Name = "_kpiOut_sub";
        _kpiOut_sub.Size = new Size(127, 16);
        _kpiOut_sub.TabIndex = 1;
        _kpiOut_sub.Text = "Tồn = 0";
        _kpiOut_sub.UseMnemonic = false;
        // 
        // _kpiOut_title
        // 
        _kpiOut_title.Dock = DockStyle.Top;
        _kpiOut_title.Font = new Font("Segoe UI", 8.5F);
        _kpiOut_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiOut_title.Location = new Point(10, 6);
        _kpiOut_title.Name = "_kpiOut_title";
        _kpiOut_title.Size = new Size(127, 20);
        _kpiOut_title.TabIndex = 2;
        _kpiOut_title.Text = "Sách hết hàng";
        _kpiOut_title.UseMnemonic = false;
        // 
        // _kpiImpToday
        // 
        _kpiImpToday.BackColor = Color.White;
        _kpiImpToday.BorderStyle = BorderStyle.FixedSingle;
        _kpiImpToday.Controls.Add(_lblValImpToday);
        _kpiImpToday.Controls.Add(_kpiImpToday_sub);
        _kpiImpToday.Controls.Add(_kpiImpToday_title);
        _kpiImpToday.Dock = DockStyle.Fill;
        _kpiImpToday.Location = new Point(628, 0);
        _kpiImpToday.Margin = new Padding(0, 0, 8, 0);
        _kpiImpToday.Name = "_kpiImpToday";
        _kpiImpToday.Padding = new Padding(10, 6, 10, 6);
        _kpiImpToday.Size = new Size(149, 115);
        _kpiImpToday.TabIndex = 4;
        // 
        // _lblValImpToday
        // 
        _lblValImpToday.Dock = DockStyle.Fill;
        _lblValImpToday.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValImpToday.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValImpToday.Location = new Point(10, 26);
        _lblValImpToday.Name = "_lblValImpToday";
        _lblValImpToday.Size = new Size(127, 65);
        _lblValImpToday.TabIndex = 0;
        _lblValImpToday.Text = "0";
        _lblValImpToday.TextAlign = ContentAlignment.MiddleLeft;
        _lblValImpToday.UseMnemonic = false;
        // 
        // _kpiImpToday_sub
        // 
        _kpiImpToday_sub.Dock = DockStyle.Bottom;
        _kpiImpToday_sub.Font = new Font("Segoe UI", 8F);
        _kpiImpToday_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiImpToday_sub.Location = new Point(10, 91);
        _kpiImpToday_sub.Name = "_kpiImpToday_sub";
        _kpiImpToday_sub.Size = new Size(127, 16);
        _kpiImpToday_sub.TabIndex = 1;
        _kpiImpToday_sub.Text = "Trong ngày";
        _kpiImpToday_sub.UseMnemonic = false;
        // 
        // _kpiImpToday_title
        // 
        _kpiImpToday_title.Dock = DockStyle.Top;
        _kpiImpToday_title.Font = new Font("Segoe UI", 8.5F);
        _kpiImpToday_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiImpToday_title.Location = new Point(10, 6);
        _kpiImpToday_title.Name = "_kpiImpToday_title";
        _kpiImpToday_title.Size = new Size(127, 20);
        _kpiImpToday_title.TabIndex = 2;
        _kpiImpToday_title.Text = "Phiếu nhập hôm nay";
        _kpiImpToday_title.UseMnemonic = false;
        // 
        // _kpiExpToday
        // 
        _kpiExpToday.BackColor = Color.White;
        _kpiExpToday.BorderStyle = BorderStyle.FixedSingle;
        _kpiExpToday.Controls.Add(_lblValExpToday);
        _kpiExpToday.Controls.Add(_kpiExpToday_sub);
        _kpiExpToday.Controls.Add(_kpiExpToday_title);
        _kpiExpToday.Dock = DockStyle.Fill;
        _kpiExpToday.Location = new Point(785, 0);
        _kpiExpToday.Margin = new Padding(0, 0, 8, 0);
        _kpiExpToday.Name = "_kpiExpToday";
        _kpiExpToday.Padding = new Padding(10, 6, 10, 6);
        _kpiExpToday.Size = new Size(149, 115);
        _kpiExpToday.TabIndex = 5;
        // 
        // _lblValExpToday
        // 
        _lblValExpToday.Dock = DockStyle.Fill;
        _lblValExpToday.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValExpToday.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValExpToday.Location = new Point(10, 26);
        _lblValExpToday.Name = "_lblValExpToday";
        _lblValExpToday.Size = new Size(127, 65);
        _lblValExpToday.TabIndex = 0;
        _lblValExpToday.Text = "0";
        _lblValExpToday.TextAlign = ContentAlignment.MiddleLeft;
        _lblValExpToday.UseMnemonic = false;
        // 
        // _kpiExpToday_sub
        // 
        _kpiExpToday_sub.Dock = DockStyle.Bottom;
        _kpiExpToday_sub.Font = new Font("Segoe UI", 8F);
        _kpiExpToday_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiExpToday_sub.Location = new Point(10, 91);
        _kpiExpToday_sub.Name = "_kpiExpToday_sub";
        _kpiExpToday_sub.Size = new Size(127, 16);
        _kpiExpToday_sub.TabIndex = 1;
        _kpiExpToday_sub.Text = "Trong ngày";
        _kpiExpToday_sub.UseMnemonic = false;
        // 
        // _kpiExpToday_title
        // 
        _kpiExpToday_title.Dock = DockStyle.Top;
        _kpiExpToday_title.Font = new Font("Segoe UI", 8.5F);
        _kpiExpToday_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiExpToday_title.Location = new Point(10, 6);
        _kpiExpToday_title.Name = "_kpiExpToday_title";
        _kpiExpToday_title.Size = new Size(127, 20);
        _kpiExpToday_title.TabIndex = 2;
        _kpiExpToday_title.Text = "Phiếu xuất hôm nay";
        _kpiExpToday_title.UseMnemonic = false;
        // 
        // _kpiStockVal
        // 
        _kpiStockVal.BackColor = Color.White;
        _kpiStockVal.BorderStyle = BorderStyle.FixedSingle;
        _kpiStockVal.Controls.Add(_lblValStockVal);
        _kpiStockVal.Controls.Add(_kpiStockVal_sub);
        _kpiStockVal.Controls.Add(_kpiStockVal_title);
        _kpiStockVal.Dock = DockStyle.Fill;
        _kpiStockVal.Location = new Point(942, 0);
        _kpiStockVal.Margin = new Padding(0);
        _kpiStockVal.Name = "_kpiStockVal";
        _kpiStockVal.Padding = new Padding(10, 6, 10, 6);
        _kpiStockVal.Size = new Size(158, 115);
        _kpiStockVal.TabIndex = 6;
        // 
        // _lblValStockVal
        // 
        _lblValStockVal.Dock = DockStyle.Fill;
        _lblValStockVal.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValStockVal.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValStockVal.Location = new Point(10, 26);
        _lblValStockVal.Name = "_lblValStockVal";
        _lblValStockVal.Size = new Size(136, 65);
        _lblValStockVal.TabIndex = 0;
        _lblValStockVal.Text = "0 đ";
        _lblValStockVal.TextAlign = ContentAlignment.MiddleLeft;
        _lblValStockVal.UseMnemonic = false;
        // 
        // _kpiStockVal_sub
        // 
        _kpiStockVal_sub.Dock = DockStyle.Bottom;
        _kpiStockVal_sub.Font = new Font("Segoe UI", 8F);
        _kpiStockVal_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiStockVal_sub.Location = new Point(10, 91);
        _kpiStockVal_sub.Name = "_kpiStockVal_sub";
        _kpiStockVal_sub.Size = new Size(136, 16);
        _kpiStockVal_sub.TabIndex = 1;
        _kpiStockVal_sub.Text = "Theo giá bán";
        _kpiStockVal_sub.UseMnemonic = false;
        // 
        // _kpiStockVal_title
        // 
        _kpiStockVal_title.Dock = DockStyle.Top;
        _kpiStockVal_title.Font = new Font("Segoe UI", 8.5F);
        _kpiStockVal_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiStockVal_title.Location = new Point(10, 6);
        _kpiStockVal_title.Name = "_kpiStockVal_title";
        _kpiStockVal_title.Size = new Size(136, 20);
        _kpiStockVal_title.TabIndex = 2;
        _kpiStockVal_title.Text = "Tổng giá trị tồn kho";
        _kpiStockVal_title.UseMnemonic = false;
        // 
        // _spacerTop
        // 
        _spacerTop.Dock = DockStyle.Top;
        _spacerTop.Location = new Point(0, 115);
        _spacerTop.Name = "_spacerTop";
        _spacerTop.Size = new Size(1100, 10);
        _spacerTop.TabIndex = 1;
        // 
        // _actionBar
        // 
        _actionBar.BackColor = Color.White;
        _actionBar.BorderStyle = BorderStyle.FixedSingle;
        _actionBar.Controls.Add(_flow);
        _actionBar.Dock = DockStyle.Top;
        _actionBar.Location = new Point(0, 125);
        _actionBar.Name = "_actionBar";
        _actionBar.Padding = new Padding(12);
        _actionBar.Size = new Size(1100, 58);
        _actionBar.TabIndex = 2;
        // 
        // _flow
        // 
        _flow.Controls.Add(_btnImport);
        _flow.Controls.Add(_btnExport);
        _flow.Controls.Add(_btnAudit);
        _flow.Controls.Add(_btnRefresh);
        _flow.Dock = DockStyle.Fill;
        _flow.Location = new Point(12, 12);
        _flow.Name = "_flow";
        _flow.Size = new Size(1074, 32);
        _flow.TabIndex = 0;
        _flow.WrapContents = false;
        // 
        // _btnImport
        // 
        _btnImport.BackColor = Color.FromArgb(239, 190, 208);
        _btnImport.Cursor = Cursors.Hand;
        _btnImport.FlatAppearance.BorderSize = 0;
        _btnImport.FlatStyle = FlatStyle.Flat;
        _btnImport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnImport.ForeColor = Color.White;
        _btnImport.Location = new Point(3, 3);
        _btnImport.Name = "_btnImport";
        _btnImport.Size = new Size(155, 34);
        _btnImport.TabIndex = 0;
        _btnImport.Text = "+ Nhập sách từ NCC";
        _btnImport.UseVisualStyleBackColor = false;
        _btnImport.Click += _btnImport_Click;
        // 
        // _btnExport
        // 
        _btnExport.BackColor = Color.White;
        _btnExport.Cursor = Cursors.Hand;
        _btnExport.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnExport.FlatStyle = FlatStyle.Flat;
        _btnExport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnExport.ForeColor = Color.FromArgb(73, 59, 70);
        _btnExport.Location = new Point(164, 3);
        _btnExport.Name = "_btnExport";
        _btnExport.Size = new Size(110, 34);
        _btnExport.TabIndex = 1;
        _btnExport.Text = "+ Xuất kho";
        _btnExport.UseVisualStyleBackColor = false;
        _btnExport.Click += _btnExport_Click;
        // 
        // _btnAudit
        // 
        _btnAudit.BackColor = Color.White;
        _btnAudit.Cursor = Cursors.Hand;
        _btnAudit.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnAudit.FlatStyle = FlatStyle.Flat;
        _btnAudit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnAudit.ForeColor = Color.FromArgb(73, 59, 70);
        _btnAudit.Location = new Point(280, 3);
        _btnAudit.Name = "_btnAudit";
        _btnAudit.Size = new Size(125, 34);
        _btnAudit.TabIndex = 2;
        _btnAudit.Text = "+ Kiểm kê kho";
        _btnAudit.UseVisualStyleBackColor = false;
        _btnAudit.Click += _btnAudit_Click;
        // 
        // _btnRefresh
        // 
        _btnRefresh.BackColor = Color.White;
        _btnRefresh.Cursor = Cursors.Hand;
        _btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnRefresh.FlatStyle = FlatStyle.Flat;
        _btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnRefresh.ForeColor = Color.FromArgb(73, 59, 70);
        _btnRefresh.Location = new Point(411, 3);
        _btnRefresh.Name = "_btnRefresh";
        _btnRefresh.Size = new Size(95, 34);
        _btnRefresh.TabIndex = 3;
        _btnRefresh.Text = "Làm mới";
        _btnRefresh.UseVisualStyleBackColor = false;
        _btnRefresh.Click += _btnRefresh_Click;
        // 
        // _spacerMid
        // 
        _spacerMid.Dock = DockStyle.Top;
        _spacerMid.Location = new Point(0, 183);
        _spacerMid.Name = "_spacerMid";
        _spacerMid.Size = new Size(1100, 10);
        _spacerMid.TabIndex = 3;
        // 
        // _bodySplit
        // 
        _bodySplit.Dock = DockStyle.Fill;
        _bodySplit.Location = new Point(0, 193);
        _bodySplit.Name = "_bodySplit";
        _bodySplit.Orientation = Orientation.Horizontal;
        // 
        // _bodySplit.Panel1
        // 
        _bodySplit.Panel1.Controls.Add(_chartMovement);
        // 
        // _bodySplit.Panel2
        // 
        _bodySplit.Panel2.Controls.Add(_alertCard);
        _bodySplit.Size = new Size(1100, 487);
        _bodySplit.SplitterDistance = 240;
        _bodySplit.TabIndex = 4;
        // 
        // _chartMovement
        // 
        _chartMovement.BackColor = Color.White;
        _chartMovement.BorderStyle = BorderStyle.FixedSingle;
        _chartMovement.Dock = DockStyle.Fill;
        _chartMovement.Location = new Point(0, 0);
        _chartMovement.Name = "_chartMovement";
        _chartMovement.Size = new Size(1100, 240);
        _chartMovement.TabIndex = 0;
        _chartMovement.Paint += _chartMovement_Paint;
        // 
        // _alertCard
        // 
        _alertCard.BackColor = Color.White;
        _alertCard.BorderStyle = BorderStyle.FixedSingle;
        _alertCard.Controls.Add(_gridLowStock);
        _alertCard.Controls.Add(_lblHeader);
        _alertCard.Dock = DockStyle.Fill;
        _alertCard.Location = new Point(0, 0);
        _alertCard.Name = "_alertCard";
        _alertCard.Padding = new Padding(12);
        _alertCard.Size = new Size(1100, 243);
        _alertCard.TabIndex = 0;
        // 
        // _gridLowStock
        // 
        _gridLowStock.AllowUserToAddRows = false;
        _gridLowStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _gridLowStock.BackgroundColor = Color.White;
        _gridLowStock.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.765218F);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        _gridLowStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        _gridLowStock.ColumnHeadersHeight = 28;
        _gridLowStock.Dock = DockStyle.Fill;
        _gridLowStock.EnableHeadersVisualStyles = false;
        _gridLowStock.Location = new Point(12, 42);
        _gridLowStock.Name = "_gridLowStock";
        _gridLowStock.ReadOnly = true;
        _gridLowStock.RowHeadersVisible = false;
        _gridLowStock.RowHeadersWidth = 49;
        _gridLowStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _gridLowStock.Size = new Size(1074, 187);
        _gridLowStock.TabIndex = 0;
        // 
        // _lblHeader
        // 
        _lblHeader.Dock = DockStyle.Top;
        _lblHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblHeader.ForeColor = Color.FromArgb(73, 59, 70);
        _lblHeader.Location = new Point(12, 12);
        _lblHeader.Name = "_lblHeader";
        _lblHeader.Size = new Size(1074, 30);
        _lblHeader.TabIndex = 1;
        _lblHeader.Text = "Cảnh báo sách sắp hết / hết hàng (tồn kho <= 5)";
        // 
        // WarehouseDashboardView
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_bodySplit);
        Controls.Add(_spacerMid);
        Controls.Add(_actionBar);
        Controls.Add(_spacerTop);
        Controls.Add(_kpiRow);
        Name = "WarehouseDashboardView";
        Size = new Size(1100, 680);
        _kpiRow.ResumeLayout(false);
        _kpiTitles.ResumeLayout(false);
        _kpiCopies.ResumeLayout(false);
        _kpiLow.ResumeLayout(false);
        _kpiOut.ResumeLayout(false);
        _kpiImpToday.ResumeLayout(false);
        _kpiExpToday.ResumeLayout(false);
        _kpiStockVal.ResumeLayout(false);
        _actionBar.ResumeLayout(false);
        _flow.ResumeLayout(false);
        _bodySplit.Panel1.ResumeLayout(false);
        _bodySplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_bodySplit).EndInit();
        _bodySplit.ResumeLayout(false);
        _alertCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_gridLowStock).EndInit();
        ResumeLayout(false);
    }
    private Label _kpiTitles_sub;
    private Label _kpiTitles_title;
    private Label _kpiCopies_sub;
    private Label _kpiCopies_title;
    private Label _kpiLow_sub;
    private Label _kpiLow_title;
    private Label _kpiOut_sub;
    private Label _kpiOut_title;
    private Label _kpiImpToday_sub;
    private Label _kpiImpToday_title;
    private Label _kpiExpToday_sub;
    private Label _kpiExpToday_title;
    private Label _kpiStockVal_sub;
    private Label _kpiStockVal_title;
}

#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class AccountingDashboardView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _filterBar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.Label _lblPreset = null!;
    private System.Windows.Forms.ComboBox _cboPreset = null!;
    private System.Windows.Forms.Label _lblFrom = null!;
    private System.Windows.Forms.DateTimePicker _dtpFrom = null!;
    private System.Windows.Forms.Label _lblTo = null!;
    private System.Windows.Forms.DateTimePicker _dtpTo = null!;
    private System.Windows.Forms.Button _btnRefresh = null!;
    private System.Windows.Forms.Panel _spacer1 = null!;
    private System.Windows.Forms.Panel _kpiHost = null!;
    private System.Windows.Forms.TableLayoutPanel _kpiRow1 = null!;
    private System.Windows.Forms.TableLayoutPanel _kpiRow2 = null!;
    private System.Windows.Forms.Label _lblNote = null!;
    private System.Windows.Forms.Panel _spacer2 = null!;
    private System.Windows.Forms.Panel _chartsHost = null!;
    private System.Windows.Forms.TableLayoutPanel _chartsRow1 = null!;
    private System.Windows.Forms.TableLayoutPanel _chartsRow2 = null!;

    private System.Windows.Forms.Panel _kpiToday = null!;
    private System.Windows.Forms.Label _lblValToday = null!;
    private System.Windows.Forms.Panel _kpiPeriod = null!;
    private System.Windows.Forms.Label _lblValPeriod = null!;
    private System.Windows.Forms.Panel _kpiCash = null!;
    private System.Windows.Forms.Label _lblValCash = null!;
    private System.Windows.Forms.Panel _kpiQr = null!;
    private System.Windows.Forms.Label _lblValQr = null!;
    private System.Windows.Forms.Panel _kpiExpense = null!;
    private System.Windows.Forms.Label _lblValExpense = null!;
    private System.Windows.Forms.Panel _kpiProfit = null!;
    private System.Windows.Forms.Label _lblValProfit = null!;
    private System.Windows.Forms.Panel _kpiAr = null!;
    private System.Windows.Forms.Label _lblValAr = null!;
    private System.Windows.Forms.Panel _kpiAp = null!;
    private System.Windows.Forms.Label _lblValAp = null!;

    private System.Windows.Forms.Panel _chartDaily = null!;
    private System.Windows.Forms.Panel _chartMethod = null!;
    private System.Windows.Forms.Panel _chartExpense = null!;
    private System.Windows.Forms.Panel _chartCashflow = null!;
    private System.Windows.Forms.Panel _chartDebt = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _filterBar = new Panel();
        _flow = new FlowLayoutPanel();
        _lblPreset = new Label();
        _cboPreset = new ComboBox();
        _lblFrom = new Label();
        _dtpFrom = new DateTimePicker();
        _lblTo = new Label();
        _dtpTo = new DateTimePicker();
        _btnRefresh = new Button();
        _spacer1 = new Panel();
        _kpiHost = new Panel();
        _kpiRow2 = new TableLayoutPanel();
        _kpiExpense = new Panel();
        _lblValExpense = new Label();
        _kpiExpense_sub = new Label();
        _kpiExpense_title = new Label();
        _kpiExpense_accent = new Panel();
        _kpiProfit = new Panel();
        _lblValProfit = new Label();
        _kpiProfit_sub = new Label();
        _kpiProfit_title = new Label();
        _kpiProfit_accent = new Panel();
        _kpiAr = new Panel();
        _lblValAr = new Label();
        _kpiAr_sub = new Label();
        _kpiAr_title = new Label();
        _kpiAr_accent = new Panel();
        _kpiAp = new Panel();
        _lblValAp = new Label();
        _kpiAp_sub = new Label();
        _kpiAp_title = new Label();
        _kpiAp_accent = new Panel();
        kpiSpacer = new Panel();
        _kpiRow1 = new TableLayoutPanel();
        _kpiToday = new Panel();
        _lblValToday = new Label();
        _kpiToday_sub = new Label();
        _kpiToday_title = new Label();
        _kpiToday_accent = new Panel();
        _kpiPeriod = new Panel();
        _lblValPeriod = new Label();
        _kpiPeriod_sub = new Label();
        _kpiPeriod_title = new Label();
        _kpiPeriod_accent = new Panel();
        _kpiCash = new Panel();
        _lblValCash = new Label();
        _kpiCash_sub = new Label();
        _kpiCash_title = new Label();
        _kpiCash_accent = new Panel();
        _kpiQr = new Panel();
        _lblValQr = new Label();
        _kpiQr_sub = new Label();
        _kpiQr_title = new Label();
        _kpiQr_accent = new Panel();
        _lblNote = new Label();
        _spacer2 = new Panel();
        _chartsHost = new Panel();
        _chartDebt = new Panel();
        chartSpacer2 = new Panel();
        _chartsRow2 = new TableLayoutPanel();
        _chartExpense = new Panel();
        _chartCashflow = new Panel();
        chartSpacer1 = new Panel();
        _chartsRow1 = new TableLayoutPanel();
        _chartDaily = new Panel();
        _chartMethod = new Panel();
        _filterBar.SuspendLayout();
        _flow.SuspendLayout();
        _kpiHost.SuspendLayout();
        _kpiRow2.SuspendLayout();
        _kpiExpense.SuspendLayout();
        _kpiProfit.SuspendLayout();
        _kpiAr.SuspendLayout();
        _kpiAp.SuspendLayout();
        _kpiRow1.SuspendLayout();
        _kpiToday.SuspendLayout();
        _kpiPeriod.SuspendLayout();
        _kpiCash.SuspendLayout();
        _kpiQr.SuspendLayout();
        _chartsHost.SuspendLayout();
        _chartsRow2.SuspendLayout();
        _chartsRow1.SuspendLayout();
        SuspendLayout();
        // 
        // _filterBar
        // 
        _filterBar.BackColor = Color.White;
        _filterBar.BorderStyle = BorderStyle.FixedSingle;
        _filterBar.Controls.Add(_flow);
        _filterBar.Dock = DockStyle.Top;
        _filterBar.Location = new Point(0, 0);
        _filterBar.Name = "_filterBar";
        _filterBar.Padding = new Padding(10);
        _filterBar.Size = new Size(1130, 58);
        _filterBar.TabIndex = 5;
        // 
        // _flow
        // 
        _flow.Controls.Add(_lblPreset);
        _flow.Controls.Add(_cboPreset);
        _flow.Controls.Add(_lblFrom);
        _flow.Controls.Add(_dtpFrom);
        _flow.Controls.Add(_lblTo);
        _flow.Controls.Add(_dtpTo);
        _flow.Controls.Add(_btnRefresh);
        _flow.Dock = DockStyle.Fill;
        _flow.Location = new Point(10, 10);
        _flow.Name = "_flow";
        _flow.Size = new Size(1108, 36);
        _flow.TabIndex = 0;
        _flow.WrapContents = false;
        // 
        // _lblPreset
        // 
        _lblPreset.AutoSize = true;
        _lblPreset.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblPreset.ForeColor = Color.FromArgb(73, 59, 70);
        _lblPreset.Location = new Point(3, 0);
        _lblPreset.Name = "_lblPreset";
        _lblPreset.Padding = new Padding(0, 8, 6, 0);
        _lblPreset.Size = new Size(102, 29);
        _lblPreset.TabIndex = 0;
        _lblPreset.Text = "Kỳ báo cáo:";
        // 
        // _cboPreset
        // 
        _cboPreset.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboPreset.Font = new Font("Segoe UI", 9.5F);
        _cboPreset.FormattingEnabled = true;
        _cboPreset.Items.AddRange(new object[] { "Hôm nay", "7 ngày gần nhất", "Tháng này", "Tháng trước", "Tùy chọn" });
        _cboPreset.Location = new Point(111, 3);
        _cboPreset.Name = "_cboPreset";
        _cboPreset.Size = new Size(155, 28);
        _cboPreset.TabIndex = 1;
        _cboPreset.SelectedIndexChanged += _cboPreset_SelectedIndexChanged;
        // 
        // _lblFrom
        // 
        _lblFrom.AutoSize = true;
        _lblFrom.Font = new Font("Segoe UI", 9.5F);
        _lblFrom.ForeColor = Color.FromArgb(73, 59, 70);
        _lblFrom.Location = new Point(272, 0);
        _lblFrom.Name = "_lblFrom";
        _lblFrom.Padding = new Padding(10, 8, 4, 0);
        _lblFrom.Size = new Size(44, 29);
        _lblFrom.TabIndex = 2;
        _lblFrom.Text = "Từ:";
        // 
        // _dtpFrom
        // 
        _dtpFrom.Font = new Font("Segoe UI", 9.5F);
        _dtpFrom.Format = DateTimePickerFormat.Short;
        _dtpFrom.Location = new Point(322, 3);
        _dtpFrom.Name = "_dtpFrom";
        _dtpFrom.Size = new Size(110, 28);
        _dtpFrom.TabIndex = 3;
        // 
        // _lblTo
        // 
        _lblTo.AutoSize = true;
        _lblTo.Font = new Font("Segoe UI", 9.5F);
        _lblTo.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTo.Location = new Point(438, 0);
        _lblTo.Name = "_lblTo";
        _lblTo.Padding = new Padding(8, 8, 4, 0);
        _lblTo.Size = new Size(53, 29);
        _lblTo.TabIndex = 4;
        _lblTo.Text = "Đến:";
        // 
        // _dtpTo
        // 
        _dtpTo.Font = new Font("Segoe UI", 9.5F);
        _dtpTo.Format = DateTimePickerFormat.Short;
        _dtpTo.Location = new Point(497, 3);
        _dtpTo.Name = "_dtpTo";
        _dtpTo.Size = new Size(110, 28);
        _dtpTo.TabIndex = 5;
        // 
        // _btnRefresh
        // 
        _btnRefresh.BackColor = Color.FromArgb(239, 190, 208);
        _btnRefresh.Cursor = Cursors.Hand;
        _btnRefresh.FlatAppearance.BorderSize = 0;
        _btnRefresh.FlatStyle = FlatStyle.Flat;
        _btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnRefresh.ForeColor = Color.White;
        _btnRefresh.Location = new Point(613, 3);
        _btnRefresh.Name = "_btnRefresh";
        _btnRefresh.Size = new Size(115, 34);
        _btnRefresh.TabIndex = 6;
        _btnRefresh.Text = "Xem số liệu";
        _btnRefresh.UseVisualStyleBackColor = false;
        _btnRefresh.Click += _btnRefresh_Click;
        // 
        // _spacer1
        // 
        _spacer1.Dock = DockStyle.Top;
        _spacer1.Location = new Point(0, 58);
        _spacer1.Name = "_spacer1";
        _spacer1.Size = new Size(1130, 10);
        _spacer1.TabIndex = 4;
        // 
        // _kpiHost
        // 
        _kpiHost.AutoSize = true;
        _kpiHost.Controls.Add(_kpiRow2);
        _kpiHost.Controls.Add(kpiSpacer);
        _kpiHost.Controls.Add(_kpiRow1);
        _kpiHost.Dock = DockStyle.Top;
        _kpiHost.Location = new Point(0, 68);
        _kpiHost.Name = "_kpiHost";
        _kpiHost.Size = new Size(1130, 220);
        _kpiHost.TabIndex = 3;
        // 
        // _kpiRow2
        // 
        _kpiRow2.ColumnCount = 4;
        _kpiRow2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _kpiRow2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _kpiRow2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _kpiRow2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _kpiRow2.Controls.Add(_kpiExpense, 0, 0);
        _kpiRow2.Controls.Add(_kpiProfit, 1, 0);
        _kpiRow2.Controls.Add(_kpiAr, 2, 0);
        _kpiRow2.Controls.Add(_kpiAp, 3, 0);
        _kpiRow2.Dock = DockStyle.Top;
        _kpiRow2.Location = new Point(0, 114);
        _kpiRow2.Name = "_kpiRow2";
        _kpiRow2.RowCount = 1;
        _kpiRow2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _kpiRow2.Size = new Size(1130, 106);
        _kpiRow2.TabIndex = 0;
        // 
        // _kpiExpense
        // 
        _kpiExpense.BackColor = Color.White;
        _kpiExpense.BorderStyle = BorderStyle.FixedSingle;
        _kpiExpense.Controls.Add(_lblValExpense);
        _kpiExpense.Controls.Add(_kpiExpense_sub);
        _kpiExpense.Controls.Add(_kpiExpense_title);
        _kpiExpense.Controls.Add(_kpiExpense_accent);
        _kpiExpense.Dock = DockStyle.Fill;
        _kpiExpense.Location = new Point(0, 0);
        _kpiExpense.Margin = new Padding(0, 0, 10, 0);
        _kpiExpense.Name = "_kpiExpense";
        _kpiExpense.Padding = new Padding(10, 6, 10, 6);
        _kpiExpense.Size = new Size(272, 106);
        _kpiExpense.TabIndex = 0;
        // 
        // _lblValExpense
        // 
        _lblValExpense.Dock = DockStyle.Fill;
        _lblValExpense.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValExpense.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValExpense.Location = new Point(10, 29);
        _lblValExpense.Name = "_lblValExpense";
        _lblValExpense.Size = new Size(250, 53);
        _lblValExpense.TabIndex = 0;
        _lblValExpense.Text = "0 đ";
        _lblValExpense.TextAlign = ContentAlignment.MiddleLeft;
        _lblValExpense.UseMnemonic = false;
        // 
        // _kpiExpense_sub
        // 
        _kpiExpense_sub.Dock = DockStyle.Bottom;
        _kpiExpense_sub.Font = new Font("Segoe UI", 8F);
        _kpiExpense_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiExpense_sub.Location = new Point(10, 82);
        _kpiExpense_sub.Name = "_kpiExpense_sub";
        _kpiExpense_sub.Size = new Size(250, 16);
        _kpiExpense_sub.TabIndex = 1;
        _kpiExpense_sub.Text = "Không gồm trả NCC";
        _kpiExpense_sub.UseMnemonic = false;
        // 
        // _kpiExpense_title
        // 
        _kpiExpense_title.Dock = DockStyle.Top;
        _kpiExpense_title.Font = new Font("Segoe UI", 8.5F);
        _kpiExpense_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiExpense_title.Location = new Point(10, 9);
        _kpiExpense_title.Name = "_kpiExpense_title";
        _kpiExpense_title.Size = new Size(250, 20);
        _kpiExpense_title.TabIndex = 2;
        _kpiExpense_title.Text = "Chi phí hoạt động";
        _kpiExpense_title.UseMnemonic = false;
        // 
        // _kpiExpense_accent
        // 
        _kpiExpense_accent.BackColor = Color.FromArgb(248, 210, 169);
        _kpiExpense_accent.Dock = DockStyle.Top;
        _kpiExpense_accent.Location = new Point(10, 6);
        _kpiExpense_accent.Name = "_kpiExpense_accent";
        _kpiExpense_accent.Size = new Size(250, 3);
        _kpiExpense_accent.TabIndex = 3;
        // 
        // _kpiProfit
        // 
        _kpiProfit.BackColor = Color.White;
        _kpiProfit.BorderStyle = BorderStyle.FixedSingle;
        _kpiProfit.Controls.Add(_lblValProfit);
        _kpiProfit.Controls.Add(_kpiProfit_sub);
        _kpiProfit.Controls.Add(_kpiProfit_title);
        _kpiProfit.Controls.Add(_kpiProfit_accent);
        _kpiProfit.Dock = DockStyle.Fill;
        _kpiProfit.Location = new Point(282, 0);
        _kpiProfit.Margin = new Padding(0, 0, 10, 0);
        _kpiProfit.Name = "_kpiProfit";
        _kpiProfit.Padding = new Padding(10, 6, 10, 6);
        _kpiProfit.Size = new Size(272, 106);
        _kpiProfit.TabIndex = 1;
        // 
        // _lblValProfit
        // 
        _lblValProfit.Dock = DockStyle.Fill;
        _lblValProfit.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValProfit.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValProfit.Location = new Point(10, 29);
        _lblValProfit.Name = "_lblValProfit";
        _lblValProfit.Size = new Size(250, 53);
        _lblValProfit.TabIndex = 0;
        _lblValProfit.Text = "0 đ";
        _lblValProfit.TextAlign = ContentAlignment.MiddleLeft;
        _lblValProfit.UseMnemonic = false;
        // 
        // _kpiProfit_sub
        // 
        _kpiProfit_sub.Dock = DockStyle.Bottom;
        _kpiProfit_sub.Font = new Font("Segoe UI", 8F);
        _kpiProfit_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiProfit_sub.Location = new Point(10, 82);
        _kpiProfit_sub.Name = "_kpiProfit_sub";
        _kpiProfit_sub.Size = new Size(250, 16);
        _kpiProfit_sub.TabIndex = 1;
        _kpiProfit_sub.Text = "Tạm tính từ giá vốn";
        _kpiProfit_sub.UseMnemonic = false;
        // 
        // _kpiProfit_title
        // 
        _kpiProfit_title.Dock = DockStyle.Top;
        _kpiProfit_title.Font = new Font("Segoe UI", 8.5F);
        _kpiProfit_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiProfit_title.Location = new Point(10, 9);
        _kpiProfit_title.Name = "_kpiProfit_title";
        _kpiProfit_title.Size = new Size(250, 20);
        _kpiProfit_title.TabIndex = 2;
        _kpiProfit_title.Text = "Lợi nhuận ước tính*";
        _kpiProfit_title.UseMnemonic = false;
        // 
        // _kpiProfit_accent
        // 
        _kpiProfit_accent.BackColor = Color.FromArgb(167, 243, 208);
        _kpiProfit_accent.Dock = DockStyle.Top;
        _kpiProfit_accent.Location = new Point(10, 6);
        _kpiProfit_accent.Name = "_kpiProfit_accent";
        _kpiProfit_accent.Size = new Size(250, 3);
        _kpiProfit_accent.TabIndex = 3;
        // 
        // _kpiAr
        // 
        _kpiAr.BackColor = Color.White;
        _kpiAr.BorderStyle = BorderStyle.FixedSingle;
        _kpiAr.Controls.Add(_lblValAr);
        _kpiAr.Controls.Add(_kpiAr_sub);
        _kpiAr.Controls.Add(_kpiAr_title);
        _kpiAr.Controls.Add(_kpiAr_accent);
        _kpiAr.Dock = DockStyle.Fill;
        _kpiAr.Location = new Point(564, 0);
        _kpiAr.Margin = new Padding(0, 0, 10, 0);
        _kpiAr.Name = "_kpiAr";
        _kpiAr.Padding = new Padding(10, 6, 10, 6);
        _kpiAr.Size = new Size(272, 106);
        _kpiAr.TabIndex = 2;
        // 
        // _lblValAr
        // 
        _lblValAr.Dock = DockStyle.Fill;
        _lblValAr.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValAr.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValAr.Location = new Point(10, 29);
        _lblValAr.Name = "_lblValAr";
        _lblValAr.Size = new Size(250, 53);
        _lblValAr.TabIndex = 0;
        _lblValAr.Text = "0 đ";
        _lblValAr.TextAlign = ContentAlignment.MiddleLeft;
        _lblValAr.UseMnemonic = false;
        // 
        // _kpiAr_sub
        // 
        _kpiAr_sub.Dock = DockStyle.Bottom;
        _kpiAr_sub.Font = new Font("Segoe UI", 8F);
        _kpiAr_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiAr_sub.Location = new Point(10, 82);
        _kpiAr_sub.Name = "_kpiAr_sub";
        _kpiAr_sub.Size = new Size(250, 16);
        _kpiAr_sub.TabIndex = 1;
        _kpiAr_sub.Text = "Khách hàng còn nợ";
        _kpiAr_sub.UseMnemonic = false;
        // 
        // _kpiAr_title
        // 
        _kpiAr_title.Dock = DockStyle.Top;
        _kpiAr_title.Font = new Font("Segoe UI", 8.5F);
        _kpiAr_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiAr_title.Location = new Point(10, 9);
        _kpiAr_title.Name = "_kpiAr_title";
        _kpiAr_title.Size = new Size(250, 20);
        _kpiAr_title.TabIndex = 2;
        _kpiAr_title.Text = "Công nợ phải thu";
        _kpiAr_title.UseMnemonic = false;
        // 
        // _kpiAr_accent
        // 
        _kpiAr_accent.BackColor = Color.FromArgb(253, 186, 116);
        _kpiAr_accent.Dock = DockStyle.Top;
        _kpiAr_accent.Location = new Point(10, 6);
        _kpiAr_accent.Name = "_kpiAr_accent";
        _kpiAr_accent.Size = new Size(250, 3);
        _kpiAr_accent.TabIndex = 3;
        // 
        // _kpiAp
        // 
        _kpiAp.BackColor = Color.White;
        _kpiAp.BorderStyle = BorderStyle.FixedSingle;
        _kpiAp.Controls.Add(_lblValAp);
        _kpiAp.Controls.Add(_kpiAp_sub);
        _kpiAp.Controls.Add(_kpiAp_title);
        _kpiAp.Controls.Add(_kpiAp_accent);
        _kpiAp.Dock = DockStyle.Fill;
        _kpiAp.Location = new Point(846, 0);
        _kpiAp.Margin = new Padding(0);
        _kpiAp.Name = "_kpiAp";
        _kpiAp.Padding = new Padding(10, 6, 10, 6);
        _kpiAp.Size = new Size(284, 106);
        _kpiAp.TabIndex = 3;
        // 
        // _lblValAp
        // 
        _lblValAp.Dock = DockStyle.Fill;
        _lblValAp.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValAp.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValAp.Location = new Point(10, 29);
        _lblValAp.Name = "_lblValAp";
        _lblValAp.Size = new Size(262, 53);
        _lblValAp.TabIndex = 0;
        _lblValAp.Text = "0 đ";
        _lblValAp.TextAlign = ContentAlignment.MiddleLeft;
        _lblValAp.UseMnemonic = false;
        // 
        // _kpiAp_sub
        // 
        _kpiAp_sub.Dock = DockStyle.Bottom;
        _kpiAp_sub.Font = new Font("Segoe UI", 8F);
        _kpiAp_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiAp_sub.Location = new Point(10, 82);
        _kpiAp_sub.Name = "_kpiAp_sub";
        _kpiAp_sub.Size = new Size(262, 16);
        _kpiAp_sub.TabIndex = 1;
        _kpiAp_sub.Text = "NCC chưa thanh toán";
        _kpiAp_sub.UseMnemonic = false;
        // 
        // _kpiAp_title
        // 
        _kpiAp_title.Dock = DockStyle.Top;
        _kpiAp_title.Font = new Font("Segoe UI", 8.5F);
        _kpiAp_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiAp_title.Location = new Point(10, 9);
        _kpiAp_title.Name = "_kpiAp_title";
        _kpiAp_title.Size = new Size(262, 20);
        _kpiAp_title.TabIndex = 2;
        _kpiAp_title.Text = "Công nợ phải trả NCC";
        _kpiAp_title.UseMnemonic = false;
        // 
        // _kpiAp_accent
        // 
        _kpiAp_accent.BackColor = Color.FromArgb(224, 135, 150);
        _kpiAp_accent.Dock = DockStyle.Top;
        _kpiAp_accent.Location = new Point(10, 6);
        _kpiAp_accent.Name = "_kpiAp_accent";
        _kpiAp_accent.Size = new Size(262, 3);
        _kpiAp_accent.TabIndex = 3;
        // 
        // kpiSpacer
        // 
        kpiSpacer.Dock = DockStyle.Top;
        kpiSpacer.Location = new Point(0, 106);
        kpiSpacer.Name = "kpiSpacer";
        kpiSpacer.Size = new Size(1130, 8);
        kpiSpacer.TabIndex = 1;
        // 
        // _kpiRow1
        // 
        _kpiRow1.ColumnCount = 4;
        _kpiRow1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _kpiRow1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _kpiRow1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _kpiRow1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _kpiRow1.Controls.Add(_kpiToday, 0, 0);
        _kpiRow1.Controls.Add(_kpiPeriod, 1, 0);
        _kpiRow1.Controls.Add(_kpiCash, 2, 0);
        _kpiRow1.Controls.Add(_kpiQr, 3, 0);
        _kpiRow1.Dock = DockStyle.Top;
        _kpiRow1.Location = new Point(0, 0);
        _kpiRow1.Name = "_kpiRow1";
        _kpiRow1.RowCount = 1;
        _kpiRow1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _kpiRow1.Size = new Size(1130, 106);
        _kpiRow1.TabIndex = 2;
        // 
        // _kpiToday
        // 
        _kpiToday.BackColor = Color.White;
        _kpiToday.BorderStyle = BorderStyle.FixedSingle;
        _kpiToday.Controls.Add(_lblValToday);
        _kpiToday.Controls.Add(_kpiToday_sub);
        _kpiToday.Controls.Add(_kpiToday_title);
        _kpiToday.Controls.Add(_kpiToday_accent);
        _kpiToday.Dock = DockStyle.Fill;
        _kpiToday.Location = new Point(0, 0);
        _kpiToday.Margin = new Padding(0, 0, 10, 0);
        _kpiToday.Name = "_kpiToday";
        _kpiToday.Padding = new Padding(10, 6, 10, 6);
        _kpiToday.Size = new Size(272, 106);
        _kpiToday.TabIndex = 0;
        // 
        // _lblValToday
        // 
        _lblValToday.Dock = DockStyle.Fill;
        _lblValToday.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValToday.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValToday.Location = new Point(10, 29);
        _lblValToday.Name = "_lblValToday";
        _lblValToday.Size = new Size(250, 53);
        _lblValToday.TabIndex = 0;
        _lblValToday.Text = "0 đ";
        _lblValToday.TextAlign = ContentAlignment.MiddleLeft;
        _lblValToday.UseMnemonic = false;
        // 
        // _kpiToday_sub
        // 
        _kpiToday_sub.Dock = DockStyle.Bottom;
        _kpiToday_sub.Font = new Font("Segoe UI", 8F);
        _kpiToday_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiToday_sub.Location = new Point(10, 82);
        _kpiToday_sub.Name = "_kpiToday_sub";
        _kpiToday_sub.Size = new Size(250, 16);
        _kpiToday_sub.TabIndex = 1;
        _kpiToday_sub.Text = "Hóa đơn đã thanh toán";
        _kpiToday_sub.UseMnemonic = false;
        // 
        // _kpiToday_title
        // 
        _kpiToday_title.Dock = DockStyle.Top;
        _kpiToday_title.Font = new Font("Segoe UI", 8.5F);
        _kpiToday_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiToday_title.Location = new Point(10, 9);
        _kpiToday_title.Name = "_kpiToday_title";
        _kpiToday_title.Size = new Size(250, 20);
        _kpiToday_title.TabIndex = 2;
        _kpiToday_title.Text = "Doanh thu hôm nay";
        _kpiToday_title.UseMnemonic = false;
        // 
        // _kpiToday_accent
        // 
        _kpiToday_accent.BackColor = Color.FromArgb(239, 190, 208);
        _kpiToday_accent.Dock = DockStyle.Top;
        _kpiToday_accent.Location = new Point(10, 6);
        _kpiToday_accent.Name = "_kpiToday_accent";
        _kpiToday_accent.Size = new Size(250, 3);
        _kpiToday_accent.TabIndex = 3;
        // 
        // _kpiPeriod
        // 
        _kpiPeriod.BackColor = Color.White;
        _kpiPeriod.BorderStyle = BorderStyle.FixedSingle;
        _kpiPeriod.Controls.Add(_lblValPeriod);
        _kpiPeriod.Controls.Add(_kpiPeriod_sub);
        _kpiPeriod.Controls.Add(_kpiPeriod_title);
        _kpiPeriod.Controls.Add(_kpiPeriod_accent);
        _kpiPeriod.Dock = DockStyle.Fill;
        _kpiPeriod.Location = new Point(282, 0);
        _kpiPeriod.Margin = new Padding(0, 0, 10, 0);
        _kpiPeriod.Name = "_kpiPeriod";
        _kpiPeriod.Padding = new Padding(10, 6, 10, 6);
        _kpiPeriod.Size = new Size(272, 106);
        _kpiPeriod.TabIndex = 1;
        // 
        // _lblValPeriod
        // 
        _lblValPeriod.Dock = DockStyle.Fill;
        _lblValPeriod.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValPeriod.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValPeriod.Location = new Point(10, 29);
        _lblValPeriod.Name = "_lblValPeriod";
        _lblValPeriod.Size = new Size(250, 53);
        _lblValPeriod.TabIndex = 0;
        _lblValPeriod.Text = "0 đ";
        _lblValPeriod.TextAlign = ContentAlignment.MiddleLeft;
        _lblValPeriod.UseMnemonic = false;
        // 
        // _kpiPeriod_sub
        // 
        _kpiPeriod_sub.Dock = DockStyle.Bottom;
        _kpiPeriod_sub.Font = new Font("Segoe UI", 8F);
        _kpiPeriod_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiPeriod_sub.Location = new Point(10, 82);
        _kpiPeriod_sub.Name = "_kpiPeriod_sub";
        _kpiPeriod_sub.Size = new Size(250, 16);
        _kpiPeriod_sub.TabIndex = 1;
        _kpiPeriod_sub.Text = "Đã trừ hoàn trả";
        _kpiPeriod_sub.UseMnemonic = false;
        // 
        // _kpiPeriod_title
        // 
        _kpiPeriod_title.Dock = DockStyle.Top;
        _kpiPeriod_title.Font = new Font("Segoe UI", 8.5F);
        _kpiPeriod_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiPeriod_title.Location = new Point(10, 9);
        _kpiPeriod_title.Name = "_kpiPeriod_title";
        _kpiPeriod_title.Size = new Size(250, 20);
        _kpiPeriod_title.TabIndex = 2;
        _kpiPeriod_title.Text = "Doanh thu kỳ chọn";
        _kpiPeriod_title.UseMnemonic = false;
        // 
        // _kpiPeriod_accent
        // 
        _kpiPeriod_accent.BackColor = Color.FromArgb(147, 197, 253);
        _kpiPeriod_accent.Dock = DockStyle.Top;
        _kpiPeriod_accent.Location = new Point(10, 6);
        _kpiPeriod_accent.Name = "_kpiPeriod_accent";
        _kpiPeriod_accent.Size = new Size(250, 3);
        _kpiPeriod_accent.TabIndex = 3;
        // 
        // _kpiCash
        // 
        _kpiCash.BackColor = Color.White;
        _kpiCash.BorderStyle = BorderStyle.FixedSingle;
        _kpiCash.Controls.Add(_lblValCash);
        _kpiCash.Controls.Add(_kpiCash_sub);
        _kpiCash.Controls.Add(_kpiCash_title);
        _kpiCash.Controls.Add(_kpiCash_accent);
        _kpiCash.Dock = DockStyle.Fill;
        _kpiCash.Location = new Point(564, 0);
        _kpiCash.Margin = new Padding(0, 0, 10, 0);
        _kpiCash.Name = "_kpiCash";
        _kpiCash.Padding = new Padding(10, 6, 10, 6);
        _kpiCash.Size = new Size(272, 106);
        _kpiCash.TabIndex = 2;
        // 
        // _lblValCash
        // 
        _lblValCash.Dock = DockStyle.Fill;
        _lblValCash.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValCash.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValCash.Location = new Point(10, 29);
        _lblValCash.Name = "_lblValCash";
        _lblValCash.Size = new Size(250, 53);
        _lblValCash.TabIndex = 0;
        _lblValCash.Text = "0 đ";
        _lblValCash.TextAlign = ContentAlignment.MiddleLeft;
        _lblValCash.UseMnemonic = false;
        // 
        // _kpiCash_sub
        // 
        _kpiCash_sub.Dock = DockStyle.Bottom;
        _kpiCash_sub.Font = new Font("Segoe UI", 8F);
        _kpiCash_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiCash_sub.Location = new Point(10, 82);
        _kpiCash_sub.Name = "_kpiCash_sub";
        _kpiCash_sub.Size = new Size(250, 16);
        _kpiCash_sub.TabIndex = 1;
        _kpiCash_sub.Text = "Phiếu thu tiền mặt";
        _kpiCash_sub.UseMnemonic = false;
        // 
        // _kpiCash_title
        // 
        _kpiCash_title.Dock = DockStyle.Top;
        _kpiCash_title.Font = new Font("Segoe UI", 8.5F);
        _kpiCash_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiCash_title.Location = new Point(10, 9);
        _kpiCash_title.Name = "_kpiCash_title";
        _kpiCash_title.Size = new Size(250, 20);
        _kpiCash_title.TabIndex = 2;
        _kpiCash_title.Text = "Thu tiền mặt";
        _kpiCash_title.UseMnemonic = false;
        // 
        // _kpiCash_accent
        // 
        _kpiCash_accent.BackColor = Color.FromArgb(177, 211, 190);
        _kpiCash_accent.Dock = DockStyle.Top;
        _kpiCash_accent.Location = new Point(10, 6);
        _kpiCash_accent.Name = "_kpiCash_accent";
        _kpiCash_accent.Size = new Size(250, 3);
        _kpiCash_accent.TabIndex = 3;
        // 
        // _kpiQr
        // 
        _kpiQr.BackColor = Color.White;
        _kpiQr.BorderStyle = BorderStyle.FixedSingle;
        _kpiQr.Controls.Add(_lblValQr);
        _kpiQr.Controls.Add(_kpiQr_sub);
        _kpiQr.Controls.Add(_kpiQr_title);
        _kpiQr.Controls.Add(_kpiQr_accent);
        _kpiQr.Dock = DockStyle.Fill;
        _kpiQr.Location = new Point(846, 0);
        _kpiQr.Margin = new Padding(0);
        _kpiQr.Name = "_kpiQr";
        _kpiQr.Padding = new Padding(10, 6, 10, 6);
        _kpiQr.Size = new Size(284, 106);
        _kpiQr.TabIndex = 3;
        // 
        // _lblValQr
        // 
        _lblValQr.Dock = DockStyle.Fill;
        _lblValQr.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        _lblValQr.ForeColor = Color.FromArgb(73, 59, 70);
        _lblValQr.Location = new Point(10, 29);
        _lblValQr.Name = "_lblValQr";
        _lblValQr.Size = new Size(262, 53);
        _lblValQr.TabIndex = 0;
        _lblValQr.Text = "0 đ";
        _lblValQr.TextAlign = ContentAlignment.MiddleLeft;
        _lblValQr.UseMnemonic = false;
        // 
        // _kpiQr_sub
        // 
        _kpiQr_sub.Dock = DockStyle.Bottom;
        _kpiQr_sub.Font = new Font("Segoe UI", 8F);
        _kpiQr_sub.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiQr_sub.Location = new Point(10, 82);
        _kpiQr_sub.Name = "_kpiQr_sub";
        _kpiQr_sub.Size = new Size(262, 16);
        _kpiQr_sub.TabIndex = 1;
        _kpiQr_sub.Text = "Phiếu thu QR / NH";
        _kpiQr_sub.UseMnemonic = false;
        // 
        // _kpiQr_title
        // 
        _kpiQr_title.Dock = DockStyle.Top;
        _kpiQr_title.Font = new Font("Segoe UI", 8.5F);
        _kpiQr_title.ForeColor = Color.FromArgb(145, 128, 140);
        _kpiQr_title.Location = new Point(10, 9);
        _kpiQr_title.Name = "_kpiQr_title";
        _kpiQr_title.Size = new Size(262, 20);
        _kpiQr_title.TabIndex = 2;
        _kpiQr_title.Text = "Thu chuyển khoản QR";
        _kpiQr_title.UseMnemonic = false;
        // 
        // _kpiQr_accent
        // 
        _kpiQr_accent.BackColor = Color.FromArgb(125, 211, 252);
        _kpiQr_accent.Dock = DockStyle.Top;
        _kpiQr_accent.Location = new Point(10, 6);
        _kpiQr_accent.Name = "_kpiQr_accent";
        _kpiQr_accent.Size = new Size(262, 3);
        _kpiQr_accent.TabIndex = 3;
        // 
        // _lblNote
        // 
        _lblNote.Dock = DockStyle.Top;
        _lblNote.Font = new Font("Segoe UI", 8.5F);
        _lblNote.ForeColor = Color.FromArgb(145, 128, 140);
        _lblNote.Location = new Point(0, 288);
        _lblNote.Name = "_lblNote";
        _lblNote.Padding = new Padding(4, 4, 0, 0);
        _lblNote.Size = new Size(1130, 26);
        _lblNote.TabIndex = 2;
        // 
        // _spacer2
        // 
        _spacer2.Dock = DockStyle.Top;
        _spacer2.Location = new Point(0, 314);
        _spacer2.Name = "_spacer2";
        _spacer2.Size = new Size(1130, 10);
        _spacer2.TabIndex = 1;
        // 
        // _chartsHost
        // 
        _chartsHost.AutoSize = true;
        _chartsHost.Controls.Add(_chartDebt);
        _chartsHost.Controls.Add(chartSpacer2);
        _chartsHost.Controls.Add(_chartsRow2);
        _chartsHost.Controls.Add(chartSpacer1);
        _chartsHost.Controls.Add(_chartsRow1);
        _chartsHost.Dock = DockStyle.Top;
        _chartsHost.Location = new Point(0, 324);
        _chartsHost.Name = "_chartsHost";
        _chartsHost.Size = new Size(1130, 800);
        _chartsHost.TabIndex = 0;
        // 
        // _chartDebt
        // 
        _chartDebt.BackColor = Color.White;
        _chartDebt.BorderStyle = BorderStyle.FixedSingle;
        _chartDebt.Dock = DockStyle.Top;
        _chartDebt.Location = new Point(0, 540);
        _chartDebt.Margin = new Padding(0);
        _chartDebt.Name = "_chartDebt";
        _chartDebt.Size = new Size(1130, 260);
        _chartDebt.TabIndex = 0;
        _chartDebt.Paint += _chartDebt_Paint;
        // 
        // chartSpacer2
        // 
        chartSpacer2.Dock = DockStyle.Top;
        chartSpacer2.Location = new Point(0, 530);
        chartSpacer2.Name = "chartSpacer2";
        chartSpacer2.Size = new Size(1130, 10);
        chartSpacer2.TabIndex = 1;
        // 
        // _chartsRow2
        // 
        _chartsRow2.ColumnCount = 2;
        _chartsRow2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _chartsRow2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _chartsRow2.Controls.Add(_chartExpense, 0, 0);
        _chartsRow2.Controls.Add(_chartCashflow, 1, 0);
        _chartsRow2.Dock = DockStyle.Top;
        _chartsRow2.Location = new Point(0, 270);
        _chartsRow2.Name = "_chartsRow2";
        _chartsRow2.RowCount = 1;
        _chartsRow2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _chartsRow2.Size = new Size(1130, 260);
        _chartsRow2.TabIndex = 2;
        // 
        // _chartExpense
        // 
        _chartExpense.BackColor = Color.White;
        _chartExpense.BorderStyle = BorderStyle.FixedSingle;
        _chartExpense.Dock = DockStyle.Fill;
        _chartExpense.Location = new Point(0, 0);
        _chartExpense.Margin = new Padding(0, 0, 10, 0);
        _chartExpense.Name = "_chartExpense";
        _chartExpense.Size = new Size(555, 260);
        _chartExpense.TabIndex = 0;
        _chartExpense.Paint += _chartExpense_Paint;
        // 
        // _chartCashflow
        // 
        _chartCashflow.BackColor = Color.White;
        _chartCashflow.BorderStyle = BorderStyle.FixedSingle;
        _chartCashflow.Dock = DockStyle.Fill;
        _chartCashflow.Location = new Point(565, 0);
        _chartCashflow.Margin = new Padding(0);
        _chartCashflow.Name = "_chartCashflow";
        _chartCashflow.Size = new Size(565, 260);
        _chartCashflow.TabIndex = 1;
        _chartCashflow.Paint += _chartCashflow_Paint;
        // 
        // chartSpacer1
        // 
        chartSpacer1.Dock = DockStyle.Top;
        chartSpacer1.Location = new Point(0, 260);
        chartSpacer1.Name = "chartSpacer1";
        chartSpacer1.Size = new Size(1130, 10);
        chartSpacer1.TabIndex = 3;
        // 
        // _chartsRow1
        // 
        _chartsRow1.ColumnCount = 2;
        _chartsRow1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _chartsRow1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _chartsRow1.Controls.Add(_chartDaily, 0, 0);
        _chartsRow1.Controls.Add(_chartMethod, 1, 0);
        _chartsRow1.Dock = DockStyle.Top;
        _chartsRow1.Location = new Point(0, 0);
        _chartsRow1.Name = "_chartsRow1";
        _chartsRow1.RowCount = 1;
        _chartsRow1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _chartsRow1.Size = new Size(1130, 260);
        _chartsRow1.TabIndex = 4;
        // 
        // _chartDaily
        // 
        _chartDaily.BackColor = Color.White;
        _chartDaily.BorderStyle = BorderStyle.FixedSingle;
        _chartDaily.Dock = DockStyle.Fill;
        _chartDaily.Location = new Point(0, 0);
        _chartDaily.Margin = new Padding(0, 0, 10, 0);
        _chartDaily.Name = "_chartDaily";
        _chartDaily.Size = new Size(555, 260);
        _chartDaily.TabIndex = 0;
        _chartDaily.Paint += _chartDaily_Paint;
        // 
        // _chartMethod
        // 
        _chartMethod.BackColor = Color.White;
        _chartMethod.BorderStyle = BorderStyle.FixedSingle;
        _chartMethod.Dock = DockStyle.Fill;
        _chartMethod.Location = new Point(565, 0);
        _chartMethod.Margin = new Padding(0);
        _chartMethod.Name = "_chartMethod";
        _chartMethod.Size = new Size(565, 260);
        _chartMethod.TabIndex = 1;
        _chartMethod.Paint += _chartMethod_Paint;
        // 
        // AccountingDashboardView
        // 
        AutoScroll = true;
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_chartsHost);
        Controls.Add(_spacer2);
        Controls.Add(_lblNote);
        Controls.Add(_kpiHost);
        Controls.Add(_spacer1);
        Controls.Add(_filterBar);
        Name = "AccountingDashboardView";
        Size = new Size(1130, 960);
        _filterBar.ResumeLayout(false);
        _flow.ResumeLayout(false);
        _flow.PerformLayout();
        _kpiHost.ResumeLayout(false);
        _kpiRow2.ResumeLayout(false);
        _kpiExpense.ResumeLayout(false);
        _kpiProfit.ResumeLayout(false);
        _kpiAr.ResumeLayout(false);
        _kpiAp.ResumeLayout(false);
        _kpiRow1.ResumeLayout(false);
        _kpiToday.ResumeLayout(false);
        _kpiPeriod.ResumeLayout(false);
        _kpiCash.ResumeLayout(false);
        _kpiQr.ResumeLayout(false);
        _chartsHost.ResumeLayout(false);
        _chartsRow2.ResumeLayout(false);
        _chartsRow1.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }
    private Label _kpiExpense_sub;
    private Label _kpiExpense_title;
    private Panel _kpiExpense_accent;
    private Label _kpiProfit_sub;
    private Label _kpiProfit_title;
    private Panel _kpiProfit_accent;
    private Label _kpiAr_sub;
    private Label _kpiAr_title;
    private Panel _kpiAr_accent;
    private Label _kpiAp_sub;
    private Label _kpiAp_title;
    private Panel _kpiAp_accent;
    private Panel kpiSpacer;
    private Label _kpiToday_sub;
    private Label _kpiToday_title;
    private Panel _kpiToday_accent;
    private Label _kpiPeriod_sub;
    private Label _kpiPeriod_title;
    private Panel _kpiPeriod_accent;
    private Label _kpiCash_sub;
    private Label _kpiCash_title;
    private Panel _kpiCash_accent;
    private Label _kpiQr_sub;
    private Label _kpiQr_title;
    private Panel _kpiQr_accent;
    private Panel chartSpacer2;
    private Panel chartSpacer1;
}

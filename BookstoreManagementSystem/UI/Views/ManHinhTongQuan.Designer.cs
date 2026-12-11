#nullable enable
namespace BookstoreManagementSystem.UI.Views;

public sealed partial class DashboardView
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _topBar = null!;
    private System.Windows.Forms.Label _lblSubtitle = null!;
    private System.Windows.Forms.Button _btnRefresh = null!;
    private System.Windows.Forms.TableLayoutPanel _kpiGrid = null!;
    private System.Windows.Forms.Panel _kpiTitles = null!;
    private System.Windows.Forms.Label _lblKpiTitlesTitle = null!;
    private System.Windows.Forms.Label _lblKpiTitlesValue = null!;
    private System.Windows.Forms.Label _lblKpiTitlesSub = null!;
    private System.Windows.Forms.Panel _kpiCopies = null!;
    private System.Windows.Forms.Label _lblKpiCopiesTitle = null!;
    private System.Windows.Forms.Label _lblKpiCopiesValue = null!;
    private System.Windows.Forms.Label _lblKpiCopiesSub = null!;
    private System.Windows.Forms.Panel _kpiAvailable = null!;
    private System.Windows.Forms.Label _lblKpiAvailableTitle = null!;
    private System.Windows.Forms.Label _lblKpiAvailableValue = null!;
    private System.Windows.Forms.Label _lblKpiAvailableSub = null!;
    private System.Windows.Forms.Panel _kpiCustomers = null!;
    private System.Windows.Forms.Label _lblKpiCustomersTitle = null!;
    private System.Windows.Forms.Label _lblKpiCustomersValue = null!;
    private System.Windows.Forms.Label _lblKpiCustomersSub = null!;
    private System.Windows.Forms.Panel _kpiRevenueToday = null!;
    private System.Windows.Forms.Label _lblKpiRevenueTodayTitle = null!;
    private System.Windows.Forms.Label _lblKpiRevenueTodayValue = null!;
    private System.Windows.Forms.Label _lblKpiRevenueTodaySub = null!;
    private System.Windows.Forms.Panel _kpiRevenueMonth = null!;
    private System.Windows.Forms.Label _lblKpiRevenueMonthTitle = null!;
    private System.Windows.Forms.Label _lblKpiRevenueMonthValue = null!;
    private System.Windows.Forms.Label _lblKpiRevenueMonthSub = null!;
    private System.Windows.Forms.TableLayoutPanel _chartGrid = null!;
    private System.Windows.Forms.Panel _chartMonthly = null!;
    private System.Windows.Forms.Panel _chartTopBooks = null!;
    private System.Windows.Forms.Panel _chartCategories = null!;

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
        this._topBar = new System.Windows.Forms.Panel();
        this._lblSubtitle = new System.Windows.Forms.Label();
        this._btnRefresh = new System.Windows.Forms.Button();
        this._kpiGrid = new System.Windows.Forms.TableLayoutPanel();
        this._kpiTitles = new System.Windows.Forms.Panel();
        this._lblKpiTitlesTitle = new System.Windows.Forms.Label();
        this._lblKpiTitlesValue = new System.Windows.Forms.Label();
        this._lblKpiTitlesSub = new System.Windows.Forms.Label();
        this._kpiCopies = new System.Windows.Forms.Panel();
        this._lblKpiCopiesTitle = new System.Windows.Forms.Label();
        this._lblKpiCopiesValue = new System.Windows.Forms.Label();
        this._lblKpiCopiesSub = new System.Windows.Forms.Label();
        this._kpiAvailable = new System.Windows.Forms.Panel();
        this._lblKpiAvailableTitle = new System.Windows.Forms.Label();
        this._lblKpiAvailableValue = new System.Windows.Forms.Label();
        this._lblKpiAvailableSub = new System.Windows.Forms.Label();
        this._kpiCustomers = new System.Windows.Forms.Panel();
        this._lblKpiCustomersTitle = new System.Windows.Forms.Label();
        this._lblKpiCustomersValue = new System.Windows.Forms.Label();
        this._lblKpiCustomersSub = new System.Windows.Forms.Label();
        this._kpiRevenueToday = new System.Windows.Forms.Panel();
        this._lblKpiRevenueTodayTitle = new System.Windows.Forms.Label();
        this._lblKpiRevenueTodayValue = new System.Windows.Forms.Label();
        this._lblKpiRevenueTodaySub = new System.Windows.Forms.Label();
        this._kpiRevenueMonth = new System.Windows.Forms.Panel();
        this._lblKpiRevenueMonthTitle = new System.Windows.Forms.Label();
        this._lblKpiRevenueMonthValue = new System.Windows.Forms.Label();
        this._lblKpiRevenueMonthSub = new System.Windows.Forms.Label();
        this._chartGrid = new System.Windows.Forms.TableLayoutPanel();
        this._chartMonthly = new System.Windows.Forms.Panel();
        this._chartTopBooks = new System.Windows.Forms.Panel();
        this._chartCategories = new System.Windows.Forms.Panel();

        this._topBar.SuspendLayout();
        this._kpiGrid.SuspendLayout();
        this._kpiTitles.SuspendLayout();
        this._kpiCopies.SuspendLayout();
        this._kpiAvailable.SuspendLayout();
        this._kpiCustomers.SuspendLayout();
        this._kpiRevenueToday.SuspendLayout();
        this._kpiRevenueMonth.SuspendLayout();
        this._chartGrid.SuspendLayout();
        this.SuspendLayout();

        //
        // _topBar
        //
        this._topBar.Controls.Add(this._lblSubtitle);
        this._topBar.Controls.Add(this._btnRefresh);
        this._topBar.Dock = System.Windows.Forms.DockStyle.Top;
        this._topBar.Location = new System.Drawing.Point(0, 0);
        this._topBar.Name = "_topBar";
        this._topBar.Size = new System.Drawing.Size(960, 44);
        this._topBar.TabIndex = 0;

        //
        // _lblSubtitle
        //
        this._lblSubtitle.Dock = System.Windows.Forms.DockStyle.Left;
        this._lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
        this._lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblSubtitle.Location = new System.Drawing.Point(0, 0);
        this._lblSubtitle.Name = "_lblSubtitle";
        this._lblSubtitle.Size = new System.Drawing.Size(620, 44);
        this._lblSubtitle.TabIndex = 0;
        this._lblSubtitle.Text = "Tổng quan hoạt động kinh doanh nhà sách theo thời gian thực";
        this._lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblSubtitle.UseMnemonic = false;

        //
        // _btnRefresh
        //
        this._btnRefresh.BackColor = System.Drawing.Color.White;
        this._btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnRefresh.Dock = System.Windows.Forms.DockStyle.Right;
        this._btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnRefresh.FlatAppearance.BorderSize = 1;
        this._btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
        this._btnRefresh.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnRefresh.Location = new System.Drawing.Point(820, 0);
        this._btnRefresh.Name = "_btnRefresh";
        this._btnRefresh.Size = new System.Drawing.Size(140, 44);
        this._btnRefresh.TabIndex = 1;
        this._btnRefresh.Text = "Làm mới số liệu";
        this._btnRefresh.UseMnemonic = false;
        this._btnRefresh.UseVisualStyleBackColor = false;
        this._btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

        //
        // _kpiGrid
        //
        this._kpiGrid.ColumnCount = 3;
        this._kpiGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
        this._kpiGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
        this._kpiGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
        this._kpiGrid.Controls.Add(this._kpiTitles, 0, 0);
        this._kpiGrid.Controls.Add(this._kpiCopies, 1, 0);
        this._kpiGrid.Controls.Add(this._kpiAvailable, 2, 0);
        this._kpiGrid.Controls.Add(this._kpiCustomers, 0, 1);
        this._kpiGrid.Controls.Add(this._kpiRevenueToday, 1, 1);
        this._kpiGrid.Controls.Add(this._kpiRevenueMonth, 2, 1);
        this._kpiGrid.Dock = System.Windows.Forms.DockStyle.Top;
        this._kpiGrid.Location = new System.Drawing.Point(0, 44);
        this._kpiGrid.Margin = new System.Windows.Forms.Padding(0, 8, 0, 12);
        this._kpiGrid.Name = "_kpiGrid";
        this._kpiGrid.RowCount = 2;
        this._kpiGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this._kpiGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this._kpiGrid.Size = new System.Drawing.Size(960, 248);
        this._kpiGrid.TabIndex = 1;

        // _kpiTitles
        this._kpiTitles.BackColor = System.Drawing.Color.White;
        this._kpiTitles.Controls.Add(this._lblKpiTitlesValue);
        this._kpiTitles.Controls.Add(this._lblKpiTitlesSub);
        this._kpiTitles.Controls.Add(this._lblKpiTitlesTitle);
        this._kpiTitles.Dock = System.Windows.Forms.DockStyle.Fill;
        this._kpiTitles.Location = new System.Drawing.Point(0, 4);
        this._kpiTitles.Margin = new System.Windows.Forms.Padding(0, 4, 6, 8);
        this._kpiTitles.Name = "_kpiTitles";
        this._kpiTitles.Padding = new System.Windows.Forms.Padding(14, 10, 12, 9);
        this._kpiTitles.Size = new System.Drawing.Size(314, 112);
        this._kpiTitles.TabIndex = 0;
        this._kpiTitles.Resize += new System.EventHandler(this.KpiCard_Resize);

        this._lblKpiTitlesTitle.AutoEllipsis = true;
        this._lblKpiTitlesTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblKpiTitlesTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
        this._lblKpiTitlesTitle.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblKpiTitlesTitle.Name = "_lblKpiTitlesTitle";
        this._lblKpiTitlesTitle.Size = new System.Drawing.Size(288, 17);
        this._lblKpiTitlesTitle.Text = "Tổng số đầu sách";
        this._lblKpiTitlesTitle.UseMnemonic = false;

        this._lblKpiTitlesValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblKpiTitlesValue.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
        this._lblKpiTitlesValue.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblKpiTitlesValue.Name = "_lblKpiTitlesValue";
        this._lblKpiTitlesValue.Size = new System.Drawing.Size(288, 60);
        this._lblKpiTitlesValue.Text = "0";
        this._lblKpiTitlesValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblKpiTitlesValue.UseMnemonic = false;

        this._lblKpiTitlesSub.AutoEllipsis = true;
        this._lblKpiTitlesSub.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._lblKpiTitlesSub.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular);
        this._lblKpiTitlesSub.ForeColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._lblKpiTitlesSub.Name = "_lblKpiTitlesSub";
        this._lblKpiTitlesSub.Size = new System.Drawing.Size(288, 16);
        this._lblKpiTitlesSub.Text = "Đầu sách trong cửa hàng";
        this._lblKpiTitlesSub.UseMnemonic = false;

        // _kpiCopies
        this._kpiCopies.BackColor = System.Drawing.Color.White;
        this._kpiCopies.Controls.Add(this._lblKpiCopiesValue);
        this._kpiCopies.Controls.Add(this._lblKpiCopiesSub);
        this._kpiCopies.Controls.Add(this._lblKpiCopiesTitle);
        this._kpiCopies.Dock = System.Windows.Forms.DockStyle.Fill;
        this._kpiCopies.Location = new System.Drawing.Point(326, 4);
        this._kpiCopies.Margin = new System.Windows.Forms.Padding(6, 4, 6, 8);
        this._kpiCopies.Name = "_kpiCopies";
        this._kpiCopies.Padding = new System.Windows.Forms.Padding(14, 10, 12, 9);
        this._kpiCopies.Size = new System.Drawing.Size(308, 112);
        this._kpiCopies.TabIndex = 1;
        this._kpiCopies.Resize += new System.EventHandler(this.KpiCard_Resize);

        this._lblKpiCopiesTitle.AutoEllipsis = true;
        this._lblKpiCopiesTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblKpiCopiesTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
        this._lblKpiCopiesTitle.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblKpiCopiesTitle.Name = "_lblKpiCopiesTitle";
        this._lblKpiCopiesTitle.Size = new System.Drawing.Size(282, 17);
        this._lblKpiCopiesTitle.Text = "Tổng số bản sách";
        this._lblKpiCopiesTitle.UseMnemonic = false;

        this._lblKpiCopiesValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblKpiCopiesValue.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
        this._lblKpiCopiesValue.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblKpiCopiesValue.Name = "_lblKpiCopiesValue";
        this._lblKpiCopiesValue.Size = new System.Drawing.Size(282, 60);
        this._lblKpiCopiesValue.Text = "0";
        this._lblKpiCopiesValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblKpiCopiesValue.UseMnemonic = false;

        this._lblKpiCopiesSub.AutoEllipsis = true;
        this._lblKpiCopiesSub.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._lblKpiCopiesSub.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular);
        this._lblKpiCopiesSub.ForeColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._lblKpiCopiesSub.Name = "_lblKpiCopiesSub";
        this._lblKpiCopiesSub.Size = new System.Drawing.Size(282, 16);
        this._lblKpiCopiesSub.Text = "Tổng số lượng lưu kho";
        this._lblKpiCopiesSub.UseMnemonic = false;

        // _kpiAvailable
        this._kpiAvailable.BackColor = System.Drawing.Color.White;
        this._kpiAvailable.Controls.Add(this._lblKpiAvailableValue);
        this._kpiAvailable.Controls.Add(this._lblKpiAvailableSub);
        this._kpiAvailable.Controls.Add(this._lblKpiAvailableTitle);
        this._kpiAvailable.Dock = System.Windows.Forms.DockStyle.Fill;
        this._kpiAvailable.Location = new System.Drawing.Point(646, 4);
        this._kpiAvailable.Margin = new System.Windows.Forms.Padding(6, 4, 0, 8);
        this._kpiAvailable.Name = "_kpiAvailable";
        this._kpiAvailable.Padding = new System.Windows.Forms.Padding(14, 10, 12, 9);
        this._kpiAvailable.Size = new System.Drawing.Size(314, 112);
        this._kpiAvailable.TabIndex = 2;
        this._kpiAvailable.Resize += new System.EventHandler(this.KpiCard_Resize);

        this._lblKpiAvailableTitle.AutoEllipsis = true;
        this._lblKpiAvailableTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblKpiAvailableTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
        this._lblKpiAvailableTitle.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblKpiAvailableTitle.Name = "_lblKpiAvailableTitle";
        this._lblKpiAvailableTitle.Size = new System.Drawing.Size(288, 17);
        this._lblKpiAvailableTitle.Text = "Sách sẵn sàng bán";
        this._lblKpiAvailableTitle.UseMnemonic = false;

        this._lblKpiAvailableValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblKpiAvailableValue.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
        this._lblKpiAvailableValue.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblKpiAvailableValue.Name = "_lblKpiAvailableValue";
        this._lblKpiAvailableValue.Size = new System.Drawing.Size(288, 60);
        this._lblKpiAvailableValue.Text = "0";
        this._lblKpiAvailableValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblKpiAvailableValue.UseMnemonic = false;

        this._lblKpiAvailableSub.AutoEllipsis = true;
        this._lblKpiAvailableSub.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._lblKpiAvailableSub.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular);
        this._lblKpiAvailableSub.ForeColor = System.Drawing.Color.FromArgb(177, 211, 190);
        this._lblKpiAvailableSub.Name = "_lblKpiAvailableSub";
        this._lblKpiAvailableSub.Size = new System.Drawing.Size(288, 16);
        this._lblKpiAvailableSub.Text = "Còn trong kho";
        this._lblKpiAvailableSub.UseMnemonic = false;

        // _kpiCustomers
        this._kpiCustomers.BackColor = System.Drawing.Color.White;
        this._kpiCustomers.Controls.Add(this._lblKpiCustomersValue);
        this._kpiCustomers.Controls.Add(this._lblKpiCustomersSub);
        this._kpiCustomers.Controls.Add(this._lblKpiCustomersTitle);
        this._kpiCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
        this._kpiCustomers.Location = new System.Drawing.Point(0, 128);
        this._kpiCustomers.Margin = new System.Windows.Forms.Padding(0, 4, 6, 8);
        this._kpiCustomers.Name = "_kpiCustomers";
        this._kpiCustomers.Padding = new System.Windows.Forms.Padding(14, 10, 12, 9);
        this._kpiCustomers.Size = new System.Drawing.Size(314, 112);
        this._kpiCustomers.TabIndex = 3;
        this._kpiCustomers.Resize += new System.EventHandler(this.KpiCard_Resize);

        this._lblKpiCustomersTitle.AutoEllipsis = true;
        this._lblKpiCustomersTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblKpiCustomersTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
        this._lblKpiCustomersTitle.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblKpiCustomersTitle.Name = "_lblKpiCustomersTitle";
        this._lblKpiCustomersTitle.Size = new System.Drawing.Size(288, 17);
        this._lblKpiCustomersTitle.Text = "Tổng số khách hàng";
        this._lblKpiCustomersTitle.UseMnemonic = false;

        this._lblKpiCustomersValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblKpiCustomersValue.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
        this._lblKpiCustomersValue.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblKpiCustomersValue.Name = "_lblKpiCustomersValue";
        this._lblKpiCustomersValue.Size = new System.Drawing.Size(288, 60);
        this._lblKpiCustomersValue.Text = "0";
        this._lblKpiCustomersValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblKpiCustomersValue.UseMnemonic = false;

        this._lblKpiCustomersSub.AutoEllipsis = true;
        this._lblKpiCustomersSub.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._lblKpiCustomersSub.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular);
        this._lblKpiCustomersSub.ForeColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._lblKpiCustomersSub.Name = "_lblKpiCustomersSub";
        this._lblKpiCustomersSub.Size = new System.Drawing.Size(288, 16);
        this._lblKpiCustomersSub.Text = "Thành viên tích điểm";
        this._lblKpiCustomersSub.UseMnemonic = false;

        // _kpiRevenueToday
        this._kpiRevenueToday.BackColor = System.Drawing.Color.White;
        this._kpiRevenueToday.Controls.Add(this._lblKpiRevenueTodayValue);
        this._kpiRevenueToday.Controls.Add(this._lblKpiRevenueTodaySub);
        this._kpiRevenueToday.Controls.Add(this._lblKpiRevenueTodayTitle);
        this._kpiRevenueToday.Dock = System.Windows.Forms.DockStyle.Fill;
        this._kpiRevenueToday.Location = new System.Drawing.Point(326, 128);
        this._kpiRevenueToday.Margin = new System.Windows.Forms.Padding(6, 4, 6, 8);
        this._kpiRevenueToday.Name = "_kpiRevenueToday";
        this._kpiRevenueToday.Padding = new System.Windows.Forms.Padding(14, 10, 12, 9);
        this._kpiRevenueToday.Size = new System.Drawing.Size(308, 112);
        this._kpiRevenueToday.TabIndex = 4;
        this._kpiRevenueToday.Resize += new System.EventHandler(this.KpiCard_Resize);

        this._lblKpiRevenueTodayTitle.AutoEllipsis = true;
        this._lblKpiRevenueTodayTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblKpiRevenueTodayTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
        this._lblKpiRevenueTodayTitle.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblKpiRevenueTodayTitle.Name = "_lblKpiRevenueTodayTitle";
        this._lblKpiRevenueTodayTitle.Size = new System.Drawing.Size(282, 17);
        this._lblKpiRevenueTodayTitle.Text = "Doanh thu hôm nay";
        this._lblKpiRevenueTodayTitle.UseMnemonic = false;

        this._lblKpiRevenueTodayValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblKpiRevenueTodayValue.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
        this._lblKpiRevenueTodayValue.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblKpiRevenueTodayValue.Name = "_lblKpiRevenueTodayValue";
        this._lblKpiRevenueTodayValue.Size = new System.Drawing.Size(282, 60);
        this._lblKpiRevenueTodayValue.Text = "0 đ";
        this._lblKpiRevenueTodayValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblKpiRevenueTodayValue.UseMnemonic = false;

        this._lblKpiRevenueTodaySub.AutoEllipsis = true;
        this._lblKpiRevenueTodaySub.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._lblKpiRevenueTodaySub.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular);
        this._lblKpiRevenueTodaySub.ForeColor = System.Drawing.Color.FromArgb(248, 210, 169);
        this._lblKpiRevenueTodaySub.Name = "_lblKpiRevenueTodaySub";
        this._lblKpiRevenueTodaySub.Size = new System.Drawing.Size(282, 16);
        this._lblKpiRevenueTodaySub.Text = "Đơn hàng trong ngày";
        this._lblKpiRevenueTodaySub.UseMnemonic = false;

        // _kpiRevenueMonth
        this._kpiRevenueMonth.BackColor = System.Drawing.Color.White;
        this._kpiRevenueMonth.Controls.Add(this._lblKpiRevenueMonthValue);
        this._kpiRevenueMonth.Controls.Add(this._lblKpiRevenueMonthSub);
        this._kpiRevenueMonth.Controls.Add(this._lblKpiRevenueMonthTitle);
        this._kpiRevenueMonth.Dock = System.Windows.Forms.DockStyle.Fill;
        this._kpiRevenueMonth.Location = new System.Drawing.Point(646, 128);
        this._kpiRevenueMonth.Margin = new System.Windows.Forms.Padding(6, 4, 0, 8);
        this._kpiRevenueMonth.Name = "_kpiRevenueMonth";
        this._kpiRevenueMonth.Padding = new System.Windows.Forms.Padding(14, 10, 12, 9);
        this._kpiRevenueMonth.Size = new System.Drawing.Size(314, 112);
        this._kpiRevenueMonth.TabIndex = 5;
        this._kpiRevenueMonth.Resize += new System.EventHandler(this.KpiCard_Resize);

        this._lblKpiRevenueMonthTitle.AutoEllipsis = true;
        this._lblKpiRevenueMonthTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblKpiRevenueMonthTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
        this._lblKpiRevenueMonthTitle.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblKpiRevenueMonthTitle.Name = "_lblKpiRevenueMonthTitle";
        this._lblKpiRevenueMonthTitle.Size = new System.Drawing.Size(288, 17);
        this._lblKpiRevenueMonthTitle.Text = "Doanh thu tháng này";
        this._lblKpiRevenueMonthTitle.UseMnemonic = false;

        this._lblKpiRevenueMonthValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblKpiRevenueMonthValue.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
        this._lblKpiRevenueMonthValue.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblKpiRevenueMonthValue.Name = "_lblKpiRevenueMonthValue";
        this._lblKpiRevenueMonthValue.Size = new System.Drawing.Size(288, 60);
        this._lblKpiRevenueMonthValue.Text = "0 đ";
        this._lblKpiRevenueMonthValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._lblKpiRevenueMonthValue.UseMnemonic = false;

        this._lblKpiRevenueMonthSub.AutoEllipsis = true;
        this._lblKpiRevenueMonthSub.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._lblKpiRevenueMonthSub.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular);
        this._lblKpiRevenueMonthSub.ForeColor = System.Drawing.Color.FromArgb(177, 211, 190);
        this._lblKpiRevenueMonthSub.Name = "_lblKpiRevenueMonthSub";
        this._lblKpiRevenueMonthSub.Size = new System.Drawing.Size(288, 16);
        this._lblKpiRevenueMonthSub.Text = "Tổng thu tháng hiện tại";
        this._lblKpiRevenueMonthSub.UseMnemonic = false;

        //
        // _chartGrid
        //
        this._chartGrid.ColumnCount = 2;
        this._chartGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this._chartGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this._chartGrid.Controls.Add(this._chartMonthly, 0, 0);
        this._chartGrid.Controls.Add(this._chartTopBooks, 1, 0);
        this._chartGrid.Controls.Add(this._chartCategories, 0, 1);
        this._chartGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        this._chartGrid.Location = new System.Drawing.Point(0, 292);
        this._chartGrid.MinimumSize = new System.Drawing.Size(0, 480);
        this._chartGrid.Name = "_chartGrid";
        this._chartGrid.RowCount = 2;
        this._chartGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this._chartGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this._chartGrid.Size = new System.Drawing.Size(960, 480);
        this._chartGrid.TabIndex = 2;

        // _chartMonthly
        this._chartMonthly.BackColor = System.Drawing.Color.White;
        this._chartMonthly.Dock = System.Windows.Forms.DockStyle.Fill;
        this._chartMonthly.Location = new System.Drawing.Point(0, 0);
        this._chartMonthly.Margin = new System.Windows.Forms.Padding(0, 0, 10, 10);
        this._chartMonthly.Name = "_chartMonthly";
        this._chartMonthly.Size = new System.Drawing.Size(470, 230);
        this._chartMonthly.TabIndex = 0;
        this._chartMonthly.Paint += new System.Windows.Forms.PaintEventHandler(this.ChartMonthly_Paint);

        // _chartTopBooks
        this._chartTopBooks.BackColor = System.Drawing.Color.White;
        this._chartTopBooks.Dock = System.Windows.Forms.DockStyle.Fill;
        this._chartTopBooks.Location = new System.Drawing.Point(480, 0);
        this._chartTopBooks.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
        this._chartTopBooks.Name = "_chartTopBooks";
        this._chartTopBooks.Size = new System.Drawing.Size(480, 230);
        this._chartTopBooks.TabIndex = 1;
        this._chartTopBooks.Paint += new System.Windows.Forms.PaintEventHandler(this.ChartTopBooks_Paint);

        // _chartCategories
        this._chartCategories.BackColor = System.Drawing.Color.White;
        this._chartCategories.Dock = System.Windows.Forms.DockStyle.Fill;
        this._chartCategories.Location = new System.Drawing.Point(0, 240);
        this._chartCategories.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
        this._chartCategories.Name = "_chartCategories";
        this._chartCategories.Size = new System.Drawing.Size(470, 240);
        this._chartCategories.TabIndex = 2;
        this._chartCategories.Paint += new System.Windows.Forms.PaintEventHandler(this.ChartCategories_Paint);

        //
        // DashboardView
        //
        this.AutoScroll = true;
        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.Controls.Add(this._chartGrid);
        this.Controls.Add(this._kpiGrid);
        this.Controls.Add(this._topBar);
        this.Name = "DashboardView";
        this.Size = new System.Drawing.Size(960, 772);
        this.Load += new System.EventHandler(this.DashboardView_Load);

        this._topBar.ResumeLayout(false);
        this._kpiGrid.ResumeLayout(false);
        this._kpiTitles.ResumeLayout(false);
        this._kpiCopies.ResumeLayout(false);
        this._kpiAvailable.ResumeLayout(false);
        this._kpiCustomers.ResumeLayout(false);
        this._kpiRevenueToday.ResumeLayout(false);
        this._kpiRevenueMonth.ResumeLayout(false);
        this._chartGrid.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}

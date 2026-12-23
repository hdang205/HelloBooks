using System.Diagnostics;
using System.ComponentModel;
using System.Reflection;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class ManagerDashboardView : UserControl
{
    private ManagerReportRepository? _mgrRepo;
    private DashboardRepository? _dashRepo;
    private ManagerReportRepository MgrRepo => _mgrRepo ??= new ManagerReportRepository();
    private DashboardRepository DashRepo => _dashRepo ??= new DashboardRepository();

    private List<ChartPoint> _revenueData = new();
    private List<ChartPoint> _topBooksData = new();
    private int _currentLayoutTier = -1;
    private bool _loaded;
    private bool _isLoading;
    private bool _firstDataLoaded;
    private readonly Label _loadingState;
    private readonly System.Windows.Forms.Timer _resizeLayoutTimer;

    public ManagerDashboardView()
    {
        InitializeComponent();
        DoubleBuffered = true;
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);
        UpdateStyles();
        EnableDoubleBuffering(this);

        _loadingState = new Label
        {
            Text = "Đang tải dữ liệu tổng quan...",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = AppTheme.FontSubtitle,
            ForeColor = AppTheme.TextSecondary,
            BackColor = Color.White
        };

        // Keep the whole dashboard hidden until the first layout (at the final
        // size, after the shell has applied its responsive sidebar) and the
        // first data load have both finished. Showing it earlier is what
        // produced the half-width, smeared-cards first paint in the video:
        // the view is created at its designer size (1220px), laid out, then
        // resized to the maximised content area and reflowed a second time.
        if (!IsInDesignMode())
        {
            _stackPanel.Visible = false;
            Controls.Add(_loadingState);
            _loadingState.BringToFront();
        }

        _chartRevenue.Resize += (_, _) => _chartRevenue.Invalidate();
        _chartTopBooks.Resize += (_, _) => _chartTopBooks.Invalidate();

        // Coalesce a burst of Resize events (maximise, sidebar collapse)
        // into a single reflow instead of clearing/re-adding every KPI
        // card on each intermediate size.
        _resizeLayoutTimer = new System.Windows.Forms.Timer { Interval = 75 };
        _resizeLayoutTimer.Tick += (_, _) =>
        {
            _resizeLayoutTimer.Stop();
            ApplyResponsiveLayout();
        };
        Disposed += (_, _) =>
        {
            _resizeLayoutTimer.Stop();
            _resizeLayoutTimer.Dispose();
        };

        Load += ManagerDashboardView_Load;
        Resize += ManagerDashboardView_Resize;
    }

    // DoubleBuffered on the UserControl only buffers its own surface; every
    // child Panel/Label is a separate window handle and still repaints (and
    // smears its accent line / text) on its own during a resize.
    private static void EnableDoubleBuffering(Control root)
    {
        var doubleBuffered = typeof(Control).GetProperty(
            "DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
        foreach (Control child in root.Controls)
        {
            if (child is Panel or Label)
                doubleBuffered?.SetValue(child, true);
            EnableDoubleBuffering(child);
        }
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void ManagerDashboardView_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(ModuleCodes.ManagerDashboard, PermissionActions.View);
        ApplyResponsiveLayout();
        _cboPreset.SelectedIndex = 2; // Tháng này -> calls ApplyPreset -> LoadData
    }

    private void ManagerDashboardView_Resize(object? sender, EventArgs e)
    {
        if (!_loaded || IsInDesignMode()) return;
        _resizeLayoutTimer.Stop();
        _resizeLayoutTimer.Start();
    }

    private void _cboPreset_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        ApplyPreset();
    }

    private async void _btnApply_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        await LoadDataAsync();
    }

    private void _chartRevenue_Paint(object? sender, PaintEventArgs e)
    {
        BarChartPanel.Render(
            e.Graphics,
            _chartRevenue.Width,
            _chartRevenue.Height,
            "Doanh thu 6 tháng gần nhất",
            _revenueData,
            AppTheme.AccentBlue,
            horizontal: false);
    }

    private void _chartTopBooks_Paint(object? sender, PaintEventArgs e)
    {
        DonutChartPanel.Render(
            e.Graphics,
            _chartTopBooks.Width,
            _chartTopBooks.Height,
            "Top 5 sách bán chạy",
            _topBooksData);
    }

    private void ApplyResponsiveLayout()
    {
        int w = ClientSize.Width;
        if (w <= 0) w = 1320;

        int tier = w >= 1240 ? 4 :
                   w >= 1150 ? 3 :
                   w >= 1060 ? 2 :
                   w >= 900 ? 1 : 0;

        if (tier == _currentLayoutTier) return;
        _currentLayoutTier = tier;

        int salesCols = tier switch { 4 => 4, 3 => 4, 2 => 3, 1 => 3, _ => 2 };
        int khoCols = tier switch { 4 => 4, 3 => 4, 2 => 4, 1 => 3, _ => 2 };
        int accCols = tier switch { 4 => 3, 3 => 3, 2 => 3, 1 => 3, _ => 2 };
        int hrCols = tier switch { 4 => 5, 3 => 5, 2 => 3, 1 => 3, _ => 2 };
        int chartCols = tier >= 3 ? 2 : 1;
        int cardHeight = tier >= 4 ? 76 : (tier == 3 ? 72 : 68);
        int gap = tier >= 4 ? 8 : 6;

        _stackPanel.SuspendLayout();
        try
        {
            ReflowGroupCard(_secSales, _gridSales, salesCols, cardHeight, gap,
                _kpiSalesToday, _kpiSalesMonth, _kpiTotalOrders, _kpiBooksSold, _kpiCash, _kpiTransfer, _kpiPaidOrders);
            ReflowGroupCard(_secKho, _gridKho, khoCols, cardHeight, gap,
                _kpiTitles, _kpiStockQty, _kpiLowStock, _kpiOutStock, _kpiStockValue, _kpiImports, _kpiExports, _kpiAudits);
            ReflowGroupCard(_secAcc, _gridAcc, accCols, cardHeight, gap,
                _kpiReceipts, _kpiPayments, _kpiAp, _kpiAr, _kpiOpExp, _kpiProfit);
            ReflowGroupCard(_secHr, _gridHr, hrCols, cardHeight, gap,
                _kpiStaffTotal, _kpiAccActive, _kpiSalesAcc, _kpiKhoAcc, _kpiKtAcc);

            _spacer1.Height = _spacer2.Height = _spacer3.Height = _spacer4.Height = _spacer5.Height = gap;
            ReflowChartsGrid(chartCols, gap);
        }
        finally
        {
            // One layout pass for the whole stack. The per-grid
            // ResumeLayout(false) calls below must not force their own
            // layout/paint while the stack is still suspended.
            _stackPanel.ResumeLayout(true);
        }
    }

    private static void ReflowGroupCard(Panel container, TableLayoutPanel grid, int columnsPerRow, int cardHeight, int rowGap, params Panel[] cards)
    {
        int rowCount = (int)Math.Ceiling(cards.Length / (double)columnsPerRow);
        int gridHeight = rowCount * cardHeight + Math.Max(0, rowCount - 1) * rowGap;
        container.Height = 26 + gridHeight + 18;

        grid.SuspendLayout();
        grid.Controls.Clear();
        grid.ColumnStyles.Clear();
        grid.RowStyles.Clear();
        grid.ColumnCount = columnsPerRow;
        grid.RowCount = rowCount;

        for (int c = 0; c < columnsPerRow; c++)
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columnsPerRow));
        for (int r = 0; r < rowCount; r++)
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, cardHeight + (r < rowCount - 1 ? rowGap : 0)));

        for (int i = 0; i < cards.Length; i++)
        {
            int col = i % columnsPerRow;
            int row = i / columnsPerRow;
            cards[i].Dock = DockStyle.Fill;
            cards[i].Margin = new Padding(0, 0, col < columnsPerRow - 1 ? rowGap : 0, row < rowCount - 1 ? rowGap : 0);
            grid.Controls.Add(cards[i], col, row);
        }
        grid.ResumeLayout(false);
    }

    private void ReflowChartsGrid(int chartCols, int gap)
    {
        _chartsPanel.SuspendLayout();
        _chartsPanel.Controls.Clear();
        _chartsPanel.ColumnStyles.Clear();
        _chartsPanel.RowStyles.Clear();

        if (chartCols == 2)
        {
            _chartsPanel.Height = 256;
            _chartsPanel.ColumnCount = 2;
            _chartsPanel.RowCount = 1;
            _chartsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
            _chartsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
            _chartsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            _chartRevenue.Margin = new Padding(0, 0, gap + 2, 0);
            _chartTopBooks.Margin = new Padding(0);
            _chartsPanel.Controls.Add(_chartRevenue, 0, 0);
            _chartsPanel.Controls.Add(_chartTopBooks, 1, 0);
        }
        else
        {
            _chartsPanel.Height = 468;
            _chartsPanel.ColumnCount = 1;
            _chartsPanel.RowCount = 2;
            _chartsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            _chartsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 230));
            _chartsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 230));
            _chartRevenue.Margin = new Padding(0, 0, 0, gap);
            _chartTopBooks.Margin = new Padding(0);
            _chartsPanel.Controls.Add(_chartRevenue, 0, 0);
            _chartsPanel.Controls.Add(_chartTopBooks, 0, 1);
        }
        _chartsPanel.ResumeLayout(false);
    }

    private void ApplyPreset()
    {
        DateTime today = DateTime.Today;
        switch (_cboPreset.SelectedItem?.ToString())
        {
            case "Hôm nay":
                _dtpFrom.Value = today;
                _dtpTo.Value = today;
                break;
            case "7 ngày gần nhất":
                _dtpFrom.Value = today.AddDays(-6);
                _dtpTo.Value = today;
                break;
            case "Tháng này":
                _dtpFrom.Value = new DateTime(today.Year, today.Month, 1);
                _dtpTo.Value = today;
                break;
            case "Tháng trước":
                var firstPrev = new DateTime(today.Year, today.Month, 1).AddMonths(-1);
                _dtpFrom.Value = firstPrev;
                _dtpTo.Value = firstPrev.AddMonths(1).AddDays(-1);
                break;
            case "Năm nay":
                _dtpFrom.Value = new DateTime(today.Year, 1, 1);
                _dtpTo.Value = today;
                break;
            default:
                return;
        }
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (_dtpFrom.Value.Date > _dtpTo.Value.Date)
        {
            MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_isLoading || IsDisposed)
            return;

        _isLoading = true;
        var timer = Stopwatch.StartNew();
        if (!_firstDataLoaded)
        {
            _stackPanel.Visible = false;
            _loadingState.Text = "Đang tải dữ liệu tổng quan...";
            _loadingState.Visible = true;
            _loadingState.BringToFront();
        }
        // On a filter change keep the previous figures on screen instead
        // of blanking the dashboard again.
        UseWaitCursor = true;
        SetFilterControlsEnabled(false);

        var managerRepository = MgrRepo;
        var dashboardRepository = DashRepo;
        DateTime fromDate = _dtpFrom.Value;
        DateTime toDate = _dtpTo.Value;

        try
        {
            var data = await StartupPerformance.MeasureAsync(
                "Manager dashboard database queries",
                () => Task.Run(() =>
                {
                    var stats = managerRepository.GetComprehensiveStats(fromDate, toDate);
                    var revenue = dashboardRepository.GetMonthlyRevenue(6);
                    var topBooks = dashboardRepository.GetTopSellingBooks(fromDate, toDate);
                    return (Stats: stats, Revenue: revenue, TopBooks: topBooks);
                }));

            if (IsDisposed || Disposing)
                return;

            // Settle the layout at the current (final) size while the
            // dashboard is still hidden, so KPI font sizing below uses
            // the real card widths and no reflow is painted.
            _resizeLayoutTimer.Stop();
            ApplyResponsiveLayout();

            var s = data.Stats;

            UpdateKpi(_kpiSalesToday, _lblValSalesToday, _lblSubSalesToday, AppTheme.FormatCurrency(s.RevenueToday));
            UpdateKpi(_kpiSalesMonth, _lblValSalesMonth, null, AppTheme.FormatCurrency(s.RevenuePeriod));
            UpdateKpi(_kpiTotalOrders, _lblValTotalOrders, _lblSubTotalOrders, AppTheme.FormatNumber(s.TotalOrdersCount));
            UpdateKpi(_kpiBooksSold, _lblValBooksSold, _lblSubBooksSold, AppTheme.FormatNumber(s.TotalBooksSold));
            UpdateKpi(_kpiCash, _lblValCash, null, AppTheme.FormatCurrency(s.CashCollected));
            UpdateKpi(_kpiTransfer, _lblValTransfer, null, AppTheme.FormatCurrency(s.TransferCollected));
            UpdateKpi(_kpiPaidOrders, _lblValPaidOrders, null, AppTheme.FormatNumber(s.PaidOrdersCount));

            UpdateKpi(_kpiTitles, _lblValTitles, null, AppTheme.FormatNumber(s.TotalBookTitles));
            UpdateKpi(_kpiStockQty, _lblValStockQty, null, AppTheme.FormatNumber(s.TotalStockCopies));
            UpdateKpi(_kpiLowStock, _lblValLowStock, null, AppTheme.FormatNumber(s.LowStockCount));
            UpdateKpi(_kpiOutStock, _lblValOutStock, null, AppTheme.FormatNumber(s.OutOfStockCount));
            UpdateKpi(_kpiStockValue, _lblValStockValue, null, AppTheme.FormatCurrency(s.InventoryRetailValue));
            UpdateKpi(_kpiImports, _lblValImports, null, AppTheme.FormatNumber(s.ImportsCountPeriod));
            UpdateKpi(_kpiExports, _lblValExports, null, AppTheme.FormatNumber(s.ExportsCountPeriod));
            UpdateKpi(_kpiAudits, _lblValAudits, null, AppTheme.FormatNumber(s.AuditsCountPeriod));

            UpdateKpi(_kpiReceipts, _lblValReceipts, null, AppTheme.FormatCurrency(s.TotalReceiptsPeriod));
            UpdateKpi(_kpiPayments, _lblValPayments, null, AppTheme.FormatCurrency(s.TotalPaymentsPeriod));
            UpdateKpi(_kpiAp, _lblValAp, null, AppTheme.FormatCurrency(s.AccountsPayableTotal));
            UpdateKpi(_kpiAr, _lblValAr, null, AppTheme.FormatCurrency(s.AccountsReceivableTotal));
            UpdateKpi(_kpiOpExp, _lblValOpExp, null, AppTheme.FormatCurrency(s.OperatingExpensesPeriod));
            // EstimatedProfitPeriod already subtracts COGS, but COGS is 0
            // when Books.CostPrice is null/0, which makes profit look equal
            // to revenue. Say so on the card instead of showing a bare
            // figure that reads as real profit.
            _kpiProfit_title.Text = s.HasCostBasisForAllSoldItems
                ? "Lợi nhuận ước tính"
                : "Lợi nhuận ước tính (chưa có giá vốn)";
            UpdateKpi(_kpiProfit, _lblValProfit, null, AppTheme.FormatCurrency(s.EstimatedProfitPeriod));

            UpdateKpi(_kpiStaffTotal, _lblValStaffTotal, null, AppTheme.FormatNumber(s.TotalStaffCount));
            UpdateKpi(_kpiAccActive, _lblValAccActive, null, AppTheme.FormatNumber(s.ActiveAccountsCount));
            UpdateKpi(_kpiSalesAcc, _lblValSalesAcc, null, AppTheme.FormatNumber(s.SalesStaffAccountsCount));
            UpdateKpi(_kpiKhoAcc, _lblValKhoAcc, null, AppTheme.FormatNumber(s.WarehouseStaffAccountsCount));
            UpdateKpi(_kpiKtAcc, _lblValKtAcc, null, AppTheme.FormatNumber(s.AccountantAccountsCount));

            _revenueData = data.Revenue;
            _topBooksData = data.TopBooks;
            _firstDataLoaded = true;
            _stackPanel.Visible = true;
            _loadingState.Visible = false;
            _chartRevenue.Invalidate();
            _chartTopBooks.Invalidate();
        }
        catch (Exception ex)
        {
            StartupPerformance.RecordFailure("Manager dashboard load", ex);
            if (IsDisposed || Disposing)
                return;

            if (!_firstDataLoaded)
            {
                _loadingState.Text = $"Không thể tải dữ liệu tổng quan:\n{ex.Message}";
                _loadingState.Visible = true;
                _loadingState.BringToFront();
            }
            MessageBox.Show($"Không thể tải dữ liệu Dashboard:\n{ex.Message}", "Lỗi truy vấn", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _isLoading = false;
            if (!IsDisposed && !Disposing)
            {
                UseWaitCursor = false;
                SetFilterControlsEnabled(true);
            }
            StartupPerformance.Record("Manager dashboard data load and binding", timer.Elapsed);
        }
    }

    private void SetFilterControlsEnabled(bool enabled)
    {
        _cboPreset.Enabled = enabled;
        _dtpFrom.Enabled = enabled;
        _dtpTo.Enabled = enabled;
        _btnApply.Enabled = enabled;
    }

    private static void UpdateKpi(Panel card, Label lblValue, Label? lblSub, string value, string? subtext = null)
    {
        lblValue.Text = value;
        if (lblSub != null && subtext != null)
        {
            lblSub.Text = subtext;
            lblSub.Visible = !string.IsNullOrWhiteSpace(subtext);
        }
        int availWidth = Math.Max(60, card.Width - card.Padding.Horizontal - 4);
        float[] candidates = [14.5f, 13.5f, 12.5f, 11.5f, 10.5f];
        foreach (float size in candidates)
        {
            using var probeFont = new Font("Segoe UI", size, FontStyle.Bold);
            var measured = TextRenderer.MeasureText(lblValue.Text, probeFont);
            if (measured.Width <= availWidth || size <= 10.5f)
            {
                if (Math.Abs(lblValue.Font.Size - size) > 0.1f)
                    lblValue.Font = new Font("Segoe UI", size, FontStyle.Bold);
                break;
            }
        }
    }

}

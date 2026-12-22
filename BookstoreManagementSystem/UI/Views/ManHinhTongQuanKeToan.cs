using System.Diagnostics;
using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class AccountingDashboardView : UserControl
{
    private AccountingRepository? _repo;
    private AccountingRepository Repo => _repo ??= new AccountingRepository();

    private List<ChartPoint> _dailyData = new();
    private List<ChartPoint> _cashflowData = new();
    private List<ChartPoint> _methodData = new();
    private List<ChartPoint> _expenseData = new();
    private List<ChartPoint> _debtData = new();
    private bool _loaded;
    private bool _isLoading;
    private readonly Label _loadingState;

    public AccountingDashboardView()
    {
        InitializeComponent();
        DoubleBuffered = true;
        _loadingState = new Label
        {
            Text = "Đang tải dữ liệu tổng quan kế toán...",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = AppTheme.FontSubtitle,
            ForeColor = AppTheme.TextSecondary,
            BackColor = Color.White
        };
        Load += AccountingDashboardView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void AccountingDashboardView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        Controls.Add(_loadingState);
        _loadingState.BringToFront();
        SessionContext.RequirePermission(ModuleCodes.AccDashboard, PermissionActions.View);
        _cboPreset.SelectedIndex = 2; // Tháng này -> calls ApplyPreset -> LoadData
    }

    private void _cboPreset_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        ApplyPreset();
    }

    private async void _btnRefresh_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        await LoadDataAsync();
    }

    private void _chartDaily_Paint(object? sender, PaintEventArgs e)
    {
        BarChartPanel.Render(e.Graphics, _chartDaily.Width, _chartDaily.Height, "Doanh thu bán hàng theo ngày", _dailyData, AppTheme.PrimaryRose, horizontal: false);
    }

    private void _chartCashflow_Paint(object? sender, PaintEventArgs e)
    {
        BarChartPanel.Render(e.Graphics, _chartCashflow.Width, _chartCashflow.Height, "Dòng tiền Thu - Chi ròng 6 tháng", _cashflowData, AppTheme.SuccessMint, horizontal: false);
    }

    private void _chartMethod_Paint(object? sender, PaintEventArgs e)
    {
        DonutChartPanel.Render(e.Graphics, _chartMethod.Width, _chartMethod.Height, "Tỷ trọng Tiền mặt / QR", _methodData);
    }

    private void _chartExpense_Paint(object? sender, PaintEventArgs e)
    {
        DonutChartPanel.Render(e.Graphics, _chartExpense.Width, _chartExpense.Height, "Cơ cấu chi phí theo khoản mục", _expenseData);
    }

    private void _chartDebt_Paint(object? sender, PaintEventArgs e)
    {
        BarChartPanel.Render(e.Graphics, _chartDebt.Width, _chartDebt.Height, "Tổng quan công nợ & Đã thanh toán", _debtData, AppTheme.WarningPeach, horizontal: false);
    }

    private void RebuildAllowedKpiCards(List<Panel> visibleCards)
    {
        _kpiHost.SuspendLayout();
        _kpiHost.Controls.Clear();

        if (visibleCards.Count > 0)
        {
            var rows = new List<Control>();
            for (int i = 0; i < visibleCards.Count; i += 4)
            {
                int count = Math.Min(4, visibleCards.Count - i);
                rows.Add(CreateKpiRow(visibleCards.GetRange(i, count).ToArray()));
                if (i + count < visibleCards.Count)
                    rows.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            }
            for (int i = rows.Count - 1; i >= 0; i--)
                _kpiHost.Controls.Add(rows[i]);
        }

        _kpiHost.ResumeLayout(true);
    }

    private void RebuildAllowedCharts(List<Panel> visibleCharts)
    {
        _chartsHost.SuspendLayout();
        _chartsHost.Controls.Clear();

        if (visibleCharts.Count > 0)
        {
            var rows = new List<Control>();
            for (int i = 0; i < visibleCharts.Count; i += 2)
            {
                int count = Math.Min(2, visibleCharts.Count - i);
                var tbl = new TableLayoutPanel { Dock = DockStyle.Top, Height = 260, ColumnCount = count };
                for (int c = 0; c < count; c++)
                {
                    tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / count));
                    var ctrl = visibleCharts[i + c];
                    ctrl.Dock = DockStyle.Fill;
                    ctrl.Margin = c < count - 1 ? new Padding(0, 0, 10, 0) : new Padding(0);
                    tbl.Controls.Add(ctrl, c, 0);
                }
                rows.Add(tbl);
                if (i + count < visibleCharts.Count)
                    rows.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            }
            for (int i = rows.Count - 1; i >= 0; i--)
                _chartsHost.Controls.Add(rows[i]);
        }

        _chartsHost.ResumeLayout(true);
    }

    private static TableLayoutPanel CreateKpiRow(params Panel[] cards)
    {
        var tbl = new TableLayoutPanel { Dock = DockStyle.Top, Height = 106, ColumnCount = cards.Length };
        for (int i = 0; i < cards.Length; i++)
        {
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / cards.Length));
            cards[i].Dock = DockStyle.Fill;
            cards[i].Margin = i < cards.Length - 1 ? new Padding(0, 0, 10, 0) : new Padding(0);
            tbl.Controls.Add(cards[i], i, 0);
        }
        return tbl;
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
        _loadingState.Text = "Đang tải dữ liệu tổng quan kế toán...";
        _loadingState.Visible = true;
        _loadingState.BringToFront();
        SetFilterControlsEnabled(false);

        var accountingRepository = Repo;
        DateTime fromDate = _dtpFrom.Value;
        DateTime toDate = _dtpTo.Value;

        try
        {
            var data = await StartupPerformance.MeasureAsync(
                "Accounting dashboard database queries",
                () => Task.Run(() =>
                {
                    var stats = accountingRepository.GetDashboardStats(fromDate, toDate);
                    var daily = stats.CanViewRevenue
                        ? accountingRepository.GetDailyRevenueChart(fromDate, toDate)
                        : new List<ChartPoint>();
                    var methods = stats.CanViewRevenue
                        ? accountingRepository.GetPaymentMethodDistribution(fromDate, toDate)
                        : new List<ChartPoint>();
                    var expenses = stats.CanViewExpenses
                        ? accountingRepository.GetExpenseByCategoryChart(fromDate, toDate)
                        : new List<ChartPoint>();
                    var cashflow = stats.CanViewReceipts && stats.CanViewExpenses
                        ? accountingRepository.GetMonthlyCashflowChart(6)
                        : new List<ChartPoint>();
                    var debts = stats.CanViewDebts
                        ? accountingRepository.GetDebtOverviewChart()
                        : new List<ChartPoint>();

                    return (Stats: stats, Daily: daily, Methods: methods, Expenses: expenses, Cashflow: cashflow, Debts: debts);
                }));

            if (IsDisposed || Disposing)
                return;

            var stats = data.Stats;
            _dailyData = data.Daily;
            _methodData = data.Methods;
            _expenseData = data.Expenses;
            _cashflowData = data.Cashflow;
            _debtData = data.Debts;

            var visibleKpis = new List<Panel>();
            var visibleCharts = new List<Panel>();
            var notes = new List<string>();

            if (stats.CanViewRevenue)
            {
                _lblValToday.Text = $"{stats.RevenueToday:N0} đ";
                _lblValPeriod.Text = $"{stats.RevenuePeriod:N0} đ";
                visibleKpis.Add(_kpiToday);
                visibleKpis.Add(_kpiPeriod);

                visibleCharts.Add(_chartDaily);
                visibleCharts.Add(_chartMethod);
                _chartDaily.Invalidate();
                _chartMethod.Invalidate();
            }

            if (stats.CanViewReceipts)
            {
                _lblValCash.Text = $"{stats.CashCollectedPeriod:N0} đ";
                _lblValQr.Text = $"{stats.QrCollectedPeriod:N0} đ";
                visibleKpis.Add(_kpiCash);
                visibleKpis.Add(_kpiQr);
            }

            if (stats.CanViewExpenses)
            {
                _lblValExpense.Text = $"{stats.OperatingExpensesPeriod:N0} đ";
                visibleKpis.Add(_kpiExpense);

                visibleCharts.Add(_chartExpense);
                _chartExpense.Invalidate();
            }

            if (stats.CanViewReceipts && stats.CanViewExpenses)
            {
                visibleCharts.Add(_chartCashflow);
                _chartCashflow.Invalidate();
            }

            if (stats.CanViewProfit)
            {
                _lblValProfit.Text = $"{stats.EstimatedProfitPeriod:N0} đ";
                visibleKpis.Add(_kpiProfit);

                string costNote = stats.HasCostBasisForAllSoldItems
                    ? string.Empty
                    : "Chưa đủ giá vốn nhập kho cho toàn bộ sách.";
                notes.Add($"Lợi nhuận ước tính = Doanh thu thuần - Giá vốn ({AppTheme.FormatCurrency(stats.EstimatedCogsPeriod)}) - Chi phí hoạt động. {costNote}".Trim());
            }

            if (stats.CanViewDebts)
            {
                _lblValAr.Text = $"{stats.AccountsReceivableTotal:N0} đ";
                _lblValAp.Text = $"{stats.AccountsPayableTotal:N0} đ";
                visibleKpis.Add(_kpiAr);
                visibleKpis.Add(_kpiAp);

                visibleCharts.Add(_chartDebt);
                _chartDebt.Invalidate();
            }

            if (stats.CanViewReconciliation)
                notes.Add($"Chờ đối soát: {stats.UnreconciledCount} đơn ({stats.UnreconciledAmount:N0} đ).");

            RebuildAllowedKpiCards(visibleKpis);
            RebuildAllowedCharts(visibleCharts);

            _lblNote.Text = visibleKpis.Count == 0
                ? "Tài khoản hiện chỉ có quyền xem Tổng quan kế toán và chưa được cấp quyền xem chi tiết doanh thu / thu chi / công nợ."
                : string.Join(" ", notes);

            _loadingState.Visible = false;
        }
        catch (Exception ex)
        {
            StartupPerformance.RecordFailure("Accounting dashboard load", ex);
            if (IsDisposed || Disposing)
                return;

            _loadingState.Text = $"Không thể tải dữ liệu tổng quan kế toán:\n{ex.Message}";
            _loadingState.Visible = true;
            MessageBox.Show($"Không thể tải dữ liệu tổng quan kế toán:\n{ex.Message}", "Lỗi truy vấn", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _isLoading = false;
            if (!IsDisposed && !Disposing)
                SetFilterControlsEnabled(true);
            StartupPerformance.Record("Accounting dashboard data load and binding", timer.Elapsed);
        }
    }

    private void SetFilterControlsEnabled(bool enabled)
    {
        _cboPreset.Enabled = enabled;
        _dtpFrom.Enabled = enabled;
        _dtpTo.Enabled = enabled;
        _btnRefresh.Enabled = enabled;
    }
}

using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public sealed partial class DashboardView : UserControl
{
    private DashboardRepository? _repo;
    private ReportSettingsRepository? _settingsRepo;
    private List<ChartPoint> _monthlyRevenueData = new();
    private List<ChartPoint> _topBooksData = new();
    private List<ChartPoint> _categoriesData = new();

    public DashboardView()
    {
        InitializeComponent();
        DoubleBuffered = true;
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void EnsureRepositories()
    {
        _repo ??= new DashboardRepository();
        _settingsRepo ??= new ReportSettingsRepository();
    }

    private void DashboardView_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        EnsureRepositories();
        LoadDashboardData();
    }

    private void BtnRefresh_Click(object? sender, EventArgs e)
    {
        if (IsInDesignMode()) return;
        LoadDashboardData();
    }

    private void KpiCard_Resize(object? sender, EventArgs e)
    {
        if (sender is not Panel card) return;
        var valLbl = card.Controls.OfType<Label>().FirstOrDefault(l => l.Dock == DockStyle.Fill);
        if (valLbl != null)
            AdjustKpiValueFont(card, valLbl);
    }

    private void ChartMonthly_Paint(object? sender, PaintEventArgs e)
    {
        BarChartPanel.Render(
            e.Graphics,
            _chartMonthly.Width,
            _chartMonthly.Height,
            "Doanh thu bán sách theo tháng (6 tháng gần nhất)",
            _monthlyRevenueData,
            AppTheme.PrimaryRose,
            horizontal: false);
    }

    private void ChartTopBooks_Paint(object? sender, PaintEventArgs e)
    {
        BarChartPanel.Render(
            e.Graphics,
            _chartTopBooks.Width,
            _chartTopBooks.Height,
            "Top 5 sách bán chạy nhất",
            _topBooksData,
            Color.FromArgb(129, 178, 154),
            horizontal: true);
    }

    private void ChartCategories_Paint(object? sender, PaintEventArgs e)
    {
        DonutChartPanel.Render(
            e.Graphics,
            _chartCategories.Width,
            _chartCategories.Height,
            "Số lượng sách theo thể loại",
            _categoriesData);
    }

    private void LoadDashboardData()
    {
        if (IsInDesignMode()) return;
        EnsureRepositories();

        try
        {
            var settings = _settingsRepo!.GetSettings();
            _lblSubtitle.Text = $"{settings.StoreName} · Tổng quan hoạt động kinh doanh nhà sách theo thời gian thực";

            var stats = _repo!.GetStats();
            UpdateKpi(_kpiTitles, _lblKpiTitlesValue, _lblKpiTitlesSub, stats.TotalBookTitles.ToString("N0"));
            UpdateKpi(_kpiCopies, _lblKpiCopiesValue, _lblKpiCopiesSub, stats.TotalBookCopies.ToString("N0"));
            UpdateKpi(_kpiAvailable, _lblKpiAvailableValue, _lblKpiAvailableSub, stats.AvailableCopies.ToString("N0"));
            UpdateKpi(_kpiCustomers, _lblKpiCustomersValue, _lblKpiCustomersSub, stats.TotalCustomers.ToString("N0"));
            UpdateKpi(_kpiRevenueToday, _lblKpiRevenueTodayValue, _lblKpiRevenueTodaySub, $"{stats.RevenueToday:N0} đ", $"{stats.OrdersTodayCount} đơn hàng hôm nay");
            UpdateKpi(_kpiRevenueMonth, _lblKpiRevenueMonthValue, _lblKpiRevenueMonthSub, $"{stats.RevenueMonth:N0} đ", "Tháng hiện tại");

            _monthlyRevenueData = _repo.GetMonthlyRevenue(6);
            _topBooksData = _repo.GetTopSellingBooks();
            _categoriesData = _repo.GetBooksByCategory();

            _chartMonthly.Invalidate();
            _chartTopBooks.Invalidate();
            _chartCategories.Invalidate();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải dữ liệu Dashboard:\n{ex.Message}", "Lỗi truy vấn", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void UpdateKpi(Panel card, Label lblValue, Label lblSub, string value, string? subtext = null)
    {
        lblValue.Text = value;
        if (subtext != null)
        {
            lblSub.Text = subtext;
            lblSub.Visible = !string.IsNullOrWhiteSpace(subtext);
        }
        AdjustKpiValueFont(card, lblValue);
    }

    private static void AdjustKpiValueFont(Panel card, Label lblValue)
    {
        if (string.IsNullOrEmpty(lblValue.Text)) return;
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

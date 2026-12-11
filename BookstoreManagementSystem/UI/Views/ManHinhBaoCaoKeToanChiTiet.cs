using System.ComponentModel;
using System.Data;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class AccountingReportView : UserControl
{
    private AccountingRepository? _repo;
    private AccountingReportService? _reportService;
    private ReportSettingsRepository? _settingsRepo;
    private AccountingRepository Repo => _repo ??= new AccountingRepository();
    private AccountingReportService ReportService => _reportService ??= new AccountingReportService(Repo);
    private ReportSettingsRepository SettingsRepo => _settingsRepo ??= new ReportSettingsRepository();

    private readonly string _mode = "FINANCIAL";
    private List<ChartPoint> _chartPoints = new();
    private string _chartTitle = "Biểu đồ tài chính";
    private DataTable _table = new();
    private bool _loaded;

    public AccountingReportView()
    {
        InitializeComponent();
        Load += AccountingReportView_Load;
    }

    public AccountingReportView(string mode) : this()
    {
        _mode = mode;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private string PermModule => _mode switch
    {
        "REVENUE" => ModuleCodes.AccReportRevenue,
        "EXPENSE" => ModuleCodes.AccReportExpense,
        _ => ModuleCodes.AccReportFinancial
    };

    private void AccountingReportView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(PermModule, PermissionActions.View);
        _dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-2);
        _dtpTo.Value = DateTime.Today;

        _cboReport.Items.Clear();
        switch (_mode)
        {
            case "REVENUE":
                _cboReport.Items.AddRange(new object[] { "Doanh thu theo ngày", "Doanh thu theo tháng", "Doanh thu theo phương thức" });
                break;
            case "EXPENSE":
                _cboReport.Items.AddRange(new object[] { "Chi phí theo khoản mục" });
                break;
            default:
                _cboReport.Items.AddRange(new object[] { "Thu chi tổng hợp", "Công nợ nhà cung cấp", "Nhập hàng & Thanh toán NCC" });
                break;
        }
        _cboReport.SelectedIndex = 0;

        bool canExport = SessionContext.HasPermission(PermModule, PermissionActions.Export);
        _btnExcel.Visible = canExport;
        _btnPdf.Visible = canExport;

        AppTheme.StyleDataGridView(_grid);
        LoadReport();
    }

    private void _cboReport_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadReport();
    }

    private void _btnRun_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        LoadReport();
    }

    private void _dtpRange_ValueChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        if (_dtpFrom.Value.Date <= _dtpTo.Value.Date)
            LoadReport();
    }

    private void _chart_Resize(object? sender, EventArgs e)
    {
        _chart.Invalidate();
    }

    private void _btnExcel_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        ExportExcel();
    }

    private void _btnPdf_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        ExportPdf();
    }

    private void _chart_Paint(object? sender, PaintEventArgs e)
    {
        BarChartPanel.Render(e.Graphics, _chart.Width, _chart.Height, _chartTitle, _chartPoints, AppTheme.PrimaryRose, horizontal: false);
    }

    private void LoadReport()
    {
        if (_dtpFrom.Value.Date > _dtpTo.Value.Date)
        {
            MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string kind = _cboReport.SelectedItem?.ToString() ?? string.Empty;
        AccountingReportResult result = ReportService.GetReport(_mode, kind, _dtpFrom.Value, _dtpTo.Value);
        _table = result.Table;
        _grid.DataSource = _table;
        foreach (DataGridViewColumn col in _grid.Columns)
        {
            if (col.ValueType == typeof(decimal)) col.DefaultCellStyle.Format = "N0";
            else if (col.ValueType == typeof(DateTime)) col.DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        UpdateChartAndFooter(kind, result);
    }

    private void UpdateChartAndFooter(string kind, AccountingReportResult result)
    {
        _chartTitle = result.ChartTitle;
        _chartPoints = result.ChartPoints;
        _chart.Invalidate();

        if (_mode == "REVENUE")
        {
            _lblFooter.Text = _table.Rows.Count > 0
                ? $"Tổng doanh thu kỳ báo cáo: {result.TotalAmount:N0} đ | Tổng số hóa đơn: {result.TotalOrders:N0} | Kỳ {_dtpFrom.Value:dd/MM/yyyy} - {_dtpTo.Value:dd/MM/yyyy}"
                : $"Chưa có hóa đơn đã thanh toán trong kỳ {_dtpFrom.Value:dd/MM/yyyy} - {_dtpTo.Value:dd/MM/yyyy}.";
            return;
        }

        if (_mode == "FINANCIAL" &&
            SessionContext.HasPermission(ModuleCodes.AccDashboard, PermissionActions.View) &&
            SessionContext.HasPermission(ModuleCodes.AccReportFinancial, PermissionActions.View))
        {
            var stats = Repo.GetDashboardStats(_dtpFrom.Value, _dtpTo.Value);
            var parts = new List<string>();
            if (stats.CanViewRevenue) parts.Add($"Doanh thu thuần: {stats.RevenuePeriod:N0} đ");
            if (stats.CanViewExpenses) parts.Add($"Chi phí HĐ: {stats.OperatingExpensesPeriod:N0} đ | Chi trả NCC: {stats.SupplierImportPaidPeriod:N0} đ");
            if (stats.CanViewReceipts && stats.CanViewExpenses)
            {
                decimal netCashflow = (stats.CashCollectedPeriod + stats.QrCollectedPeriod) - (stats.OperatingExpensesPeriod + stats.SupplierImportPaidPeriod);
                parts.Add($"Dòng tiền thuần: {netCashflow:N0} đ");
            }
            if (stats.CanViewProfit) parts.Add($"Lợi nhuận ước tính*: {stats.EstimatedProfitPeriod:N0} đ");
            _lblFooter.Text = parts.Count > 0 ? string.Join(" | ", parts) : $"Báo cáo '{kind}' — Số dòng dữ liệu: {_table.Rows.Count:N0}";
        }
        else if (_mode == "EXPENSE")
        {
            _lblFooter.Text = _table.Rows.Count > 0
                ? $"Tổng chi phí kỳ báo cáo: {result.TotalAmount:N0} đ | Số khoản mục: {_table.Rows.Count:N0} (Kỳ {_dtpFrom.Value:dd/MM/yyyy} - {_dtpTo.Value:dd/MM/yyyy})"
                : $"Chưa có phiếu chi hoàn tất trong kỳ {_dtpFrom.Value:dd/MM/yyyy} - {_dtpTo.Value:dd/MM/yyyy}.";
        }
        else
        {
            _lblFooter.Text = $"Báo cáo '{kind}' — Số dòng dữ liệu: {_table.Rows.Count:N0} (Kỳ {_dtpFrom.Value:dd/MM/yyyy} - {_dtpTo.Value:dd/MM/yyyy})";
        }
    }

    private void ExportExcel()
    {
        SessionContext.RequirePermission(PermModule, PermissionActions.Export);
        if (_table.Rows.Count == 0) { MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        using var sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = $"KeToan_{_mode}_{DateTime.Now:yyyyMMdd}.xlsx" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        string title = $"{_cboReport.SelectedItem} ({_dtpFrom.Value:dd/MM/yyyy} - {_dtpTo.Value:dd/MM/yyyy})";
        ExcelExportService.ExportDataTable(_table, "BaoCaoKeToan", title, sfd.FileName, SettingsRepo.GetSettings());
        MessageBox.Show("Xuất Excel thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ExportPdf()
    {
        SessionContext.RequirePermission(PermModule, PermissionActions.Export);
        if (_table.Rows.Count == 0) { MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        using var sfd = new SaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = $"KeToan_{_mode}_{DateTime.Now:yyyyMMdd}.pdf" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        string title = $"{_cboReport.SelectedItem} ({_dtpFrom.Value:dd/MM/yyyy} - {_dtpTo.Value:dd/MM/yyyy})";
        PdfExportService.ExportReportPdf(_table, title, SettingsRepo.GetSettings(), sfd.FileName);
        MessageBox.Show("Xuất PDF thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}

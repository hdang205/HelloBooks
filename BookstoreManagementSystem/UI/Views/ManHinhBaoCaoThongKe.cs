using System.ComponentModel;
using System.Data;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class ReportsView : UserControl
{
    private ReportSettingsRepository? _repo;
    private ReportSettingsRepository Repo => _repo ??= new ReportSettingsRepository();
    private DataTable _currentTable = new();
    private bool _loaded;

    public ReportsView()
    {
        InitializeComponent();
        Load += ReportsView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void ReportsView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        if (!SessionContext.HasPermission(ModuleCodes.SalesReports, PermissionActions.View) &&
            !SessionContext.HasPermission(ModuleCodes.BusinessReports, PermissionActions.View) &&
            !SessionContext.HasPermission(ModuleCodes.AccReportRevenue, PermissionActions.View))
        {
            SessionContext.RequirePermission(ModuleCodes.SalesReports, PermissionActions.View);
        }

        _dtpFrom.Value = DateTime.Today.AddMonths(-3);
        _dtpTo.Value = DateTime.Today;
        _cboReportType.SelectedIndex = 0;

        bool canExport = SessionContext.HasPermission(ModuleCodes.SalesReports, PermissionActions.Export) ||
                         SessionContext.HasPermission(ModuleCodes.AccReportRevenue, PermissionActions.Export) ||
                         SessionContext.HasPermission(ModuleCodes.BusinessReports, PermissionActions.Export);
        _btnExcel.Visible = canExport;
        _btnPdf.Visible = canExport;

        AppTheme.StyleDataGridView(_grid);
        _loaded = true;
        LoadReport();
    }

    private void _cboReportType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadReport();
    }

    private void _btnRun_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        LoadReport();
    }

    private void _btnExcel_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        EnsureReportExportPermission();
        if (_currentTable.Rows.Count == 0)
        {
            MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        using var sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = $"BaoCaoDoanhThu_{DateTime.Now:yyyyMMdd}.xlsx" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        var settings = Repo.GetSettings();
        string title = $"{_cboReportType.SelectedItem} ({_dtpFrom.Value:dd/MM/yyyy} - {_dtpTo.Value:dd/MM/yyyy})";
        ExcelExportService.ExportDataTable(_currentTable, "BaoCao", title, sfd.FileName, settings);
        MessageBox.Show("Xuất báo cáo Excel thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void _btnPdf_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        EnsureReportExportPermission();
        if (_currentTable.Rows.Count == 0)
        {
            MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        using var sfd = new SaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = $"BaoCaoDoanhThu_{DateTime.Now:yyyyMMdd}.pdf" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        string title = $"{_cboReportType.SelectedItem} ({_dtpFrom.Value:dd/MM/yyyy} - {_dtpTo.Value:dd/MM/yyyy})";
        PdfExportService.ExportReportPdf(_currentTable, title, Repo.GetSettings(), sfd.FileName);
        MessageBox.Show("Xuất báo cáo PDF thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void _dtpRange_ValueChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadReport();
    }

    private static void EnsureReportExportPermission()
    {
        if (SessionContext.HasPermission(ModuleCodes.SalesReports, PermissionActions.Export) ||
            SessionContext.HasPermission(ModuleCodes.AccReportRevenue, PermissionActions.Export) ||
            SessionContext.HasPermission(ModuleCodes.BusinessReports, PermissionActions.Export))
            return;

        SessionContext.RequirePermission(ModuleCodes.SalesReports, PermissionActions.Export);
    }

    private void LoadReport()
    {
        if (_dtpFrom.Value.Date > _dtpTo.Value.Date)
        {
            _currentTable = new DataTable();
            _grid.DataSource = _currentTable;
            _lblSummary.Text = "Khoảng ngày không hợp lệ.";
            MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            string type = _cboReportType.SelectedItem?.ToString() ?? "Thống kê doanh thu bán hàng";
            _currentTable = Repo.GetReportTable(type, _dtpFrom.Value.Date, _dtpTo.Value.Date);
            _grid.DataSource = _currentTable;

            FormatReportColumns();
            UpdateSummaryLabel(type);
        }
        catch (Exception ex)
        {
            _currentTable = new DataTable();
            _grid.DataSource = _currentTable;
            _lblSummary.Text = "Không thể tải báo cáo.";
            MessageBox.Show($"Lỗi tải báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FormatReportColumns()
    {
        foreach (DataGridViewColumn col in _grid.Columns)
        {
            if (col.ValueType == typeof(decimal))
                col.DefaultCellStyle.Format = "N0";
            else if (col.ValueType == typeof(DateTime))
                col.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        }
    }

    private void UpdateSummaryLabel(string type)
    {
        int count = _currentTable.Rows.Count;
        decimal sumRevenue = 0;
        string sumCol = type switch
        {
            "Top sách bán chạy" => "Tổng doanh thu",
            "Thống kê khách hàng VIP" => "Tổng chi tiêu",
            _ => "Thanh toán"
        };

        if (_currentTable.Columns.Contains(sumCol))
        {
            foreach (DataRow row in _currentTable.Rows)
            {
                if (row[sumCol] != DBNull.Value)
                    sumRevenue += Convert.ToDecimal(row[sumCol]);
            }
        }

        _lblSummary.Text = $"Số bản ghi: {count:N0}   |   Tổng cộng ({sumCol}): {sumRevenue:N0} đ";
    }
}

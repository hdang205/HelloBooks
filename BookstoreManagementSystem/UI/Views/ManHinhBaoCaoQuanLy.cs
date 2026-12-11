using System.ComponentModel;
using System.Data;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class ManagerReportView : UserControl
{
    private ManagerReportRepository? _repo;
    private ReportSettingsRepository? _settingsRepo;
    private ManagerReportRepository Repo => _repo ??= new ManagerReportRepository();
    private ReportSettingsRepository SettingsRepo => _settingsRepo ??= new ReportSettingsRepository();
    private readonly string _mode = "BUSINESS_EFFICIENCY";
    private DataTable _table = new();
    private bool _loaded;

    public ManagerReportView()
    {
        InitializeComponent();
        Load += ManagerReportView_Load;
    }

    public ManagerReportView(string mode) : this()
    {
        _mode = mode;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private string PermModule => _mode switch
    {
        "INVENTORY" => ModuleCodes.InventoryReports,
        "SALES_ACTIVITY" => ModuleCodes.SalesReports,
        _ => ModuleCodes.BusinessReports
    };

    private string ReportTitle => _mode switch
    {
        "INVENTORY" => "BÁO CÁO TỒN KHO SÁCH",
        "SALES_ACTIVITY" => "BÁO CÁO HOẠT ĐỘNG BÁN HÀNG THEO NHÂN VIÊN",
        _ => "BÁO CÁO HIỆU QUẢ KINH DOANH THEO DANH MỤC"
    };

    private void ManagerReportView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(PermModule, PermissionActions.View);
        _dtpFrom.Value = DateTime.Today.AddMonths(-2);
        _dtpTo.Value = DateTime.Today;

        bool canExport = SessionContext.HasPermission(PermModule, PermissionActions.Export);
        _btnExcel.Visible = canExport;
        _btnPdf.Visible = canExport;

        bool showDateRange = _mode != "INVENTORY";
        _lblFrom.Visible = showDateRange;
        _dtpFrom.Visible = showDateRange;
        _lblTo.Visible = showDateRange;
        _dtpTo.Visible = showDateRange;

        AppTheme.StyleDataGridView(_grid);
        LoadData();
    }

    private void _btnRun_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        LoadData();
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

    private void LoadData()
    {
        if (_mode != "INVENTORY" && _dtpFrom.Value.Date > _dtpTo.Value.Date)
        {
            MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _table = _mode switch
        {
            "INVENTORY" => Repo.GetInventoryReport(),
            "SALES_ACTIVITY" => Repo.GetSalesActivityReport(_dtpFrom.Value, _dtpTo.Value),
            _ => Repo.GetBusinessEfficiencyByCategoryReport(_dtpFrom.Value, _dtpTo.Value)
        };
        _grid.DataSource = _table;
        foreach (DataGridViewColumn col in _grid.Columns)
        {
            if (col.ValueType == typeof(decimal)) col.DefaultCellStyle.Format = "N0";
        }

        _lblNote.Text = _mode == "BUSINESS_EFFICIENCY"
            ? $"Lãi gộp ước tính dựa trên Giá vốn nhập kho đã ghi nhận. Số dòng: {_table.Rows.Count:N0}"
            : $"Tổng số dòng dữ liệu: {_table.Rows.Count:N0}";
    }

    private void ExportExcel()
    {
        if (_table.Rows.Count == 0) return;
        using var sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = $"BaoCao_{_mode}_{DateTime.Now:yyyyMMdd}.xlsx" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        ExcelExportService.ExportDataTable(_table, _mode, ReportTitle, sfd.FileName, SettingsRepo.GetSettings());
        MessageBox.Show("Xuất Excel thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ExportPdf()
    {
        if (_table.Rows.Count == 0) return;
        using var sfd = new SaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = $"BaoCao_{_mode}_{DateTime.Now:yyyyMMdd}.pdf" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        PdfExportService.ExportReportPdf(_table, ReportTitle, SettingsRepo.GetSettings(), sfd.FileName);
        MessageBox.Show("Xuất PDF thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}

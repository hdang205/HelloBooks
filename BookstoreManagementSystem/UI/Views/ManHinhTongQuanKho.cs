using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Forms;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class WarehouseDashboardView : UserControl
{
    private WarehouseRepository? _repo;
    private WarehouseRepository Repo => _repo ??= new WarehouseRepository();
    private List<ChartPoint> _movementData = new();
    private bool _loaded;

    public WarehouseDashboardView()
    {
        InitializeComponent();
        DoubleBuffered = true;
        Load += WarehouseDashboardView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void WarehouseDashboardView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(ModuleCodes.WarehouseDashboard, PermissionActions.View);
        _btnImport.Visible = SessionContext.HasPermission(ModuleCodes.WarehouseImports, PermissionActions.Create);
        _btnExport.Visible = SessionContext.HasPermission(ModuleCodes.WarehouseExports, PermissionActions.Create);
        _btnAudit.Visible = SessionContext.HasPermission(ModuleCodes.WarehouseAudits, PermissionActions.Create);

        AppTheme.StyleDataGridView(_gridLowStock);
        LoadDashboard();
    }

    private void _btnImport_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        using var f = new PurchaseImportCreateForm();
        if (f.ShowDialog() == DialogResult.OK) LoadDashboard();
    }

    private void _btnExport_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        using var f = new StockExportCreateForm();
        if (f.ShowDialog() == DialogResult.OK) LoadDashboard();
    }

    private void _btnAudit_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        using var f = new StockAuditCreateForm();
        if (f.ShowDialog() == DialogResult.OK) LoadDashboard();
    }

    private void _btnRefresh_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        LoadDashboard();
    }

    private void _chartMovement_Paint(object? sender, PaintEventArgs e)
    {
        BarChartPanel.Render(
            e.Graphics,
            _chartMovement.Width,
            _chartMovement.Height,
            "Biểu đồ lưu lượng nhập xuất kho 14 ngày gần nhất (SL cuốn)",
            _movementData,
            AppTheme.PrimaryRose,
            horizontal: false);
    }

    private void LoadDashboard()
    {
        var s = Repo.GetDashboardStats();
        _lblValTitles.Text = s.TotalTitles.ToString("N0");
        _lblValCopies.Text = s.TotalStockCopies.ToString("N0");
        _lblValLow.Text = s.LowStockCount.ToString("N0");
        _lblValOut.Text = s.OutOfStockCount.ToString("N0");
        _lblValImpToday.Text = $"{s.ImportsTodayCount:N0} phiếu";
        _lblValExpToday.Text = $"{s.ExportsTodayCount:N0} phiếu";
        _lblValStockVal.Text = $"{s.TotalStockValue:N0} đ";

        _movementData = Repo.GetStockMovementChart(14);
        _chartMovement.Invalidate();

        var lowBooks = Repo.GetLowStockBooks(5);
        _gridLowStock.DataSource = lowBooks.Select(b => new
        {
            MaSach = b.BookCode,
            TenSach = b.Title,
            DanhMuc = b.CategoryName,
            KeSach = b.ShelfLocation,
            TonKho = b.AvailableCopies,
            TrangThai = b.Status
        }).ToList();

        if (_gridLowStock.Columns["MaSach"] != null) _gridLowStock.Columns["MaSach"].HeaderText = "Mã sách";
        if (_gridLowStock.Columns["TenSach"] != null) _gridLowStock.Columns["TenSach"].HeaderText = "Tên sách";
        if (_gridLowStock.Columns["DanhMuc"] != null) _gridLowStock.Columns["DanhMuc"].HeaderText = "Danh mục";
        if (_gridLowStock.Columns["KeSach"] != null) _gridLowStock.Columns["KeSach"].HeaderText = "Kệ sách";
        if (_gridLowStock.Columns["TonKho"] != null) _gridLowStock.Columns["TonKho"].HeaderText = "Tồn hiện tại";
        if (_gridLowStock.Columns["TrangThai"] != null) _gridLowStock.Columns["TrangThai"].HeaderText = "Trạng thái";
    }
}

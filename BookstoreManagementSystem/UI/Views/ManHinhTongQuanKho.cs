using System.Diagnostics;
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
    private bool _isLoading;
    private readonly Label _loadingState;

    public WarehouseDashboardView()
    {
        InitializeComponent();
        DoubleBuffered = true;
        _loadingState = new Label
        {
            Text = "Đang tải dữ liệu tổng quan kho...",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = AppTheme.FontSubtitle,
            ForeColor = AppTheme.TextSecondary,
            BackColor = Color.White
        };
        Load += WarehouseDashboardView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void WarehouseDashboardView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        Controls.Add(_loadingState);
        _loadingState.BringToFront();
        SessionContext.RequirePermission(ModuleCodes.WarehouseDashboard, PermissionActions.View);
        _btnImport.Visible = SessionContext.HasPermission(ModuleCodes.WarehouseImports, PermissionActions.Create);
        _btnExport.Visible = SessionContext.HasPermission(ModuleCodes.WarehouseExports, PermissionActions.Create);
        _btnAudit.Visible = SessionContext.HasPermission(ModuleCodes.WarehouseAudits, PermissionActions.Create);

        AppTheme.StyleDataGridView(_gridLowStock);
        _ = LoadDashboardAsync();
    }

    private async void _btnImport_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        using var f = new PurchaseImportCreateForm();
        if (f.ShowDialog() == DialogResult.OK) await LoadDashboardAsync();
    }

    private async void _btnExport_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        using var f = new StockExportCreateForm();
        if (f.ShowDialog() == DialogResult.OK) await LoadDashboardAsync();
    }

    private async void _btnAudit_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        using var f = new StockAuditCreateForm();
        if (f.ShowDialog() == DialogResult.OK) await LoadDashboardAsync();
    }

    private async void _btnRefresh_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        await LoadDashboardAsync();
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

    private async Task LoadDashboardAsync()
    {
        if (_isLoading || IsDisposed)
            return;

        _isLoading = true;
        var timer = Stopwatch.StartNew();
        _loadingState.Text = "Đang tải dữ liệu tổng quan kho...";
        _loadingState.Visible = true;
        _loadingState.BringToFront();
        _btnRefresh.Enabled = false;
        _btnImport.Enabled = false;
        _btnExport.Enabled = false;
        _btnAudit.Enabled = false;

        var warehouseRepository = Repo;
        try
        {
            var data = await StartupPerformance.MeasureAsync(
                "Warehouse dashboard database queries",
                () => Task.Run(() =>
                {
                    var stats = warehouseRepository.GetDashboardStats();
                    var movement = warehouseRepository.GetStockMovementChart(14);
                    var lowBooks = warehouseRepository.GetLowStockBooks(5);
                    return (Stats: stats, Movement: movement, LowBooks: lowBooks);
                }));

            if (IsDisposed || Disposing)
                return;

            var s = data.Stats;
            _lblValTitles.Text = s.TotalTitles.ToString("N0");
            _lblValCopies.Text = s.TotalStockCopies.ToString("N0");
            _lblValLow.Text = s.LowStockCount.ToString("N0");
            _lblValOut.Text = s.OutOfStockCount.ToString("N0");
            _lblValImpToday.Text = $"{s.ImportsTodayCount:N0} phiếu";
            _lblValExpToday.Text = $"{s.ExportsTodayCount:N0} phiếu";
            _lblValStockVal.Text = $"{s.TotalStockValue:N0} đ";

            _movementData = data.Movement;
            _chartMovement.Invalidate();

            _gridLowStock.DataSource = data.LowBooks.Select(b => new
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

            _loadingState.Visible = false;
        }
        catch (Exception ex)
        {
            StartupPerformance.RecordFailure("Warehouse dashboard load", ex);
            if (IsDisposed || Disposing)
                return;

            _loadingState.Text = $"Không thể tải dữ liệu tổng quan kho:\n{ex.Message}";
            _loadingState.Visible = true;
            MessageBox.Show($"Không thể tải dữ liệu tổng quan kho:\n{ex.Message}", "Lỗi truy vấn", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _isLoading = false;
            if (!IsDisposed && !Disposing)
            {
                _btnRefresh.Enabled = true;
                _btnImport.Enabled = SessionContext.HasPermission(ModuleCodes.WarehouseImports, PermissionActions.Create);
                _btnExport.Enabled = SessionContext.HasPermission(ModuleCodes.WarehouseExports, PermissionActions.Create);
                _btnAudit.Enabled = SessionContext.HasPermission(ModuleCodes.WarehouseAudits, PermissionActions.Create);
            }
            StartupPerformance.Record("Warehouse dashboard data load and binding", timer.Elapsed);
        }
    }
}

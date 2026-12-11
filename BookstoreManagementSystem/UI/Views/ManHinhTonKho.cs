using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class WarehouseStockView : UserControl
{
    private WarehouseRepository? _repo;
    private WarehouseRepository Repo => _repo ??= new WarehouseRepository();
    private bool _loaded;

    public WarehouseStockView()
    {
        InitializeComponent();
        Load += WarehouseStockView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void WarehouseStockView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(ModuleCodes.WarehouseDashboard, PermissionActions.View);
        _cboFilter.SelectedIndex = 0;
        _btnExport.Visible = SessionContext.HasPermission(ModuleCodes.InventoryReports, PermissionActions.Export) ||
                             SessionContext.HasPermission(ModuleCodes.Books, PermissionActions.Export);

        AppTheme.StyleDataGridView(_grid);
        LoadData();
    }

    private void _txtSearch_TextChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _cboFilter_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _btnExport_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        ExportHelper.ExportGrid(_grid, "TonKhoSach", "BẢNG THEO DÕI TỒN KHO SÁCH");
    }

    private void LoadData()
    {
        string kw = _txtSearch.Text.Trim();
        string mode = _cboFilter.SelectedItem?.ToString() ?? "Tất cả tồn kho";
        var books = Repo.GetAllBooksSnapshot()
            .Where(b => string.IsNullOrEmpty(kw) ||
                        b.BookCode.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        b.Title.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        (b.ShelfLocation ?? string.Empty).Contains(kw, StringComparison.OrdinalIgnoreCase))
            .Where(b => mode switch
            {
                "Còn sách (> 5)" => b.AvailableCopies > 5,
                "Sắp hết (1 - 5)" => b.AvailableCopies > 0 && b.AvailableCopies <= 5,
                "Hết hàng (= 0)" => b.AvailableCopies <= 0,
                _ => true
            })
            .ToList();

        _grid.DataSource = books.Select(b => new
        {
            MaSach = b.BookCode,
            TenSach = b.Title,
            DanhMuc = b.CategoryName,
            KeSach = b.ShelfLocation,
            TongBan = b.TotalCopies,
            TonHienTai = b.AvailableCopies,
            GiaBan = b.Price.ToString("N0"),
            GiaTriTon = (b.AvailableCopies * b.Price).ToString("N0"),
            TrangThai = b.Status
        }).ToList();

        _lblSummary.Text = $"Số đầu sách: {books.Count:N0}   |   Tổng tồn: {books.Sum(x => x.AvailableCopies):N0} cuốn   |   Giá trị tồn: {books.Sum(x => x.AvailableCopies * x.Price):N0} đ";
    }
}

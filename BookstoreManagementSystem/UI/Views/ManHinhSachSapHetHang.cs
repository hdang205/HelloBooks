using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Forms;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class WarehouseLowStockView : UserControl
{
    private WarehouseRepository? _repo;
    private WarehouseRepository Repo => _repo ??= new WarehouseRepository();
    private bool _loaded;

    public WarehouseLowStockView()
    {
        InitializeComponent();
        Load += WarehouseLowStockView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void WarehouseLowStockView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(ModuleCodes.WarehouseDashboard, PermissionActions.View);
        _btnImport.Visible = SessionContext.HasPermission(ModuleCodes.WarehouseImports, PermissionActions.Create);

        AppTheme.StyleDataGridView(_grid);
        LoadData();
    }

    private void _btnImport_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        using var f = new PurchaseImportCreateForm();
        if (f.ShowDialog() == DialogResult.OK) LoadData();
    }

    private void _btnRefresh_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void LoadData()
    {
        var items = Repo.GetLowStockBooks(5);
        _grid.DataSource = items.Select(b => new
        {
            MaSach = b.BookCode,
            TenSach = b.Title,
            DanhMuc = b.CategoryName,
            KeSach = b.ShelfLocation,
            TonKho = b.AvailableCopies,
            GiaBan = b.Price.ToString("N0"),
            TrangThai = b.Status
        }).ToList();
    }
}

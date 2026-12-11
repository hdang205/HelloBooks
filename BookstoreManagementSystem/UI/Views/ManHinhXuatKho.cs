using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Forms;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class WarehouseExportsView : UserControl
{
    private WarehouseRepository? _repo;
    private WarehouseRepository Repo => _repo ??= new WarehouseRepository();
    private bool _loaded;

    public WarehouseExportsView()
    {
        InitializeComponent();
        Load += WarehouseExportsView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void WarehouseExportsView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(ModuleCodes.WarehouseExports, PermissionActions.View);
        _btnAdd.Visible = SessionContext.HasPermission(ModuleCodes.WarehouseExports, PermissionActions.Create);
        _btnExport.Visible = SessionContext.HasPermission(ModuleCodes.WarehouseExports, PermissionActions.Export);

        AppTheme.StyleDataGridView(_gridMaster);
        AppTheme.StyleDataGridView(_gridDetail);
        LoadData();
    }

    private void _txtSearch_TextChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _btnAdd_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        using var f = new StockExportCreateForm();
        if (f.ShowDialog() == DialogResult.OK) LoadData();
    }

    private void _btnExport_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        ExportHelper.ExportGrid(_gridMaster, "PhieuXuatKho", "DANH SÁCH PHIẾU XUẤT KHO");
    }

    private void _gridMaster_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadDetails();
    }

    private void LoadData()
    {
        var items = Repo.GetExports(_txtSearch.Text);
        _gridMaster.DataSource = items.Select(x => new
        {
            x.ExportId,
            MaPhieu = x.ExportCode,
            NgayXuat = x.ExportDate.ToString("dd/MM/yyyy HH:mm"),
            LoaiXuat = x.ExportType,
            NguoiLap = x.StaffName,
            TongSL = x.TotalQuantity,
            GiaTri = x.EstimatedValue.ToString("N0"),
            LyDo = x.Reason
        }).ToList();
        if (_gridMaster.Columns["ExportId"] != null) _gridMaster.Columns["ExportId"].Visible = false;
        LoadDetails();
    }

    private void LoadDetails()
    {
        if (_gridMaster.CurrentRow == null)
        {
            _gridDetail.DataSource = null;
            return;
        }
        int id = Convert.ToInt32(_gridMaster.CurrentRow.Cells["ExportId"].Value);
        var details = Repo.GetExportDetails(id);
        _gridDetail.DataSource = details.Select(d => new
        {
            MaSach = d.BookCode,
            TenSach = d.BookTitle,
            SoLuong = d.Quantity,
            DonGia = d.UnitValue.ToString("N0"),
            ThanhTien = d.TotalValue.ToString("N0")
        }).ToList();
    }
}

using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class WarehouseHistoryView : UserControl
{
    private WarehouseRepository? _repo;
    private WarehouseRepository Repo => _repo ??= new WarehouseRepository();
    private bool _loaded;

    public WarehouseHistoryView()
    {
        InitializeComponent();
        Load += WarehouseHistoryView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void WarehouseHistoryView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(ModuleCodes.WarehouseHistory, PermissionActions.View);
        _dtpFrom.Value = DateTime.Today.AddMonths(-3);
        _dtpTo.Value = DateTime.Today;
        _cboType.SelectedIndex = 0;
        _btnExport.Visible = SessionContext.HasPermission(ModuleCodes.WarehouseHistory, PermissionActions.Export);

        AppTheme.StyleDataGridView(_grid);
        LoadData();
    }

    private void _txtSearch_TextChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _cboType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _btnFilter_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _btnExport_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        ExportHelper.ExportGrid(_grid, "LichSuKho", "LỊCH SỬ NHẬP XUẤT TỒN KHO");
    }

    private void LoadData()
    {
        var items = Repo.GetMovementHistory(_txtSearch.Text, _dtpFrom.Value, _dtpTo.Value, _cboType.SelectedItem?.ToString());
        _grid.DataSource = items.Select(x => new
        {
            ThoiGian = x.MovementDate.ToString("dd/MM/yyyy HH:mm"),
            LoaiNghiepVu = x.MovementType,
            ChungTu = x.DocumentCode,
            MaSach = x.BookCode,
            TenSach = x.BookTitle,
            BienDong = x.QuantityDelta > 0 ? $"+{x.QuantityDelta}" : x.QuantityDelta.ToString(),
            NguoiThucHien = x.ActorName,
            GhiChu = x.Note
        }).ToList();
    }
}

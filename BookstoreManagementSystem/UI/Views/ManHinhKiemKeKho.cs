using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Forms;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class WarehouseAuditsView : UserControl
{
    private WarehouseRepository? _repo;
    private WarehouseRepository Repo => _repo ??= new WarehouseRepository();
    private bool _loaded;

    public WarehouseAuditsView()
    {
        InitializeComponent();
        Load += WarehouseAuditsView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void WarehouseAuditsView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(ModuleCodes.WarehouseAudits, PermissionActions.View);
        _btnAdd.Visible = SessionContext.HasPermission(ModuleCodes.WarehouseAudits, PermissionActions.Create);
        _btnExport.Visible = SessionContext.HasPermission(ModuleCodes.WarehouseAudits, PermissionActions.Export);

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
        using var f = new StockAuditCreateForm();
        if (f.ShowDialog() == DialogResult.OK) LoadData();
    }

    private void _btnExport_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        ExportHelper.ExportGrid(_gridDetail, "KiemKeKho", "CHI TIẾT PHIẾU KIỂM KÊ KHO");
    }

    private void _gridMaster_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadDetails();
    }

    private void LoadData()
    {
        var items = Repo.GetAudits(_txtSearch.Text);
        _gridMaster.DataSource = items.Select(x => new
        {
            x.AuditId,
            MaKiemKe = x.AuditCode,
            NgayKiemKe = x.AuditDate.ToString("dd/MM/yyyy HH:mm"),
            NguoiKiemKe = x.StaffName,
            SoDauSach = x.TotalCheckedBooks,
            TongChechLech = x.TotalDiscrepancyQty,
            DaDieuChinhTon = x.ApplyStockAdjustment ? "Có" : "Không",
            GhiChu = x.Notes
        }).ToList();
        if (_gridMaster.Columns["AuditId"] != null) _gridMaster.Columns["AuditId"].Visible = false;
        LoadDetails();
    }

    private void LoadDetails()
    {
        if (_gridMaster.CurrentRow == null)
        {
            _gridDetail.DataSource = null;
            return;
        }
        int id = Convert.ToInt32(_gridMaster.CurrentRow.Cells["AuditId"].Value);
        var details = Repo.GetAuditDetails(id);
        _gridDetail.DataSource = details.Select(d => new
        {
            MaSach = d.BookCode,
            TenSach = d.BookTitle,
            TonHeThong = d.SystemQuantity,
            ThucTe = d.ActualQuantity,
            ChenhLech = d.DiscrepancyQty,
            GhiChu = d.Note
        }).ToList();
    }
}

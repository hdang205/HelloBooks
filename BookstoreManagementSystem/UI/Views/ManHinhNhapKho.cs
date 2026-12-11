using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Forms;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class WarehouseImportsView : UserControl
{
    private WarehouseRepository? _repo;
    private WarehouseRepository Repo => _repo ??= new WarehouseRepository();
    private List<PurchaseImportSummary> _items = new();
    private bool _loaded;

    public WarehouseImportsView()
    {
        InitializeComponent();
        Load += WarehouseImportsView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void WarehouseImportsView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        if (!SessionContext.HasPermission(ModuleCodes.WarehouseImports, PermissionActions.View) &&
            !SessionContext.HasPermission(ModuleCodes.AccImports, PermissionActions.View))
        {
            SessionContext.RequirePermission(ModuleCodes.WarehouseImports, PermissionActions.View);
        }

        _btnAdd.Visible = SessionContext.HasPermission(ModuleCodes.WarehouseImports, PermissionActions.Create);
        _btnSup.Visible = SessionContext.HasPermission(ModuleCodes.WarehouseSuppliers, PermissionActions.View);
        _btnExport.Visible = SessionContext.HasPermission(ModuleCodes.WarehouseImports, PermissionActions.Export) ||
                             SessionContext.HasPermission(ModuleCodes.AccImports, PermissionActions.Export);

        _cboPayStatus.SelectedIndex = 0;
        AppTheme.StyleDataGridView(_gridMaster);
        AppTheme.StyleDataGridView(_gridDetail);
        LoadData();
    }

    private void _txtSearch_TextChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _cboPayStatus_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _btnAdd_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        using var f = new PurchaseImportCreateForm();
        if (f.ShowDialog() == DialogResult.OK) LoadData();
    }

    private void _btnSup_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        using var f = new SupplierManageForm();
        f.ShowDialog();
    }

    private void _btnExport_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        ExportHelper.ExportGrid(_gridMaster, "PhieuNhapHang", "DANH SÁCH PHIẾU NHẬP HÀNG");
    }

    private void _gridMaster_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadDetails();
    }

    private void LoadData()
    {
        _items = Repo.GetImports(_txtSearch.Text, null, null, _cboPayStatus.SelectedItem?.ToString());
        _gridMaster.DataSource = _items.Select(x => new
        {
            x.ImportId,
            MaPhieu = x.ImportCode,
            NgayNhap = x.ImportDate.ToString("dd/MM/yyyy HH:mm"),
            NhaCungCap = x.SupplierName,
            NguoiLap = x.StaffName,
            TongTien = x.TotalAmount.ToString("N0"),
            DaTra = x.PaidAmount.ToString("N0"),
            ConNo = x.RemainingAmount.ToString("N0"),
            TrangThaiTT = x.PaymentStatus switch
            {
                "PAID" => "Đã thanh toán",
                "PARTIAL" => "Trả một phần",
                _ => "Chưa thanh toán"
            },
            HanTT = x.DueDate?.ToString("dd/MM/yyyy") ?? "-"
        }).ToList();

        if (_gridMaster.Columns["ImportId"] != null) _gridMaster.Columns["ImportId"].Visible = false;
        LoadDetails();
    }

    private void LoadDetails()
    {
        if (_gridMaster.CurrentRow == null)
        {
            _gridDetail.DataSource = null;
            return;
        }
        int id = Convert.ToInt32(_gridMaster.CurrentRow.Cells["ImportId"].Value);
        var details = Repo.GetImportDetails(id);
        _gridDetail.DataSource = details.Select(d => new
        {
            MaSach = d.BookCode,
            TenSach = d.BookTitle,
            SoLuong = d.Quantity,
            DonGiaNhap = d.UnitCost.ToString("N0"),
            ThanhTien = d.TotalCost.ToString("N0")
        }).ToList();
    }
}

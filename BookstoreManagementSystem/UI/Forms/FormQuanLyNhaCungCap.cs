using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class SupplierManageForm : Form
{
    private WarehouseRepository? _repo;
    private int _editingId;
    private List<Supplier> _items = new();
    private bool _initialized;

    public SupplierManageForm()
    {
        InitializeComponent();
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void SupplierManageForm_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(ModuleCodes.WarehouseSuppliers, PermissionActions.View);
        _repo ??= new WarehouseRepository();

        bool canEdit = SessionContext.HasPermission(ModuleCodes.WarehouseSuppliers, PermissionActions.Create) ||
                       SessionContext.HasPermission(ModuleCodes.WarehouseSuppliers, PermissionActions.Update);
        _btnSave.Visible = canEdit;

        _initialized = true;
        LoadSuppliers();
    }

    private void CardPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Control panel)
        {
            using var pen = new Pen(AppTheme.BorderColor, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e) => Save();
    private void BtnNew_Click(object? sender, EventArgs e) => ClearForm();

    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (_initialized && !IsInDesignMode())
            LoadSelectedToInputs();
    }

    private void ClearForm()
    {
        _editingId = 0;
        _txtCode.Clear();
        _txtName.Clear();
        _txtPhone.Clear();
        _txtTax.Clear();
        _txtAddress.Clear();
    }

    private void LoadSelectedToInputs()
    {
        if (_grid.CurrentRow == null) return;
        int id = Convert.ToInt32(_grid.CurrentRow.Cells["SupplierId"].Value);
        var s = _items.FirstOrDefault(x => x.SupplierId == id);
        if (s == null) return;
        _editingId = s.SupplierId;
        _txtCode.Text = s.SupplierCode;
        _txtName.Text = s.SupplierName;
        _txtPhone.Text = s.Phone ?? string.Empty;
        _txtTax.Text = s.TaxCode ?? string.Empty;
        _txtAddress.Text = s.Address ?? string.Empty;
    }

    private void LoadSuppliers()
    {
        if (IsInDesignMode()) return;
        _repo ??= new WarehouseRepository();

        _items = _repo.GetSuppliers();
        _grid.DataSource = _items.Select(s => new
        {
            s.SupplierId,
            MaNCC = s.SupplierCode,
            TenNCC = s.SupplierName,
            DienThoai = s.Phone,
            MaSoThue = s.TaxCode,
            DiaChi = s.Address
        }).ToList();
        if (_grid.Columns["SupplierId"] != null) _grid.Columns["SupplierId"].Visible = false;
        if (_grid.Columns["MaNCC"] != null) _grid.Columns["MaNCC"].HeaderText = "Mã NCC";
        if (_grid.Columns["TenNCC"] != null) _grid.Columns["TenNCC"].HeaderText = "Tên nhà cung cấp";
        if (_grid.Columns["DienThoai"] != null) _grid.Columns["DienThoai"].HeaderText = "Điện thoại";
        if (_grid.Columns["MaSoThue"] != null) _grid.Columns["MaSoThue"].HeaderText = "Mã số thuế";
        if (_grid.Columns["DiaChi"] != null) _grid.Columns["DiaChi"].HeaderText = "Địa chỉ";
    }

    private void Save()
    {
        _repo ??= new WarehouseRepository();
        if (string.IsNullOrWhiteSpace(_txtCode.Text) || string.IsNullOrWhiteSpace(_txtName.Text))
        {
            MessageBox.Show("Vui lòng nhập Mã NCC và Tên nhà cung cấp.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            _repo.SaveSupplier(new Supplier
            {
                SupplierId = _editingId,
                SupplierCode = _txtCode.Text.Trim(),
                SupplierName = _txtName.Text.Trim(),
                Phone = _txtPhone.Text.Trim(),
                TaxCode = _txtTax.Text.Trim(),
                Address = _txtAddress.Text.Trim(),
                IsActive = true
            });
            ClearForm();
            LoadSuppliers();
            MessageBox.Show("Lưu nhà cung cấp thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi lưu NCC: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

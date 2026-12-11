using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Forms;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class StaffView : UserControl
{
    private StaffAccountRepository? _repo;
    private StaffAccountRepository Repo => _repo ??= new StaffAccountRepository();
    private List<StaffMember> _items = new();
    private bool _loaded;

    public StaffView()
    {
        InitializeComponent();
        Load += StaffView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void StaffView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(ModuleCodes.Staff, PermissionActions.View);
        _btnAdd.Visible = SessionContext.HasPermission(ModuleCodes.Staff, PermissionActions.Create);
        _btnEdit.Visible = SessionContext.HasPermission(ModuleCodes.Staff, PermissionActions.Update);
        _btnDel.Visible = SessionContext.HasPermission(ModuleCodes.Staff, PermissionActions.Delete);

        AppTheme.StyleDataGridView(_grid);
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
        using var f = new StaffEditForm();
        if (f.ShowDialog() == DialogResult.OK) LoadData();
    }

    private void _btnEdit_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        var sel = Selected();
        if (sel != null)
        {
            using var f = new StaffEditForm(sel);
            if (f.ShowDialog() == DialogResult.OK) LoadData();
        }
    }

    private void _btnDel_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        var sel = Selected();
        if (sel == null) return;
        if (MessageBox.Show($"Xác nhận xóa nhân viên '{sel.FullName}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            Repo.DeleteStaff(sel.StaffId);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private StaffMember? Selected() => _grid.CurrentRow == null ? null : _items.FirstOrDefault(x => x.StaffId == Convert.ToInt32(_grid.CurrentRow.Cells["StaffId"].Value));

    private void LoadData()
    {
        _items = Repo.GetStaff(_txtSearch.Text);
        _grid.DataSource = _items.Select(s => new
        {
            s.StaffId,
            MaNV = s.StaffCode,
            HoTen = s.FullName,
            GioiTinh = s.Gender,
            ChucVu = s.Position,
            DienThoai = s.Phone,
            s.Email,
            NgayVaoLam = s.HireDate.ToString("dd/MM/yyyy"),
            TrangThai = s.IsActive ? "Đang làm việc" : "Đã nghỉ"
        }).ToList();

        if (_grid.Columns["StaffId"] != null) _grid.Columns["StaffId"].Visible = false;
        if (_grid.Columns["MaNV"] != null) _grid.Columns["MaNV"].HeaderText = "Mã NV";
        if (_grid.Columns["HoTen"] != null) _grid.Columns["HoTen"].HeaderText = "Họ và tên";
        if (_grid.Columns["GioiTinh"] != null) _grid.Columns["GioiTinh"].HeaderText = "Giới tính";
        if (_grid.Columns["ChucVu"] != null) _grid.Columns["ChucVu"].HeaderText = "Chức vụ";
        if (_grid.Columns["DienThoai"] != null) _grid.Columns["DienThoai"].HeaderText = "Điện thoại";
        if (_grid.Columns["NgayVaoLam"] != null) _grid.Columns["NgayVaoLam"].HeaderText = "Ngày vào làm";
        if (_grid.Columns["TrangThai"] != null) _grid.Columns["TrangThai"].HeaderText = "Trạng thái";
    }
}

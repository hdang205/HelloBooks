using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Forms;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class AccountsView : UserControl
{
    private StaffAccountRepository? _repo;
    private StaffAccountRepository Repo => _repo ??= new StaffAccountRepository();
    private List<UserAccount> _items = new();
    private bool _loaded;

    public AccountsView()
    {
        InitializeComponent();
        Load += AccountsView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void AccountsView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(ModuleCodes.Accounts, PermissionActions.View);
        _btnAdd.Visible = SessionContext.HasPermission(ModuleCodes.Accounts, PermissionActions.Create);
        _btnEdit.Visible = _btnToggleLock.Visible = SessionContext.HasPermission(ModuleCodes.Accounts, PermissionActions.Update);
        _btnDel.Visible = SessionContext.HasPermission(ModuleCodes.Accounts, PermissionActions.Delete);
        _btnAccountPerm.Visible = _btnRolePerm.Visible = SessionContext.HasPermission(ModuleCodes.Permissions, PermissionActions.View);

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
        using var f = new AccountEditForm();
        if (f.ShowDialog() == DialogResult.OK) LoadData();
    }

    private void _btnEdit_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        var sel = Selected();
        if (sel != null)
        {
            using var f = new AccountEditForm(sel);
            if (f.ShowDialog() == DialogResult.OK) LoadData();
        }
    }

    private void _btnToggleLock_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        var sel = Selected();
        if (sel == null) return;
        bool nextActive = !sel.IsActive;
        string verb = nextActive ? "mở khóa" : "khóa";
        if (MessageBox.Show($"Xác nhận {verb} tài khoản '{sel.Username}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        try
        {
            Repo.SetUserActiveStatus(sel.UserId, nextActive);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void _btnAccountPerm_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        var sel = Selected();
        using var f = new PermissionConfigForm(sel?.UserId, sel != null);
        f.ShowDialog();
    }

    private void _btnRolePerm_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        using var f = new PermissionConfigForm(null, false);
        f.ShowDialog();
    }

    private void _btnDel_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        var sel = Selected();
        if (sel == null) return;
        if (MessageBox.Show($"Xác nhận xóa tài khoản '{sel.Username}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            Repo.DeleteUserAccount(sel.UserId);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private UserAccount? Selected() => _grid.CurrentRow == null ? null : _items.FirstOrDefault(x => x.UserId == Convert.ToInt32(_grid.CurrentRow.Cells["UserId"].Value));

    private void LoadData()
    {
        _items = Repo.GetUserAccounts(_txtSearch.Text);
        _grid.DataSource = _items.Select(u => new
        {
            u.UserId,
            TenDangNhap = u.Username,
            VaiTro = u.RoleName,
            NhanVien = u.StaffName ?? "(Chưa gán)",
            TrangThai = u.IsActive ? "Hoạt động" : "Đã khóa",
            DangNhapCuoi = u.LastLoginAt?.ToString("dd/MM/yyyy HH:mm") ?? "-"
        }).ToList();

        if (_grid.Columns["UserId"] != null) _grid.Columns["UserId"].Visible = false;
        if (_grid.Columns["TenDangNhap"] != null) _grid.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
        if (_grid.Columns["VaiTro"] != null) _grid.Columns["VaiTro"].HeaderText = "Vai trò";
        if (_grid.Columns["NhanVien"] != null) _grid.Columns["NhanVien"].HeaderText = "Nhân viên";
        if (_grid.Columns["TrangThai"] != null) _grid.Columns["TrangThai"].HeaderText = "Trạng thái";
        if (_grid.Columns["DangNhapCuoi"] != null) _grid.Columns["DangNhapCuoi"].HeaderText = "Đăng nhập gần nhất";
    }
}

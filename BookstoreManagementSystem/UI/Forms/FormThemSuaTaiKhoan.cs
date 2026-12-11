using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class AccountEditForm : Form
{
    private readonly UserAccount? _existing;
    private UserAccount _account = new();
    private StaffAccountRepository? _repo;

    public AccountEditForm() : this(null)
    {
    }

    public AccountEditForm(UserAccount? existing)
    {
        _existing = existing;
        InitializeComponent();
        if (existing != null)
        {
            Text = "Cập nhật tài khoản & phân quyền";
            _lblPassword.Text = "Mật khẩu mới (để trống nếu giữ nguyên)";
        }
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void AccountEditForm_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(
            ModuleCodes.Accounts,
            _existing == null ? PermissionActions.Create : PermissionActions.Update);

        _repo ??= new StaffAccountRepository();
        _account = _existing ?? new UserAccount { IsActive = true };
        Text = _existing == null ? "Tạo tài khoản mới" : "Cập nhật tài khoản & phân quyền";
        _lblPassword.Text = _existing == null ? "Mật khẩu *" : "Mật khẩu mới (để trống nếu giữ nguyên)";

        var roles = _repo.GetRoles();
        _cboRole.BindingContext = new BindingContext();
        _cboRole.DisplayMember = "RoleName";
        _cboRole.ValueMember = "RoleId";
        _cboRole.DataSource = roles;

        var staffMembers = _repo.GetStaffForAccountLinking(_account.StaffId);
        var staffChoices = new List<StaffLinkOption>
        {
            new() { StaffId = 0, DisplayText = "-- Không gán nhân viên --" }
        };
        foreach (var s in staffMembers)
        {
            string suffix = s.IsActive ? string.Empty : " - Đã nghỉ/vô hiệu hóa";
            staffChoices.Add(new StaffLinkOption
            {
                StaffId = s.StaffId,
                DisplayText = $"{s.FullName} ({s.StaffCode}){suffix}"
            });
        }
        _cboStaff.BindingContext = new BindingContext();
        _cboStaff.DisplayMember = "DisplayText";
        _cboStaff.ValueMember = "StaffId";
        _cboStaff.DataSource = staffChoices;

        _txtUsername.Text = _account.Username;
        if (_account.RoleId > 0) _cboRole.SelectedValue = _account.RoleId;
        if (_account.StaffId.HasValue && _account.StaffId.Value > 0)
        {
            _cboStaff.SelectedValue = _account.StaffId.Value;
            if (_cboStaff.SelectedIndex < 0 && _cboStaff.Items.Count > 0) _cboStaff.SelectedIndex = 0;
        }
        else
        {
            _cboStaff.SelectedIndex = -1;
            _cboStaff.Text = string.Empty;
        }
        _chkActive.Checked = _account.IsActive;
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        _repo ??= new StaffAccountRepository();
        if (string.IsNullOrWhiteSpace(_txtUsername.Text))
        {
            MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_cboRole.SelectedItem is not RoleItem selectedRole || selectedRole.RoleId <= 0)
        {
            MessageBox.Show("Vui lòng chọn vai trò cho tài khoản.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            _account.Username = _txtUsername.Text.Trim();
            _account.RoleId = selectedRole.RoleId;

            string typedStaff = _cboStaff.Text.Trim();
            if (string.IsNullOrWhiteSpace(typedStaff) || typedStaff == "-- Không gán nhân viên --")
            {
                _account.StaffId = null;
            }
            else if (_cboStaff.SelectedItem is StaffLinkOption chosen && chosen.StaffId > 0 &&
                     string.Equals(typedStaff, chosen.DisplayText, StringComparison.OrdinalIgnoreCase))
            {
                _account.StaffId = chosen.StaffId;
            }
            else
            {
                _account.StaffId = _repo.GetOrCreateStaffIdByName(typedStaff, selectedRole.RoleName);
            }

            _account.IsActive = _chkActive.Checked;

            _repo.SaveUserAccount(_account, _txtPassword.Text);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi lưu tài khoản: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private sealed class StaffLinkOption
    {
        public int StaffId { get; init; }
        public string DisplayText { get; init; } = string.Empty;
    }
}

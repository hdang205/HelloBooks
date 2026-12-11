using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class StaffEditForm : Form
{
    private readonly StaffMember? _existing;
    private StaffMember _staff = new();
    private StaffAccountRepository? _repo;

    public StaffEditForm() : this(null)
    {
    }

    public StaffEditForm(StaffMember? existing)
    {
        _existing = existing;
        InitializeComponent();
        if (existing != null)
            Text = "Cập nhật nhân viên";
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void StaffEditForm_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(
            ModuleCodes.Staff,
            _existing == null ? PermissionActions.Create : PermissionActions.Update);

        _repo ??= new StaffAccountRepository();
        _staff = _existing ?? new StaffMember { HireDate = DateTime.Today, IsActive = true };
        Text = _existing == null ? "Thêm nhân viên" : "Cập nhật nhân viên";

        _txtCode.Text = _staff.StaffCode;
        _txtName.Text = _staff.FullName;
        _cboGender.SelectedItem = _staff.Gender;
        _txtPosition.Text = _staff.Position;
        _dtpHire.Value = _staff.HireDate;
        _txtPhone.Text = _staff.Phone ?? string.Empty;
        _txtEmail.Text = _staff.Email ?? string.Empty;
        _chkActive.Checked = _staff.IsActive;
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        _repo ??= new StaffAccountRepository();
        if (string.IsNullOrWhiteSpace(_txtCode.Text) || string.IsNullOrWhiteSpace(_txtName.Text) || string.IsNullOrWhiteSpace(_txtPosition.Text))
        {
            MessageBox.Show("Vui lòng nhập Mã, Họ tên và Chức vụ.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            _staff.StaffCode = _txtCode.Text.Trim();
            _staff.FullName = _txtName.Text.Trim();
            _staff.Gender = _cboGender.SelectedItem?.ToString() ?? "Nam";
            _staff.Position = _txtPosition.Text.Trim();
            _staff.HireDate = _dtpHire.Value.Date;
            _staff.Phone = _txtPhone.Text.Trim();
            _staff.Email = _txtEmail.Text.Trim();
            _staff.IsActive = _chkActive.Checked;
            _repo.SaveStaff(_staff);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi lưu nhân viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void _cboGender_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    private void _txtCode_TextChanged(object sender, EventArgs e)
    {

    }
}

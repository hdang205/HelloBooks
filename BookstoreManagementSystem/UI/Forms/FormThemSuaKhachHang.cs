using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class CustomerEditForm : Form
{
    private readonly Customer? _existing;
    private readonly bool _isNewCardMode;
    private Customer _customer = new();
    private CustomerRepository? _repo;
    private SystemSettingsModel _settings = new();
    private bool _loaded;

    public Customer SavedCustomer => _customer;
    public int SavedCustomerId => _customer.CustomerId;

    public CustomerEditForm() : this(null, false)
    {
    }

    public CustomerEditForm(Customer? existing, bool isNewCardMode = false)
    {
        _existing = existing;
        _isNewCardMode = isNewCardMode;
        InitializeComponent();
        Text = existing == null
            ? (isNewCardMode ? "Mở thẻ khách hàng mới" : "Thêm khách hàng mới")
            : "Cập nhật thông tin khách hàng";
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void EnsureRuntimeInitialized()
    {
        if (_loaded || IsInDesignMode())
            return;

        SessionContext.RequirePermission(
            ModuleCodes.Customers,
            _existing == null ? PermissionActions.Create : PermissionActions.Update);

        _repo ??= new CustomerRepository();
        _settings = new ReportSettingsRepository().GetSettings();
        _customer = _existing ?? new Customer
        {
            CustomerCode = _repo.GenerateNextCode(),
            DateOfBirth = null,
            JoinDate = DateTime.Today,
            Points = 0,
            MembershipTier = CustomerValidationAndTierService.ResolveMembershipTier(0, _settings),
            Status = CustomerValidationAndTierService.CustomerStatusActive,
            CardStatus = CustomerValidationAndTierService.CardStatusActive,
            CardIssuedAt = DateTime.Now
        };
        _loaded = true;
        BindData();
    }

    private void CustomerEditForm_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        EnsureRuntimeInitialized();
    }

    private void NumPoints_ValueChanged(object? sender, EventArgs e)
    {
        UpdateComputedTier();
    }

    private void InputField_TextChanged(object? sender, EventArgs e)
    {
        if (sender == _txtCode) SetFieldError(_txtCode, _errCode, null);
        else if (sender == _txtName) SetFieldError(_txtName, _errName, null);
        else if (sender == _txtPhone) SetFieldError(_txtPhone, _errPhone, null);
        else if (sender == _txtEmail) SetFieldError(_txtEmail, _errEmail, null);
        else if (sender == _txtAddress) SetFieldError(_txtAddress, _errAddress, null);
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void BindData()
    {
        _txtCode.Text = _customer.CustomerCode;
        _txtName.Text = _customer.FullName;
        if (!_cboGender.Items.Contains(_customer.Gender))
            _cboGender.Items.Add(_customer.Gender);
        _cboGender.SelectedItem = _customer.Gender;

        if (_customer.DateOfBirth.HasValue)
        {
            _dtpDob.Checked = true;
            _dtpDob.Value = _customer.DateOfBirth.Value;
        }
        else
        {
            _dtpDob.Value = new DateTime(2000, 1, 1);
            _dtpDob.Checked = false;
        }

        _txtPhone.Text = _customer.Phone;
        _txtEmail.Text = _customer.Email ?? string.Empty;
        _numPoints.Value = Math.Clamp(_customer.Points, 0, 1_000_000);
        UpdateComputedTier();

        if (!_cboStatus.Items.Contains(_customer.Status))
            _cboStatus.Items.Add(_customer.Status);
        _cboStatus.SelectedItem = _customer.Status;

        string cardDisplay = _customer.CustomerId == 0
            ? CustomerValidationAndTierService.FormatCardStatusDisplay(CustomerValidationAndTierService.CardStatusActive)
            : CustomerValidationAndTierService.FormatCardStatusDisplay(_customer.CardStatus);
        _cboCardStatus.SelectedItem = cardDisplay;
        // New customer cards ALWAYS start ACTIVE; only Admin / CUSTOMERS:APPROVE can lock or unlock existing cards.
        _cboCardStatus.Enabled = _customer.CustomerId > 0 &&
                                 SessionContext.HasPermission(ModuleCodes.Customers, PermissionActions.Approve);

        _txtAddress.Text = _customer.Address ?? string.Empty;
        _txtNotes.Text = _customer.Notes ?? string.Empty;
    }

    private void UpdateComputedTier()
    {
        _txtTier.Text = CustomerValidationAndTierService.ResolveMembershipTier((int)_numPoints.Value, _settings);
    }

    private void SetFieldError(Control input, Label errLabel, string? error)
    {
        if (string.IsNullOrWhiteSpace(error))
        {
            _errorProvider.SetError(input, string.Empty);
            errLabel.Text = string.Empty;
            errLabel.Visible = false;
        }
        else
        {
            _errorProvider.SetError(input, error);
            errLabel.Text = error;
            errLabel.Visible = true;
        }
    }

    private bool ValidateInputs(out string cleanedCode, out string cleanedName, out string normalizedPhone, out string? normalizedEmail)
    {
        EnsureRuntimeInitialized();
        bool ok = true;
        Control? firstInvalid = null;

        if (!CustomerValidationAndTierService.TryValidateRequiredText(_txtCode.Text, "Mã khách hàng", out cleanedCode, out string codeErr))
        {
            SetFieldError(_txtCode, _errCode, codeErr);
            firstInvalid ??= _txtCode;
            ok = false;
        }
        else
        {
            SetFieldError(_txtCode, _errCode, null);
        }

        if (!CustomerValidationAndTierService.TryValidateRequiredText(_txtName.Text, "Họ và tên", out cleanedName, out string nameErr))
        {
            SetFieldError(_txtName, _errName, nameErr);
            firstInvalid ??= _txtName;
            ok = false;
        }
        else
        {
            SetFieldError(_txtName, _errName, null);
        }

        if (!CustomerValidationAndTierService.TryValidatePhone(_txtPhone.Text, out normalizedPhone, out string phoneErr))
        {
            SetFieldError(_txtPhone, _errPhone, phoneErr);
            firstInvalid ??= _txtPhone;
            ok = false;
        }
        else if (_repo!.IsPhoneExists(normalizedPhone, _customer.CustomerId))
        {
            SetFieldError(_txtPhone, _errPhone, $"Số điện thoại '{normalizedPhone}' đã thuộc về khách hàng khác.");
            firstInvalid ??= _txtPhone;
            ok = false;
        }
        else
        {
            SetFieldError(_txtPhone, _errPhone, null);
        }

        if (!CustomerValidationAndTierService.TryValidateEmail(_txtEmail.Text, out normalizedEmail, out string emailErr))
        {
            SetFieldError(_txtEmail, _errEmail, emailErr);
            firstInvalid ??= _txtEmail;
            ok = false;
        }
        else
        {
            SetFieldError(_txtEmail, _errEmail, null);
        }

        if (_txtAddress.Text.Length > 0 && string.IsNullOrWhiteSpace(_txtAddress.Text))
        {
            SetFieldError(_txtAddress, _errAddress, "Địa chỉ không được chỉ chứa khoảng trắng.");
            firstInvalid ??= _txtAddress;
            ok = false;
        }
        else
        {
            SetFieldError(_txtAddress, _errAddress, null);
        }

        firstInvalid?.Focus();
        return ok;
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        EnsureRuntimeInitialized();
        if (!ValidateInputs(out string cleanedCode, out string cleanedName, out string normalizedPhone, out string? normalizedEmail))
            return;

        try
        {
            _customer.CustomerCode = cleanedCode;
            _customer.FullName = cleanedName;
            _customer.Gender = _cboGender.SelectedItem?.ToString() ?? "Nam";
            _customer.DateOfBirth = _dtpDob.Checked ? _dtpDob.Value.Date : null;
            _customer.Phone = normalizedPhone;
            _customer.Email = normalizedEmail;
            _customer.Points = (int)_numPoints.Value;
            _customer.MembershipTier = CustomerValidationAndTierService.ResolveMembershipTier(_customer.Points, _settings);
            _customer.Status = _cboStatus.SelectedItem?.ToString() ?? CustomerValidationAndTierService.CustomerStatusActive;

            if (_customer.CustomerId == 0)
            {
                _customer.CardStatus = CustomerValidationAndTierService.CardStatusActive;
                _customer.CardIssuedAt ??= DateTime.Now;
            }
            else if (_cboCardStatus.Enabled)
            {
                string selectedCard = _cboCardStatus.SelectedItem?.ToString() ?? string.Empty;
                _customer.CardStatus = selectedCard.Contains("LOCKED", StringComparison.OrdinalIgnoreCase)
                    ? CustomerValidationAndTierService.CardStatusLocked
                    : CustomerValidationAndTierService.CardStatusActive;
            }

            _customer.Address = string.IsNullOrWhiteSpace(_txtAddress.Text) ? null : _txtAddress.Text.Trim();
            _customer.Notes = string.IsNullOrWhiteSpace(_txtNotes.Text) ? null : _txtNotes.Text.Trim();

            _repo!.Save(_customer);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể lưu khách hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

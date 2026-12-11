using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class CashPaymentEditForm : Form
{
    private readonly CashPaymentItem? _existing;
    private CashPaymentItem _item = new();
    private AccountingRepository? _repo;

    public CashPaymentEditForm() : this(null)
    {
    }

    public CashPaymentEditForm(CashPaymentItem? existing)
    {
        _existing = existing;
        InitializeComponent();
        if (existing != null)
            Text = $"Cập nhật phiếu chi {existing.PaymentCode}";
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void CashPaymentEditForm_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(
            ModuleCodes.AccPayments,
            _existing == null ? PermissionActions.Create : PermissionActions.Update);

        _repo ??= new AccountingRepository();
        _item = _existing ?? new CashPaymentItem { PaymentDate = DateTime.Now, Amount = 100_000, PaymentMethod = "CASH" };
        Text = _existing == null ? "Lập phiếu chi tiền" : $"Cập nhật phiếu chi {_item.PaymentCode}";

        var cats = _repo.GetAccountingCategories("PAYMENT");
        _cboCat.BindingContext = new BindingContext();
        _cboCat.DisplayMember = "CategoryName";
        _cboCat.ValueMember = "CategoryId";
        _cboCat.DataSource = cats;

        _dtpDate.Value = _item.PaymentDate == default ? DateTime.Now : _item.PaymentDate;
        if (_item.AccountingCategoryId > 0) _cboCat.SelectedValue = _item.AccountingCategoryId;
        _txtReceiver.Text = _item.ReceiverName;
        _numAmount.Value = Math.Clamp(_item.Amount, 1000, 1_000_000_000);
        _cboMethod.SelectedItem = string.IsNullOrWhiteSpace(_item.PaymentMethod) ? "CASH" : _item.PaymentMethod;
        _txtRefDoc.Text = _item.ReferenceDoc ?? string.Empty;
        _txtNotes.Text = _item.Notes ?? string.Empty;
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        _repo ??= new AccountingRepository();
        if (_cboCat.SelectedItem is not AccountingCategory cat || string.IsNullOrWhiteSpace(_txtReceiver.Text))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ khoản mục và người nhận.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            _item.PaymentDate = _dtpDate.Value;
            _item.AccountingCategoryId = cat.CategoryId;
            _item.ReceiverName = _txtReceiver.Text.Trim();
            _item.Amount = _numAmount.Value;
            _item.PaymentMethod = _cboMethod.SelectedItem?.ToString() ?? "CASH";
            _item.ReferenceDoc = _txtRefDoc.Text.Trim();
            _item.Notes = _txtNotes.Text.Trim();
            _repo.SaveCashPayment(_item);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi lưu phiếu chi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

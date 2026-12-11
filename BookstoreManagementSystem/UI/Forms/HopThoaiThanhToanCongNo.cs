using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class DebtPaymentDialog : Form
{
    private readonly DebtRecordItem _debt = new();
    private AccountingRepository? _repo;

    public DebtPaymentDialog()
    {
        InitializeComponent();
    }

    public DebtPaymentDialog(DebtRecordItem debt) : this()
    {
        _debt = debt;
        string verb = debt.DebtType == "PAYABLE" ? "Thanh toán công nợ NCC" : "Thu hồi công nợ KH";
        Text = $"{verb} - {debt.DebtCode}";
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void DebtPaymentDialog_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(ModuleCodes.AccDebts, PermissionActions.Create);
        _repo ??= new AccountingRepository();

        _lblPartner.Text = $"Đối tác: {_debt.PartnerName} ({_debt.PartnerCode})";
        _lblRemaining.Text = $"Còn phải {(_debt.DebtType == "PAYABLE" ? "trả" : "thu")}: {_debt.RemainingAmount:N0} đ";
        _numAmount.Maximum = Math.Max(1000, _debt.RemainingAmount);
        _numAmount.Value = Math.Clamp(_debt.RemainingAmount, 1000, _numAmount.Maximum);
        if (_cboMethod.Items.Count > 0 && _cboMethod.SelectedIndex < 0) _cboMethod.SelectedIndex = 0;
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        _repo ??= new AccountingRepository();
        try
        {
            string voucher = _repo.RecordDebtPayment(_debt.DebtId, _numAmount.Value, _cboMethod.SelectedItem?.ToString() ?? "CASH", _txtNotes.Text);
            MessageBox.Show($"Ghi nhận thành công. Chứng từ kế toán sinh tự động: {voucher}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi thanh toán công nợ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

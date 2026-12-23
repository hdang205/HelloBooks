using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class ReconciliationDialog : Form
{
    private readonly ReconciliationItem _item = new();
    private AccountingRepository? _repo;

    public ReconciliationDialog()
    {
        InitializeComponent();
    }

    public ReconciliationDialog(ReconciliationItem item) : this()
    {
        _item = item;
        Text = $"Đối soát thanh toán - {item.OrderCode}";
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void ReconciliationDialog_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(ModuleCodes.AccReconciliation, PermissionActions.Approve);
        _repo ??= new AccountingRepository();

        _lblOrderInfo.Text = $"Hóa đơn: {_item.OrderCode}  |  Hình thức: {(_item.PaymentMethod == "BANK_TRANSFER_QR" ? "Chuyển khoản QR" : "Tiền mặt")}";
        _lblExpected.Text = $"Số tiền theo hóa đơn: {_item.ExpectedAmount:N0} đ";
        _numActual.Value = Math.Clamp(_item.ActualAmount, 0, 1_000_000_000);
        _txtBankRef.Text = _item.BankReference ?? string.Empty;
        _txtNotes.Text = _item.Notes ?? string.Empty;
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        _repo ??= new AccountingRepository();
        try
        {
            _repo.SaveReconciliation(_item.OrderId, _numActual.Value, _txtBankRef.Text, _txtNotes.Text);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi đối soát: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void _lblOrderInfo_Click(object? sender, EventArgs e)
    {

    }
}

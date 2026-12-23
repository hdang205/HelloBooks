using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class ReceivableDebtDialog : Form
{
    private AccountingRepository? _repo;

    public ReceivableDebtDialog()
    {
        InitializeComponent();
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void ReceivableDebtDialog_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(ModuleCodes.AccDebts, PermissionActions.Create);
        _repo ??= new AccountingRepository();

        var customers = _repo.GetCustomersForReceivable()
            .Select(c => new CustomerOption(c))
            .ToList();
        _cboCustomer.DataSource = customers;
        if (customers.Count > 0)
            _cboCustomer.SelectedIndex = 0;

        _dtpDueDate.MinDate = DateTime.Today;
        _dtpDueDate.Value = DateTime.Today.AddDays(30);
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        _repo ??= new AccountingRepository();
        try
        {
            if (_cboCustomer.SelectedItem is not CustomerOption selected)
            {
                MessageBox.Show("Vui lòng chọn khách hàng ghi nợ.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string debtCode = _repo.CreateReceivableDebt(
                selected.Customer.CustomerId,
                _numAmount.Value,
                _dtpDueDate.Value,
                _txtReference.Text,
                _txtNotes.Text);

            MessageBox.Show(
                $"Đã ghi công nợ phải thu {debtCode} cho khách {selected.Customer.FullName}: {_numAmount.Value:N0} đ, hạn {_dtpDueDate.Value:dd/MM/yyyy}.",
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi ghi công nợ phải thu: {ex.Message}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private sealed class CustomerOption
    {
        public CustomerOption(Customer customer) => Customer = customer;

        public Customer Customer { get; }

        public override string ToString() =>
            string.IsNullOrWhiteSpace(Customer.Phone)
                ? $"{Customer.FullName} ({Customer.CustomerCode})"
                : $"{Customer.FullName} ({Customer.CustomerCode} - {Customer.Phone})";
    }
}

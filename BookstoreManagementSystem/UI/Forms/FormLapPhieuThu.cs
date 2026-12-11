using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class CashReceiptCreateForm : Form
{
    private AccountingRepository? _repo;

    public CashReceiptCreateForm()
    {
        InitializeComponent();
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void CashReceiptCreateForm_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(ModuleCodes.AccReceipts, PermissionActions.Create);
        _repo ??= new AccountingRepository();

        var cats = _repo.GetAccountingCategories("RECEIPT")
            .Where(c => !string.Equals(c.CategoryCode, "THU_BANHANG", StringComparison.OrdinalIgnoreCase))
            .ToList();
        _cboCat.BindingContext = new BindingContext();
        _cboCat.DisplayMember = "CategoryName";
        _cboCat.ValueMember = "CategoryId";
        _cboCat.DataSource = cats;

        if (_cboMethod.Items.Count > 0 && _cboMethod.SelectedIndex < 0)
            _cboMethod.SelectedIndex = 0;
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        _repo ??= new AccountingRepository();
        if (_cboCat.SelectedItem is not AccountingCategory cat || string.IsNullOrWhiteSpace(_txtPayer.Text))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ khoản mục và người nộp.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            _repo.CreateCashReceipt(_dtpDate.Value, cat.CategoryId, _txtPayer.Text, _numAmount.Value, _cboMethod.SelectedItem?.ToString() ?? "CASH", _txtRef.Text, _txtNotes.Text);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi lập phiếu thu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

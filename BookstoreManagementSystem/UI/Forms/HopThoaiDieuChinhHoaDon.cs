using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class OrderAdjustmentDialog : Form
{
    private readonly OrderSummary _order = new();
    private AccountingRepository? _repo;

    public OrderAdjustmentDialog()
    {
        InitializeComponent();
    }

    public OrderAdjustmentDialog(OrderSummary order) : this()
    {
        _order = order;
        Text = $"Điều chỉnh / Hoàn tiền hóa đơn {order.OrderCode}";
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void OrderAdjustmentDialog_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(ModuleCodes.AccInvoices, PermissionActions.Create);
        SessionContext.RequirePermission(ModuleCodes.AccInvoices, PermissionActions.Approve);
        _repo ??= new AccountingRepository();

        _lblOrderInfo.Text = $"Hóa đơn gốc: {_order.OrderCode}  |  Giá trị: {_order.FinalAmount:N0} đ";
        if (_cboType.Items.Count > 0 && _cboType.SelectedIndex < 0) _cboType.SelectedIndex = 0;
        if (_cboMethod.Items.Count > 0 && _cboMethod.SelectedIndex < 0) _cboMethod.SelectedIndex = 0;
        _numAmount.Maximum = Math.Max(1000, _order.FinalAmount);
        _numAmount.Value = Math.Clamp(_order.FinalAmount, 1000, _numAmount.Maximum);
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        _repo ??= new AccountingRepository();
        if (string.IsNullOrWhiteSpace(_txtReason.Text))
        {
            MessageBox.Show("Vui lòng nhập lý do điều chỉnh.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            string adjCode = _repo.CreateOrderAdjustment(
                _order.OrderId,
                _cboType.SelectedItem?.ToString() ?? "PARTIAL_REFUND",
                _numAmount.Value,
                _cboMethod.SelectedItem?.ToString() ?? "CASH",
                _txtReason.Text);
            MessageBox.Show($"Đã lập phiếu điều chỉnh {adjCode} và sinh phiếu chi hoàn tiền tương ứng. Hóa đơn gốc vẫn được giữ nguyên.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi điều chỉnh: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

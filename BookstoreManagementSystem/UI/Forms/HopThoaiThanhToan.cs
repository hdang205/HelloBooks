using System.ComponentModel;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class PaymentDialog : Form
{
    private readonly string _orderCode = string.Empty;
    private readonly Customer? _customer;
    private readonly IReadOnlyCollection<SalesCartItem> _items = Array.Empty<SalesCartItem>();
    private readonly decimal _totalAmount;
    private readonly decimal _discountAmount;
    private readonly decimal _finalAmount;
    private readonly int _pointsUsed;
    private readonly SystemSettingsModel _settings = new();

    private bool _qrReady;
    private string? _qrTransferContent;

    public PaymentConfirmation? Confirmation { get; private set; }

    public PaymentDialog()
    {
        InitializeComponent();
    }

    public PaymentDialog(
        string orderCode,
        Customer? customer,
        IReadOnlyCollection<SalesCartItem> items,
        decimal totalAmount,
        decimal discountAmount,
        decimal finalAmount,
        int pointsUsed,
        SystemSettingsModel settings) : this()
    {
        _orderCode = orderCode;
        _customer = customer;
        _items = items;
        _totalAmount = totalAmount;
        _discountAmount = discountAmount;
        _finalAmount = finalAmount;
        _pointsUsed = pointsUsed;
        _settings = settings;
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void PaymentDialog_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        _lblHeader.Text = $"Mã hóa đơn: {_orderCode}     |     Khách hàng: {_customer?.FullName ?? "Khách lẻ"}";
        _itemList.Items.Clear();
        foreach (var item in _items)
            _itemList.Items.Add(new ListViewItem(new[] { item.Title, item.Quantity.ToString(), $"{item.TotalPrice:N0} đ" }));

        _lblSumTotal.Text = $"Tổng tiền hàng: {_totalAmount:N0} đ";
        _lblSumDiscount.Text = $"Giảm giá: -{_discountAmount:N0} đ";
        _lblSumPoints.Text = $"Điểm tích lũy sử dụng: {_pointsUsed:N0} điểm";
        _lblSumFinal.Text = $"TỔNG PHẢI THANH TOÁN: {_finalAmount:N0} đ";
        _lblCashNeedPay.Text = $"Cần thanh toán: {_finalAmount:N0} đ";

        BuildQrPanel(_settings, _finalAmount, _orderCode);
        _numAmountReceived.Value = Math.Min(_finalAmount, _numAmountReceived.Maximum);
        UpdateCashChange();
        UpdatePaymentMethod();
    }

    private void CardPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Control panel)
        {
            using var pen = new Pen(AppTheme.BorderColor, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }
    }

    private void QrImagePanel_Resize(object? sender, EventArgs e)
    {
        _picQr.Left = Math.Max(0, (_qrImagePanel.ClientSize.Width - _picQr.Width) / 2);
    }

    private void NumAmountReceived_ValueChanged(object? sender, EventArgs e)
    {
        if (!IsInDesignMode())
            UpdateCashChange();
    }

    private void PaymentMethod_CheckedChanged(object? sender, EventArgs e)
    {
        if (!IsInDesignMode())
            UpdatePaymentMethod();
    }

    private void BtnConfirm_Click(object? sender, EventArgs e)
    {
        ConfirmPayment(_orderCode);
    }

    private void BuildQrPanel(SystemSettingsModel settings, decimal finalAmount, string orderCode)
    {
        if (!VietQrPaymentService.IsConfigured(settings))
        {
            _picQr.Visible = false;
            _lblQrDetails.Text = "Chưa cấu hình đầy đủ ngân hàng, mã BIN, số tài khoản và tên chủ tài khoản. Hãy bổ sung trong Cài đặt.";
            _lblQrStatus.Text = string.Empty;
            _qrReady = false;
            return;
        }

        try
        {
            byte[] imageBytes = VietQrPaymentService.CreateQrPng(settings, finalAmount, orderCode);
            using (var stream = new MemoryStream(imageBytes))
            using (var image = Image.FromStream(stream))
                _picQr.Image = new Bitmap(image);

            string transferContent = VietQrPaymentService.BuildTransferContent(settings.BankTransferTemplate, orderCode);
            _qrTransferContent = transferContent;
            _picQr.Visible = true;
            _picQr.Left = Math.Max(0, (_qrImagePanel.ClientSize.Width - _picQr.Width) / 2);
            _lblQrDetails.Text = $"Ngân hàng: {settings.BankName}\r\nSố tài khoản: {settings.BankAccountNumber}\r\nChủ tài khoản: {settings.BankAccountHolder}\r\nSố tiền: {finalAmount:N0} đ\r\nNội dung: {transferContent}";
            _lblQrStatus.Text = "Chưa tích hợp API ngân hàng. Chỉ nhấn xác nhận sau khi đã kiểm tra và nhận đủ tiền.";
            _qrReady = true;
        }
        catch (Exception ex)
        {
            _picQr.Visible = false;
            _lblQrDetails.Text = $"Không thể tạo QR: {ex.Message}";
            _lblQrStatus.Text = string.Empty;
            _qrReady = false;
        }
    }

    private void UpdateCashChange()
    {
        decimal change = _numAmountReceived.Value - _finalAmount;
        _lblChange.Text = change >= 0
            ? $"Tiền thừa: {change:N0} đ"
            : $"Còn thiếu: {-change:N0} đ";
        _lblPaymentError.Text = string.Empty;
    }

    private void UpdatePaymentMethod()
    {
        bool qrSelected = _rdoQr.Checked;
        _cashPanel.Visible = !qrSelected;
        _qrPanel.Visible = qrSelected;
        _btnConfirm.Enabled = !qrSelected || _qrReady;
        _btnConfirm.Text = qrSelected ? "Xác nhận đã nhận tiền" : "Xác nhận thanh toán";
    }

    private void ConfirmPayment(string orderCode)
    {
        if (_rdoCash.Checked)
        {
            if (_numAmountReceived.Value < _finalAmount)
            {
                _lblPaymentError.Text = "Số tiền khách đưa chưa đủ. Vui lòng nhập lại.";
                _numAmountReceived.Focus();
                return;
            }

            Confirmation = new PaymentConfirmation
            {
                PaymentMethod = "CASH",
                AmountReceived = _numAmountReceived.Value,
                ChangeAmount = _numAmountReceived.Value - _finalAmount
            };
            DialogResult = DialogResult.OK;
            return;
        }

        var confirm = MessageBox.Show(
            $"Xác nhận đã kiểm tra và nhận đủ {_finalAmount:N0} đ cho hóa đơn {orderCode}?",
            "Xác nhận nhận chuyển khoản",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes)
            return;

        Confirmation = new PaymentConfirmation
        {
            PaymentMethod = "BANK_TRANSFER_QR",
            AmountReceived = _finalAmount,
            ChangeAmount = 0,
            TransactionReference = _qrTransferContent ?? orderCode
        };
        DialogResult = DialogResult.OK;
    }
}

public sealed class PaymentConfirmation
{
    public string PaymentMethod { get; init; } = string.Empty;
    public decimal AmountReceived { get; init; }
    public decimal ChangeAmount { get; init; }
    public string? TransactionReference { get; init; }
}

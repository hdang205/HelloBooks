using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public sealed partial class OrderHistoryView : UserControl
{
    private SalesRepository? _salesRepo;
    private ReportSettingsRepository? _settingsRepo;
    private List<OrderSummary> _orders = new();
    private bool _initialized;

    public OrderHistoryView()
    {
        InitializeComponent();
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void EnsureRepositories()
    {
        _salesRepo ??= new SalesRepository();
        _settingsRepo ??= new ReportSettingsRepository();
    }

    private void OrderHistoryView_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(ModuleCodes.Orders, PermissionActions.View);
        EnsureRepositories();

        _initialized = true;
        LoadOrders();
    }

    private void CardPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Control panel)
        {
            using var pen = new Pen(AppTheme.BorderColor, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }
    }

    private void TxtSearch_TextChanged(object? sender, EventArgs e)
    {
        if (!_initialized || IsInDesignMode())
            return;

        LoadOrders();
    }

    private void GridOrders_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_initialized || IsInDesignMode())
            return;

        LoadOrderDetails();
    }

    private void LoadOrders()
    {
        if (IsInDesignMode()) return;
        EnsureRepositories();

        _orders = _salesRepo!.GetOrders(_txtSearch.Text);
        _gridOrders.DataSource = _orders.Select(o => new
        {
            o.OrderId,
            MaHD = o.OrderCode,
            MaKH = o.CustomerCode,
            KhachHang = o.CustomerName,
            DienThoai = o.CustomerPhone,
            ThoiGian = o.OrderDate.ToString("dd/MM/yyyy HH:mm"),
            TienHang = o.TotalAmount,
            GiamGia = o.DiscountAmount,
            ThanhToan = o.FinalAmount,
            DiemCong = o.PointsEarned,
            PhuongThuc = o.PaymentMethod == "CASH" ? "Tiền mặt"
                : o.PaymentMethod == "BANK_TRANSFER_QR" ? "QR chuyển khoản" : string.Empty,
            TrangThaiTT = o.PaymentStatus,
            DaNhan = o.AmountReceived,
            TienThua = o.ChangeAmount
        }).ToList();

        if (_gridOrders.Columns["OrderId"] != null) _gridOrders.Columns["OrderId"].Visible = false;
        if (_gridOrders.Columns["MaHD"] != null) _gridOrders.Columns["MaHD"].HeaderText = "Mã hóa đơn";
        if (_gridOrders.Columns["MaKH"] != null) _gridOrders.Columns["MaKH"].HeaderText = "Mã KH";
        if (_gridOrders.Columns["KhachHang"] != null) _gridOrders.Columns["KhachHang"].HeaderText = "Khách hàng";
        if (_gridOrders.Columns["DienThoai"] != null) _gridOrders.Columns["DienThoai"].HeaderText = "Điện thoại";
        if (_gridOrders.Columns["ThoiGian"] != null) _gridOrders.Columns["ThoiGian"].HeaderText = "Thời gian";
        if (_gridOrders.Columns["TienHang"] != null) { _gridOrders.Columns["TienHang"].HeaderText = "Tiền hàng"; _gridOrders.Columns["TienHang"].DefaultCellStyle.Format = "N0"; }
        if (_gridOrders.Columns["GiamGia"] != null) { _gridOrders.Columns["GiamGia"].HeaderText = "Giảm giá"; _gridOrders.Columns["GiamGia"].DefaultCellStyle.Format = "N0"; }
        if (_gridOrders.Columns["ThanhToan"] != null) { _gridOrders.Columns["ThanhToan"].HeaderText = "Thanh toán"; _gridOrders.Columns["ThanhToan"].DefaultCellStyle.Format = "N0"; }
        if (_gridOrders.Columns["DiemCong"] != null) _gridOrders.Columns["DiemCong"].HeaderText = "Điểm cộng";
        if (_gridOrders.Columns["PhuongThuc"] != null) _gridOrders.Columns["PhuongThuc"].HeaderText = "Phương thức";
        if (_gridOrders.Columns["TrangThaiTT"] != null) _gridOrders.Columns["TrangThaiTT"].HeaderText = "TT thanh toán";
        if (_gridOrders.Columns["DaNhan"] != null) { _gridOrders.Columns["DaNhan"].HeaderText = "Đã nhận"; _gridOrders.Columns["DaNhan"].DefaultCellStyle.Format = "N0"; }
        if (_gridOrders.Columns["TienThua"] != null) { _gridOrders.Columns["TienThua"].HeaderText = "Tiền thừa"; _gridOrders.Columns["TienThua"].DefaultCellStyle.Format = "N0"; }

        LoadOrderDetails();
    }

    private void LoadOrderDetails()
    {
        if (IsInDesignMode()) return;
        EnsureRepositories();

        if (_gridOrders.CurrentRow == null)
        {
            _gridDetails.DataSource = null;
            return;
        }

        int orderId = Convert.ToInt32(_gridOrders.CurrentRow.Cells["OrderId"].Value);
        var details = _salesRepo!.GetOrderDetails(orderId);

        _gridDetails.DataSource = details.Select(d => new
        {
            MaSach = d.BookCode,
            TenSach = d.BookTitle,
            DonGia = d.UnitPrice,
            SoLuong = d.Quantity,
            ThanhTien = d.TotalPrice
        }).ToList();

        if (_gridDetails.Columns["MaSach"] != null) _gridDetails.Columns["MaSach"].HeaderText = "Mã sách";
        if (_gridDetails.Columns["TenSach"] != null) _gridDetails.Columns["TenSach"].HeaderText = "Tên sách";
        if (_gridDetails.Columns["DonGia"] != null) { _gridDetails.Columns["DonGia"].HeaderText = "Đơn giá"; _gridDetails.Columns["DonGia"].DefaultCellStyle.Format = "N0"; }
        if (_gridDetails.Columns["SoLuong"] != null) _gridDetails.Columns["SoLuong"].HeaderText = "SL";
        if (_gridDetails.Columns["ThanhTien"] != null) { _gridDetails.Columns["ThanhTien"].HeaderText = "Thành tiền"; _gridDetails.Columns["ThanhTien"].DefaultCellStyle.Format = "N0"; }
    }

    private void BtnPrintPdf_Click(object? sender, EventArgs e)
    {
        EnsureRepositories();
        if (_gridOrders.CurrentRow == null) return;
        int orderId = Convert.ToInt32(_gridOrders.CurrentRow.Cells["OrderId"].Value);
        var order = _orders.FirstOrDefault(o => o.OrderId == orderId);
        if (order == null) return;

        using var sfd = new SaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = $"HoaDon_{order.OrderCode}.pdf" };
        if (sfd.ShowDialog() != DialogResult.OK) return;

        var details = _salesRepo!.GetOrderDetails(orderId);
        var settings = _settingsRepo!.GetSettings();
        PdfExportService.ExportOrderInvoicePdf(order, details, settings, sfd.FileName);
        MessageBox.Show("Xuất hóa đơn PDF thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void _gridDetails_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {

    }

    private void _mainLayout_Paint(object? sender, PaintEventArgs e)
    {

    }
}

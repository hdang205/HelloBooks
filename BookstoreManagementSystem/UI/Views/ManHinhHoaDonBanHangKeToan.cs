using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Forms;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class AccountingInvoicesView : UserControl
{
    private AccountingRepository? _repo;
    private SalesRepository? _salesRepo;
    private AccountingRepository Repo => _repo ??= new AccountingRepository();
    private SalesRepository SalesRepo => _salesRepo ??= new SalesRepository();

    private List<OrderSummary> _orders = new();
    private bool _loaded;

    public AccountingInvoicesView()
    {
        InitializeComponent();
        Load += AccountingInvoicesView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void AccountingInvoicesView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(ModuleCodes.AccInvoices, PermissionActions.View);
        _dtpFrom.Value = DateTime.Today.AddMonths(-3);
        _dtpTo.Value = DateTime.Today;

        var staffOptions = Repo.GetOrderStaffFilterOptions();
        var staffChoices = new List<OrderStaffFilterOption> { new() { UserId = 0, DisplayName = "Tất cả NV" } };
        staffChoices.AddRange(staffOptions);
        _cboStaff.BindingContext = new BindingContext();
        _cboStaff.DisplayMember = nameof(OrderStaffFilterOption.DisplayName);
        _cboStaff.ValueMember = nameof(OrderStaffFilterOption.UserId);
        _cboStaff.DataSource = staffChoices;

        _cboMethod.SelectedIndex = 0;

        bool canExport = SessionContext.HasPermission(ModuleCodes.AccInvoices, PermissionActions.Export);
        _btnPdf.Visible = canExport;
        _btnExcel.Visible = canExport;
        _btnAdjust.Visible = SessionContext.HasPermission(ModuleCodes.AccInvoices, PermissionActions.Create) &&
                             SessionContext.HasPermission(ModuleCodes.AccInvoices, PermissionActions.Approve);

        AppTheme.StyleDataGridView(_gridOrders);
        AppTheme.StyleDataGridView(_gridDetails);
        LoadData();
    }

    private void _txtSearch_TextChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _cboStaff_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _cboMethod_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _btnFilter_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _btnPdf_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        PrintSelectedPdf();
    }

    private void _btnExcel_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        ExportHelper.ExportGrid(_gridOrders, "HoaDonBanHang", "DANH SÁCH HÓA ĐƠN BÁN HÀNG (KẾ TOÁN)");
    }

    private void _btnAdjust_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        OpenAdjustment();
    }

    private void _gridOrders_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadDetails();
    }

    private OrderSummary? Selected() =>
        _gridOrders.CurrentRow == null ? null : _orders.FirstOrDefault(x => x.OrderId == Convert.ToInt32(_gridOrders.CurrentRow.Cells["OrderId"].Value));

    private void LoadData()
    {
        int? staffId = _cboStaff.SelectedValue is int sid && sid > 0 ? sid : null;
        _orders = Repo.GetAccountingOrders(_txtSearch.Text, _dtpFrom.Value, _dtpTo.Value, staffId, _cboMethod.SelectedItem?.ToString());
        _gridOrders.DataSource = _orders.Select(o => new
        {
            o.OrderId,
            MaHD = o.OrderCode,
            NgayBan = o.OrderDate.ToString("dd/MM/yyyy HH:mm"),
            KhachHang = o.CustomerName,
            PhuongThuc = o.PaymentMethod == "BANK_TRANSFER_QR" ? "Chuyển khoản QR" : "Tiền mặt",
            ThanhToan = o.FinalAmount.ToString("N0"),
            TrangThai = o.Status,
            GhiChu = o.Notes
        }).ToList();
        if (_gridOrders.Columns["OrderId"] != null) _gridOrders.Columns["OrderId"].Visible = false;
        LoadDetails();
    }

    private void LoadDetails()
    {
        var ord = Selected();
        if (ord == null) { _gridDetails.DataSource = null; return; }
        var details = SalesRepo.GetOrderDetails(ord.OrderId);
        _gridDetails.DataSource = details.Select(d => new
        {
            MaSach = d.BookCode,
            TenSach = d.BookTitle,
            SoLuong = d.Quantity,
            DonGia = d.UnitPrice.ToString("N0"),
            ThanhTien = d.TotalPrice.ToString("N0")
        }).ToList();
    }

    private void PrintSelectedPdf()
    {
        SessionContext.RequirePermission(ModuleCodes.AccInvoices, PermissionActions.Export);
        var ord = Selected();
        if (ord == null) return;
        using var sfd = new SaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = $"HoaDon_{ord.OrderCode}.pdf" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        PdfExportService.ExportOrderInvoicePdf(ord, SalesRepo.GetOrderDetails(ord.OrderId), new ReportSettingsRepository().GetSettings(), sfd.FileName);
        MessageBox.Show("Xuất PDF hóa đơn thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void OpenAdjustment()
    {
        var ord = Selected();
        if (ord == null) return;
        using var dlg = new OrderAdjustmentDialog(ord);
        if (dlg.ShowDialog() == DialogResult.OK) LoadData();
    }
}

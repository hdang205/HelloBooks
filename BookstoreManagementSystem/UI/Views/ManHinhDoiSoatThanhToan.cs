using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Forms;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class PaymentReconciliationView : UserControl
{
    private AccountingRepository? _repo;
    private AccountingRepository Repo => _repo ??= new AccountingRepository();
    private List<ReconciliationItem> _items = new();
    private bool _loaded;

    public PaymentReconciliationView()
    {
        InitializeComponent();
        Load += PaymentReconciliationView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void PaymentReconciliationView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(ModuleCodes.AccReconciliation, PermissionActions.View);
        _dtpFrom.Value = DateTime.Today.AddMonths(-2);
        _dtpTo.Value = DateTime.Today;
        _cboMethod.SelectedIndex = 0;
        _cboStatus.SelectedIndex = 0;

        _btnReconcile.Visible = SessionContext.HasPermission(ModuleCodes.AccReconciliation, PermissionActions.Approve);
        _btnExport.Visible = SessionContext.HasPermission(ModuleCodes.AccReconciliation, PermissionActions.Export);

        AppTheme.StyleDataGridView(_grid);
        LoadData();
    }

    private void _cboMethod_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _cboStatus_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _btnFilter_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _btnReconcile_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        ReconcileSelected();
    }

    private void _btnExport_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        ExportHelper.ExportGrid(_grid, "DoiSoatThanhToan", "BẢNG ĐỐI SOÁT THANH TOÁN TIỀN MẶT & QR");
    }

    private ReconciliationItem? Selected() =>
        _grid.CurrentRow == null ? null : _items.FirstOrDefault(x => x.OrderId == Convert.ToInt32(_grid.CurrentRow.Cells["OrderId"].Value));

    private void LoadData()
    {
        _items = Repo.GetReconciliationItems(_dtpFrom.Value, _dtpTo.Value, _cboMethod.SelectedItem?.ToString(), _cboStatus.SelectedItem?.ToString());
        _grid.DataSource = _items.Select(x => new
        {
            x.OrderId,
            MaHD = x.OrderCode,
            NgayBan = x.OrderDate.ToString("dd/MM/yyyy HH:mm"),
            NhanVien = x.StaffName,
            HinhThuc = x.PaymentMethod == "BANK_TRANSFER_QR" ? "Chuyển khoản QR" : "Tiền mặt",
            TienHoaDon = x.ExpectedAmount.ToString("N0"),
            TienThucNhan = x.ActualAmount.ToString("N0"),
            ChenhLech = x.DiscrepancyAmount.ToString("N0"),
            TrangThai = x.Status switch
            {
                "MATCHED" => "Đã khớp",
                "DISCREPANCY" => "Có chênh lệch",
                _ => "Chờ đối soát"
            },
            MaThamChieuNH = x.BankReference ?? "-",
            NguoiDoiSoat = x.ReconciledByName ?? "-",
            NgayDoiSoat = x.ReconciledAt?.ToString("dd/MM/yyyy HH:mm") ?? "-"
        }).ToList();
        if (_grid.Columns["OrderId"] != null) _grid.Columns["OrderId"].Visible = false;

        decimal cashTotal = _items.Where(x => x.PaymentMethod == "CASH").Sum(x => x.ExpectedAmount);
        decimal qrTotal = _items.Where(x => x.PaymentMethod == "BANK_TRANSFER_QR").Sum(x => x.ExpectedAmount);
        int pendingCount = _items.Count(x => x.Status == "PENDING");
        _lblSummary.Text = $"Tiền mặt: {cashTotal:N0} đ  |  QR: {qrTotal:N0} đ  |  Chờ đối soát: {pendingCount} đơn (QR chỉ xác nhận sau khi kế toán đối soát thủ công)";
    }

    private void ReconcileSelected()
    {
        var item = Selected();
        if (item == null) return;
        using var dlg = new ReconciliationDialog(item);
        if (dlg.ShowDialog() == DialogResult.OK) LoadData();
    }
}

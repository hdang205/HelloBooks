using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Forms;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class DebtManagementView : UserControl
{
    private AccountingRepository? _repo;
    private AccountingRepository Repo => _repo ??= new AccountingRepository();
    private List<DebtRecordItem> _debts = new();
    private bool _loaded;

    public DebtManagementView()
    {
        InitializeComponent();
        Load += DebtManagementView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void DebtManagementView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(ModuleCodes.AccDebts, PermissionActions.View);
        _cboType.SelectedIndex = 0;
        _btnPay.Visible = SessionContext.HasPermission(ModuleCodes.AccDebts, PermissionActions.Create);
        _btnCreateReceivable.Visible = SessionContext.HasPermission(ModuleCodes.AccDebts, PermissionActions.Create);
        _btnExport.Visible = SessionContext.HasPermission(ModuleCodes.AccDebts, PermissionActions.Export);

        AppTheme.StyleDataGridView(_gridDebts);
        AppTheme.StyleDataGridView(_gridHistory);
        LoadData();
    }

    private void _txtSearch_TextChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _cboType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _chkOverdue_CheckedChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _btnCreateReceivable_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        using var dlg = new ReceivableDebtDialog();
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            _cboType.SelectedItem = "RECEIVABLE";
            LoadData();
        }
    }

    private void _btnPay_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        PaySelected();
    }

    private void _btnExport_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        ExportHelper.ExportGrid(_gridDebts, "CongNo", "BÁO CÁO CHI TIẾT CÔNG NỢ");
    }

    private void _gridDebts_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadHistory();
    }

    private DebtRecordItem? Selected() =>
        _gridDebts.CurrentRow == null ? null : _debts.FirstOrDefault(x => x.DebtId == Convert.ToInt32(_gridDebts.CurrentRow.Cells["DebtId"].Value));

    private void LoadData()
    {
        _debts = Repo.GetDebts(_cboType.SelectedItem?.ToString(), _txtSearch.Text, _chkOverdue.Checked);
        _gridDebts.DataSource = _debts.Select(d => new
        {
            d.DebtId,
            MaNo = d.DebtCode,
            Loai = d.DebtType == "PAYABLE" ? "Phải trả NCC" : "Phải thu KH",
            DoiTac = $"{d.PartnerName} ({d.PartnerCode})",
            ChungTu = d.ReferenceCode ?? "-",
            TongNo = d.OriginalAmount.ToString("N0"),
            DaTra = d.PaidAmount.ToString("N0"),
            ConLai = d.RemainingAmount.ToString("N0"),
            HanTT = d.DueDate?.ToString("dd/MM/yyyy") ?? "-",
            TrangThai = d.Status switch
            {
                "PAID" => "Đã tất toán",
                "PARTIAL" => "Trả một phần",
                "OVERDUE" => "Quá hạn",
                _ => "Chưa thanh toán"
            }
        }).ToList();
        if (_gridDebts.Columns["DebtId"] != null) _gridDebts.Columns["DebtId"].Visible = false;
        LoadHistory();
    }

    private void LoadHistory()
    {
        var debt = Selected();
        if (debt == null) { _gridHistory.DataSource = null; return; }
        var hist = Repo.GetDebtPayments(debt.DebtId);
        _gridHistory.DataSource = hist.Select(h => new
        {
            NgayTT = h.PaymentDate.ToString("dd/MM/yyyy HH:mm"),
            ChungTu = h.VoucherCode ?? "-",
            SoTien = h.Amount.ToString("N0"),
            PhuongThuc = h.PaymentMethod,
            NguoiThucHien = h.PaidByName,
            GhiChu = h.Notes
        }).ToList();
    }

    private void PaySelected()
    {
        var debt = Selected();
        if (debt == null) return;
        if (debt.RemainingAmount <= 0)
        {
            MessageBox.Show("Khoản công nợ này đã tất toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dlg = new DebtPaymentDialog(debt);
        if (dlg.ShowDialog() == DialogResult.OK) LoadData();
    }
}

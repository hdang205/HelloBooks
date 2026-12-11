using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Forms;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class CashPaymentsView : UserControl
{
    private AccountingRepository? _repo;
    private AccountingRepository Repo => _repo ??= new AccountingRepository();
    private List<CashPaymentItem> _items = new();
    private bool _loaded;

    public CashPaymentsView()
    {
        InitializeComponent();
        Load += CashPaymentsView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void CashPaymentsView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(ModuleCodes.AccPayments, PermissionActions.View);
        _dtpFrom.Value = DateTime.Today.AddMonths(-2);
        _dtpTo.Value = DateTime.Today;

        var cats = new List<AccountingCategory> { new() { CategoryId = 0, CategoryName = "Tất cả khoản chi" } };
        cats.AddRange(Repo.GetAccountingCategories("PAYMENT"));
        _cboCat.BindingContext = new BindingContext();
        _cboCat.DisplayMember = "CategoryName";
        _cboCat.ValueMember = "CategoryId";
        _cboCat.DataSource = cats;

        _btnAdd.Visible = SessionContext.HasPermission(ModuleCodes.AccPayments, PermissionActions.Create);
        _btnEdit.Visible = SessionContext.HasPermission(ModuleCodes.AccPayments, PermissionActions.Update);
        _btnCancel.Visible = SessionContext.HasPermission(ModuleCodes.AccPayments, PermissionActions.Delete);
        bool canExport = SessionContext.HasPermission(ModuleCodes.AccPayments, PermissionActions.Export);
        _btnPrint.Visible = canExport;
        _btnExport.Visible = canExport;

        AppTheme.StyleDataGridView(_grid);
        LoadData();
    }

    private void _txtSearch_TextChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _cboCat_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _btnFilter_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _btnAdd_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        using var f = new CashPaymentEditForm();
        if (f.ShowDialog() == DialogResult.OK) LoadData();
    }

    private void _btnEdit_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        var sel = Selected();
        if (sel != null)
        {
            using var f = new CashPaymentEditForm(sel);
            if (f.ShowDialog() == DialogResult.OK) LoadData();
        }
    }

    private void _btnCancel_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        CancelSelected();
    }

    private void _btnPrint_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        PrintPayment();
    }

    private void _btnExport_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        ExportHelper.ExportGrid(_grid, "SoChiTien", "SỔ CHI TIỀN KẾ TOÁN");
    }

    private CashPaymentItem? Selected() =>
        _grid.CurrentRow == null ? null : _items.FirstOrDefault(x => x.PaymentId == Convert.ToInt32(_grid.CurrentRow.Cells["PaymentId"].Value));

    private void LoadData()
    {
        int? catId = _cboCat.SelectedValue is int cid && cid > 0 ? cid : null;
        _items = Repo.GetCashPayments(_txtSearch.Text, _dtpFrom.Value, _dtpTo.Value, catId);
        _grid.DataSource = _items.Select(x => new
        {
            x.PaymentId,
            MaPhieuChi = x.PaymentCode,
            NgayChi = x.PaymentDate.ToString("dd/MM/yyyy HH:mm"),
            KhoanMuc = x.CategoryName,
            NguoiNhan = x.ReceiverName,
            SoTien = x.Amount.ToString("N0"),
            PhuongThuc = x.PaymentMethod,
            TrangThai = x.Status == "CANCELLED" ? "Đã hủy" : "Hiệu lực",
            GhiChu = x.Status == "CANCELLED" ? $"[HỦY: {x.CancelReason}] {x.Notes}" : x.Notes
        }).ToList();
        if (_grid.Columns["PaymentId"] != null) _grid.Columns["PaymentId"].Visible = false;
        decimal sum = _items.Where(x => x.Status == "COMPLETED").Sum(x => x.Amount);
        _lblSum.Text = $"Số phiếu hiệu lực: {_items.Count(x => x.Status == "COMPLETED"):N0}   |   Tổng chi: {sum:N0} đ";
    }

    private void CancelSelected()
    {
        var item = Selected();
        if (item == null) return;
        string? reason = PromptReason($"Nhập lý do hủy phiếu chi {item.PaymentCode}:");
        if (string.IsNullOrWhiteSpace(reason)) return;
        try
        {
            Repo.CancelCashPayment(item.PaymentId, reason);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không thể hủy", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PrintPayment()
    {
        SessionContext.RequirePermission(ModuleCodes.AccPayments, PermissionActions.Export);
        var item = Selected();
        if (item == null) return;
        using var sfd = new SaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = $"PhieuChi_{item.PaymentCode}.pdf" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        PdfExportService.ExportAccountingVoucherPdf("Phiếu Chi Tiền", item.PaymentCode, item.PaymentDate, "Người nhận tiền", item.ReceiverName, item.CategoryName, item.PaymentMethod, item.Amount, item.CreatedByName, item.Notes, new ReportSettingsRepository().GetSettings(), sfd.FileName);
        MessageBox.Show("In phiếu chi PDF thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static string? PromptReason(string title)
    {
        using var dlg = new Form { Text = "Xác nhận hủy (Audit Log)", Size = new Size(400, 175), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
        var lbl = new Label { Text = title, Location = new Point(16, 14), AutoSize = true };
        var txt = new TextBox { Location = new Point(16, 40), Width = 350 };
        var btnOk = AppTheme.CreateDangerButton("Xác nhận hủy", 125);
        btnOk.Location = new Point(241, 82);
        btnOk.Click += (_, _) => { dlg.DialogResult = DialogResult.OK; dlg.Close(); };
        dlg.Controls.AddRange(new Control[] { lbl, txt, btnOk });
        return dlg.ShowDialog() == DialogResult.OK ? txt.Text : null;
    }
}

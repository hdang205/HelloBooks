using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class CashbookView : UserControl
{
    private AccountingRepository? _repo;
    private AccountingRepository Repo => _repo ??= new AccountingRepository();
    private bool _loaded;

    public CashbookView()
    {
        InitializeComponent();
        Load += CashbookView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void CashbookView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(ModuleCodes.AccCashbook, PermissionActions.View);
        _dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        _dtpTo.Value = DateTime.Today;
        _cboMethod.SelectedIndex = 0;
        _btnExport.Visible = SessionContext.HasPermission(ModuleCodes.AccCashbook, PermissionActions.Export);

        AppTheme.StyleDataGridView(_grid);
        LoadData();
    }

    private void _btnRun_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _btnExport_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        ExportHelper.ExportGrid(_grid, "SoQuyThuChi", "SỔ QUỸ QUẢN LÝ THU CHI");
    }

    private void LoadData()
    {
        var (opening, entries) = Repo.GetCashbook(_dtpFrom.Value, _dtpTo.Value, _cboMethod.SelectedItem?.ToString());
        decimal totalIn = entries.Sum(e => e.CashIn);
        decimal totalOut = entries.Sum(e => e.CashOut);
        decimal closing = opening + totalIn - totalOut;

        _lblValOpening.Text = $"{opening:N0} đ";
        _lblValIn.Text = $"{totalIn:N0} đ";
        _lblValOut.Text = $"{totalOut:N0} đ";
        _lblValClosing.Text = $"{closing:N0} đ";

        _grid.DataSource = entries.OrderByDescending(x => x.TransactionDate).Select(x => new
        {
            NgayGS = x.TransactionDate.ToString("dd/MM/yyyy HH:mm"),
            ChungTu = x.DocumentCode,
            Loai = x.VoucherType,
            KhoanMuc = x.CategoryName,
            DoiTac = x.Counterparty,
            PhuongThuc = x.PaymentMethod,
            Thu = x.CashIn > 0 ? x.CashIn.ToString("N0") : "-",
            Chi = x.CashOut > 0 ? x.CashOut.ToString("N0") : "-",
            TonQuy = x.RunningBalance.ToString("N0"),
            GhiChu = x.Notes
        }).ToList();
    }
}

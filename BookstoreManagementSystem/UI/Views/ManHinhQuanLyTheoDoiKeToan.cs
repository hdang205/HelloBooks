using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class ManagerTrackAccountingView : UserControl
{
    private ManagerReportRepository? _repo;
    private ManagerReportRepository Repo => _repo ??= new ManagerReportRepository();
    private bool _loaded;

    public ManagerTrackAccountingView()
    {
        InitializeComponent();
        Load += ManagerTrackAccountingView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void ManagerTrackAccountingView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        SessionContext.RequirePermission(ModuleCodes.ManagerTrackAccounting, PermissionActions.View);
        _dtpFrom.Value = DateTime.Today.AddMonths(-2);
        _dtpTo.Value = DateTime.Today;
        _cboKind.SelectedIndex = 0;

        _loaded = true;
        AppTheme.StyleDataGridView(_grid);
        LoadData();
    }

    private void _cboKind_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _dtpRange_ValueChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void LoadData()
    {
        _grid.DataSource = Repo.GetAccountingTrackingLedger(_dtpFrom.Value, _dtpTo.Value, _cboKind.SelectedItem?.ToString() ?? "Phiếu thu tiền");
        foreach (DataGridViewColumn c in _grid.Columns)
        {
            if (c.ValueType == typeof(decimal)) c.DefaultCellStyle.Format = "N0";
            else if (c.ValueType == typeof(DateTime)) c.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        }
    }
}

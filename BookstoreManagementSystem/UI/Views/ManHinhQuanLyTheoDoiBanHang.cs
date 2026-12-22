using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class ManagerTrackSalesView : UserControl
{
    private ManagerReportRepository? _repo;
    private ManagerReportRepository Repo => _repo ??= new ManagerReportRepository();
    private bool _loaded;

    public ManagerTrackSalesView()
    {
        InitializeComponent();
        Load += ManagerTrackSalesView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void ManagerTrackSalesView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        SessionContext.RequirePermission(ModuleCodes.ManagerTrackSales, PermissionActions.View);
        _dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-1);
        _dtpTo.Value = DateTime.Today;

        _loaded = true;
        AppTheme.StyleDataGridView(_gridOrders);
        AppTheme.StyleDataGridView(_gridByStaff);
        LoadData();
    }

    private void _txtSearch_TextChanged(object? sender, EventArgs e)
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
        var orders = Repo.GetSalesTrackingOrders(_dtpFrom.Value, _dtpTo.Value, _txtSearch.Text);
        _gridOrders.DataSource = orders;
        FormatGrid(_gridOrders);

        var staff = Repo.GetSalesActivityReport(_dtpFrom.Value, _dtpTo.Value);
        _gridByStaff.DataSource = staff;
        FormatGrid(_gridByStaff);
    }

    private static void FormatGrid(DataGridView g)
    {
        foreach (DataGridViewColumn c in g.Columns)
        {
            if (c.ValueType == typeof(decimal)) c.DefaultCellStyle.Format = "N0";
            else if (c.ValueType == typeof(DateTime)) c.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        }
    }
}

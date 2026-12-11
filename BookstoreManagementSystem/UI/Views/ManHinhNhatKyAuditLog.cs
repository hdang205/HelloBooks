using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class AuditLogsView : UserControl
{
    private PermissionRepository? _repo;
    private PermissionRepository Repo => _repo ??= new PermissionRepository();
    private bool _loaded;

    public AuditLogsView()
    {
        InitializeComponent();
        Load += AuditLogsView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void AuditLogsView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(ModuleCodes.AuditLogs, PermissionActions.View);
        _btnExport.Visible = SessionContext.HasPermission(ModuleCodes.AuditLogs, PermissionActions.Export);

        AppTheme.StyleDataGridView(_grid);
        LoadData();
    }

    private void _txtSearch_TextChanged(object? sender, EventArgs e)
    {
        if (!_loaded || DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _btnRefresh_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        LoadData();
    }

    private void _btnExport_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        ExportHelper.ExportGrid(_grid, "AuditLog", "NHẬT KÝ KIỂM SOÁT HỆ THỐNG");
    }

    private void LoadData()
    {
        var items = Repo.GetAuditLogs(_txtSearch.Text);
        _grid.DataSource = items.Select(x => new
        {
            ThoiGian = x.CreatedAt.ToString("dd/MM/yyyy HH:mm:ss"),
            TaiKhoan = x.Username,
            PhanHe = x.ModuleCode,
            HanhDong = x.ActionCode,
            DoiTuong = x.EntityName,
            MaThamChieu = x.EntityId ?? "-",
            NoiDung = x.Summary
        }).ToList();
    }
}

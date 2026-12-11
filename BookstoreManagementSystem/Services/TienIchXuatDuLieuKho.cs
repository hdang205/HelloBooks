using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Services;

namespace BookstoreManagementSystem.UI.Views;

internal static class ExportHelper
{
    public static void ExportGrid(DataGridView grid, string sheetName, string title)
    {
        if (grid.Rows.Count == 0)
        {
            MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        using var sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = $"{sheetName}_{DateTime.Now:yyyyMMdd}.xlsx" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        var settings = new ReportSettingsRepository().GetSettings();
        ExcelExportService.ExportDataTable(ExcelExportService.FromDataGridView(grid), sheetName, title, sfd.FileName, settings);
        MessageBox.Show("Xuất Excel thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}

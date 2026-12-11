using BookstoreManagementSystem.Models;
using ClosedXML.Excel;
using System.Data;

namespace BookstoreManagementSystem.Services;

public static class ExcelExportService
{
    public static void ExportDataTable(DataTable table, string sheetName, string title, string filePath, SystemSettingsModel? settings = null)
    {
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add(sheetName);

        int rowCursor = 1;
        if (settings != null && !string.IsNullOrWhiteSpace(settings.StoreName))
        {
            ws.Cell(rowCursor, 1).Value = settings.StoreName;
            ws.Cell(rowCursor, 1).Style.Font.Bold = true;
            ws.Cell(rowCursor, 1).Style.Font.FontSize = 13;
            ws.Cell(rowCursor, 1).Style.Font.FontColor = XLColor.FromHtml("#9D174D");
            rowCursor++;

            ws.Cell(rowCursor, 1).Value = $"{settings.StoreAddress} · ĐT: {settings.StorePhone}";
            ws.Cell(rowCursor, 1).Style.Font.FontSize = 9;
            ws.Cell(rowCursor, 1).Style.Font.FontColor = XLColor.Gray;
            rowCursor++;
        }

        ws.Cell(rowCursor, 1).Value = title;
        ws.Cell(rowCursor, 1).Style.Font.Bold = true;
        ws.Cell(rowCursor, 1).Style.Font.FontSize = 14;
        ws.Cell(rowCursor, 1).Style.Font.FontColor = XLColor.FromHtml("#1D4ED8");
        rowCursor++;

        ws.Cell(rowCursor, 1).Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
        ws.Cell(rowCursor, 1).Style.Font.Italic = true;
        ws.Cell(rowCursor, 1).Style.Font.FontColor = XLColor.Gray;

        int startRow = rowCursor + 2;
        for (int c = 0; c < table.Columns.Count; c++)
        {
            var cell = ws.Cell(startRow, c + 1);
            cell.Value = table.Columns[c].ColumnName;
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1E40AF");
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        for (int r = 0; r < table.Rows.Count; r++)
        {
            for (int c = 0; c < table.Columns.Count; c++)
            {
                var val = table.Rows[r][c];
                var cell = ws.Cell(startRow + 1 + r, c + 1);
                if (val == DBNull.Value || val == null)
                {
                    cell.Value = string.Empty;
                }
                else if (val is DateTime dt)
                {
                    cell.Value = dt.TimeOfDay == TimeSpan.Zero ? dt.ToString("dd/MM/yyyy") : dt.ToString("dd/MM/yyyy HH:mm");
                }
                else if (val is decimal dec)
                {
                    cell.Value = dec;
                    cell.Style.NumberFormat.Format = "#,##0";
                }
                else if (val is int i)
                {
                    cell.Value = i;
                }
                else
                {
                    cell.Value = val.ToString();
                }

                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                if (r % 2 == 1)
                {
                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#F8FAFC");
                }
            }
        }

        ws.Columns().AdjustToContents();
        workbook.SaveAs(filePath);
    }

    public static DataTable FromDataGridView(DataGridView grid)
    {
        var dt = new DataTable();
        var visibleCols = grid.Columns.Cast<DataGridViewColumn>()
            .Where(c => c.Visible && !(c is DataGridViewButtonColumn))
            .ToList();

        foreach (var col in visibleCols)
            dt.Columns.Add(col.HeaderText);

        foreach (DataGridViewRow row in grid.Rows)
        {
            if (row.IsNewRow) continue;
            var values = visibleCols.Select(c => row.Cells[c.Index].Value ?? string.Empty).ToArray();
            dt.Rows.Add(values);
        }

        return dt;
    }
}

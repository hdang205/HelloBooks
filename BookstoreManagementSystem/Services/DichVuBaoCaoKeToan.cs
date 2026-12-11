using System.Data;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;

namespace BookstoreManagementSystem.Services;

public sealed class AccountingReportResult
{
    public required DataTable Table { get; init; }
    public required List<ChartPoint> ChartPoints { get; init; }
    public required string ChartTitle { get; init; }
    public decimal TotalAmount { get; init; }
    public int TotalOrders { get; init; }
    public bool IsRevenueReport { get; init; }
}

public sealed class AccountingReportService
{
    private readonly AccountingRepository _repository;

    public AccountingReportService(AccountingRepository? repository = null)
    {
        _repository = repository ?? new AccountingRepository();
    }

    public AccountingReportResult GetReport(string mode, string reportKind, DateTime fromDate, DateTime toDate)
    {
        DataTable table = _repository.GetAccountingReportTable(reportKind, fromDate, toDate);
        bool isRevenue = string.Equals(mode, "REVENUE", StringComparison.OrdinalIgnoreCase) ||
                         reportKind is "Doanh thu theo ngày" or "Doanh thu theo tháng" or "Doanh thu theo phương thức";

        List<ChartPoint> points = BuildChartPoints(table, reportKind);
        decimal totalAmount = ComputePrimaryTotal(table, reportKind);
        int totalOrders = ComputeTotalOrders(table);
        string chartTitle = BuildChartTitle(mode, reportKind, fromDate, toDate);

        return new AccountingReportResult
        {
            Table = table,
            ChartPoints = points,
            ChartTitle = chartTitle,
            TotalAmount = totalAmount,
            TotalOrders = totalOrders,
            IsRevenueReport = isRevenue
        };
    }

    private static List<ChartPoint> BuildChartPoints(DataTable table, string reportKind)
    {
        if (table.Rows.Count == 0 || table.Columns.Count < 2)
            return new List<ChartPoint>();

        string? valueColName = reportKind switch
        {
            "Doanh thu theo ngày" => "Doanh thu thực",
            "Doanh thu theo tháng" => "Tổng doanh thu",
            "Doanh thu theo phương thức" => "Tổng doanh thu",
            "Chi phí theo khoản mục" => "Tổng chi",
            "Công nợ nhà cung cấp" => "Còn phải trả",
            "Nhập hàng & Thanh toán NCC" => "Giá trị nhập",
            "Thu chi tổng hợp" => "Tổng thu",
            _ => null
        };

        int valColIdx = valueColName != null && table.Columns.Contains(valueColName)
            ? table.Columns.IndexOf(valueColName)
            : table.Columns.Cast<DataColumn>()
                .Select((c, idx) => (c, idx))
                .LastOrDefault(x => x.c.DataType == typeof(decimal) || x.c.DataType == typeof(int)).idx;
        if (valColIdx <= 0)
            valColIdx = table.Columns.Count - 1;

        IEnumerable<DataRow> rows = reportKind switch
        {
            "Doanh thu theo ngày" when table.Columns.Contains("Ngày") =>
                table.Rows.Cast<DataRow>().OrderBy(r => Convert.ToDateTime(r["Ngày"])),
            "Doanh thu theo tháng" when table.Columns.Contains("Năm") && table.Columns.Contains("Tháng số") =>
                table.Rows.Cast<DataRow>().OrderBy(r => Convert.ToInt32(r["Năm"])).ThenBy(r => Convert.ToInt32(r["Tháng số"])),
            "Doanh thu theo phương thức" =>
                table.Rows.Cast<DataRow>(),
            _ =>
                table.Rows.Cast<DataRow>().Take(12)
        };

        string labelColName = reportKind == "Nhập hàng & Thanh toán NCC" && table.Columns.Contains("Nhà cung cấp")
            ? "Mã phiếu nhập"
            : table.Columns[0].ColumnName;
        int labelColIdx = table.Columns.IndexOf(labelColName);

        var points = new List<ChartPoint>();
        foreach (DataRow row in rows)
        {
            object rawLabel = row[labelColIdx];
            string lbl = rawLabel is DateTime d ? d.ToString("dd/MM") : (rawLabel?.ToString() ?? string.Empty);
            decimal val = ToDecimal(row[valColIdx]);
            points.Add(new ChartPoint
            {
                Label = lbl.Length > 18 ? lbl[..16] + ".." : lbl,
                Value = Math.Max(0, val)
            });
        }
        return points;
    }

    private static decimal ComputePrimaryTotal(DataTable table, string reportKind)
    {
        if (table.Rows.Count == 0) return 0m;

        string targetCol = reportKind switch
        {
            "Doanh thu theo ngày" => "Doanh thu thực",
            "Doanh thu theo tháng" => "Tổng doanh thu",
            "Doanh thu theo phương thức" => "Tổng doanh thu",
            "Chi phí theo khoản mục" => "Tổng chi",
            "Công nợ nhà cung cấp" => "Còn phải trả",
            "Nhập hàng & Thanh toán NCC" => "Giá trị nhập",
            "Thu chi tổng hợp" => "Tổng thu",
            _ => string.Empty
        };

        if (string.IsNullOrEmpty(targetCol) || !table.Columns.Contains(targetCol))
            return 0m;

        decimal sum = 0m;
        foreach (DataRow row in table.Rows)
            sum += ToDecimal(row[targetCol]);
        return sum;
    }

    private static int ComputeTotalOrders(DataTable table)
    {
        if (table.Rows.Count == 0 || !table.Columns.Contains("Số hóa đơn"))
            return 0;

        int sum = 0;
        foreach (DataRow row in table.Rows)
        {
            if (row["Số hóa đơn"] != DBNull.Value && int.TryParse(row["Số hóa đơn"].ToString(), out int cnt))
                sum += cnt;
        }
        return sum;
    }

    private static string BuildChartTitle(string mode, string reportKind, DateTime fromDate, DateTime toDate)
    {
        string range = $"{fromDate:dd/MM/yyyy} - {toDate:dd/MM/yyyy}";
        return mode switch
        {
            "REVENUE" => $"Biểu đồ {reportKind.ToLowerInvariant()} ({range})",
            "EXPENSE" => $"Biểu đồ chi phí theo khoản mục ({range})",
            _ => $"Biểu đồ {reportKind.ToLowerInvariant()} ({range})"
        };
    }

    private static decimal ToDecimal(object? value) =>
        value != null && value != DBNull.Value && decimal.TryParse(value.ToString(), out decimal parsed)
            ? parsed
            : 0m;
}

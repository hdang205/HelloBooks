using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using Microsoft.Data.SqlClient;

namespace BookstoreManagementSystem.Data;

public sealed class DashboardRepository
{
    public DashboardStats GetStats()
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT
                (SELECT COUNT(*) FROM dbo.Books) AS TotalBookTitles,
                (SELECT ISNULL(SUM(TotalCopies), 0) FROM dbo.Books) AS TotalBookCopies,
                (SELECT ISNULL(SUM(AvailableCopies), 0) FROM dbo.Books) AS AvailableCopies,
                (SELECT COUNT(*) FROM dbo.Customers) AS TotalCustomers,
                (SELECT COUNT(*) FROM dbo.Orders WHERE Status = N'Đã thanh toán' AND CAST(OrderDate AS DATE) = CAST(GETDATE() AS DATE)) AS OrdersTodayCount,
                (SELECT ISNULL(SUM(FinalAmount), 0) FROM dbo.Orders WHERE Status = N'Đã thanh toán' AND CAST(OrderDate AS DATE) = CAST(GETDATE() AS DATE)) AS RevenueToday,
                (SELECT ISNULL(SUM(FinalAmount), 0) FROM dbo.Orders WHERE Status = N'Đã thanh toán' AND MONTH(OrderDate) = MONTH(GETDATE()) AND YEAR(OrderDate) = YEAR(GETDATE())) AS RevenueMonth,
                (SELECT ISNULL(SUM(FinalAmount), 0) FROM dbo.Orders WHERE Status = N'Đã thanh toán') AS TotalRevenue;
            """;

        using var cmd = new SqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return new DashboardStats();

        return new DashboardStats
        {
            TotalBookTitles = r.GetInt32(0),
            TotalBookCopies = r.GetInt32(1),
            AvailableCopies = r.GetInt32(2),
            TotalCustomers = r.GetInt32(3),
            OrdersTodayCount = r.GetInt32(4),
            RevenueToday = r.GetDecimal(5),
            RevenueMonth = r.GetDecimal(6),
            TotalRevenue = r.GetDecimal(7)
        };
    }

    public List<ChartPoint> GetMonthlyRevenue(int months = 6)
    {
        var result = new List<ChartPoint>();
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            WITH Months AS (
                SELECT 0 AS Offset
                UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5
            ),
            RangeMonths AS (
                SELECT
                    YEAR(DATEADD(MONTH, -Offset, GETDATE())) AS Y,
                    MONTH(DATEADD(MONTH, -Offset, GETDATE())) AS M,
                    FORMAT(DATEADD(MONTH, -Offset, GETDATE()), 'MM/yyyy') AS Label
                FROM Months
                WHERE Offset < @Months
            )
            SELECT rm.Label, ISNULL(SUM(o.FinalAmount), 0) AS Revenue
            FROM RangeMonths rm
            LEFT JOIN dbo.Orders o
                ON YEAR(o.OrderDate) = rm.Y AND MONTH(o.OrderDate) = rm.M AND o.Status = N'Đã thanh toán'
            GROUP BY rm.Y, rm.M, rm.Label
            ORDER BY rm.Y, rm.M;
            """;

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Months", months);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            result.Add(new ChartPoint
            {
                Label = r.GetString(0),
                Value = r.GetDecimal(1)
            });
        }
        return result;
    }

    public List<ChartPoint> GetTopSellingBooks() =>
        GetTopSellingBooks(DateTime.MinValue, DateTime.MaxValue);

    // Top sellers for one period. The manager dashboard passes its filter
    // range so the chart agrees with "Số lượng sách bán ra" for the same
    // period; the parameterless overload keeps the all-time behaviour for
    // the other dashboard. Only books that actually sold are returned, so
    // the donut legend no longer lists titles with 0 copies.
    public List<ChartPoint> GetTopSellingBooks(DateTime fromDate, DateTime toDate)
    {
        var result = new List<ChartPoint>();
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        DateTime start = fromDate.Date;
        DateTime endExcl = toDate.Date >= DateTime.MaxValue.Date
            ? DateTime.MaxValue
            : toDate.Date.AddDays(1);

        const string sql = """
            SELECT TOP 5
                CASE WHEN LEN(b.Title) > 22 THEN LEFT(b.Title, 20) + N'...' ELSE b.Title END AS ShortTitle,
                SUM(od.Quantity) AS SoldQty
            FROM dbo.OrderDetails od
            INNER JOIN dbo.Orders o ON od.OrderId = o.OrderId
            INNER JOIN dbo.Books b ON od.BookId = b.BookId
            WHERE o.Status = N'Đã thanh toán'
              AND o.OrderDate >= @From AND o.OrderDate < @To
            GROUP BY b.BookId, b.Title
            HAVING SUM(od.Quantity) > 0
            ORDER BY SoldQty DESC, b.Title ASC;
            """;

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", start);
        cmd.Parameters.AddWithValue("@To", endExcl);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            result.Add(new ChartPoint
            {
                Label = r.GetString(0),
                Value = r.GetInt32(1)
            });
        }
        return result;
    }

    public List<ChartPoint> GetBooksByCategory()
    {
        var result = new List<ChartPoint>();
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        const string sql = """
            SELECT c.CategoryName, ISNULL(SUM(b.TotalCopies), 0) AS TotalCopies
            FROM dbo.Categories c
            LEFT JOIN dbo.Books b ON c.CategoryId = b.CategoryId
            GROUP BY c.CategoryName
            ORDER BY TotalCopies DESC;
            """;

        using var cmd = new SqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            result.Add(new ChartPoint
            {
                Label = r.GetString(0),
                Value = r.GetInt32(1)
            });
        }
        return result;
    }
}

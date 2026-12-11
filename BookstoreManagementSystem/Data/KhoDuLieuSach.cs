using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using Microsoft.Data.SqlClient;

namespace BookstoreManagementSystem.Data;

public sealed class BookRepository
{
    public PagedResult<Book> GetPaged(string? search, int? categoryId, string? status, int pageNumber, int pageSize)
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        string where = "WHERE 1=1";
        if (!string.IsNullOrWhiteSpace(search))
            where += " AND (b.BookCode LIKE @Search OR b.Title LIKE @Search OR b.ISBN LIKE @Search)";
        if (categoryId.HasValue && categoryId.Value > 0)
            where += " AND b.CategoryId = @CategoryId";
        if (!string.IsNullOrWhiteSpace(status) && status != "Tất cả")
            where += " AND b.Status = @Status";

        string countSql = $"""
            SELECT COUNT(*)
            FROM dbo.Books b
            {where};
            """;

        int totalCount;
        using (var countCmd = new SqlCommand(countSql, conn))
        {
            AddFilterParams(countCmd, search, categoryId, status);
            totalCount = Convert.ToInt32(countCmd.ExecuteScalar());
        }

        string dataSql = $"""
            SELECT b.BookId, b.BookCode, b.Title, b.ISBN,
                   b.CategoryId, c.CategoryName,
                   b.PublishYear, b.Language, b.Price, b.TotalCopies, b.AvailableCopies,
                   b.ShelfLocation, b.Description, b.ImagePath, b.Status
            FROM dbo.Books b
            INNER JOIN dbo.Categories c ON b.CategoryId = c.CategoryId
            {where}
            ORDER BY b.BookId DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

        var items = new List<Book>();
        using (var cmd = new SqlCommand(dataSql, conn))
        {
            AddFilterParams(cmd, search, categoryId, status);
            cmd.Parameters.AddWithValue("@Offset", Math.Max(0, (pageNumber - 1) * pageSize));
            cmd.Parameters.AddWithValue("@PageSize", pageSize);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                items.Add(MapBook(r));
            }
        }

        return new PagedResult<Book>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public List<Book> GetAvailableForSale(string? search = null)
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        string sql = """
            SELECT b.BookId, b.BookCode, b.Title, b.ISBN,
                   b.CategoryId, c.CategoryName,
                   b.PublishYear, b.Language, b.Price, b.TotalCopies, b.AvailableCopies,
                   b.ShelfLocation, b.Description, b.ImagePath, b.Status
            FROM dbo.Books b
            INNER JOIN dbo.Categories c ON b.CategoryId = c.CategoryId
            WHERE b.AvailableCopies > 0
              AND (@Search IS NULL OR b.BookCode LIKE @Search OR b.Title LIKE @Search OR b.ISBN LIKE @Search)
            ORDER BY b.Title;
            """;

        var list = new List<Book>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : $"%{search.Trim()}%");
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(MapBook(r));
        return list;
    }

    public string GenerateNextCode()
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var cmd = new SqlCommand("SELECT ISNULL(MAX(BookId), 0) + 1 FROM dbo.Books", conn);
        int nextId = Convert.ToInt32(cmd.ExecuteScalar());
        return $"S{nextId:D4}";
    }

    public void Save(Book book)
    {
        SessionContext.RequirePermission(
            ModuleCodes.Books,
            book.BookId == 0 ? PermissionActions.Create : PermissionActions.Update);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        book.Status = book.AvailableCopies > 0 ? "Còn sách" : "Hết hàng";

        if (book.BookId == 0)
        {
            const string insertSql = """
                INSERT INTO dbo.Books
                (BookCode, Title, ISBN, CategoryId, PublishYear, Language, Price, TotalCopies, AvailableCopies, ShelfLocation, Description, ImagePath, Status)
                VALUES
                (@BookCode, @Title, @ISBN, @CategoryId, @PublishYear, @Language, @Price, @TotalCopies, @AvailableCopies, @ShelfLocation, @Description, @ImagePath, @Status);
                """;
            using var cmd = new SqlCommand(insertSql, conn);
            BindBookParams(cmd, book);
            cmd.ExecuteNonQuery();
        }
        else
        {
            const string updateSql = """
                UPDATE dbo.Books
                SET BookCode = @BookCode,
                    Title = @Title,
                    ISBN = @ISBN,
                    CategoryId = @CategoryId,
                    PublishYear = @PublishYear,
                    Language = @Language,
                    Price = @Price,
                    TotalCopies = @TotalCopies,
                    AvailableCopies = @AvailableCopies,
                    ShelfLocation = @ShelfLocation,
                    Description = @Description,
                    ImagePath = @ImagePath,
                    Status = @Status,
                    UpdatedAt = SYSDATETIME()
                WHERE BookId = @BookId;
                """;
            using var cmd = new SqlCommand(updateSql, conn);
            cmd.Parameters.AddWithValue("@BookId", book.BookId);
            BindBookParams(cmd, book);
            cmd.ExecuteNonQuery();
        }
    }

    public void Delete(int bookId)
    {
        SessionContext.RequirePermission(ModuleCodes.Books, PermissionActions.Delete);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();

        using var checkCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.OrderDetails WHERE BookId = @BookId", conn);
        checkCmd.Parameters.AddWithValue("@BookId", bookId);
        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
            throw new InvalidOperationException("Không thể xóa sách đã phát sinh đơn hàng.");

        using var delCmd = new SqlCommand("DELETE FROM dbo.Books WHERE BookId = @BookId", conn);
        delCmd.Parameters.AddWithValue("@BookId", bookId);
        delCmd.ExecuteNonQuery();
    }

    private static void AddFilterParams(SqlCommand cmd, string? search, int? categoryId, string? status)
    {
        if (!string.IsNullOrWhiteSpace(search))
            cmd.Parameters.AddWithValue("@Search", $"%{search.Trim()}%");
        if (categoryId.HasValue && categoryId.Value > 0)
            cmd.Parameters.AddWithValue("@CategoryId", categoryId.Value);
        if (!string.IsNullOrWhiteSpace(status) && status != "Tất cả")
            cmd.Parameters.AddWithValue("@Status", status);
    }

    private static void BindBookParams(SqlCommand cmd, Book b)
    {
        cmd.Parameters.AddWithValue("@BookCode", b.BookCode.Trim());
        cmd.Parameters.AddWithValue("@Title", b.Title.Trim());
        cmd.Parameters.AddWithValue("@ISBN", string.IsNullOrWhiteSpace(b.ISBN) ? DBNull.Value : b.ISBN.Trim());
        cmd.Parameters.AddWithValue("@CategoryId", b.CategoryId);
        cmd.Parameters.AddWithValue("@PublishYear", b.PublishYear);
        cmd.Parameters.AddWithValue("@Language", b.Language.Trim());
        cmd.Parameters.AddWithValue("@Price", b.Price);
        cmd.Parameters.AddWithValue("@TotalCopies", b.TotalCopies);
        cmd.Parameters.AddWithValue("@AvailableCopies", Math.Min(b.AvailableCopies, b.TotalCopies));
        cmd.Parameters.AddWithValue("@ShelfLocation", string.IsNullOrWhiteSpace(b.ShelfLocation) ? DBNull.Value : b.ShelfLocation.Trim());
        cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(b.Description) ? DBNull.Value : b.Description.Trim());
        cmd.Parameters.AddWithValue("@ImagePath", string.IsNullOrWhiteSpace(b.ImagePath) ? DBNull.Value : b.ImagePath.Trim());
        cmd.Parameters.AddWithValue("@Status", b.Status);
    }

    private static Book MapBook(SqlDataReader r) => new()
    {
        BookId = r.GetInt32(r.GetOrdinal("BookId")),
        BookCode = r.GetString(r.GetOrdinal("BookCode")),
        Title = r.GetString(r.GetOrdinal("Title")),
        ISBN = r.IsDBNull(r.GetOrdinal("ISBN")) ? null : r.GetString(r.GetOrdinal("ISBN")),
        CategoryId = r.GetInt32(r.GetOrdinal("CategoryId")),
        CategoryName = r.GetString(r.GetOrdinal("CategoryName")),
        PublishYear = r.GetInt32(r.GetOrdinal("PublishYear")),
        Language = r.GetString(r.GetOrdinal("Language")),
        Price = r.GetDecimal(r.GetOrdinal("Price")),
        TotalCopies = r.GetInt32(r.GetOrdinal("TotalCopies")),
        AvailableCopies = r.GetInt32(r.GetOrdinal("AvailableCopies")),
        ShelfLocation = r.IsDBNull(r.GetOrdinal("ShelfLocation")) ? null : r.GetString(r.GetOrdinal("ShelfLocation")),
        Description = r.IsDBNull(r.GetOrdinal("Description")) ? null : r.GetString(r.GetOrdinal("Description")),
        ImagePath = r.IsDBNull(r.GetOrdinal("ImagePath")) ? null : r.GetString(r.GetOrdinal("ImagePath")),
        Status = r.GetString(r.GetOrdinal("Status"))
    };
}

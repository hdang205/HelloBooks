using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using Microsoft.Data.SqlClient;

namespace BookstoreManagementSystem.Data;

public sealed class CatalogRepository
{
    // --- CATEGORIES ---
    public List<Category> GetCategories(string? search = null)
    {
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT c.CategoryId, c.CategoryCode, c.CategoryName, c.Description, COUNT(b.BookId) AS BookCount
            FROM dbo.Categories c
            LEFT JOIN dbo.Books b ON c.CategoryId = b.CategoryId
            WHERE (@Search IS NULL OR c.CategoryCode LIKE @Search OR c.CategoryName LIKE @Search)
            GROUP BY c.CategoryId, c.CategoryCode, c.CategoryName, c.Description
            ORDER BY c.CategoryName;
            """;
        var list = new List<Category>();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : $"%{search.Trim()}%");
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Category
            {
                CategoryId = r.GetInt32(0),
                CategoryCode = r.GetString(1),
                CategoryName = r.GetString(2),
                Description = r.IsDBNull(3) ? null : r.GetString(3),
                BookCount = r.GetInt32(4)
            });
        }
        return list;
    }

    public void SaveCategory(Category item)
    {
        SessionContext.RequirePermission(
            ModuleCodes.Categories,
            item.CategoryId == 0 ? PermissionActions.Create : PermissionActions.Update);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        string sql = item.CategoryId == 0
            ? "INSERT INTO dbo.Categories (CategoryCode, CategoryName, Description) VALUES (@Code, @Name, @Desc);"
            : "UPDATE dbo.Categories SET CategoryCode = @Code, CategoryName = @Name, Description = @Desc WHERE CategoryId = @Id;";
        using var cmd = new SqlCommand(sql, conn);
        if (item.CategoryId != 0) cmd.Parameters.AddWithValue("@Id", item.CategoryId);
        cmd.Parameters.AddWithValue("@Code", item.CategoryCode.Trim());
        cmd.Parameters.AddWithValue("@Name", item.CategoryName.Trim());
        cmd.Parameters.AddWithValue("@Desc", string.IsNullOrWhiteSpace(item.Description) ? DBNull.Value : item.Description.Trim());
        cmd.ExecuteNonQuery();
    }

    public void DeleteCategory(int id)
    {
        SessionContext.RequirePermission(ModuleCodes.Categories, PermissionActions.Delete);
        using var conn = DbConnectionFactory.CreateConnection();
        conn.Open();
        using var chk = new SqlCommand("SELECT COUNT(*) FROM dbo.Books WHERE CategoryId = @Id", conn);
        chk.Parameters.AddWithValue("@Id", id);
        if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
            throw new InvalidOperationException("Không thể xóa danh mục đang có sách.");
        using var cmd = new SqlCommand("DELETE FROM dbo.Categories WHERE CategoryId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }
}

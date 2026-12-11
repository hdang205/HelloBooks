using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BookstoreManagementSystem.Services;

public static class DbConnectionFactory
{
    private static readonly IConfigurationRoot Configuration;

    static DbConnectionFactory()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
        Configuration = builder.Build();
    }

    public static string GetConnectionString()
    {
        return Configuration.GetConnectionString("DefaultConnection") 
            ?? "Server=.\\SQLEXPRESS;Database=BookstoreDB;Trusted_Connection=True;TrustServerCertificate=True;";
    }

    public static SqlConnection CreateConnection()
    {
        return new SqlConnection(GetConnectionString());
    }

    public static SqlConnection CreateMasterConnection()
    {
        var builder = new SqlConnectionStringBuilder(GetConnectionString())
        {
            InitialCatalog = "master"
        };
        return new SqlConnection(builder.ConnectionString);
    }

    public static string GetDatabaseName()
    {
        var builder = new SqlConnectionStringBuilder(GetConnectionString());
        return string.IsNullOrWhiteSpace(builder.InitialCatalog) ? "BookstoreDB" : builder.InitialCatalog;
    }

    public static bool TestConnection(string connString, out string message)
    {
        try
        {
            using var conn = new SqlConnection(connString);
            conn.Open();
            message = "Kết nối SQL Server thành công!";
            return true;
        }
        catch (Exception ex)
        {
            message = $"Lỗi kết nối: {ex.Message}";
            return false;
        }
    }

    public static void UpdateConnectionString(string newConnString)
    {
        try
        {
            string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
            string json = $$"""
                {
                  "ConnectionStrings": {
                    "DefaultConnection": "{{newConnString.Replace("\\", "\\\\")}}"
                  }
                }
                """;
            File.WriteAllText(jsonPath, json);
        }
        catch
        {
            // ignore if write fails
        }
    }
}

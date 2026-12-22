using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Forms;
using QuestPDF.Infrastructure;

namespace BookstoreManagementSystem;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        StartupPerformance.Record("Process start", TimeSpan.Zero);
        StartupPerformance.Measure("Application initialization", () =>
        {
            ApplicationConfiguration.Initialize();
            QuestPDF.Settings.License = LicenseType.Community;
        });

        Application.ThreadException += (s, e) =>
        {
            if (e.Exception is UnauthorizedAccessException uex)
            {
                MessageBox.Show(
                    uex.Message,
                    "Từ chối truy cập (Phân quyền)",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                $"Đã xảy ra lỗi hệ thống:\n{e.Exception.Message}",
                "Lỗi ứng dụng",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        };

        try
        {
            StartupPerformance.Measure("Database initialization total", DatabaseInitializer.EnsureInitialized);
            SessionContext.RegisterLiveSyncProvider(userId => new PermissionRepository().GetLiveUserSyncState(userId));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể kết nối hoặc tự động khởi tạo cơ sở dữ liệu SQL Server:\n{ex.Message}\n\nVui lòng kiểm tra dịch vụ SQL Server Express (.\\SQLEXPRESS) đã được khởi động và chuỗi kết nối trong appsettings.json.",
                "Lỗi kết nối cơ sở dữ liệu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        while (true)
        {
            using var loginForm = new LoginForm();
            if (loginForm.ShowDialog() != DialogResult.OK)
                break;

            SystemSettingsModel? initialSettings = loginForm.InitialSettings;
            var formCreationTimer = System.Diagnostics.Stopwatch.StartNew();
            Form? workspaceForm = SessionContext.DefaultWorkspace switch
            {
                WorkspaceKind.Manager => new ManagerMainForm(initialSettings),
                WorkspaceKind.Warehouse => new WarehouseMainForm(initialSettings),
                WorkspaceKind.Sales => new SalesMainForm(initialSettings),
                WorkspaceKind.CustomerService => new CustomerServiceMainForm(initialSettings),
                WorkspaceKind.Accounting => new AccountantMainForm(initialSettings),
                _ => null
            };
            StartupPerformance.Record("Main form construction", formCreationTimer.Elapsed);

            if (workspaceForm == null)
            {
                SessionContext.Clear();
                MessageBox.Show(
                    "Vai trò của tài khoản không hợp lệ. Vui lòng liên hệ quản trị viên.",
                    "Không thể truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                continue;
            }

            bool restartToLogin;
            using (workspaceForm)
            {
                Application.Run(workspaceForm);
                restartToLogin = (workspaceForm as IRoleWorkspaceForm)?.RestartToLogin ?? false;
            }

            SessionContext.Clear();
            if (!restartToLogin)
                break;
        }
    }
}

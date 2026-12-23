using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class LoginForm : Form
{
    private AuthRepository? _authRepo;
    private bool _authenticating;
    private Task _settingsLoadTask = Task.CompletedTask;

    public SystemSettingsModel InitialSettings { get; private set; } = new();

    public LoginForm()
    {
        InitializeComponent();
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private async void LoginForm_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        _authRepo ??= new AuthRepository();

        _settingsLoadTask = LoadInitialSettingsAsync();
        await _settingsLoadTask;
    }

    private async Task LoadInitialSettingsAsync()
    {
        string storeName = InitialSettings.StoreName;
        var timer = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            InitialSettings = await Task.Run(() => new ReportSettingsRepository().GetSettings());
            storeName = InitialSettings.StoreName;
        }
        catch (Exception ex)
        {
            StartupPerformance.RecordFailure("Login branding settings", ex);
        }
        finally
        {
            StartupPerformance.Record("Login branding settings", timer.Elapsed);
        }

        _lblApp.Text = storeName.ToUpperInvariant();
        Text = $"Đăng nhập - Hệ Thống Quản lý Cửa hàng Sách {storeName}";
    }

    private async void BtnLogin_Click(object? sender, EventArgs e)
    {
        if (_authenticating)
            return;

        _authRepo ??= new AuthRepository();
        _lblError.Text = string.Empty;
        string username = _txtUsername.Text.Trim();
        string password = _txtPassword.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
        {
            _lblError.Text = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
            return;
        }

        _authenticating = true;
        _btnLogin.Enabled = false;
        _btnLogin.Text = "Đang xác thực...";
        _lblError.Text = "Đang xác thực thông tin đăng nhập...";
        try
        {
            await _settingsLoadTask;
            var result = await StartupPerformance.MeasureAsync(
                "Login authentication and permission load",
                () => Task.Run(() =>
                {
                    var session = _authRepo.Authenticate(username, password, out string error, out var permissions);
                    return (Session: session, Error: error, Permissions: permissions);
                }));

            var session = result.Session;
            if (session == null)
            {
                _lblError.Text = result.Error;
                return;
            }

            if (AuthorizationService.GetDefaultWorkspace(session.RoleName) == WorkspaceKind.Unknown)
            {
                SessionContext.Clear();
                _lblError.Text = "Tài khoản không có vai trò hợp lệ. Vui lòng liên hệ quản trị viên.";
                return;
            }

            SessionContext.SetUser(session, result.Permissions);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            _lblError.Text = $"Lỗi kết nối CSDL: {ex.Message}";
        }
        finally
        {
            _authenticating = false;
            if (!IsDisposed)
            {
                _btnLogin.Enabled = true;
                _btnLogin.Text = "Đăng nhập hệ thống";
            }
        }
    }

    private void label1_Click(object? sender, EventArgs e)
    { }
}

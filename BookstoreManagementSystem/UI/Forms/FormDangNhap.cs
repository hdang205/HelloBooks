using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class LoginForm : Form
{
    private AuthRepository? _authRepo;

    public LoginForm()
    {
        InitializeComponent();
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void LoginForm_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        _authRepo ??= new AuthRepository();

        string storeName = "Nhà sách D&D";
        try
        {
            storeName = new ReportSettingsRepository().GetSettings().StoreName;
        }
        catch
        {
            // Keep default branding if settings cannot be queried before DB initialization
        }

        _lblApp.Text = storeName.ToUpperInvariant();
        Text = $"Đăng nhập - Hệ thống Quản lý Cửa hàng Sách {storeName}";
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        _authRepo ??= new AuthRepository();
        _lblError.Text = string.Empty;
        string username = _txtUsername.Text.Trim();
        string password = _txtPassword.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
        {
            _lblError.Text = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
            return;
        }

        try
        {
            var session = _authRepo.Authenticate(username, password, out string err, out var permissions);
            if (session == null)
            {
                _lblError.Text = err;
                return;
            }

            if (AuthorizationService.GetDefaultWorkspace(session.RoleName) == WorkspaceKind.Unknown)
            {
                SessionContext.Clear();
                _lblError.Text = "Tài khoản không có vai trò hợp lệ. Vui lòng liên hệ quản trị viên.";
                return;
            }

            SessionContext.SetUser(session, permissions);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            _lblError.Text = $"Lỗi kết nối CSDL: {ex.Message}";
        }
    }
}

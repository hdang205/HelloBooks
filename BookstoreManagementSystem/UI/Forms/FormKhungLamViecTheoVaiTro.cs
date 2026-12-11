using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Forms;

public partial class RoleWorkspaceForm : Form, IRoleWorkspaceForm
{
    private Button? _activeButton;
    private Action? _selectFirstNav;
    private bool? _manualCollapsed;
    private string _fullStoreName = "NHÀ SÁCH D&D";
    private bool _workspaceInitialized;
    private bool _loadCompleted;

    public bool RestartToLogin { get; private set; }

    protected virtual WorkspaceKind ExpectedWorkspace => WorkspaceKind.Manager;
    protected virtual string DepartmentSubtitle => string.Empty;
    protected virtual string FormTitlePrefix => string.Empty;
    protected virtual int NavButtonHeight => 35;
    protected virtual int NavButtonBottomMargin => 3;

    public RoleWorkspaceForm()
    {
        InitializeComponent();
    }

    protected bool IsInDesignMode() =>
        RoleWorkspaceShellController.IsDesignTime(this);

    private void RoleWorkspaceForm_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        AuthorizationService.EnsureWorkspaceAccess(ExpectedWorkspace);

        var user = SessionContext.CurrentUser;
        _lblUserInfo.Text = user != null ? $"{user.FullName} · {user.RoleName}" : "Chưa đăng nhập";

        ApplyStoreBranding(LoadInitialSettings());
        if (!_workspaceInitialized)
        {
            ReportSettingsRepository.SettingsUpdated += OnStoreSettingsUpdated;
            SessionContext.PermissionsChanged += OnSessionPermissionsChanged;
            _workspaceInitialized = true;
        }

        _loadCompleted = true;
        RebuildNavigationAndSelectFirst();
        ApplyResponsiveSidebar();
    }

    private void RoleWorkspaceForm_Resize(object? sender, EventArgs e)
    {
        if (!_loadCompleted || IsInDesignMode())
            return;

        ApplyResponsiveSidebar();
    }

    private void TopHeader_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(AppTheme.BorderColor, 1);
        e.Graphics.DrawLine(pen, 0, _topHeader.Height - 1, _topHeader.Width, _topHeader.Height - 1);
    }

    private void BtnToggleSidebar_Click(object? sender, EventArgs e)
    {
        bool currentlyCollapsed = _sidebar.Width <= 80;
        _manualCollapsed = !currentlyCollapsed;
        ApplyResponsiveSidebar();
    }

    private void BtnLogout_Click(object? sender, EventArgs e)
    {
        if (IsInDesignMode()) return;

        if (MessageBox.Show("Bạn có chắc muốn đăng xuất khỏi phiên làm việc hiện tại?", "Đăng xuất",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            SessionContext.Clear();
            RestartToLogin = true;
            Close();
        }
    }

    private void RebuildNavigationAndSelectFirst()
    {
        _navFlow.SuspendLayout();
        foreach (Control oldBtn in _navFlow.Controls) oldBtn.Dispose();
        _navFlow.Controls.Clear();
        _activeButton = null;
        _selectFirstNav = null;

        BuildNavigation();
        _navFlow.ResumeLayout(true);

        if (_selectFirstNav != null)
            _selectFirstNav();
        else
            ShowControlledAccessMessage("Tài khoản hiện tại chưa được cấp quyền XEM chức năng nào trong phân hệ này. Vui lòng liên hệ Admin.");

        ApplyResponsiveSidebar();
    }

    private void OnSessionPermissionsChanged()
    {
        if (IsDisposed) return;
        if (InvokeRequired)
        {
            BeginInvoke(OnSessionPermissionsChanged);
            return;
        }
        if (SessionContext.CurrentUser == null || SessionContext.DefaultWorkspace != ExpectedWorkspace)
        {
            MessageBox.Show("Phiên làm việc hoặc vai trò của tài khoản đã thay đổi. Vui lòng đăng nhập lại.", "Thông báo bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            RestartToLogin = true;
            Close();
            return;
        }
        RebuildNavigationAndSelectFirst();
    }

    protected virtual void BuildNavigation()
    {
    }

    private static SystemSettingsModel LoadInitialSettings()
    {
        try
        {
            return new ReportSettingsRepository().GetSettings();
        }
        catch
        {
            return new SystemSettingsModel();
        }
    }

    private void OnStoreSettingsUpdated(SystemSettingsModel settings)
    {
        if (IsDisposed) return;
        if (InvokeRequired)
        {
            BeginInvoke(() => ApplyStoreBranding(settings));
            return;
        }
        ApplyStoreBranding(settings);
    }

    private void ApplyStoreBranding(SystemSettingsModel settings)
    {
        _fullStoreName = string.IsNullOrWhiteSpace(settings.StoreName) ? "NHÀ SÁCH D&D" : settings.StoreName.Trim();
        Text = $" {_fullStoreName.ToUpperInvariant()}";
        _lblBrand.Text = _sidebar.Width <= 80 ? "D&D" : _fullStoreName.ToUpperInvariant();
        _lblBrandSub.Text = DepartmentSubtitle;
    }

    private void ApplyResponsiveSidebar()
    {
        if (IsDisposed) return;

        int w = ClientSize.Width;
        bool collapsed = _manualCollapsed ?? (w < 1180);

        int sidebarWidth;
        int btnWidth;
        int hostPadding;
        if (collapsed)
        {
            sidebarWidth = 56;
            btnWidth = 40;
            hostPadding = 10;
        }
        else if (w < 1320) // 1280x720
        {
            sidebarWidth = 196;
            btnWidth = 178;
            hostPadding = 10;
        }
        else if (w < 1500) // 1366x768 & 1440x900
        {
            sidebarWidth = 214;
            btnWidth = 194;
            hostPadding = 12;
        }
        else // >= 1600x900
        {
            sidebarWidth = 234;
            btnWidth = 212;
            hostPadding = 14;
        }

        _sidebar.Width = sidebarWidth;
        _contentHost.Padding = new Padding(hostPadding);

        _brandPanel.Height = collapsed ? 50 : 76;
        _lblBrand.Text = collapsed ? "D&D" : _fullStoreName.ToUpperInvariant();
        _lblBrand.TextAlign = collapsed ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft;
        _lblBrandSub.Visible = !collapsed;

        _btnLogout.Text = collapsed ? "⎋" : "Đăng xuất";

        foreach (Control c in _navFlow.Controls)
        {
            if (c is Button btn && btn.Tag is string fullTitle)
            {
                btn.Width = btnWidth;
                btn.Text = collapsed ? GetCompactBadge(fullTitle) : "  " + fullTitle;
                btn.TextAlign = collapsed ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft;
            }
        }
    }

    private static string GetCompactBadge(string title)
    {
        var words = title.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 1) return words[0][..Math.Min(2, words[0].Length)].ToUpperInvariant();
        return $"{char.ToUpperInvariant(words[0][0])}{char.ToUpperInvariant(words[^1][0])}";
    }

    protected void TryAddNav(string title, string moduleCode, Func<UserControl> viewFactory)
    {
        if (!SessionContext.HasPermission(moduleCode, PermissionActions.View)) return;
        AddNavButton(title, viewFactory);
    }

    protected void AddNavButton(string title, Func<UserControl> viewFactory)
    {
        var btn = CreateSidebarButton(title);
        void Activate()
        {
            try
            {
                SessionContext.ForceSyncPermissions();
                if (SessionContext.DefaultWorkspace != ExpectedWorkspace)
                {
                    MessageBox.Show("Vai trò tài khoản đã thay đổi. Vui lòng đăng nhập lại.", "Thông báo bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    RestartToLogin = true;
                    Close();
                    return;
                }

                var view = viewFactory();
                SetActiveButton(btn);
                _lblHeaderTitle.Text = title;
                LoadView(view);
            }
            catch (UnauthorizedAccessException ex)
            {
                ShowControlledAccessMessage(ex.Message);
                MessageBox.Show(ex.Message, "Không có quyền truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        btn.Click += (_, _) => Activate();
        _selectFirstNav ??= Activate;
        _navFlow.Controls.Add(btn);
    }

    protected void AddActionNavButton(string title, string moduleCode, Action onClick)
    {
        if (!SessionContext.HasPermission(moduleCode, PermissionActions.View)) return;
        var btn = CreateSidebarButton(title);
        btn.Click += (_, _) =>
        {
            try
            {
                SessionContext.RequirePermission(moduleCode, PermissionActions.View);
                onClick();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Không có quyền truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };
        _navFlow.Controls.Add(btn);
    }

    private void ShowControlledAccessMessage(string message)
    {
        _lblHeaderTitle.Text = "Thông báo phân quyền";
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(32) };
        panel.Paint += (_, e) =>
        {
            using var pen = new Pen(AppTheme.BorderColor, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        };
        var lbl = new Label
        {
            Text = message,
            Font = AppTheme.FontSubtitle,
            ForeColor = AppTheme.TextSecondary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };
        panel.Controls.Add(lbl);
        LoadView(panel);
    }

    private Button CreateSidebarButton(string title)
    {
        var btn = new Button
        {
            Tag = title,
            Text = "  " + title,
            UseMnemonic = false,
            Width = 212,
            Height = NavButtonHeight,
            Margin = new Padding(0, 0, 0, NavButtonBottomMargin),
            Padding = new Padding(4, 0, 4, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = AppTheme.SidebarBg,
            ForeColor = AppTheme.SidebarText,
            Font = AppTheme.FontRegular,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = AppTheme.SidebarHover;
        _navToolTip.SetToolTip(btn, title);
        return btn;
    }

    private void SetActiveButton(Button selected)
    {
        if (_activeButton != null)
        {
            _activeButton.BackColor = AppTheme.SidebarBg;
            _activeButton.ForeColor = AppTheme.SidebarText;
            _activeButton.Font = AppTheme.FontRegular;
        }

        _activeButton = selected;
        _activeButton.BackColor = AppTheme.SidebarActive;
        _activeButton.ForeColor = Color.White;
        _activeButton.Font = AppTheme.FontBold;
    }

    private void LoadView(Control view)
    {
        _contentHost.SuspendLayout();
        foreach (Control c in _contentHost.Controls) c.Dispose();
        _contentHost.Controls.Clear();
        view.Dock = DockStyle.Fill;
        _contentHost.Controls.Add(view);
        _contentHost.ResumeLayout(true);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (_workspaceInitialized)
        {
            ReportSettingsRepository.SettingsUpdated -= OnStoreSettingsUpdated;
            SessionContext.PermissionsChanged -= OnSessionPermissionsChanged;
        }
        base.OnFormClosed(e);
    }
}

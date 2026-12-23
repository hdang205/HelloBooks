using System.Diagnostics;
using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Forms;

public interface IRoleWorkspaceForm
{
    bool RestartToLogin { get; }
}

public sealed class RoleWorkspaceShellController
{
    private readonly Form _hostForm;
    private readonly WorkspaceKind _expectedWorkspace;
    private readonly string _departmentSubtitle;
    private readonly string _formTitlePrefix;
    private readonly Panel _sidebar;
    private readonly FlowLayoutPanel _navFlow;
    private readonly Panel _brandPanel;
    private readonly Label _lblBrand;
    private readonly Label _lblBrandSub;
    private readonly Button _btnLogout;
    private readonly Panel _topHeader;
    private readonly Label _lblHeaderTitle;
    private readonly Label _lblUserInfo;
    private readonly Panel _contentHost;
    private readonly ToolTip _navToolTip;

    private readonly List<NavEntry> _entries = new();
    private Button? _activeButton;
    private bool? _manualCollapsed;
    private string _fullStoreName = "NHÀ SÁCH D&D";
    private bool _workspaceInitialized;
    private bool _loadCompleted;

    private sealed class NavEntry
    {
        public required Button Button { get; init; }
        public required string Title { get; init; }
        public required string ModuleCode { get; init; }
        public required Func<UserControl>? ViewFactory { get; init; }
        public required Action? OnActionClick { get; init; }
        public Func<Task>? Activate { get; set; }
    }

    public bool RestartToLogin { get; private set; }

    public RoleWorkspaceShellController(
        Form hostForm,
        WorkspaceKind expectedWorkspace,
        string departmentSubtitle,
        string formTitlePrefix,
        Panel sidebar,
        FlowLayoutPanel navFlow,
        Panel brandPanel,
        Label lblBrand,
        Label lblBrandSub,
        Button btnLogout,
        Panel topHeader,
        Label lblHeaderTitle,
        Label lblUserInfo,
        Panel contentHost,
        ToolTip navToolTip)
    {
        _hostForm = hostForm;
        _expectedWorkspace = expectedWorkspace;
        _departmentSubtitle = departmentSubtitle;
        _formTitlePrefix = formTitlePrefix;
        _sidebar = sidebar;
        _navFlow = navFlow;
        _brandPanel = brandPanel;
        _lblBrand = lblBrand;
        _lblBrandSub = lblBrandSub;
        _btnLogout = btnLogout;
        _topHeader = topHeader;
        _lblHeaderTitle = lblHeaderTitle;
        _lblUserInfo = lblUserInfo;
        _contentHost = contentHost;
        _navToolTip = navToolTip;
    }

    public static bool IsDesignTime(Control control)
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            return true;

        for (Control? cur = control; cur != null; cur = cur.Parent)
        {
            if (cur.Site?.DesignMode == true)
                return true;
        }

        string proc = Environment.ProcessPath ?? string.Empty;
        return proc.Contains("DesignToolsServer", StringComparison.OrdinalIgnoreCase) ||
               proc.Contains("devenv", StringComparison.OrdinalIgnoreCase);
    }

    public void RegisterNav(Button button, string title, string moduleCode, Func<UserControl> viewFactory)
    {
        var entry = new NavEntry
        {
            Button = button,
            Title = title,
            ModuleCode = moduleCode,
            ViewFactory = viewFactory,
            OnActionClick = null
        };
        entry.Activate = () => ActivateViewEntryAsync(entry);
        button.Tag = title;
        _navToolTip.SetToolTip(button, title);
        button.Click += async (_, _) => await entry.Activate!();
        _entries.Add(entry);
    }

    public void RegisterActionNav(Button button, string title, string moduleCode, Action onClick)
    {
        var entry = new NavEntry
        {
            Button = button,
            Title = title,
            ModuleCode = moduleCode,
            ViewFactory = null,
            OnActionClick = onClick
        };
        entry.Activate = () => ActivateActionEntryAsync(entry);
        button.Tag = title;
        _navToolTip.SetToolTip(button, title);
        button.Click += async (_, _) => await entry.Activate!();
        _entries.Add(entry);
    }

    public async Task HandleLoadAsync(Action configureEntries, SystemSettingsModel? initialSettings)
    {
        if (IsDesignTime(_hostForm))
            return;

        var timer = Stopwatch.StartNew();
        AuthorizationService.EnsureWorkspaceAccess(_expectedWorkspace);

        var user = SessionContext.CurrentUser;
        _lblUserInfo.Text = user != null ? $"{user.FullName} · {user.RoleName}" : "Chưa đăng nhập";

        ShowLoadingStatus("Đang tải phân hệ được cấp quyền...");
        try
        {
            SystemSettingsModel settings = initialSettings ??
                await StartupPerformance.MeasureAsync(
                    "Workspace branding settings",
                    () => Task.Run(LoadInitialSettings));
            ApplyStoreBranding(settings);
            if (!_workspaceInitialized)
            {
                _entries.Clear();
                configureEntries();
                ReportSettingsRepository.SettingsUpdated += OnStoreSettingsUpdated;
                SessionContext.PermissionsChanged += OnSessionPermissionsChanged;
                _workspaceInitialized = true;
            }

            _loadCompleted = true;
            await RebuildNavigationAndSelectFirstAsync();
            ApplyResponsiveSidebar();
        }
        finally
        {
            StartupPerformance.Record("Workspace shell initialization", timer.Elapsed);
        }
    }

    public void HandleResize()
    {
        if (!_loadCompleted || IsDesignTime(_hostForm))
            return;

        ApplyResponsiveSidebar();
    }

    public void HandleTopHeaderPaint(PaintEventArgs e)
    {
        using var pen = new Pen(AppTheme.BorderColor, 1);
        e.Graphics.DrawLine(pen, 0, _topHeader.Height - 1, _topHeader.Width, _topHeader.Height - 1);
    }

    public static void PaintCardBorder(object? sender, PaintEventArgs e)
    {
        if (sender is Control panel)
        {
            using var pen = new Pen(AppTheme.BorderColor, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }
    }

    public void HandleToggleSidebar()
    {
        if (IsDesignTime(_hostForm)) return;
        bool currentlyCollapsed = _sidebar.Width <= 80;
        _manualCollapsed = !currentlyCollapsed;
        ApplyResponsiveSidebar();
    }

    public void HandleLogout()
    {
        if (IsDesignTime(_hostForm)) return;

        if (MessageBox.Show("Bạn có chắc muốn đăng xuất khỏi phiên làm việc hiện tại?", "Đăng xuất",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            SessionContext.Clear();
            RestartToLogin = true;
            _hostForm.Close();
        }
    }

    public void HandleFormClosed()
    {
        if (_workspaceInitialized)
        {
            ReportSettingsRepository.SettingsUpdated -= OnStoreSettingsUpdated;
            SessionContext.PermissionsChanged -= OnSessionPermissionsChanged;
        }
    }

    private async Task RebuildNavigationAndSelectFirstAsync()
    {
        _navFlow.SuspendLayout();
        _navFlow.Controls.Clear();
        _activeButton = null;

        Func<Task>? selectFirstNav = null;
        foreach (var entry in _entries)
        {
            ResetButtonVisual(entry.Button);
            if (!SessionContext.HasPermission(entry.ModuleCode, PermissionActions.View))
                continue;

            _navFlow.Controls.Add(entry.Button);
            if (entry.ViewFactory != null && selectFirstNav == null)
                selectFirstNav = entry.Activate;
        }
        _navFlow.ResumeLayout(true);

        if (selectFirstNav != null)
            await selectFirstNav();
        else
            ShowControlledAccessMessage("Tài khoản hiện tại chưa được cấp quyền XEM chức năng nào trong phân hệ này. Vui lòng liên hệ Admin.");

        ApplyResponsiveSidebar();
    }

    private async Task ActivateViewEntryAsync(NavEntry entry)
    {
        try
        {
            await StartupPerformance.MeasureAsync(
                "Workspace permission sync",
                () => Task.Run(SessionContext.ForceSyncPermissions));
            if (SessionContext.DefaultWorkspace != _expectedWorkspace)
            {
                MessageBox.Show("Vai trò tài khoản đã thay đổi. Vui lòng đăng nhập lại.", "Thông báo bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RestartToLogin = true;
                _hostForm.Close();
                return;
            }

            if (!SessionContext.HasPermission(entry.ModuleCode, PermissionActions.View))
                throw new UnauthorizedAccessException($"Tài khoản hiện tại không có quyền VIEW trên phân hệ '{entry.ModuleCode}'.");

            SetActiveButton(entry.Button);
            _lblHeaderTitle.Text = entry.Title;
            await Task.Yield();
            if (_hostForm.IsDisposed || _hostForm.Disposing)
                return;

            var viewTimer = Stopwatch.StartNew();
            var view = entry.ViewFactory!();
            LoadView(view);
            StartupPerformance.Record("Initial view construction and attachment", viewTimer.Elapsed);
        }
        catch (UnauthorizedAccessException ex)
        {
            ShowControlledAccessMessage(ex.Message);
            MessageBox.Show(ex.Message, "Không có quyền truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async Task ActivateActionEntryAsync(NavEntry entry)
    {
        try
        {
            await StartupPerformance.MeasureAsync(
                "Workspace permission sync",
                () => Task.Run(SessionContext.ForceSyncPermissions));
            SessionContext.RequirePermission(entry.ModuleCode, PermissionActions.View);
            entry.OnActionClick?.Invoke();
        }
        catch (UnauthorizedAccessException ex)
        {
            MessageBox.Show(ex.Message, "Không có quyền truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async void OnSessionPermissionsChanged()
    {
        if (_hostForm.IsDisposed) return;
        if (_hostForm.InvokeRequired)
        {
            _hostForm.BeginInvoke(OnSessionPermissionsChanged);
            return;
        }
        if (SessionContext.CurrentUser == null || SessionContext.DefaultWorkspace != _expectedWorkspace)
        {
            MessageBox.Show("Phiên làm việc hoặc vai trò của tài khoản đã thay đổi. Vui lòng đăng nhập lại.", "Thông báo bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            RestartToLogin = true;
            _hostForm.Close();
            return;
        }
        await RebuildNavigationAndSelectFirstAsync();
    }

    private void ApplyResponsiveSidebar()
    {
        if (_hostForm.IsDisposed) return;

        int w = _hostForm.ClientSize.Width;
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
        else if (w < 1320)
        {
            sidebarWidth = 196;
            btnWidth = 178;
            hostPadding = 10;
        }
        else if (w < 1500)
        {
            sidebarWidth = 214;
            btnWidth = 194;
            hostPadding = 12;
        }
        else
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
        _lblBrandSub.Visible = !collapsed && !string.IsNullOrWhiteSpace(_departmentSubtitle);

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

    private void ResetButtonVisual(Button btn)
    {
        btn.BackColor = AppTheme.SidebarBg;
        btn.ForeColor = AppTheme.SidebarText;
        btn.Font = AppTheme.FontRegular;
    }

    private void SetActiveButton(Button selected)
    {
        foreach (var entry in _entries)
            ResetButtonVisual(entry.Button);

        if (_activeButton != null)
            ResetButtonVisual(_activeButton);

        _activeButton = selected;
        _activeButton.BackColor = AppTheme.SidebarActive;
        _activeButton.ForeColor = Color.White;
        _activeButton.Font = AppTheme.FontBold;
    }

    private void LoadView(Control view)
    {
        // Snapshot first: disposing a child removes it from Controls, so
        // disposing inside a foreach over Controls mutates the collection
        // being enumerated. Swap the views under SuspendLayout, then
        // dispose the old view only after the new one is in place, so the
        // content area never paints an empty intermediate state.
        var oldControls = _contentHost.Controls.Cast<Control>().ToArray();
        _contentHost.SuspendLayout();
        try
        {
            _contentHost.Controls.Clear();
            view.Dock = DockStyle.Fill;
            _contentHost.Controls.Add(view);
        }
        finally
        {
            _contentHost.ResumeLayout(true);
        }

        foreach (var old in oldControls)
        {
            if (!ReferenceEquals(old, view))
                old.Dispose();
        }
    }

    private void ShowControlledAccessMessage(string message)
    {
        _lblHeaderTitle.Text = "Thông báo phân quyền";
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(32) };
        panel.Paint += PaintCardBorder;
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

    private void ShowLoadingStatus(string message)
    {
        LoadView(new Label
        {
            Text = message,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = AppTheme.FontSubtitle,
            ForeColor = AppTheme.TextSecondary,
            BackColor = Color.White
        });
    }

    private static SystemSettingsModel LoadInitialSettings()
    {
        try
        {
            return new ReportSettingsRepository().GetSettings();
        }
        catch (Exception ex)
        {
            StartupPerformance.RecordFailure("Workspace branding settings", ex);
            return new SystemSettingsModel();
        }
    }

    private void OnStoreSettingsUpdated(SystemSettingsModel settings)
    {
        if (_hostForm.IsDisposed) return;
        if (_hostForm.InvokeRequired)
        {
            _hostForm.BeginInvoke(() => ApplyStoreBranding(settings));
            return;
        }
        ApplyStoreBranding(settings);
    }

    private void ApplyStoreBranding(SystemSettingsModel settings)
    {
        _fullStoreName = string.IsNullOrWhiteSpace(settings.StoreName) ? "NHÀ SÁCH D&D" : settings.StoreName.Trim();
        _hostForm.Text = string.IsNullOrWhiteSpace(_formTitlePrefix)
            ? $" {_fullStoreName.ToUpperInvariant()}"
            : $"{_formTitlePrefix} – {_fullStoreName.ToUpperInvariant()}";
        _lblBrand.Text = _sidebar.Width <= 80 ? "D&D" : _fullStoreName.ToUpperInvariant();
        _lblBrandSub.Text = _departmentSubtitle;
    }
}

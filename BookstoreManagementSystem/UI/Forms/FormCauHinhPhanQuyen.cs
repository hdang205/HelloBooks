using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class PermissionConfigForm : Form
{
    private PermissionRepository? _permRepo;
    private StaffAccountRepository? _staffRepo;

    private List<RolePermissionMatrixItem> _roleItems = new();
    private List<MatrixPivotRow> _rolePivotRows = new();
    private List<UserPermissionOverrideItem> _userItems = new();
    private List<MatrixPivotRow> _userPivotRows = new();
    private readonly int? _initialUserId;
    private readonly bool _startOnUserTab;
    private bool _initialized;

    private static readonly (string ActionCode, string Header)[] ActionColumns =
    [
        (PermissionActions.View, "VIEW"),
        (PermissionActions.Create, "CREATE"),
        (PermissionActions.Update, "UPDATE"),
        (PermissionActions.Delete, "DELETE"),
        (PermissionActions.Approve, "APPROVE"),
        (PermissionActions.Export, "EXPORT")
    ];

    public PermissionConfigForm() : this(null, false)
    {
    }

    public PermissionConfigForm(int? initialUserId, bool startOnUserTab = false)
    {
        _initialUserId = initialUserId;
        _startOnUserTab = startOnUserTab;
        InitializeComponent();
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void EnsureRepositories()
    {
        _permRepo ??= new PermissionRepository();
        _staffRepo ??= new StaffAccountRepository();
    }

    private void PermissionConfigForm_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(ModuleCodes.Permissions, PermissionActions.View);
        EnsureRepositories();

        bool canUpdate = SessionContext.HasPermission(ModuleCodes.Permissions, PermissionActions.Update);
        _btnRoleAll.Enabled = _btnRoleNone.Enabled = _btnRoleSave.Enabled = canUpdate;
        _btnUserReset.Enabled = _btnUserSave.Enabled = canUpdate;
        _gridRole.ReadOnly = !canUpdate;
        _gridUser.ReadOnly = !canUpdate;

        _initialized = false;
        LoadRoles();
        LoadUsers();
        _initialized = true;

        LoadRoleMatrix();
        LoadUserOverrides();

        if (_startOnUserTab && _tabs.TabPages.Count > 1)
            _tabs.SelectedIndex = 1;
    }

    private void CardPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Control panel)
        {
            using var pen = new Pen(AppTheme.BorderColor, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }
    }

    private void MatrixGrid_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (sender is DataGridView grid && grid.IsCurrentCellDirty)
            grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
    }

    private void CboRoles_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_initialized && !IsInDesignMode())
            LoadRoleMatrix();
    }

    private void TxtRoleSearch_TextChanged(object? sender, EventArgs e)
    {
        if (_initialized && !IsInDesignMode())
            BindRoleGrid();
    }

    private void BtnRoleAll_Click(object? sender, EventArgs e)
    {
        foreach (var r in _roleItems) r.IsGranted = true;
        BuildRolePivot();
    }

    private void BtnRoleNone_Click(object? sender, EventArgs e)
    {
        foreach (var r in _roleItems) r.IsGranted = false;
        BuildRolePivot();
    }

    private void BtnRoleSave_Click(object? sender, EventArgs e)
    {
        SaveRoleMatrix();
    }

    private void CboUsers_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_initialized && !IsInDesignMode())
            LoadUserOverrides();
    }

    private void TxtUserSearch_TextChanged(object? sender, EventArgs e)
    {
        if (_initialized && !IsInDesignMode())
            BindUserGrid();
    }

    private void BtnUserReset_Click(object? sender, EventArgs e)
    {
        foreach (var item in _userItems) item.UserOverride = null;
        BuildUserPivot();
    }

    private void BtnUserSave_Click(object? sender, EventArgs e)
    {
        SaveUserOverrides();
    }

    private void LoadRoles()
    {
        EnsureRepositories();
        var roles = _staffRepo!.GetRoles();
        _cboRoles.BindingContext = new BindingContext();
        _cboRoles.DisplayMember = "RoleName";
        _cboRoles.ValueMember = "RoleId";
        _cboRoles.DataSource = roles;
    }

    private void LoadUsers()
    {
        EnsureRepositories();
        var accounts = _staffRepo!.GetUserAccounts()
            .Select(u => new UserChoice
            {
                Account = u,
                DisplayText = string.IsNullOrWhiteSpace(u.StaffName)
                    ? $"{u.Username} ({u.RoleName})"
                    : $"{u.StaffName} - {u.Username} ({u.RoleName})"
            }).ToList();

        _cboUsers.BindingContext = new BindingContext();
        _cboUsers.DisplayMember = nameof(UserChoice.DisplayText);
        _cboUsers.ValueMember = nameof(UserChoice.UserId);
        _cboUsers.DataSource = accounts;

        if (_initialUserId.HasValue)
            _cboUsers.SelectedValue = _initialUserId.Value;
    }

    private void LoadRoleMatrix()
    {
        EnsureRepositories();
        if (_cboRoles.SelectedItem is not RoleItem role) return;
        _roleItems = _permRepo!.GetRoleMatrix(role.RoleId);
        BuildRolePivot();
    }

    private void BuildRolePivot()
    {
        bool isAdminRole = _cboRoles.SelectedItem is RoleItem role &&
                           string.Equals(AuthorizationService.NormalizeRoleName(role.RoleName), RoleNames.Admin, StringComparison.OrdinalIgnoreCase);

        _rolePivotRows = _roleItems
            .GroupBy(x => (x.ModuleGroup, x.ModuleCode, x.ModuleName))
            .Select(g =>
            {
                var row = new MatrixPivotRow
                {
                    ModuleGroup = g.Key.ModuleGroup,
                    ModuleCode = g.Key.ModuleCode,
                    ModuleName = g.Key.ModuleName
                };
                foreach (var item in g)
                {
                    bool locked = !isAdminRole && AuthorizationService.IsAdminRestrictedModule(item.ModuleCode, item.ActionCode);
                    row.Cells[item.ActionCode] = new MatrixCellState(item.PermissionId, item.IsGranted, locked);
                }
                row.SyncPropertiesFromCells();
                return row;
            }).ToList();

        BindRoleGrid();
    }

    private void BindRoleGrid()
    {
        string kw = _txtRoleSearch.Text.Trim();
        var filtered = string.IsNullOrEmpty(kw)
            ? _rolePivotRows
            : _rolePivotRows.Where(r => r.ModuleName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                                        r.ModuleGroup.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

        BindPivotToGrid(_gridRole, filtered);
    }

    private void SaveRoleMatrix()
    {
        EnsureRepositories();
        if (_cboRoles.SelectedItem is not RoleItem role) return;
        _gridRole.EndEdit();

        foreach (var row in _rolePivotRows)
            row.PushPropertiesBackToCells();

        bool isAdminRole = string.Equals(AuthorizationService.NormalizeRoleName(role.RoleName), RoleNames.Admin, StringComparison.OrdinalIgnoreCase);
        var updates = new List<(int PermissionId, bool IsGranted)>();
        foreach (var item in _roleItems)
        {
            foreach (var pr in _rolePivotRows)
            {
                if (pr.Cells.TryGetValue(item.ActionCode, out var cell) && cell.PermissionId == item.PermissionId)
                {
                    item.IsGranted = cell.Checked;
                    if (!isAdminRole && AuthorizationService.IsAdminRestrictedModule(item.ModuleCode, item.ActionCode))
                        item.IsGranted = false;
                    if (isAdminRole && item.ModuleCode is ModuleCodes.Permissions or ModuleCodes.Accounts)
                        item.IsGranted = true;
                    updates.Add((item.PermissionId, item.IsGranted));
                    break;
                }
            }
        }

        _permRepo!.SaveRoleMatrix(role.RoleId, updates);
        MessageBox.Show($"Đã lưu phân quyền cho vai trò '{role.RoleName}'.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadUserOverrides();
    }

    private void LoadUserOverrides()
    {
        EnsureRepositories();
        if (_cboUsers.SelectedItem is not UserChoice choice) return;
        _userItems = _permRepo!.GetUserOverrides(choice.Account.UserId, choice.Account.RoleId);
        BuildUserPivot();
    }

    private void BuildUserPivot()
    {
        bool isAdminUser = _cboUsers.SelectedItem is UserChoice choice &&
                           string.Equals(AuthorizationService.NormalizeRoleName(choice.Account.RoleName), RoleNames.Admin, StringComparison.OrdinalIgnoreCase);

        _userPivotRows = _userItems
            .GroupBy(x => (x.ModuleGroup, x.ModuleCode, x.ModuleName))
            .Select(g =>
            {
                var row = new MatrixPivotRow
                {
                    ModuleGroup = g.Key.ModuleGroup,
                    ModuleCode = g.Key.ModuleCode,
                    ModuleName = g.Key.ModuleName
                };
                foreach (var item in g)
                {
                    bool locked = !isAdminUser && AuthorizationService.IsAdminRestrictedModule(item.ModuleCode, item.ActionCode);
                    bool effective = !locked && item.EffectiveGranted;
                    row.Cells[item.ActionCode] = new MatrixCellState(item.PermissionId, effective, locked);
                }
                row.SyncPropertiesFromCells();
                return row;
            }).ToList();

        BindUserGrid();
    }

    private void BindUserGrid()
    {
        string kw = _txtUserSearch.Text.Trim();
        var filtered = string.IsNullOrEmpty(kw)
            ? _userPivotRows
            : _userPivotRows.Where(r => r.ModuleName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                                        r.ModuleGroup.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

        BindPivotToGrid(_gridUser, filtered);
    }

    private void SaveUserOverrides()
    {
        EnsureRepositories();
        if (_cboUsers.SelectedItem is not UserChoice choice) return;
        _gridUser.EndEdit();

        foreach (var row in _userPivotRows)
            row.PushPropertiesBackToCells();

        try
        {
            var updates = new List<(int PermissionId, bool? IsAllowed)>();
            foreach (var item in _userItems)
            {
                foreach (var pr in _userPivotRows)
                {
                    if (pr.Cells.TryGetValue(item.ActionCode, out var cell) && cell.PermissionId == item.PermissionId)
                    {
                        bool desired = cell.Checked;
                        item.UserOverride = desired == item.RoleDefaultGranted ? null : desired;
                        updates.Add((item.PermissionId, item.UserOverride));
                        break;
                    }
                }
            }

            _permRepo!.SaveUserOverrides(choice.Account.UserId, choice.Account.RoleId, updates);
            MessageBox.Show($"Đã lưu phân quyền cho tài khoản '{choice.Account.Username}'.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUserOverrides();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi lưu phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static void BindPivotToGrid(DataGridView grid, List<MatrixPivotRow> rows)
    {
        grid.Columns.Clear();
        grid.DataSource = null;

        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(MatrixPivotRow.ModuleGroup), HeaderText = "Phân hệ", ReadOnly = true, FillWeight = 110 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(MatrixPivotRow.ModuleName), HeaderText = "Chức năng", ReadOnly = true, FillWeight = 190 });

        foreach (var (action, header) in ActionColumns)
        {
            grid.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = action,
                DataPropertyName = action switch
                {
                    PermissionActions.View => nameof(MatrixPivotRow.View),
                    PermissionActions.Create => nameof(MatrixPivotRow.Create),
                    PermissionActions.Update => nameof(MatrixPivotRow.Update),
                    PermissionActions.Delete => nameof(MatrixPivotRow.Delete),
                    PermissionActions.Approve => nameof(MatrixPivotRow.Approve),
                    _ => nameof(MatrixPivotRow.Export)
                },
                HeaderText = header,
                FillWeight = 62
            });
        }

        grid.DataSource = rows;

        // Lock unavailable actions and security-boundary cells visually & interactively
        for (int r = 0; r < rows.Count; r++)
        {
            var rowModel = rows[r];
            foreach (var (action, _) in ActionColumns)
            {
                var cell = grid.Rows[r].Cells[action];
                if (!rowModel.Cells.TryGetValue(action, out var state) || state.Locked)
                {
                    cell.ReadOnly = true;
                    cell.Style.BackColor = Color.FromArgb(244, 240, 242);
                }
            }
        }
    }

    private sealed class UserChoice
    {
        public required UserAccount Account { get; init; }
        public int UserId => Account.UserId;
        public string DisplayText { get; init; } = string.Empty;
    }

    private sealed class MatrixCellState
    {
        public int PermissionId { get; }
        public bool Checked { get; set; }
        public bool Locked { get; }

        public MatrixCellState(int permissionId, bool isChecked, bool locked)
        {
            PermissionId = permissionId;
            Checked = isChecked;
            Locked = locked;
        }
    }

    private sealed class MatrixPivotRow
    {
        public string ModuleGroup { get; init; } = string.Empty;
        public string ModuleCode { get; init; } = string.Empty;
        public string ModuleName { get; init; } = string.Empty;
        public Dictionary<string, MatrixCellState> Cells { get; } = new(StringComparer.OrdinalIgnoreCase);

        public bool View { get; set; }
        public bool Create { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
        public bool Approve { get; set; }
        public bool Export { get; set; }

        public void SyncPropertiesFromCells()
        {
            View = Cells.TryGetValue(PermissionActions.View, out var v) && v.Checked;
            Create = Cells.TryGetValue(PermissionActions.Create, out var c) && c.Checked;
            Update = Cells.TryGetValue(PermissionActions.Update, out var u) && u.Checked;
            Delete = Cells.TryGetValue(PermissionActions.Delete, out var d) && d.Checked;
            Approve = Cells.TryGetValue(PermissionActions.Approve, out var a) && a.Checked;
            Export = Cells.TryGetValue(PermissionActions.Export, out var e) && e.Checked;
        }

        public void PushPropertiesBackToCells()
        {
            SetCell(PermissionActions.View, View);
            SetCell(PermissionActions.Create, Create);
            SetCell(PermissionActions.Update, Update);
            SetCell(PermissionActions.Delete, Delete);
            SetCell(PermissionActions.Approve, Approve);
            SetCell(PermissionActions.Export, Export);
        }

        private void SetCell(string action, bool value)
        {
            if (Cells.TryGetValue(action, out var cell) && !cell.Locked)
                cell.Checked = value;
        }
    }

    private void label2_Click(object? sender, EventArgs e)
    {

    }
}

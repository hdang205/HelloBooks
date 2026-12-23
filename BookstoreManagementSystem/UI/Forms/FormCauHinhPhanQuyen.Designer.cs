#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class PermissionConfigForm
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.TabControl _tabs = null!;
    private System.Windows.Forms.TabPage _tabRole = null!;
    private System.Windows.Forms.FlowLayoutPanel _roleTopFlow = null!;
    private System.Windows.Forms.Label _lblRoleTitle = null!;
    private System.Windows.Forms.ComboBox _cboRoles = null!;
    private System.Windows.Forms.TextBox _txtRoleSearch = null!;
    private System.Windows.Forms.Button _btnRoleAll = null!;
    private System.Windows.Forms.Button _btnRoleNone = null!;
    private System.Windows.Forms.Button _btnRoleSave = null!;
    private System.Windows.Forms.Panel _roleGridCard = null!;
    private System.Windows.Forms.DataGridView _gridRole = null!;
    private System.Windows.Forms.TabPage _tabUser = null!;
    private System.Windows.Forms.FlowLayoutPanel _userTopFlow = null!;
    private System.Windows.Forms.Label _lblUserTitle = null!;
    private System.Windows.Forms.ComboBox _cboUsers = null!;
    private System.Windows.Forms.TextBox _txtUserSearch = null!;
    private System.Windows.Forms.Button _btnUserReset = null!;
    private System.Windows.Forms.Button _btnUserSave = null!;
    private System.Windows.Forms.Panel _userGridCard = null!;
    private System.Windows.Forms.DataGridView _gridUser = null!;
    private System.Windows.Forms.Label _lblPriority = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
        _tabs = new TabControl();
        _tabRole = new TabPage();
        _roleGridCard = new Panel();
        _gridRole = new DataGridView();
        _roleTopFlow = new FlowLayoutPanel();
        _lblRoleTitle = new Label();
        _cboRoles = new ComboBox();
        _txtRoleSearch = new TextBox();
        _btnRoleAll = new Button();
        _btnRoleNone = new Button();
        _btnRoleSave = new Button();
        _tabUser = new TabPage();
        _userGridCard = new Panel();
        _gridUser = new DataGridView();
        _lblPriority = new Label();
        _userTopFlow = new FlowLayoutPanel();
        _lblUserTitle = new Label();
        _cboUsers = new ComboBox();
        _txtUserSearch = new TextBox();
        _btnUserReset = new Button();
        _btnUserSave = new Button();
        label1 = new Label();
        label2 = new Label();
        _tabs.SuspendLayout();
        _tabRole.SuspendLayout();
        _roleGridCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_gridRole).BeginInit();
        _roleTopFlow.SuspendLayout();
        _tabUser.SuspendLayout();
        _userGridCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_gridUser).BeginInit();
        _userTopFlow.SuspendLayout();
        SuspendLayout();
        // 
        // _tabs
        // 
        _tabs.Controls.Add(_tabRole);
        _tabs.Controls.Add(_tabUser);
        _tabs.Dock = DockStyle.Fill;
        _tabs.Location = new Point(0, 0);
        _tabs.Name = "_tabs";
        _tabs.SelectedIndex = 0;
        _tabs.Size = new Size(1044, 641);
        _tabs.TabIndex = 0;
        // 
        // _tabRole
        // 
        _tabRole.BackColor = Color.FromArgb(255, 247, 250);
        _tabRole.Controls.Add(_roleGridCard);
        _tabRole.Controls.Add(_roleTopFlow);
        _tabRole.Location = new Point(4, 28);
        _tabRole.Name = "_tabRole";
        _tabRole.Padding = new Padding(12);
        _tabRole.Size = new Size(1036, 609);
        _tabRole.TabIndex = 0;
        _tabRole.Text = "Phân quyền theo Vai trò";
        // 
        // _roleGridCard
        // 
        _roleGridCard.BackColor = Color.White;
        _roleGridCard.Controls.Add(label2);
        _roleGridCard.Controls.Add(label1);
        _roleGridCard.Controls.Add(_gridRole);
        _roleGridCard.Dock = DockStyle.Fill;
        _roleGridCard.Location = new Point(12, 60);
        _roleGridCard.Name = "_roleGridCard";
        _roleGridCard.Padding = new Padding(1);
        _roleGridCard.Size = new Size(1012, 537);
        _roleGridCard.TabIndex = 1;
        _roleGridCard.Paint += CardPanel_Paint;
        // 
        // _gridRole
        // 
        _gridRole.AllowUserToAddRows = false;
        _gridRole.AllowUserToDeleteRows = false;
        _gridRole.AllowUserToResizeRows = false;
        dataGridViewCellStyle7.BackColor = Color.FromArgb(255, 250, 252);
        _gridRole.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
        _gridRole.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _gridRole.BackgroundColor = Color.White;
        _gridRole.BorderStyle = BorderStyle.None;
        _gridRole.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _gridRole.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle8.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle8.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle8.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle8.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
        _gridRole.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
        _gridRole.ColumnHeadersHeight = 42;
        _gridRole.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle9.BackColor = Color.White;
        dataGridViewCellStyle9.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle9.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle9.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(252, 229, 239);
        dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
        _gridRole.DefaultCellStyle = dataGridViewCellStyle9;
        _gridRole.Dock = DockStyle.Fill;
        _gridRole.EditMode = DataGridViewEditMode.EditOnEnter;
        _gridRole.EnableHeadersVisualStyles = false;
        _gridRole.GridColor = Color.FromArgb(242, 220, 230);
        _gridRole.Location = new Point(1, 1);
        _gridRole.MultiSelect = false;
        _gridRole.Name = "_gridRole";
        _gridRole.RowHeadersVisible = false;
        _gridRole.RowHeadersWidth = 49;
        _gridRole.RowTemplate.Height = 38;
        _gridRole.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _gridRole.Size = new Size(1010, 535);
        _gridRole.TabIndex = 0;
        _gridRole.CurrentCellDirtyStateChanged += MatrixGrid_CurrentCellDirtyStateChanged;
        // 
        // _roleTopFlow
        // 
        _roleTopFlow.Controls.Add(_lblRoleTitle);
        _roleTopFlow.Controls.Add(_cboRoles);
        _roleTopFlow.Controls.Add(_txtRoleSearch);
        _roleTopFlow.Controls.Add(_btnRoleAll);
        _roleTopFlow.Controls.Add(_btnRoleNone);
        _roleTopFlow.Controls.Add(_btnRoleSave);
        _roleTopFlow.Dock = DockStyle.Top;
        _roleTopFlow.Location = new Point(12, 12);
        _roleTopFlow.Name = "_roleTopFlow";
        _roleTopFlow.Size = new Size(1012, 48);
        _roleTopFlow.TabIndex = 0;
        _roleTopFlow.WrapContents = false;
        // 
        // _lblRoleTitle
        // 
        _lblRoleTitle.AutoSize = true;
        _lblRoleTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblRoleTitle.ForeColor = Color.FromArgb(73, 59, 70);
        _lblRoleTitle.Location = new Point(3, 0);
        _lblRoleTitle.Name = "_lblRoleTitle";
        _lblRoleTitle.Padding = new Padding(0, 10, 6, 0);
        _lblRoleTitle.Size = new Size(70, 31);
        _lblRoleTitle.TabIndex = 0;
        _lblRoleTitle.Text = "Vai trò:";
        // 
        // _cboRoles
        // 
        _cboRoles.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboRoles.FormattingEnabled = true;
        _cboRoles.Location = new Point(79, 3);
        _cboRoles.Name = "_cboRoles";
        _cboRoles.Size = new Size(220, 27);
        _cboRoles.TabIndex = 1;
        _cboRoles.SelectedIndexChanged += CboRoles_SelectedIndexChanged;
        // 
        // _txtRoleSearch
        // 
        _txtRoleSearch.Location = new Point(305, 3);
        _txtRoleSearch.Name = "_txtRoleSearch";
        _txtRoleSearch.PlaceholderText = "Tìm chức năng...";
        _txtRoleSearch.Size = new Size(200, 26);
        _txtRoleSearch.TabIndex = 2;
        _txtRoleSearch.TextChanged += TxtRoleSearch_TextChanged;
        // 
        // _btnRoleAll
        // 
        _btnRoleAll.BackColor = Color.White;
        _btnRoleAll.Cursor = Cursors.Hand;
        _btnRoleAll.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnRoleAll.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnRoleAll.FlatStyle = FlatStyle.Flat;
        _btnRoleAll.Font = new Font("Segoe UI", 9.5F);
        _btnRoleAll.ForeColor = Color.FromArgb(73, 59, 70);
        _btnRoleAll.Location = new Point(511, 3);
        _btnRoleAll.Name = "_btnRoleAll";
        _btnRoleAll.Size = new Size(105, 36);
        _btnRoleAll.TabIndex = 3;
        _btnRoleAll.Text = "Chọn tất cả";
        _btnRoleAll.UseMnemonic = false;
        _btnRoleAll.UseVisualStyleBackColor = false;
        _btnRoleAll.Click += BtnRoleAll_Click;
        // 
        // _btnRoleNone
        // 
        _btnRoleNone.BackColor = Color.White;
        _btnRoleNone.Cursor = Cursors.Hand;
        _btnRoleNone.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnRoleNone.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnRoleNone.FlatStyle = FlatStyle.Flat;
        _btnRoleNone.Font = new Font("Segoe UI", 9.5F);
        _btnRoleNone.ForeColor = Color.FromArgb(73, 59, 70);
        _btnRoleNone.Location = new Point(622, 3);
        _btnRoleNone.Name = "_btnRoleNone";
        _btnRoleNone.Size = new Size(95, 36);
        _btnRoleNone.TabIndex = 4;
        _btnRoleNone.Text = "Bỏ tất cả";
        _btnRoleNone.UseMnemonic = false;
        _btnRoleNone.UseVisualStyleBackColor = false;
        _btnRoleNone.Click += BtnRoleNone_Click;
        // 
        // _btnRoleSave
        // 
        _btnRoleSave.BackColor = Color.FromArgb(239, 190, 208);
        _btnRoleSave.Cursor = Cursors.Hand;
        _btnRoleSave.FlatAppearance.BorderSize = 0;
        _btnRoleSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 171, 192);
        _btnRoleSave.FlatStyle = FlatStyle.Flat;
        _btnRoleSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnRoleSave.ForeColor = Color.White;
        _btnRoleSave.Location = new Point(723, 3);
        _btnRoleSave.Name = "_btnRoleSave";
        _btnRoleSave.Size = new Size(145, 36);
        _btnRoleSave.TabIndex = 5;
        _btnRoleSave.Text = "Lưu quyền vai trò";
        _btnRoleSave.UseMnemonic = false;
        _btnRoleSave.UseVisualStyleBackColor = false;
        _btnRoleSave.Click += BtnRoleSave_Click;
        // 
        // _tabUser
        // 
        _tabUser.BackColor = Color.FromArgb(255, 247, 250);
        _tabUser.Controls.Add(_userGridCard);
        _tabUser.Controls.Add(_userTopFlow);
        _tabUser.Location = new Point(4, 28);
        _tabUser.Name = "_tabUser";
        _tabUser.Padding = new Padding(12);
        _tabUser.Size = new Size(1036, 609);
        _tabUser.TabIndex = 1;
        _tabUser.Text = "Phân quyền theo Nhân viên / Tài khoản";
        // 
        // _userGridCard
        // 
        _userGridCard.BackColor = Color.White;
        _userGridCard.Controls.Add(_gridUser);
        _userGridCard.Controls.Add(_lblPriority);
        _userGridCard.Dock = DockStyle.Fill;
        _userGridCard.Location = new Point(12, 60);
        _userGridCard.Name = "_userGridCard";
        _userGridCard.Padding = new Padding(1);
        _userGridCard.Size = new Size(1012, 537);
        _userGridCard.TabIndex = 1;
        _userGridCard.Paint += CardPanel_Paint;
        // 
        // _gridUser
        // 
        _gridUser.AllowUserToAddRows = false;
        _gridUser.AllowUserToDeleteRows = false;
        _gridUser.AllowUserToResizeRows = false;
        dataGridViewCellStyle10.BackColor = Color.FromArgb(255, 250, 252);
        _gridUser.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
        _gridUser.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _gridUser.BackgroundColor = Color.White;
        _gridUser.BorderStyle = BorderStyle.None;
        _gridUser.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _gridUser.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle11.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle11.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle11.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle11.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle11.WrapMode = DataGridViewTriState.False;
        _gridUser.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
        _gridUser.ColumnHeadersHeight = 42;
        _gridUser.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle12.BackColor = Color.White;
        dataGridViewCellStyle12.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle12.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle12.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(252, 229, 239);
        dataGridViewCellStyle12.SelectionForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle12.WrapMode = DataGridViewTriState.False;
        _gridUser.DefaultCellStyle = dataGridViewCellStyle12;
        _gridUser.Dock = DockStyle.Fill;
        _gridUser.EditMode = DataGridViewEditMode.EditOnEnter;
        _gridUser.EnableHeadersVisualStyles = false;
        _gridUser.GridColor = Color.FromArgb(242, 220, 230);
        _gridUser.Location = new Point(1, 1);
        _gridUser.MultiSelect = false;
        _gridUser.Name = "_gridUser";
        _gridUser.RowHeadersVisible = false;
        _gridUser.RowHeadersWidth = 49;
        _gridUser.RowTemplate.Height = 38;
        _gridUser.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _gridUser.Size = new Size(1010, 507);
        _gridUser.TabIndex = 0;
        _gridUser.CurrentCellDirtyStateChanged += MatrixGrid_CurrentCellDirtyStateChanged;
        // 
        // _lblPriority
        // 
        _lblPriority.Dock = DockStyle.Bottom;
        _lblPriority.Font = new Font("Segoe UI", 8.5F);
        _lblPriority.ForeColor = Color.FromArgb(145, 128, 140);
        _lblPriority.Location = new Point(1, 508);
        _lblPriority.Name = "_lblPriority";
        _lblPriority.Size = new Size(1010, 28);
        _lblPriority.TabIndex = 1;
        _lblPriority.Text = "Ưu tiên phân quyền: Tùy chỉnh riêng theo tài khoản ghi đè mặc định vai trò, nhưng không được vượt giới hạn bảo mật Admin (Tài khoản, Phân quyền, Cài đặt, Audit Log).";
        // 
        // _userTopFlow
        // 
        _userTopFlow.Controls.Add(_lblUserTitle);
        _userTopFlow.Controls.Add(_cboUsers);
        _userTopFlow.Controls.Add(_txtUserSearch);
        _userTopFlow.Controls.Add(_btnUserReset);
        _userTopFlow.Controls.Add(_btnUserSave);
        _userTopFlow.Dock = DockStyle.Top;
        _userTopFlow.Location = new Point(12, 12);
        _userTopFlow.Name = "_userTopFlow";
        _userTopFlow.Size = new Size(1012, 48);
        _userTopFlow.TabIndex = 0;
        _userTopFlow.WrapContents = false;
        // 
        // _lblUserTitle
        // 
        _lblUserTitle.AutoSize = true;
        _lblUserTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblUserTitle.ForeColor = Color.FromArgb(73, 59, 70);
        _lblUserTitle.Location = new Point(3, 0);
        _lblUserTitle.Name = "_lblUserTitle";
        _lblUserTitle.Padding = new Padding(0, 10, 6, 0);
        _lblUserTitle.Size = new Size(133, 31);
        _lblUserTitle.TabIndex = 0;
        _lblUserTitle.Text = "Nhân viên / TK:";
        // 
        // _cboUsers
        // 
        _cboUsers.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboUsers.FormattingEnabled = true;
        _cboUsers.Location = new Point(142, 3);
        _cboUsers.Name = "_cboUsers";
        _cboUsers.Size = new Size(320, 27);
        _cboUsers.TabIndex = 1;
        _cboUsers.SelectedIndexChanged += CboUsers_SelectedIndexChanged;
        // 
        // _txtUserSearch
        // 
        _txtUserSearch.Location = new Point(468, 3);
        _txtUserSearch.Name = "_txtUserSearch";
        _txtUserSearch.PlaceholderText = "Tìm chức năng...";
        _txtUserSearch.Size = new Size(200, 26);
        _txtUserSearch.TabIndex = 2;
        _txtUserSearch.TextChanged += TxtUserSearch_TextChanged;
        // 
        // _btnUserReset
        // 
        _btnUserReset.BackColor = Color.White;
        _btnUserReset.Cursor = Cursors.Hand;
        _btnUserReset.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnUserReset.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnUserReset.FlatStyle = FlatStyle.Flat;
        _btnUserReset.Font = new Font("Segoe UI", 9.5F);
        _btnUserReset.ForeColor = Color.FromArgb(73, 59, 70);
        _btnUserReset.Location = new Point(674, 3);
        _btnUserReset.Name = "_btnUserReset";
        _btnUserReset.Size = new Size(110, 36);
        _btnUserReset.TabIndex = 3;
        _btnUserReset.Text = "Theo vai trò";
        _btnUserReset.UseMnemonic = false;
        _btnUserReset.UseVisualStyleBackColor = false;
        _btnUserReset.Click += BtnUserReset_Click;
        // 
        // _btnUserSave
        // 
        _btnUserSave.BackColor = Color.FromArgb(239, 190, 208);
        _btnUserSave.Cursor = Cursors.Hand;
        _btnUserSave.FlatAppearance.BorderSize = 0;
        _btnUserSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 171, 192);
        _btnUserSave.FlatStyle = FlatStyle.Flat;
        _btnUserSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnUserSave.ForeColor = Color.White;
        _btnUserSave.Location = new Point(790, 3);
        _btnUserSave.Name = "_btnUserSave";
        _btnUserSave.Size = new Size(130, 36);
        _btnUserSave.TabIndex = 4;
        _btnUserSave.Text = "Lưu thay đổi";
        _btnUserSave.UseMnemonic = false;
        _btnUserSave.UseVisualStyleBackColor = false;
        _btnUserSave.Click += BtnUserSave_Click;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(79, 46);
        label1.Name = "label1";
        label1.Size = new Size(0, 20);
        label1.TabIndex = 1;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(79, 26);
        label2.Name = "label2";
        label2.Size = new Size(50, 20);
        label2.TabIndex = 2;
        label2.Text = "label2";
        label2.Click += label2_Click;
        // 
        // PermissionConfigForm
        // 
        BackColor = Color.White;
        ClientSize = new Size(1044, 641);
        Controls.Add(_tabs);
        Name = "PermissionConfigForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý phân quyền hệ thống (RBAC)";
        Load += PermissionConfigForm_Load;
        _tabs.ResumeLayout(false);
        _tabRole.ResumeLayout(false);
        _roleGridCard.ResumeLayout(false);
        _roleGridCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_gridRole).EndInit();
        _roleTopFlow.ResumeLayout(false);
        _roleTopFlow.PerformLayout();
        _tabUser.ResumeLayout(false);
        _userGridCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_gridUser).EndInit();
        _userTopFlow.ResumeLayout(false);
        _userTopFlow.PerformLayout();
        ResumeLayout(false);
    }
    private Label label1;
    private Label label2;
}

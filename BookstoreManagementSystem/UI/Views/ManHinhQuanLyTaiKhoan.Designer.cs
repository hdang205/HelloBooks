#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class AccountsView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.TextBox _txtSearch = null!;
    private System.Windows.Forms.Button _btnAdd = null!;
    private System.Windows.Forms.Button _btnEdit = null!;
    private System.Windows.Forms.Button _btnToggleLock = null!;
    private System.Windows.Forms.Button _btnAccountPerm = null!;
    private System.Windows.Forms.Button _btnRolePerm = null!;
    private System.Windows.Forms.Button _btnDel = null!;
    private System.Windows.Forms.Panel _spacer = null!;
    private System.Windows.Forms.Panel _card = null!;
    private System.Windows.Forms.DataGridView _grid = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this._toolbar = new System.Windows.Forms.Panel();
        this._flow = new System.Windows.Forms.FlowLayoutPanel();
        this._txtSearch = new System.Windows.Forms.TextBox();
        this._btnAdd = new System.Windows.Forms.Button();
        this._btnEdit = new System.Windows.Forms.Button();
        this._btnToggleLock = new System.Windows.Forms.Button();
        this._btnAccountPerm = new System.Windows.Forms.Button();
        this._btnRolePerm = new System.Windows.Forms.Button();
        this._btnDel = new System.Windows.Forms.Button();
        this._spacer = new System.Windows.Forms.Panel();
        this._card = new System.Windows.Forms.Panel();
        this._grid = new System.Windows.Forms.DataGridView();
        this._toolbar.SuspendLayout();
        this._flow.SuspendLayout();
        this._card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
        this.SuspendLayout();
        // 
        // _toolbar
        // 
        this._toolbar.BackColor = System.Drawing.Color.White;
        this._toolbar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._toolbar.Controls.Add(this._flow);
        this._toolbar.Dock = System.Windows.Forms.DockStyle.Top;
        this._toolbar.Location = new System.Drawing.Point(0, 0);
        this._toolbar.Name = "_toolbar";
        this._toolbar.Padding = new System.Windows.Forms.Padding(12);
        this._toolbar.Size = new System.Drawing.Size(1050, 64);
        this._toolbar.TabIndex = 0;
        // 
        // _flow
        // 
        this._flow.Controls.Add(this._txtSearch);
        this._flow.Controls.Add(this._btnAdd);
        this._flow.Controls.Add(this._btnEdit);
        this._flow.Controls.Add(this._btnToggleLock);
        this._flow.Controls.Add(this._btnAccountPerm);
        this._flow.Controls.Add(this._btnRolePerm);
        this._flow.Controls.Add(this._btnDel);
        this._flow.Dock = System.Windows.Forms.DockStyle.Fill;
        this._flow.Location = new System.Drawing.Point(12, 12);
        this._flow.Name = "_flow";
        this._flow.Size = new System.Drawing.Size(1024, 38);
        this._flow.TabIndex = 0;
        this._flow.WrapContents = false;
        // 
        // _txtSearch
        // 
        this._txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtSearch.Location = new System.Drawing.Point(3, 3);
        this._txtSearch.Name = "_txtSearch";
        this._txtSearch.PlaceholderText = "Tìm tên đăng nhập, vai trò, nhân viên...";
        this._txtSearch.Size = new System.Drawing.Size(280, 29);
        this._txtSearch.TabIndex = 0;
        this._txtSearch.TextChanged += new System.EventHandler(this._txtSearch_TextChanged);
        // 
        // _btnAdd
        // 
        this._btnAdd.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnAdd.FlatAppearance.BorderSize = 0;
        this._btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnAdd.ForeColor = System.Drawing.Color.White;
        this._btnAdd.Location = new System.Drawing.Point(289, 3);
        this._btnAdd.Name = "_btnAdd";
        this._btnAdd.Size = new System.Drawing.Size(130, 34);
        this._btnAdd.TabIndex = 1;
        this._btnAdd.Text = "+ Tạo tài khoản";
        this._btnAdd.UseVisualStyleBackColor = false;
        this._btnAdd.Click += new System.EventHandler(this._btnAdd_Click);
        // 
        // _btnEdit
        // 
        this._btnEdit.BackColor = System.Drawing.Color.White;
        this._btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnEdit.FlatAppearance.BorderSize = 1;
        this._btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnEdit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnEdit.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnEdit.Location = new System.Drawing.Point(425, 3);
        this._btnEdit.Name = "_btnEdit";
        this._btnEdit.Size = new System.Drawing.Size(115, 34);
        this._btnEdit.TabIndex = 2;
        this._btnEdit.Text = "Sửa / Đổi MK";
        this._btnEdit.UseVisualStyleBackColor = false;
        this._btnEdit.Click += new System.EventHandler(this._btnEdit_Click);
        // 
        // _btnToggleLock
        // 
        this._btnToggleLock.BackColor = System.Drawing.Color.White;
        this._btnToggleLock.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnToggleLock.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnToggleLock.FlatAppearance.BorderSize = 1;
        this._btnToggleLock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnToggleLock.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnToggleLock.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnToggleLock.Location = new System.Drawing.Point(546, 3);
        this._btnToggleLock.Name = "_btnToggleLock";
        this._btnToggleLock.Size = new System.Drawing.Size(125, 34);
        this._btnToggleLock.TabIndex = 3;
        this._btnToggleLock.Text = "Khóa / Mở khóa";
        this._btnToggleLock.UseVisualStyleBackColor = false;
        this._btnToggleLock.Click += new System.EventHandler(this._btnToggleLock_Click);
        // 
        // _btnAccountPerm
        // 
        this._btnAccountPerm.BackColor = System.Drawing.Color.White;
        this._btnAccountPerm.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnAccountPerm.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnAccountPerm.FlatAppearance.BorderSize = 1;
        this._btnAccountPerm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnAccountPerm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnAccountPerm.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnAccountPerm.Location = new System.Drawing.Point(677, 3);
        this._btnAccountPerm.Name = "_btnAccountPerm";
        this._btnAccountPerm.Size = new System.Drawing.Size(120, 34);
        this._btnAccountPerm.TabIndex = 4;
        this._btnAccountPerm.Text = "Phân quyền TK";
        this._btnAccountPerm.UseVisualStyleBackColor = false;
        this._btnAccountPerm.Click += new System.EventHandler(this._btnAccountPerm_Click);
        // 
        // _btnRolePerm
        // 
        this._btnRolePerm.BackColor = System.Drawing.Color.White;
        this._btnRolePerm.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnRolePerm.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnRolePerm.FlatAppearance.BorderSize = 1;
        this._btnRolePerm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnRolePerm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnRolePerm.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnRolePerm.Location = new System.Drawing.Point(803, 3);
        this._btnRolePerm.Name = "_btnRolePerm";
        this._btnRolePerm.Size = new System.Drawing.Size(115, 34);
        this._btnRolePerm.TabIndex = 5;
        this._btnRolePerm.Text = "Quyền vai trò";
        this._btnRolePerm.UseVisualStyleBackColor = false;
        this._btnRolePerm.Click += new System.EventHandler(this._btnRolePerm_Click);
        // 
        // _btnDel
        // 
        this._btnDel.BackColor = System.Drawing.Color.FromArgb(224, 135, 150);
        this._btnDel.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnDel.FlatAppearance.BorderSize = 0;
        this._btnDel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnDel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnDel.ForeColor = System.Drawing.Color.White;
        this._btnDel.Location = new System.Drawing.Point(924, 3);
        this._btnDel.Name = "_btnDel";
        this._btnDel.Size = new System.Drawing.Size(80, 34);
        this._btnDel.TabIndex = 6;
        this._btnDel.Text = "Xóa";
        this._btnDel.UseVisualStyleBackColor = false;
        this._btnDel.Click += new System.EventHandler(this._btnDel_Click);
        // 
        // _spacer
        // 
        this._spacer.Dock = System.Windows.Forms.DockStyle.Top;
        this._spacer.Location = new System.Drawing.Point(0, 64);
        this._spacer.Name = "_spacer";
        this._spacer.Size = new System.Drawing.Size(1050, 12);
        this._spacer.TabIndex = 1;
        // 
        // _card
        // 
        this._card.BackColor = System.Drawing.Color.White;
        this._card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._card.Controls.Add(this._grid);
        this._card.Dock = System.Windows.Forms.DockStyle.Fill;
        this._card.Location = new System.Drawing.Point(0, 76);
        this._card.Name = "_card";
        this._card.Padding = new System.Windows.Forms.Padding(1);
        this._card.Size = new System.Drawing.Size(1050, 524);
        this._card.TabIndex = 2;
        // 
        // _grid
        // 
        this._grid.AllowUserToAddRows = false;
        this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this._grid.BackgroundColor = System.Drawing.Color.White;
        this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this._grid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._grid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
        this._grid.EnableHeadersVisualStyles = false;
        this._grid.Location = new System.Drawing.Point(1, 1);
        this._grid.Name = "_grid";
        this._grid.ReadOnly = true;
        this._grid.RowHeadersVisible = false;
        this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this._grid.Size = new System.Drawing.Size(1046, 520);
        this._grid.TabIndex = 0;
        // 
        // AccountsView
        // 
        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.Controls.Add(this._card);
        this.Controls.Add(this._spacer);
        this.Controls.Add(this._toolbar);
        this.Name = "AccountsView";
        this.Size = new System.Drawing.Size(1050, 600);
        this._toolbar.ResumeLayout(false);
        this._flow.ResumeLayout(false);
        this._flow.PerformLayout();
        this._card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
        this.ResumeLayout(false);
    }
}

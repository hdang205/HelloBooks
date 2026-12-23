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
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        _toolbar = new Panel();
        _flow = new FlowLayoutPanel();
        _txtSearch = new TextBox();
        _btnAdd = new Button();
        _btnEdit = new Button();
        _btnToggleLock = new Button();
        _btnAccountPerm = new Button();
        _btnRolePerm = new Button();
        _btnDel = new Button();
        _spacer = new Panel();
        _card = new Panel();
        _grid = new DataGridView();
        _toolbar.SuspendLayout();
        _flow.SuspendLayout();
        _card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
        SuspendLayout();
        // 
        // _toolbar
        // 
        _toolbar.BackColor = Color.White;
        _toolbar.BorderStyle = BorderStyle.FixedSingle;
        _toolbar.Controls.Add(_flow);
        _toolbar.Dock = DockStyle.Top;
        _toolbar.Location = new Point(0, 0);
        _toolbar.Name = "_toolbar";
        _toolbar.Padding = new Padding(12);
        _toolbar.Size = new Size(1050, 64);
        _toolbar.TabIndex = 0;
        // 
        // _flow
        // 
        _flow.Controls.Add(_txtSearch);
        _flow.Controls.Add(_btnAdd);
        _flow.Controls.Add(_btnEdit);
        _flow.Controls.Add(_btnToggleLock);
        _flow.Controls.Add(_btnAccountPerm);
        _flow.Controls.Add(_btnRolePerm);
        _flow.Controls.Add(_btnDel);
        _flow.Dock = DockStyle.Fill;
        _flow.Location = new Point(12, 12);
        _flow.Name = "_flow";
        _flow.Size = new Size(1024, 38);
        _flow.TabIndex = 0;
        _flow.WrapContents = false;
        // 
        // _txtSearch
        // 
        _txtSearch.Font = new Font("Segoe UI", 9.5F);
        _txtSearch.Location = new Point(3, 3);
        _txtSearch.Name = "_txtSearch";
        _txtSearch.PlaceholderText = "Tìm tên đăng nhập, vai trò, nhân viên...";
        _txtSearch.Size = new Size(280, 28);
        _txtSearch.TabIndex = 0;
        _txtSearch.TextChanged += _txtSearch_TextChanged;
        // 
        // _btnAdd
        // 
        _btnAdd.BackColor = Color.FromArgb(239, 190, 208);
        _btnAdd.Cursor = Cursors.Hand;
        _btnAdd.FlatAppearance.BorderSize = 0;
        _btnAdd.FlatStyle = FlatStyle.Flat;
        _btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnAdd.ForeColor = Color.White;
        _btnAdd.Location = new Point(289, 3);
        _btnAdd.Name = "_btnAdd";
        _btnAdd.Size = new Size(130, 34);
        _btnAdd.TabIndex = 1;
        _btnAdd.Text = "+ Tạo tài khoản";
        _btnAdd.UseVisualStyleBackColor = false;
        _btnAdd.Click += _btnAdd_Click;
        // 
        // _btnEdit
        // 
        _btnEdit.BackColor = Color.White;
        _btnEdit.Cursor = Cursors.Hand;
        _btnEdit.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnEdit.FlatStyle = FlatStyle.Flat;
        _btnEdit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnEdit.ForeColor = Color.FromArgb(73, 59, 70);
        _btnEdit.Location = new Point(425, 3);
        _btnEdit.Name = "_btnEdit";
        _btnEdit.Size = new Size(115, 34);
        _btnEdit.TabIndex = 2;
        _btnEdit.Text = "Sửa / Đổi MK";
        _btnEdit.UseVisualStyleBackColor = false;
        _btnEdit.Click += _btnEdit_Click;
        // 
        // _btnToggleLock
        // 
        _btnToggleLock.BackColor = Color.White;
        _btnToggleLock.Cursor = Cursors.Hand;
        _btnToggleLock.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnToggleLock.FlatStyle = FlatStyle.Flat;
        _btnToggleLock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnToggleLock.ForeColor = Color.FromArgb(73, 59, 70);
        _btnToggleLock.Location = new Point(546, 3);
        _btnToggleLock.Name = "_btnToggleLock";
        _btnToggleLock.Size = new Size(125, 34);
        _btnToggleLock.TabIndex = 3;
        _btnToggleLock.Text = "Khóa / Mở khóa";
        _btnToggleLock.UseVisualStyleBackColor = false;
        _btnToggleLock.Click += _btnToggleLock_Click;
        // 
        // _btnAccountPerm
        // 
        _btnAccountPerm.BackColor = Color.White;
        _btnAccountPerm.Cursor = Cursors.Hand;
        _btnAccountPerm.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnAccountPerm.FlatStyle = FlatStyle.Flat;
        _btnAccountPerm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnAccountPerm.ForeColor = Color.FromArgb(73, 59, 70);
        _btnAccountPerm.Location = new Point(677, 3);
        _btnAccountPerm.Name = "_btnAccountPerm";
        _btnAccountPerm.Size = new Size(120, 34);
        _btnAccountPerm.TabIndex = 4;
        _btnAccountPerm.Text = "Phân quyền TK";
        _btnAccountPerm.UseVisualStyleBackColor = false;
        _btnAccountPerm.Click += _btnAccountPerm_Click;
        // 
        // _btnRolePerm
        // 
        _btnRolePerm.BackColor = Color.White;
        _btnRolePerm.Cursor = Cursors.Hand;
        _btnRolePerm.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnRolePerm.FlatStyle = FlatStyle.Flat;
        _btnRolePerm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnRolePerm.ForeColor = Color.FromArgb(73, 59, 70);
        _btnRolePerm.Location = new Point(803, 3);
        _btnRolePerm.Name = "_btnRolePerm";
        _btnRolePerm.Size = new Size(115, 34);
        _btnRolePerm.TabIndex = 5;
        _btnRolePerm.Text = "Quyền vai trò";
        _btnRolePerm.UseVisualStyleBackColor = false;
        _btnRolePerm.Click += _btnRolePerm_Click;
        // 
        // _btnDel
        // 
        _btnDel.BackColor = Color.FromArgb(224, 135, 150);
        _btnDel.Cursor = Cursors.Hand;
        _btnDel.FlatAppearance.BorderSize = 0;
        _btnDel.FlatStyle = FlatStyle.Flat;
        _btnDel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnDel.ForeColor = Color.White;
        _btnDel.Location = new Point(924, 3);
        _btnDel.Name = "_btnDel";
        _btnDel.Size = new Size(80, 34);
        _btnDel.TabIndex = 6;
        _btnDel.Text = "Xóa";
        _btnDel.UseVisualStyleBackColor = false;
        _btnDel.Click += _btnDel_Click;
        // 
        // _spacer
        // 
        _spacer.Dock = DockStyle.Top;
        _spacer.Location = new Point(0, 64);
        _spacer.Name = "_spacer";
        _spacer.Size = new Size(1050, 12);
        _spacer.TabIndex = 1;
        // 
        // _card
        // 
        _card.BackColor = Color.White;
        _card.BorderStyle = BorderStyle.FixedSingle;
        _card.Controls.Add(_grid);
        _card.Dock = DockStyle.Fill;
        _card.Location = new Point(0, 76);
        _card.Name = "_card";
        _card.Padding = new Padding(1);
        _card.Size = new Size(1050, 524);
        _card.TabIndex = 2;
        // 
        // _grid
        // 
        _grid.AllowUserToAddRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 8.765218F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
        _grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _grid.Dock = DockStyle.Fill;
        _grid.EnableHeadersVisualStyles = false;
        _grid.Location = new Point(1, 1);
        _grid.Name = "_grid";
        _grid.ReadOnly = true;
        _grid.RowHeadersVisible = false;
        _grid.RowHeadersWidth = 49;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Size = new Size(1046, 520);
        _grid.TabIndex = 0;
        // 
        // AccountsView
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_card);
        Controls.Add(_spacer);
        Controls.Add(_toolbar);
        Name = "AccountsView";
        Size = new Size(1050, 600);
        _toolbar.ResumeLayout(false);
        _flow.ResumeLayout(false);
        _flow.PerformLayout();
        _card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        ResumeLayout(false);
    }
}

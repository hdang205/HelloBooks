#nullable enable
namespace BookstoreManagementSystem.UI.Views;

public sealed partial class CategoriesView
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _toolbarFlow = null!;
    private System.Windows.Forms.TextBox _txtSearch = null!;
    private System.Windows.Forms.Button _btnAdd = null!;
    private System.Windows.Forms.Button _btnEdit = null!;
    private System.Windows.Forms.Button _btnDel = null!;
    private System.Windows.Forms.Panel _toolbarSpacer = null!;
    private System.Windows.Forms.Panel _card = null!;
    private System.Windows.Forms.DataGridView _grid = null!;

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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        _toolbar = new Panel();
        _toolbarFlow = new FlowLayoutPanel();
        _txtSearch = new TextBox();
        _btnAdd = new Button();
        _btnEdit = new Button();
        _btnDel = new Button();
        _toolbarSpacer = new Panel();
        _card = new Panel();
        _grid = new DataGridView();
        _toolbar.SuspendLayout();
        _toolbarFlow.SuspendLayout();
        _card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
        SuspendLayout();
        // 
        // _toolbar
        // 
        _toolbar.BackColor = Color.White;
        _toolbar.Controls.Add(_toolbarFlow);
        _toolbar.Dock = DockStyle.Top;
        _toolbar.Location = new Point(0, 0);
        _toolbar.Name = "_toolbar";
        _toolbar.Padding = new Padding(12);
        _toolbar.Size = new Size(919, 64);
        _toolbar.TabIndex = 0;
        _toolbar.Paint += CardPanel_Paint;
        // 
        // _toolbarFlow
        // 
        _toolbarFlow.Controls.Add(_txtSearch);
        _toolbarFlow.Controls.Add(_btnAdd);
        _toolbarFlow.Controls.Add(_btnEdit);
        _toolbarFlow.Controls.Add(_btnDel);
        _toolbarFlow.Dock = DockStyle.Fill;
        _toolbarFlow.Location = new Point(12, 12);
        _toolbarFlow.Name = "_toolbarFlow";
        _toolbarFlow.Size = new Size(895, 40);
        _toolbarFlow.TabIndex = 0;
        _toolbarFlow.WrapContents = false;
        // 
        // _txtSearch
        // 
        _txtSearch.Font = new Font("Segoe UI", 9.5F);
        _txtSearch.Location = new Point(3, 3);
        _txtSearch.Name = "_txtSearch";
        _txtSearch.PlaceholderText = "Tìm mã hoặc tên danh mục...";
        _txtSearch.Size = new Size(280, 28);
        _txtSearch.TabIndex = 0;
        _txtSearch.TextChanged += TxtSearch_TextChanged;
        // 
        // _btnAdd
        // 
        _btnAdd.BackColor = Color.FromArgb(239, 190, 208);
        _btnAdd.Cursor = Cursors.Hand;
        _btnAdd.FlatAppearance.BorderSize = 0;
        _btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 171, 192);
        _btnAdd.FlatStyle = FlatStyle.Flat;
        _btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnAdd.ForeColor = Color.White;
        _btnAdd.Location = new Point(289, 3);
        _btnAdd.Name = "_btnAdd";
        _btnAdd.Size = new Size(130, 36);
        _btnAdd.TabIndex = 1;
        _btnAdd.Text = "+ Thêm danh mục";
        _btnAdd.UseMnemonic = false;
        _btnAdd.UseVisualStyleBackColor = false;
        _btnAdd.Click += BtnAdd_Click;
        // 
        // _btnEdit
        // 
        _btnEdit.BackColor = Color.White;
        _btnEdit.Cursor = Cursors.Hand;
        _btnEdit.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnEdit.FlatStyle = FlatStyle.Flat;
        _btnEdit.Font = new Font("Segoe UI", 9.5F);
        _btnEdit.ForeColor = Color.FromArgb(73, 59, 70);
        _btnEdit.Location = new Point(425, 3);
        _btnEdit.Name = "_btnEdit";
        _btnEdit.Size = new Size(80, 36);
        _btnEdit.TabIndex = 2;
        _btnEdit.Text = "Sửa";
        _btnEdit.UseMnemonic = false;
        _btnEdit.UseVisualStyleBackColor = false;
        _btnEdit.Click += BtnEdit_Click;
        // 
        // _btnDel
        // 
        _btnDel.BackColor = Color.FromArgb(224, 135, 150);
        _btnDel.Cursor = Cursors.Hand;
        _btnDel.FlatAppearance.BorderSize = 0;
        _btnDel.FlatStyle = FlatStyle.Flat;
        _btnDel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnDel.ForeColor = Color.White;
        _btnDel.Location = new Point(511, 3);
        _btnDel.Name = "_btnDel";
        _btnDel.Size = new Size(80, 36);
        _btnDel.TabIndex = 3;
        _btnDel.Text = "Xóa";
        _btnDel.UseMnemonic = false;
        _btnDel.UseVisualStyleBackColor = false;
        _btnDel.Click += BtnDel_Click;
        // 
        // _toolbarSpacer
        // 
        _toolbarSpacer.Dock = DockStyle.Top;
        _toolbarSpacer.Location = new Point(0, 64);
        _toolbarSpacer.Name = "_toolbarSpacer";
        _toolbarSpacer.Size = new Size(919, 12);
        _toolbarSpacer.TabIndex = 1;
        // 
        // _card
        // 
        _card.BackColor = Color.White;
        _card.Controls.Add(_grid);
        _card.Dock = DockStyle.Fill;
        _card.Location = new Point(0, 76);
        _card.Name = "_card";
        _card.Padding = new Padding(1);
        _card.Size = new Size(919, 524);
        _card.TabIndex = 2;
        _card.Paint += CardPanel_Paint;
        // 
        // _grid
        // 
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 250, 252);
        _grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.None;
        _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle2.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        _grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        _grid.ColumnHeadersHeight = 42;
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle3.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(252, 229, 239);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        _grid.DefaultCellStyle = dataGridViewCellStyle3;
        _grid.Dock = DockStyle.Fill;
        _grid.EnableHeadersVisualStyles = false;
        _grid.GridColor = Color.FromArgb(242, 220, 230);
        _grid.Location = new Point(1, 1);
        _grid.MultiSelect = false;
        _grid.Name = "_grid";
        _grid.ReadOnly = true;
        _grid.RowHeadersVisible = false;
        _grid.RowHeadersWidth = 49;
        _grid.RowTemplate.Height = 38;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Size = new Size(917, 522);
        _grid.TabIndex = 0;
        // 
        // CategoriesView
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_card);
        Controls.Add(_toolbarSpacer);
        Controls.Add(_toolbar);
        Name = "CategoriesView";
        Size = new Size(919, 600);
        Load += CategoriesView_Load;
        _toolbar.ResumeLayout(false);
        _toolbarFlow.ResumeLayout(false);
        _toolbarFlow.PerformLayout();
        _card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        ResumeLayout(false);
    }
}

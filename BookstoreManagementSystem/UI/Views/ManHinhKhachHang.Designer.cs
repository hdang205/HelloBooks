#nullable enable
namespace BookstoreManagementSystem.UI.Views;

public sealed partial class CustomersView
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _toolbarFlow = null!;
    private System.Windows.Forms.TextBox _txtSearch = null!;
    private System.Windows.Forms.ComboBox _cboTier = null!;
    private System.Windows.Forms.Button _btnAdd = null!;
    private System.Windows.Forms.Button _btnNewCard = null!;
    private System.Windows.Forms.Button _btnEdit = null!;
    private System.Windows.Forms.Button _btnToggleCard = null!;
    private System.Windows.Forms.Button _btnDelete = null!;
    private System.Windows.Forms.Button _btnExport = null!;
    private System.Windows.Forms.Panel _toolbarSpacer = null!;
    private System.Windows.Forms.Panel _card = null!;
    private System.Windows.Forms.DataGridView _grid = null!;
    private System.Windows.Forms.Panel _paginationBar = null!;
    private System.Windows.Forms.Label _lblPaginationInfo = null!;
    private System.Windows.Forms.Button _btnPrevPage = null!;
    private System.Windows.Forms.Panel _paginationSpacer = null!;
    private System.Windows.Forms.Button _btnNextPage = null!;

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
        _cboTier = new ComboBox();
        _btnAdd = new Button();
        _btnNewCard = new Button();
        _btnEdit = new Button();
        _btnToggleCard = new Button();
        _btnDelete = new Button();
        _btnExport = new Button();
        _toolbarSpacer = new Panel();
        _card = new Panel();
        _grid = new DataGridView();
        _paginationBar = new Panel();
        _lblPaginationInfo = new Label();
        _btnPrevPage = new Button();
        _paginationSpacer = new Panel();
        _btnNextPage = new Button();
        _toolbar.SuspendLayout();
        _toolbarFlow.SuspendLayout();
        _card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
        _paginationBar.SuspendLayout();
        SuspendLayout();
        // 
        // _toolbar
        // 
        _toolbar.AutoSize = true;
        _toolbar.BackColor = Color.White;
        _toolbar.Controls.Add(_toolbarFlow);
        _toolbar.Dock = DockStyle.Top;
        _toolbar.Location = new Point(0, 0);
        _toolbar.MinimumSize = new Size(0, 62);
        _toolbar.Name = "_toolbar";
        _toolbar.Padding = new Padding(12);
        _toolbar.Size = new Size(1302, 66);
        _toolbar.TabIndex = 0;
        _toolbar.Paint += CardPanel_Paint;
        // 
        // _toolbarFlow
        // 
        _toolbarFlow.AutoSize = true;
        _toolbarFlow.Controls.Add(_txtSearch);
        _toolbarFlow.Controls.Add(_cboTier);
        _toolbarFlow.Controls.Add(_btnAdd);
        _toolbarFlow.Controls.Add(_btnNewCard);
        _toolbarFlow.Controls.Add(_btnEdit);
        _toolbarFlow.Controls.Add(_btnToggleCard);
        _toolbarFlow.Controls.Add(_btnDelete);
        _toolbarFlow.Controls.Add(_btnExport);
        _toolbarFlow.Dock = DockStyle.Fill;
        _toolbarFlow.Location = new Point(12, 12);
        _toolbarFlow.Name = "_toolbarFlow";
        _toolbarFlow.Size = new Size(1278, 42);
        _toolbarFlow.TabIndex = 0;
        // 
        // _txtSearch
        // 
        _txtSearch.Location = new Point(3, 3);
        _txtSearch.Name = "_txtSearch";
        _txtSearch.PlaceholderText = "Tìm mã KH, họ tên, số điện thoại...";
        _txtSearch.Size = new Size(280, 26);
        _txtSearch.TabIndex = 0;
        _txtSearch.TextChanged += FilterControl_Changed;
        // 
        // _cboTier
        // 
        _cboTier.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboTier.FormattingEnabled = true;
        _cboTier.Items.AddRange(new object[] { "Tất cả", "Đồng", "Bạc", "Vàng", "Kim cương" });
        _cboTier.Location = new Point(289, 3);
        _cboTier.Name = "_cboTier";
        _cboTier.Size = new Size(160, 27);
        _cboTier.TabIndex = 1;
        _cboTier.SelectedIndexChanged += FilterControl_Changed;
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
        _btnAdd.Location = new Point(455, 3);
        _btnAdd.Name = "_btnAdd";
        _btnAdd.Size = new Size(150, 36);
        _btnAdd.TabIndex = 2;
        _btnAdd.Text = "+ Thêm khách hàng";
        _btnAdd.UseMnemonic = false;
        _btnAdd.UseVisualStyleBackColor = false;
        _btnAdd.Click += BtnAdd_Click;
        // 
        // _btnNewCard
        // 
        _btnNewCard.BackColor = Color.White;
        _btnNewCard.Cursor = Cursors.Hand;
        _btnNewCard.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnNewCard.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnNewCard.FlatStyle = FlatStyle.Flat;
        _btnNewCard.Font = new Font("Segoe UI", 9.5F);
        _btnNewCard.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNewCard.Location = new Point(611, 3);
        _btnNewCard.Name = "_btnNewCard";
        _btnNewCard.Size = new Size(115, 36);
        _btnNewCard.TabIndex = 3;
        _btnNewCard.Text = "Mở thẻ mới";
        _btnNewCard.UseMnemonic = false;
        _btnNewCard.UseVisualStyleBackColor = false;
        _btnNewCard.Click += BtnNewCard_Click;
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
        _btnEdit.Location = new Point(732, 3);
        _btnEdit.Name = "_btnEdit";
        _btnEdit.Size = new Size(80, 36);
        _btnEdit.TabIndex = 4;
        _btnEdit.Text = "Sửa";
        _btnEdit.UseMnemonic = false;
        _btnEdit.UseVisualStyleBackColor = false;
        _btnEdit.Click += BtnEdit_Click;
        // 
        // _btnToggleCard
        // 
        _btnToggleCard.BackColor = Color.White;
        _btnToggleCard.Cursor = Cursors.Hand;
        _btnToggleCard.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnToggleCard.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnToggleCard.FlatStyle = FlatStyle.Flat;
        _btnToggleCard.Font = new Font("Segoe UI", 9.5F);
        _btnToggleCard.ForeColor = Color.FromArgb(73, 59, 70);
        _btnToggleCard.Location = new Point(818, 3);
        _btnToggleCard.Name = "_btnToggleCard";
        _btnToggleCard.Size = new Size(125, 36);
        _btnToggleCard.TabIndex = 5;
        _btnToggleCard.Text = "Khóa / Mở thẻ";
        _btnToggleCard.UseMnemonic = false;
        _btnToggleCard.UseVisualStyleBackColor = false;
        _btnToggleCard.Click += BtnToggleCard_Click;
        // 
        // _btnDelete
        // 
        _btnDelete.BackColor = Color.FromArgb(224, 135, 150);
        _btnDelete.Cursor = Cursors.Hand;
        _btnDelete.FlatAppearance.BorderSize = 0;
        _btnDelete.FlatStyle = FlatStyle.Flat;
        _btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnDelete.ForeColor = Color.White;
        _btnDelete.Location = new Point(949, 3);
        _btnDelete.Name = "_btnDelete";
        _btnDelete.Size = new Size(80, 36);
        _btnDelete.TabIndex = 6;
        _btnDelete.Text = "Xóa";
        _btnDelete.UseMnemonic = false;
        _btnDelete.UseVisualStyleBackColor = false;
        _btnDelete.Click += BtnDelete_Click;
        // 
        // _btnExport
        // 
        _btnExport.BackColor = Color.White;
        _btnExport.Cursor = Cursors.Hand;
        _btnExport.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnExport.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnExport.FlatStyle = FlatStyle.Flat;
        _btnExport.Font = new Font("Segoe UI", 9.5F);
        _btnExport.ForeColor = Color.FromArgb(73, 59, 70);
        _btnExport.Location = new Point(1035, 3);
        _btnExport.Name = "_btnExport";
        _btnExport.Size = new Size(105, 36);
        _btnExport.TabIndex = 7;
        _btnExport.Text = "Xuất Excel";
        _btnExport.UseMnemonic = false;
        _btnExport.UseVisualStyleBackColor = false;
        _btnExport.Click += BtnExport_Click;
        // 
        // _toolbarSpacer
        // 
        _toolbarSpacer.Dock = DockStyle.Top;
        _toolbarSpacer.Location = new Point(0, 66);
        _toolbarSpacer.Name = "_toolbarSpacer";
        _toolbarSpacer.Size = new Size(1302, 12);
        _toolbarSpacer.TabIndex = 1;
        // 
        // _card
        // 
        _card.BackColor = Color.White;
        _card.Controls.Add(_grid);
        _card.Controls.Add(_paginationBar);
        _card.Dock = DockStyle.Fill;
        _card.Location = new Point(0, 78);
        _card.Name = "_card";
        _card.Padding = new Padding(1);
        _card.Size = new Size(1302, 623);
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
        _grid.Size = new Size(1300, 573);
        _grid.TabIndex = 0;
        // 
        // _paginationBar
        // 
        _paginationBar.BackColor = Color.White;
        _paginationBar.Controls.Add(_lblPaginationInfo);
        _paginationBar.Controls.Add(_btnPrevPage);
        _paginationBar.Controls.Add(_paginationSpacer);
        _paginationBar.Controls.Add(_btnNextPage);
        _paginationBar.Dock = DockStyle.Bottom;
        _paginationBar.Location = new Point(1, 574);
        _paginationBar.Name = "_paginationBar";
        _paginationBar.Padding = new Padding(12, 7, 12, 7);
        _paginationBar.Size = new Size(1300, 48);
        _paginationBar.TabIndex = 1;
        // 
        // _lblPaginationInfo
        // 
        _lblPaginationInfo.Dock = DockStyle.Fill;
        _lblPaginationInfo.Font = new Font("Segoe UI", 8.5F);
        _lblPaginationInfo.ForeColor = Color.FromArgb(145, 128, 140);
        _lblPaginationInfo.Location = new Point(12, 7);
        _lblPaginationInfo.Name = "_lblPaginationInfo";
        _lblPaginationInfo.Size = new Size(1042, 34);
        _lblPaginationInfo.TabIndex = 0;
        _lblPaginationInfo.Text = "Trang 1 / 1 (0 bản ghi)";
        _lblPaginationInfo.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _btnPrevPage
        // 
        _btnPrevPage.BackColor = Color.White;
        _btnPrevPage.Cursor = Cursors.Hand;
        _btnPrevPage.Dock = DockStyle.Right;
        _btnPrevPage.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnPrevPage.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnPrevPage.FlatStyle = FlatStyle.Flat;
        _btnPrevPage.Font = new Font("Segoe UI", 9.5F);
        _btnPrevPage.ForeColor = Color.FromArgb(73, 59, 70);
        _btnPrevPage.Location = new Point(1054, 7);
        _btnPrevPage.Name = "_btnPrevPage";
        _btnPrevPage.Size = new Size(118, 34);
        _btnPrevPage.TabIndex = 1;
        _btnPrevPage.Text = "Trang trước";
        _btnPrevPage.UseMnemonic = false;
        _btnPrevPage.UseVisualStyleBackColor = false;
        _btnPrevPage.Click += BtnPrevPage_Click;
        // 
        // _paginationSpacer
        // 
        _paginationSpacer.Dock = DockStyle.Right;
        _paginationSpacer.Location = new Point(1172, 7);
        _paginationSpacer.Name = "_paginationSpacer";
        _paginationSpacer.Size = new Size(8, 34);
        _paginationSpacer.TabIndex = 2;
        // 
        // _btnNextPage
        // 
        _btnNextPage.BackColor = Color.White;
        _btnNextPage.Cursor = Cursors.Hand;
        _btnNextPage.Dock = DockStyle.Right;
        _btnNextPage.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnNextPage.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnNextPage.FlatStyle = FlatStyle.Flat;
        _btnNextPage.Font = new Font("Segoe UI", 9.5F);
        _btnNextPage.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNextPage.Location = new Point(1180, 7);
        _btnNextPage.Name = "_btnNextPage";
        _btnNextPage.Size = new Size(108, 34);
        _btnNextPage.TabIndex = 3;
        _btnNextPage.Text = "Trang sau";
        _btnNextPage.UseMnemonic = false;
        _btnNextPage.UseVisualStyleBackColor = false;
        _btnNextPage.Click += BtnNextPage_Click;
        // 
        // CustomersView
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_card);
        Controls.Add(_toolbarSpacer);
        Controls.Add(_toolbar);
        Name = "CustomersView";
        Size = new Size(1302, 701);
        Load += CustomersView_Load;
        _toolbar.ResumeLayout(false);
        _toolbar.PerformLayout();
        _toolbarFlow.ResumeLayout(false);
        _toolbarFlow.PerformLayout();
        _card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        _paginationBar.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }
}

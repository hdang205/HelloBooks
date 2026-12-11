#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class WarehouseHistoryView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.TextBox _txtSearch = null!;
    private System.Windows.Forms.ComboBox _cboType = null!;
    private System.Windows.Forms.DateTimePicker _dtpFrom = null!;
    private System.Windows.Forms.DateTimePicker _dtpTo = null!;
    private System.Windows.Forms.Button _btnFilter = null!;
    private System.Windows.Forms.Button _btnExport = null!;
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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        _toolbar = new Panel();
        _flow = new FlowLayoutPanel();
        _txtSearch = new TextBox();
        _cboType = new ComboBox();
        _dtpFrom = new DateTimePicker();
        _dtpTo = new DateTimePicker();
        _btnFilter = new Button();
        _btnExport = new Button();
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
        _toolbar.Size = new Size(1000, 64);
        _toolbar.TabIndex = 2;
        // 
        // _flow
        // 
        _flow.Controls.Add(_txtSearch);
        _flow.Controls.Add(_cboType);
        _flow.Controls.Add(_dtpFrom);
        _flow.Controls.Add(_dtpTo);
        _flow.Controls.Add(_btnFilter);
        _flow.Controls.Add(_btnExport);
        _flow.Dock = DockStyle.Fill;
        _flow.Location = new Point(12, 12);
        _flow.Name = "_flow";
        _flow.Size = new Size(974, 38);
        _flow.TabIndex = 0;
        _flow.WrapContents = false;
        // 
        // _txtSearch
        // 
        _txtSearch.Font = new Font("Segoe UI", 9.5F);
        _txtSearch.Location = new Point(3, 3);
        _txtSearch.Name = "_txtSearch";
        _txtSearch.PlaceholderText = "Tìm chứng từ, mã sách, tên sách...";
        _txtSearch.Size = new Size(240, 28);
        _txtSearch.TabIndex = 0;
        _txtSearch.TextChanged += _txtSearch_TextChanged;
        // 
        // _cboType
        // 
        _cboType.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboType.Font = new Font("Segoe UI", 9.5F);
        _cboType.FormattingEnabled = true;
        _cboType.Items.AddRange(new object[] { "Tất cả", "Nhập kho", "Xuất kho", "Bán POS", "Kiểm kê" });
        _cboType.Location = new Point(249, 3);
        _cboType.Name = "_cboType";
        _cboType.Size = new Size(140, 28);
        _cboType.TabIndex = 1;
        _cboType.SelectedIndexChanged += _cboType_SelectedIndexChanged;
        // 
        // _dtpFrom
        // 
        _dtpFrom.Font = new Font("Segoe UI", 9.5F);
        _dtpFrom.Format = DateTimePickerFormat.Short;
        _dtpFrom.Location = new Point(395, 3);
        _dtpFrom.Name = "_dtpFrom";
        _dtpFrom.Size = new Size(110, 28);
        _dtpFrom.TabIndex = 2;
        // 
        // _dtpTo
        // 
        _dtpTo.Font = new Font("Segoe UI", 9.5F);
        _dtpTo.Format = DateTimePickerFormat.Short;
        _dtpTo.Location = new Point(511, 3);
        _dtpTo.Name = "_dtpTo";
        _dtpTo.Size = new Size(110, 28);
        _dtpTo.TabIndex = 3;
        // 
        // _btnFilter
        // 
        _btnFilter.BackColor = Color.FromArgb(239, 190, 208);
        _btnFilter.Cursor = Cursors.Hand;
        _btnFilter.FlatAppearance.BorderSize = 0;
        _btnFilter.FlatStyle = FlatStyle.Flat;
        _btnFilter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnFilter.ForeColor = Color.White;
        _btnFilter.Location = new Point(627, 3);
        _btnFilter.Name = "_btnFilter";
        _btnFilter.Size = new Size(80, 34);
        _btnFilter.TabIndex = 4;
        _btnFilter.Text = "Lọc";
        _btnFilter.UseVisualStyleBackColor = false;
        _btnFilter.Click += _btnFilter_Click;
        // 
        // _btnExport
        // 
        _btnExport.BackColor = Color.White;
        _btnExport.Cursor = Cursors.Hand;
        _btnExport.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnExport.FlatStyle = FlatStyle.Flat;
        _btnExport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnExport.ForeColor = Color.FromArgb(73, 59, 70);
        _btnExport.Location = new Point(713, 3);
        _btnExport.Name = "_btnExport";
        _btnExport.Size = new Size(105, 34);
        _btnExport.TabIndex = 5;
        _btnExport.Text = "Xuất Excel";
        _btnExport.UseVisualStyleBackColor = false;
        _btnExport.Click += _btnExport_Click;
        // 
        // _spacer
        // 
        _spacer.Dock = DockStyle.Top;
        _spacer.Location = new Point(0, 64);
        _spacer.Name = "_spacer";
        _spacer.Size = new Size(1000, 10);
        _spacer.TabIndex = 1;
        // 
        // _card
        // 
        _card.BackColor = Color.White;
        _card.BorderStyle = BorderStyle.FixedSingle;
        _card.Controls.Add(_grid);
        _card.Dock = DockStyle.Fill;
        _card.Location = new Point(0, 74);
        _card.Name = "_card";
        _card.Padding = new Padding(1);
        _card.Size = new Size(1000, 526);
        _card.TabIndex = 0;
        // 
        // _grid
        // 
        _grid.AllowUserToAddRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.765218F);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        _grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        _grid.ColumnHeadersHeight = 28;
        _grid.Dock = DockStyle.Fill;
        _grid.EnableHeadersVisualStyles = false;
        _grid.Location = new Point(1, 1);
        _grid.Name = "_grid";
        _grid.ReadOnly = true;
        _grid.RowHeadersVisible = false;
        _grid.RowHeadersWidth = 49;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Size = new Size(996, 522);
        _grid.TabIndex = 0;
        // 
        // WarehouseHistoryView
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_card);
        Controls.Add(_spacer);
        Controls.Add(_toolbar);
        Name = "WarehouseHistoryView";
        Size = new Size(1000, 600);
        _toolbar.ResumeLayout(false);
        _flow.ResumeLayout(false);
        _flow.PerformLayout();
        _card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        ResumeLayout(false);
    }
}

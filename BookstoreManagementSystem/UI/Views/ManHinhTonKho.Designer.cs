#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class WarehouseStockView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.TextBox _txtSearch = null!;
    private System.Windows.Forms.ComboBox _cboFilter = null!;
    private System.Windows.Forms.Button _btnExport = null!;
    private System.Windows.Forms.Panel _spacer = null!;
    private System.Windows.Forms.Panel _card = null!;
    private System.Windows.Forms.DataGridView _grid = null!;
    private System.Windows.Forms.Label _lblSummary = null!;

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
        _cboFilter = new ComboBox();
        _btnExport = new Button();
        _spacer = new Panel();
        _card = new Panel();
        _grid = new DataGridView();
        _lblSummary = new Label();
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
        _toolbar.Padding = new Padding(10);
        _toolbar.Size = new Size(1000, 62);
        _toolbar.TabIndex = 2;
        // 
        // _flow
        // 
        _flow.Controls.Add(_txtSearch);
        _flow.Controls.Add(_cboFilter);
        _flow.Controls.Add(_btnExport);
        _flow.Dock = DockStyle.Fill;
        _flow.Location = new Point(10, 10);
        _flow.Name = "_flow";
        _flow.Size = new Size(978, 40);
        _flow.TabIndex = 0;
        _flow.WrapContents = false;
        // 
        // _txtSearch
        // 
        _txtSearch.Font = new Font("Segoe UI", 9.5F);
        _txtSearch.Location = new Point(3, 3);
        _txtSearch.Name = "_txtSearch";
        _txtSearch.PlaceholderText = "Tìm mã sách, tên sách, kệ...";
        _txtSearch.Size = new Size(280, 28);
        _txtSearch.TabIndex = 0;
        _txtSearch.TextChanged += _txtSearch_TextChanged;
        // 
        // _cboFilter
        // 
        _cboFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboFilter.Font = new Font("Segoe UI", 9.5F);
        _cboFilter.FormattingEnabled = true;
        _cboFilter.Items.AddRange(new object[] { "Tất cả tồn kho", "Còn sách (> 5)", "Sắp hết (1 - 5)", "Hết hàng (= 0)" });
        _cboFilter.Location = new Point(289, 3);
        _cboFilter.Name = "_cboFilter";
        _cboFilter.Size = new Size(175, 28);
        _cboFilter.TabIndex = 1;
        _cboFilter.SelectedIndexChanged += _cboFilter_SelectedIndexChanged;
        // 
        // _btnExport
        // 
        _btnExport.BackColor = Color.White;
        _btnExport.Cursor = Cursors.Hand;
        _btnExport.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnExport.FlatStyle = FlatStyle.Flat;
        _btnExport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnExport.ForeColor = Color.FromArgb(73, 59, 70);
        _btnExport.Location = new Point(470, 3);
        _btnExport.Name = "_btnExport";
        _btnExport.Size = new Size(105, 34);
        _btnExport.TabIndex = 2;
        _btnExport.Text = "Xuất Excel";
        _btnExport.UseVisualStyleBackColor = false;
        _btnExport.Click += _btnExport_Click;
        // 
        // _spacer
        // 
        _spacer.Dock = DockStyle.Top;
        _spacer.Location = new Point(0, 62);
        _spacer.Name = "_spacer";
        _spacer.Size = new Size(1000, 10);
        _spacer.TabIndex = 1;
        // 
        // _card
        // 
        _card.BackColor = Color.White;
        _card.BorderStyle = BorderStyle.FixedSingle;
        _card.Controls.Add(_grid);
        _card.Controls.Add(_lblSummary);
        _card.Dock = DockStyle.Fill;
        _card.Location = new Point(0, 72);
        _card.Name = "_card";
        _card.Padding = new Padding(1);
        _card.Size = new Size(1000, 528);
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
        _grid.Size = new Size(996, 496);
        _grid.TabIndex = 0;
        // 
        // _lblSummary
        // 
        _lblSummary.Dock = DockStyle.Bottom;
        _lblSummary.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblSummary.ForeColor = Color.FromArgb(73, 59, 70);
        _lblSummary.Location = new Point(1, 497);
        _lblSummary.Name = "_lblSummary";
        _lblSummary.Padding = new Padding(0, 0, 12, 0);
        _lblSummary.Size = new Size(996, 28);
        _lblSummary.TabIndex = 1;
        _lblSummary.Text = "Số đầu sách: 0";
        _lblSummary.TextAlign = ContentAlignment.MiddleRight;
        // 
        // WarehouseStockView
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_card);
        Controls.Add(_spacer);
        Controls.Add(_toolbar);
        Name = "WarehouseStockView";
        Size = new Size(1000, 600);
        _toolbar.ResumeLayout(false);
        _flow.ResumeLayout(false);
        _flow.PerformLayout();
        _card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        ResumeLayout(false);
    }
}

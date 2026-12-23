#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class CustomerCareView
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        _pnlEditor = new Panel();
        _lblTitle = new Label();
        _lblCustomer = new Label();
        _cboCustomer = new ComboBox();
        _lblContact = new Label();
        _cboContact = new ComboBox();
        _lblContent = new Label();
        _txtContent = new TextBox();
        _btnSave = new Button();
        _spacer = new Panel();
        _cardGrid = new Panel();
        _pnlEmptyState = new Panel();
        _lblEmptyTitle = new Label();
        _grid = new DataGridView();
        _lblHistoryTitle = new Label();
        _lblCustomerMeta = new Label();
        _pnlEditor.SuspendLayout();
        _cardGrid.SuspendLayout();
        _pnlEmptyState.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
        SuspendLayout();
        // 
        // _pnlEditor
        // 
        _pnlEditor.BackColor = Color.White;
        _pnlEditor.Controls.Add(_lblTitle);
        _pnlEditor.Controls.Add(_lblCustomer);
        _pnlEditor.Controls.Add(_cboCustomer);
        _pnlEditor.Controls.Add(_lblContact);
        _pnlEditor.Controls.Add(_cboContact);
        _pnlEditor.Controls.Add(_lblCustomerMeta);
        _pnlEditor.Controls.Add(_lblContent);
        _pnlEditor.Controls.Add(_txtContent);
        _pnlEditor.Controls.Add(_btnSave);
        _pnlEditor.Dock = DockStyle.Top;
        _pnlEditor.Location = new Point(0, 0);
        _pnlEditor.Name = "_pnlEditor";
        _pnlEditor.Padding = new Padding(16, 12, 16, 12);
        _pnlEditor.Size = new Size(1100, 224);
        _pnlEditor.TabIndex = 0;
        _pnlEditor.Paint += CardPanel_Paint;
        // 
        // _lblTitle
        // 
        _lblTitle.AutoSize = true;
        _lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        _lblTitle.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTitle.Location = new Point(16, 12);
        _lblTitle.Name = "_lblTitle";
        _lblTitle.Size = new Size(301, 28);
        _lblTitle.TabIndex = 0;
        _lblTitle.Text = "Chăm sóc & Ghi chú khách hàng";
        // 
        // _lblCustomer
        // 
        _lblCustomer.AutoSize = true;
        _lblCustomer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblCustomer.ForeColor = Color.FromArgb(73, 59, 70);
        _lblCustomer.Location = new Point(16, 68);
        _lblCustomer.Name = "_lblCustomer";
        _lblCustomer.Size = new Size(104, 21);
        _lblCustomer.TabIndex = 2;
        _lblCustomer.Text = "Khách hàng:";
        // 
        // _cboCustomer
        // 
        _cboCustomer.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        _cboCustomer.AutoCompleteSource = AutoCompleteSource.ListItems;
        _cboCustomer.Font = new Font("Segoe UI", 9.5F);
        _cboCustomer.FormattingEnabled = true;
        _cboCustomer.Location = new Point(124, 64);
        _cboCustomer.Name = "_cboCustomer";
        _cboCustomer.Size = new Size(300, 28);
        _cboCustomer.TabIndex = 3;
        _cboCustomer.SelectedIndexChanged += CboCustomer_SelectedIndexChanged;
        // 
        // _lblContact
        // 
        _lblContact.AutoSize = true;
        _lblContact.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblContact.ForeColor = Color.FromArgb(73, 59, 70);
        _lblContact.Location = new Point(430, 68);
        _lblContact.Name = "_lblContact";
        _lblContact.Size = new Size(90, 21);
        _lblContact.TabIndex = 4;
        _lblContact.Text = "Hình thức:";
        // 
        // _cboContact
        // 
        _cboContact.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboContact.Font = new Font("Segoe UI", 9.5F);
        _cboContact.FormattingEnabled = true;
        _cboContact.Items.AddRange(new object[] { "Ghi chú", "Điện thoại", "Tin nhắn", "Email", "Tư vấn trực tiếp", "Phản hồi" });
        _cboContact.Location = new Point(522, 64);
        _cboContact.Name = "_cboContact";
        _cboContact.Size = new Size(190, 28);
        _cboContact.TabIndex = 5;
        // 
        // _lblContent
        // 
        _lblContent.AutoSize = true;
        _lblContent.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblContent.ForeColor = Color.FromArgb(73, 59, 70);
        _lblContent.Location = new Point(16, 102);
        _lblContent.Name = "_lblContent";
        _lblContent.Size = new Size(161, 21);
        _lblContent.TabIndex = 7;
        _lblContent.Text = "Nội dung chăm sóc:";
        // 
        // _txtContent
        // 
        _txtContent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _txtContent.Font = new Font("Segoe UI", 9.5F);
        _txtContent.Location = new Point(16, 124);
        _txtContent.Multiline = true;
        _txtContent.Name = "_txtContent";
        _txtContent.PlaceholderText = "Nhập nội dung tư vấn, liên hệ hoặc phản hồi...";
        _txtContent.Size = new Size(912, 82);
        _txtContent.TabIndex = 8;
        // 
        // _btnSave
        // 
        _btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _btnSave.BackColor = Color.FromArgb(239, 190, 208);
        _btnSave.Cursor = Cursors.Hand;
        _btnSave.FlatAppearance.BorderSize = 0;
        _btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 171, 192);
        _btnSave.FlatStyle = FlatStyle.Flat;
        _btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnSave.ForeColor = Color.White;
        _btnSave.Location = new Point(944, 124);
        _btnSave.Name = "_btnSave";
        _btnSave.Size = new Size(140, 38);
        _btnSave.TabIndex = 9;
        _btnSave.Text = "Lưu ghi chú";
        _btnSave.UseMnemonic = false;
        _btnSave.UseVisualStyleBackColor = false;
        _btnSave.Click += BtnSave_Click;
        // 
        // _spacer
        // 
        _spacer.Dock = DockStyle.Top;
        _spacer.Location = new Point(0, 224);
        _spacer.Name = "_spacer";
        _spacer.Size = new Size(1100, 12);
        _spacer.TabIndex = 1;
        // 
        // _cardGrid
        // 
        _cardGrid.BackColor = Color.White;
        _cardGrid.Controls.Add(_pnlEmptyState);
        _cardGrid.Controls.Add(_grid);
        _cardGrid.Controls.Add(_lblHistoryTitle);
        _cardGrid.Dock = DockStyle.Fill;
        _cardGrid.Location = new Point(0, 236);
        _cardGrid.Name = "_cardGrid";
        _cardGrid.Padding = new Padding(1);
        _cardGrid.Size = new Size(1100, 444);
        _cardGrid.TabIndex = 2;
        _cardGrid.Paint += CardPanel_Paint;
        // 
        // _pnlEmptyState
        // 
        _pnlEmptyState.BackColor = Color.FromArgb(255, 251, 253);
        _pnlEmptyState.Controls.Add(_lblEmptyTitle);
        _pnlEmptyState.Dock = DockStyle.Fill;
        _pnlEmptyState.Location = new Point(1, 35);
        _pnlEmptyState.Name = "_pnlEmptyState";
        _pnlEmptyState.Size = new Size(1098, 408);
        _pnlEmptyState.TabIndex = 2;
        _pnlEmptyState.Visible = false;
        // 
        // _lblEmptyTitle
        // 
        _lblEmptyTitle.Dock = DockStyle.Fill;
        _lblEmptyTitle.Font = new Font("Segoe UI", 10.5F);
        _lblEmptyTitle.ForeColor = Color.FromArgb(145, 128, 140);
        _lblEmptyTitle.Location = new Point(0, 0);
        _lblEmptyTitle.Name = "_lblEmptyTitle";
        _lblEmptyTitle.Size = new Size(1098, 408);
        _lblEmptyTitle.TabIndex = 0;
        _lblEmptyTitle.Text = "Chưa có ghi chú chăm sóc nào cho khách hàng này.";
        _lblEmptyTitle.TextAlign = ContentAlignment.MiddleCenter;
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
        _grid.Location = new Point(1, 35);
        _grid.MultiSelect = false;
        _grid.Name = "_grid";
        _grid.ReadOnly = true;
        _grid.RowHeadersVisible = false;
        _grid.RowHeadersWidth = 49;
        _grid.RowTemplate.Height = 38;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Size = new Size(1098, 408);
        _grid.TabIndex = 1;
        // 
        // _lblHistoryTitle
        // 
        _lblHistoryTitle.Dock = DockStyle.Top;
        _lblHistoryTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblHistoryTitle.ForeColor = Color.FromArgb(73, 59, 70);
        _lblHistoryTitle.Location = new Point(1, 1);
        _lblHistoryTitle.Name = "_lblHistoryTitle";
        _lblHistoryTitle.Padding = new Padding(12, 8, 12, 4);
        _lblHistoryTitle.Size = new Size(1098, 34);
        _lblHistoryTitle.TabIndex = 0;
        _lblHistoryTitle.Text = "Lịch sử chăm sóc & tương tác";
        // 
        // _lblCustomerMeta
        // 
        _lblCustomerMeta.AutoSize = true;
        _lblCustomerMeta.Font = new Font("Segoe UI", 9F);
        _lblCustomerMeta.ForeColor = Color.FromArgb(145, 128, 140);
        _lblCustomerMeta.Location = new Point(718, 68);
        _lblCustomerMeta.Name = "_lblCustomerMeta";
        _lblCustomerMeta.Size = new Size(289, 20);
        _lblCustomerMeta.TabIndex = 6;
        _lblCustomerMeta.Text = "Chọn khách hàng để xem lịch sử tương tác";
        // 
        // CustomerCareView
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_cardGrid);
        Controls.Add(_spacer);
        Controls.Add(_pnlEditor);
        Name = "CustomerCareView";
        Size = new Size(1100, 680);
        Load += CustomerCareView_Load;
        _pnlEditor.ResumeLayout(false);
        _pnlEditor.PerformLayout();
        _cardGrid.ResumeLayout(false);
        _pnlEmptyState.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel _pnlEditor = null!;
    private System.Windows.Forms.Label _lblTitle = null!;
    private System.Windows.Forms.Label _lblCustomer = null!;
    private System.Windows.Forms.ComboBox _cboCustomer = null!;
    private System.Windows.Forms.Label _lblContact = null!;
    private System.Windows.Forms.ComboBox _cboContact = null!;
    private System.Windows.Forms.Label _lblContent = null!;
    private System.Windows.Forms.TextBox _txtContent = null!;
    private System.Windows.Forms.Button _btnSave = null!;
    private System.Windows.Forms.Panel _spacer = null!;
    private System.Windows.Forms.Panel _cardGrid = null!;
    private System.Windows.Forms.Label _lblHistoryTitle = null!;
    private System.Windows.Forms.DataGridView _grid = null!;
    private System.Windows.Forms.Panel _pnlEmptyState = null!;
    private System.Windows.Forms.Label _lblEmptyTitle = null!;
    private System.Windows.Forms.Label _lblCustomerMeta = null!;
}

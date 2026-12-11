#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class CustomerCareView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _pnlEditor = null!;
    private System.Windows.Forms.Label _lblTitle = null!;
    private System.Windows.Forms.Label _lblSubtitle = null!;
    private System.Windows.Forms.Label _lblCustomer = null!;
    private System.Windows.Forms.ComboBox _cboCustomer = null!;
    private System.Windows.Forms.Label _lblContact = null!;
    private System.Windows.Forms.ComboBox _cboContact = null!;
    private System.Windows.Forms.Label _lblCustomerMeta = null!;
    private System.Windows.Forms.Label _lblContent = null!;
    private System.Windows.Forms.TextBox _txtContent = null!;
    private System.Windows.Forms.Button _btnSave = null!;
    private System.Windows.Forms.Panel _spacer = null!;
    private System.Windows.Forms.Panel _cardGrid = null!;
    private System.Windows.Forms.Label _lblHistoryTitle = null!;
    private System.Windows.Forms.DataGridView _grid = null!;
    private System.Windows.Forms.Panel _pnlEmptyState = null!;
    private System.Windows.Forms.Label _lblEmptyTitle = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        System.Windows.Forms.DataGridViewCellStyle altCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle headerCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle defaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle();

        this._pnlEditor = new System.Windows.Forms.Panel();
        this._lblTitle = new System.Windows.Forms.Label();
        this._lblSubtitle = new System.Windows.Forms.Label();
        this._lblCustomer = new System.Windows.Forms.Label();
        this._cboCustomer = new System.Windows.Forms.ComboBox();
        this._lblContact = new System.Windows.Forms.Label();
        this._cboContact = new System.Windows.Forms.ComboBox();
        this._lblCustomerMeta = new System.Windows.Forms.Label();
        this._lblContent = new System.Windows.Forms.Label();
        this._txtContent = new System.Windows.Forms.TextBox();
        this._btnSave = new System.Windows.Forms.Button();
        this._spacer = new System.Windows.Forms.Panel();
        this._cardGrid = new System.Windows.Forms.Panel();
        this._lblHistoryTitle = new System.Windows.Forms.Label();
        this._grid = new System.Windows.Forms.DataGridView();
        this._pnlEmptyState = new System.Windows.Forms.Panel();
        this._lblEmptyTitle = new System.Windows.Forms.Label();

        this._pnlEditor.SuspendLayout();
        this._cardGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
        this._pnlEmptyState.SuspendLayout();
        this.SuspendLayout();

        // 
        // _pnlEditor
        // 
        this._pnlEditor.BackColor = System.Drawing.Color.White;
        this._pnlEditor.Controls.Add(this._lblTitle);
        this._pnlEditor.Controls.Add(this._lblSubtitle);
        this._pnlEditor.Controls.Add(this._lblCustomer);
        this._pnlEditor.Controls.Add(this._cboCustomer);
        this._pnlEditor.Controls.Add(this._lblContact);
        this._pnlEditor.Controls.Add(this._cboContact);
        this._pnlEditor.Controls.Add(this._lblCustomerMeta);
        this._pnlEditor.Controls.Add(this._lblContent);
        this._pnlEditor.Controls.Add(this._txtContent);
        this._pnlEditor.Controls.Add(this._btnSave);
        this._pnlEditor.Dock = System.Windows.Forms.DockStyle.Top;
        this._pnlEditor.Location = new System.Drawing.Point(0, 0);
        this._pnlEditor.Name = "_pnlEditor";
        this._pnlEditor.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
        this._pnlEditor.Size = new System.Drawing.Size(1100, 224);
        this._pnlEditor.TabIndex = 0;
        this._pnlEditor.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
        // 
        // _lblTitle
        // 
        this._lblTitle.AutoSize = true;
        this._lblTitle.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
        this._lblTitle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblTitle.Location = new System.Drawing.Point(16, 12);
        this._lblTitle.Name = "_lblTitle";
        this._lblTitle.Size = new System.Drawing.Size(260, 23);
        this._lblTitle.TabIndex = 0;
        this._lblTitle.Text = "Chăm sóc & Ghi chú khách hàng";
        // 
        // _lblSubtitle
        // 
        this._lblSubtitle.AutoSize = true;
        this._lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this._lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblSubtitle.Location = new System.Drawing.Point(16, 37);
        this._lblSubtitle.Name = "_lblSubtitle";
        this._lblSubtitle.Size = new System.Drawing.Size(350, 15);
        this._lblSubtitle.TabIndex = 1;
        this._lblSubtitle.Text = "Lưu lịch sử tư vấn, cuộc gọi, tin nhắn và phản hồi của từng khách hàng";
        // 
        // _lblCustomer
        // 
        this._lblCustomer.AutoSize = true;
        this._lblCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblCustomer.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblCustomer.Location = new System.Drawing.Point(16, 68);
        this._lblCustomer.Name = "_lblCustomer";
        this._lblCustomer.Size = new System.Drawing.Size(90, 17);
        this._lblCustomer.TabIndex = 2;
        this._lblCustomer.Text = "Khách hàng:";
        // 
        // _cboCustomer
        // 
        this._cboCustomer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
        this._cboCustomer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
        this._cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
        this._cboCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._cboCustomer.FormattingEnabled = true;
        this._cboCustomer.Location = new System.Drawing.Point(112, 64);
        this._cboCustomer.Name = "_cboCustomer";
        this._cboCustomer.Size = new System.Drawing.Size(300, 25);
        this._cboCustomer.TabIndex = 3;
        this._cboCustomer.SelectedIndexChanged += new System.EventHandler(this.CboCustomer_SelectedIndexChanged);
        // 
        // _lblContact
        // 
        this._lblContact.AutoSize = true;
        this._lblContact.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblContact.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblContact.Location = new System.Drawing.Point(430, 68);
        this._lblContact.Name = "_lblContact";
        this._lblContact.Size = new System.Drawing.Size(76, 17);
        this._lblContact.TabIndex = 4;
        this._lblContact.Text = "Hình thức:";
        // 
        // _cboContact
        // 
        this._cboContact.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboContact.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._cboContact.FormattingEnabled = true;
        this._cboContact.Items.AddRange(new object[] { "Ghi chú", "Điện thoại", "Tin nhắn", "Email", "Tư vấn trực tiếp", "Phản hồi" });
        this._cboContact.Location = new System.Drawing.Point(512, 64);
        this._cboContact.Name = "_cboContact";
        this._cboContact.Size = new System.Drawing.Size(190, 25);
        this._cboContact.TabIndex = 5;
        // 
        // _lblCustomerMeta
        // 
        this._lblCustomerMeta.AutoSize = true;
        this._lblCustomerMeta.Font = new System.Drawing.Font("Segoe UI", 9F);
        this._lblCustomerMeta.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblCustomerMeta.Location = new System.Drawing.Point(718, 68);
        this._lblCustomerMeta.Name = "_lblCustomerMeta";
        this._lblCustomerMeta.Size = new System.Drawing.Size(220, 15);
        this._lblCustomerMeta.TabIndex = 6;
        this._lblCustomerMeta.Text = "Chọn khách hàng để xem lịch sử tương tác";
        // 
        // _lblContent
        // 
        this._lblContent.AutoSize = true;
        this._lblContent.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblContent.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblContent.Location = new System.Drawing.Point(16, 102);
        this._lblContent.Name = "_lblContent";
        this._lblContent.Size = new System.Drawing.Size(145, 17);
        this._lblContent.TabIndex = 7;
        this._lblContent.Text = "Nội dung chăm sóc:";
        // 
        // _txtContent
        // 
        this._txtContent.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
        this._txtContent.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtContent.Location = new System.Drawing.Point(16, 124);
        this._txtContent.Multiline = true;
        this._txtContent.Name = "_txtContent";
        this._txtContent.PlaceholderText = "Nhập nội dung tư vấn, liên hệ hoặc phản hồi...";
        this._txtContent.Size = new System.Drawing.Size(912, 82);
        this._txtContent.TabIndex = 8;
        // 
        // _btnSave
        // 
        this._btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this._btnSave.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnSave.FlatAppearance.BorderSize = 0;
        this._btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(229, 171, 192);
        this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnSave.ForeColor = System.Drawing.Color.White;
        this._btnSave.Location = new System.Drawing.Point(944, 124);
        this._btnSave.Name = "_btnSave";
        this._btnSave.Size = new System.Drawing.Size(140, 38);
        this._btnSave.TabIndex = 9;
        this._btnSave.Text = "Lưu ghi chú";
        this._btnSave.UseMnemonic = false;
        this._btnSave.UseVisualStyleBackColor = false;
        this._btnSave.Click += new System.EventHandler(this.BtnSave_Click);
        // 
        // _spacer
        // 
        this._spacer.Dock = System.Windows.Forms.DockStyle.Top;
        this._spacer.Location = new System.Drawing.Point(0, 224);
        this._spacer.Name = "_spacer";
        this._spacer.Size = new System.Drawing.Size(1100, 12);
        this._spacer.TabIndex = 1;
        // 
        // _lblHistoryTitle
        // 
        this._lblHistoryTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblHistoryTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this._lblHistoryTitle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblHistoryTitle.Location = new System.Drawing.Point(1, 1);
        this._lblHistoryTitle.Name = "_lblHistoryTitle";
        this._lblHistoryTitle.Padding = new System.Windows.Forms.Padding(12, 8, 12, 4);
        this._lblHistoryTitle.Size = new System.Drawing.Size(1098, 34);
        this._lblHistoryTitle.TabIndex = 0;
        this._lblHistoryTitle.Text = "Lịch sử chăm sóc & tương tác";
        // 
        // _grid
        // 
        this._grid.AllowUserToAddRows = false;
        this._grid.AllowUserToDeleteRows = false;
        this._grid.AllowUserToResizeRows = false;
        altCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 250, 252);
        this._grid.AlternatingRowsDefaultCellStyle = altCellStyle;
        this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this._grid.BackgroundColor = System.Drawing.Color.White;
        this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this._grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this._grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        headerCellStyle.BackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        headerCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        headerCellStyle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        headerCellStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
        headerCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        this._grid.ColumnHeadersDefaultCellStyle = headerCellStyle;
        this._grid.ColumnHeadersHeight = 42;
        this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        defaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        defaultCellStyle.BackColor = System.Drawing.Color.White;
        defaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        defaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        defaultCellStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
        defaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(252, 229, 239);
        defaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        defaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        this._grid.DefaultCellStyle = defaultCellStyle;
        this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
        this._grid.EnableHeadersVisualStyles = false;
        this._grid.GridColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._grid.Location = new System.Drawing.Point(1, 35);
        this._grid.MultiSelect = false;
        this._grid.Name = "_grid";
        this._grid.ReadOnly = true;
        this._grid.RowHeadersVisible = false;
        this._grid.RowTemplate.Height = 38;
        this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this._grid.Size = new System.Drawing.Size(1098, 408);
        this._grid.TabIndex = 1;
        // 
        // _lblEmptyTitle
        // 
        this._lblEmptyTitle.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblEmptyTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
        this._lblEmptyTitle.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblEmptyTitle.Name = "_lblEmptyTitle";
        this._lblEmptyTitle.Text = "Chưa có ghi chú chăm sóc nào cho khách hàng này.";
        this._lblEmptyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // _pnlEmptyState
        // 
        this._pnlEmptyState.BackColor = System.Drawing.Color.FromArgb(255, 251, 253);
        this._pnlEmptyState.Controls.Add(this._lblEmptyTitle);
        this._pnlEmptyState.Dock = System.Windows.Forms.DockStyle.Fill;
        this._pnlEmptyState.Location = new System.Drawing.Point(1, 35);
        this._pnlEmptyState.Name = "_pnlEmptyState";
        this._pnlEmptyState.Size = new System.Drawing.Size(1098, 408);
        this._pnlEmptyState.TabIndex = 2;
        this._pnlEmptyState.Visible = false;
        // 
        // _cardGrid
        // 
        this._cardGrid.BackColor = System.Drawing.Color.White;
        this._cardGrid.Controls.Add(this._pnlEmptyState);
        this._cardGrid.Controls.Add(this._grid);
        this._cardGrid.Controls.Add(this._lblHistoryTitle);
        this._cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        this._cardGrid.Location = new System.Drawing.Point(0, 236);
        this._cardGrid.Name = "_cardGrid";
        this._cardGrid.Padding = new System.Windows.Forms.Padding(1);
        this._cardGrid.Size = new System.Drawing.Size(1100, 444);
        this._cardGrid.TabIndex = 2;
        this._cardGrid.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
        // 
        // CustomerCareView
        // 
        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.Controls.Add(this._cardGrid);
        this.Controls.Add(this._spacer);
        this.Controls.Add(this._pnlEditor);
        this.Name = "CustomerCareView";
        this.Size = new System.Drawing.Size(1100, 680);
        this.Load += new System.EventHandler(this.CustomerCareView_Load);

        this._pnlEditor.ResumeLayout(false);
        this._pnlEditor.PerformLayout();
        this._cardGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
        this._pnlEmptyState.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}

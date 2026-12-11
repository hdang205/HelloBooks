#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class CashPaymentsView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.TextBox _txtSearch = null!;
    private System.Windows.Forms.ComboBox _cboCat = null!;
    private System.Windows.Forms.DateTimePicker _dtpFrom = null!;
    private System.Windows.Forms.DateTimePicker _dtpTo = null!;
    private System.Windows.Forms.Button _btnFilter = null!;
    private System.Windows.Forms.Button _btnAdd = null!;
    private System.Windows.Forms.Button _btnEdit = null!;
    private System.Windows.Forms.Button _btnCancel = null!;
    private System.Windows.Forms.Button _btnPrint = null!;
    private System.Windows.Forms.Button _btnExport = null!;
    private System.Windows.Forms.Panel _spacer = null!;
    private System.Windows.Forms.Panel _card = null!;
    private System.Windows.Forms.DataGridView _grid = null!;
    private System.Windows.Forms.Label _lblSum = null!;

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
        this._cboCat = new System.Windows.Forms.ComboBox();
        this._dtpFrom = new System.Windows.Forms.DateTimePicker();
        this._dtpTo = new System.Windows.Forms.DateTimePicker();
        this._btnFilter = new System.Windows.Forms.Button();
        this._btnAdd = new System.Windows.Forms.Button();
        this._btnEdit = new System.Windows.Forms.Button();
        this._btnCancel = new System.Windows.Forms.Button();
        this._btnPrint = new System.Windows.Forms.Button();
        this._btnExport = new System.Windows.Forms.Button();
        this._spacer = new System.Windows.Forms.Panel();
        this._card = new System.Windows.Forms.Panel();
        this._grid = new System.Windows.Forms.DataGridView();
        this._lblSum = new System.Windows.Forms.Label();
        this._toolbar.SuspendLayout();
        this._flow.SuspendLayout();
        this._card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
        this.SuspendLayout();

        // 
        // _toolbar
        // 
        this._toolbar.AutoSize = true;
        this._toolbar.BackColor = System.Drawing.Color.White;
        this._toolbar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._toolbar.Controls.Add(this._flow);
        this._toolbar.Dock = System.Windows.Forms.DockStyle.Top;
        this._toolbar.Location = new System.Drawing.Point(0, 0);
        this._toolbar.MinimumSize = new System.Drawing.Size(0, 62);
        this._toolbar.Name = "_toolbar";
        this._toolbar.Padding = new System.Windows.Forms.Padding(10);
        this._toolbar.Size = new System.Drawing.Size(1150, 62);
        this._toolbar.TabIndex = 0;
        // 
        // _flow
        // 
        this._flow.AutoSize = true;
        this._flow.Controls.Add(this._txtSearch);
        this._flow.Controls.Add(this._cboCat);
        this._flow.Controls.Add(this._dtpFrom);
        this._flow.Controls.Add(this._dtpTo);
        this._flow.Controls.Add(this._btnFilter);
        this._flow.Controls.Add(this._btnAdd);
        this._flow.Controls.Add(this._btnEdit);
        this._flow.Controls.Add(this._btnCancel);
        this._flow.Controls.Add(this._btnPrint);
        this._flow.Controls.Add(this._btnExport);
        this._flow.Dock = System.Windows.Forms.DockStyle.Fill;
        this._flow.Location = new System.Drawing.Point(10, 10);
        this._flow.Name = "_flow";
        this._flow.Size = new System.Drawing.Size(1128, 40);
        this._flow.TabIndex = 0;
        this._flow.WrapContents = true;
        // 
        // _txtSearch
        // 
        this._txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtSearch.Location = new System.Drawing.Point(3, 3);
        this._txtSearch.Name = "_txtSearch";
        this._txtSearch.PlaceholderText = "Tìm mã phiếu chi, người nhận...";
        this._txtSearch.Size = new System.Drawing.Size(220, 29);
        this._txtSearch.TabIndex = 0;
        this._txtSearch.TextChanged += new System.EventHandler(this._txtSearch_TextChanged);
        // 
        // _cboCat
        // 
        this._cboCat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboCat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._cboCat.FormattingEnabled = true;
        this._cboCat.Location = new System.Drawing.Point(229, 3);
        this._cboCat.Name = "_cboCat";
        this._cboCat.Size = new System.Drawing.Size(175, 29);
        this._cboCat.TabIndex = 1;
        this._cboCat.SelectedIndexChanged += new System.EventHandler(this._cboCat_SelectedIndexChanged);
        // 
        // _dtpFrom
        // 
        this._dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpFrom.Location = new System.Drawing.Point(410, 3);
        this._dtpFrom.Name = "_dtpFrom";
        this._dtpFrom.Size = new System.Drawing.Size(105, 29);
        this._dtpFrom.TabIndex = 2;
        // 
        // _dtpTo
        // 
        this._dtpTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpTo.Location = new System.Drawing.Point(521, 3);
        this._dtpTo.Name = "_dtpTo";
        this._dtpTo.Size = new System.Drawing.Size(105, 29);
        this._dtpTo.TabIndex = 3;
        // 
        // _btnFilter
        // 
        this._btnFilter.BackColor = System.Drawing.Color.White;
        this._btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnFilter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnFilter.FlatAppearance.BorderSize = 1;
        this._btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnFilter.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnFilter.Location = new System.Drawing.Point(632, 3);
        this._btnFilter.Name = "_btnFilter";
        this._btnFilter.Size = new System.Drawing.Size(65, 34);
        this._btnFilter.TabIndex = 4;
        this._btnFilter.Text = "Lọc";
        this._btnFilter.UseVisualStyleBackColor = false;
        this._btnFilter.Click += new System.EventHandler(this._btnFilter_Click);
        // 
        // _btnAdd
        // 
        this._btnAdd.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnAdd.FlatAppearance.BorderSize = 0;
        this._btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnAdd.ForeColor = System.Drawing.Color.White;
        this._btnAdd.Location = new System.Drawing.Point(703, 3);
        this._btnAdd.Name = "_btnAdd";
        this._btnAdd.Size = new System.Drawing.Size(125, 34);
        this._btnAdd.TabIndex = 5;
        this._btnAdd.Text = "+ Lập phiếu chi";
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
        this._btnEdit.Location = new System.Drawing.Point(834, 3);
        this._btnEdit.Name = "_btnEdit";
        this._btnEdit.Size = new System.Drawing.Size(75, 34);
        this._btnEdit.TabIndex = 6;
        this._btnEdit.Text = "Sửa";
        this._btnEdit.UseVisualStyleBackColor = false;
        this._btnEdit.Click += new System.EventHandler(this._btnEdit_Click);
        // 
        // _btnCancel
        // 
        this._btnCancel.BackColor = System.Drawing.Color.FromArgb(224, 135, 150);
        this._btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnCancel.FlatAppearance.BorderSize = 0;
        this._btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnCancel.ForeColor = System.Drawing.Color.White;
        this._btnCancel.Location = new System.Drawing.Point(915, 3);
        this._btnCancel.Name = "_btnCancel";
        this._btnCancel.Size = new System.Drawing.Size(95, 34);
        this._btnCancel.TabIndex = 7;
        this._btnCancel.Text = "Hủy phiếu";
        this._btnCancel.UseVisualStyleBackColor = false;
        this._btnCancel.Click += new System.EventHandler(this._btnCancel_Click);
        // 
        // _btnPrint
        // 
        this._btnPrint.BackColor = System.Drawing.Color.White;
        this._btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnPrint.FlatAppearance.BorderSize = 1;
        this._btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnPrint.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnPrint.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnPrint.Location = new System.Drawing.Point(1016, 3);
        this._btnPrint.Name = "_btnPrint";
        this._btnPrint.Size = new System.Drawing.Size(85, 34);
        this._btnPrint.TabIndex = 8;
        this._btnPrint.Text = "In PDF";
        this._btnPrint.UseVisualStyleBackColor = false;
        this._btnPrint.Click += new System.EventHandler(this._btnPrint_Click);
        // 
        // _btnExport
        // 
        this._btnExport.BackColor = System.Drawing.Color.White;
        this._btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnExport.FlatAppearance.BorderSize = 1;
        this._btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnExport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnExport.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnExport.Location = new System.Drawing.Point(3, 43);
        this._btnExport.Name = "_btnExport";
        this._btnExport.Size = new System.Drawing.Size(100, 34);
        this._btnExport.TabIndex = 9;
        this._btnExport.Text = "Xuất Excel";
        this._btnExport.UseVisualStyleBackColor = false;
        this._btnExport.Click += new System.EventHandler(this._btnExport_Click);
        // 
        // _spacer
        // 
        this._spacer.Dock = System.Windows.Forms.DockStyle.Top;
        this._spacer.Location = new System.Drawing.Point(0, 62);
        this._spacer.Name = "_spacer";
        this._spacer.Size = new System.Drawing.Size(1150, 10);
        this._spacer.TabIndex = 1;
        // 
        // _card
        // 
        this._card.BackColor = System.Drawing.Color.White;
        this._card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._card.Controls.Add(this._grid);
        this._card.Controls.Add(this._lblSum);
        this._card.Dock = System.Windows.Forms.DockStyle.Fill;
        this._card.Location = new System.Drawing.Point(0, 72);
        this._card.Name = "_card";
        this._card.Padding = new System.Windows.Forms.Padding(1);
        this._card.Size = new System.Drawing.Size(1150, 528);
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
        this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
        this._grid.EnableHeadersVisualStyles = false;
        this._grid.Location = new System.Drawing.Point(1, 1);
        this._grid.Name = "_grid";
        this._grid.ReadOnly = true;
        this._grid.RowHeadersVisible = false;
        this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this._grid.Size = new System.Drawing.Size(1146, 497);
        this._grid.TabIndex = 0;
        // 
        // _lblSum
        // 
        this._lblSum.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._lblSum.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblSum.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblSum.Location = new System.Drawing.Point(1, 498);
        this._lblSum.Name = "_lblSum";
        this._lblSum.Padding = new System.Windows.Forms.Padding(0, 0, 12, 0);
        this._lblSum.Size = new System.Drawing.Size(1146, 28);
        this._lblSum.TabIndex = 1;
        this._lblSum.Text = "Số phiếu hiệu lực: 0";
        this._lblSum.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // CashPaymentsView
        // 
        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.Controls.Add(this._card);
        this.Controls.Add(this._spacer);
        this.Controls.Add(this._toolbar);
        this.Name = "CashPaymentsView";
        this.Size = new System.Drawing.Size(1150, 600);
        this._toolbar.ResumeLayout(false);
        this._toolbar.PerformLayout();
        this._flow.ResumeLayout(false);
        this._flow.PerformLayout();
        this._card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}

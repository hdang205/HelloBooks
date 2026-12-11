#nullable enable
namespace BookstoreManagementSystem.UI.Views;

public sealed partial class BooksView
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _toolbarFlow = null!;
    private System.Windows.Forms.TextBox _txtSearch = null!;
    private System.Windows.Forms.ComboBox _cboCategory = null!;
    private System.Windows.Forms.ComboBox _cboStatus = null!;
    private System.Windows.Forms.Button _btnAdd = null!;
    private System.Windows.Forms.Button _btnEdit = null!;
    private System.Windows.Forms.Button _btnDelete = null!;
    private System.Windows.Forms.Button _btnExport = null!;
    private System.Windows.Forms.Panel _toolbarSpacer = null!;
    private System.Windows.Forms.Panel _gridCard = null!;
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
        System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle alternatingStyle = new System.Windows.Forms.DataGridViewCellStyle();

        this._toolbar = new System.Windows.Forms.Panel();
        this._toolbarFlow = new System.Windows.Forms.FlowLayoutPanel();
        this._txtSearch = new System.Windows.Forms.TextBox();
        this._cboCategory = new System.Windows.Forms.ComboBox();
        this._cboStatus = new System.Windows.Forms.ComboBox();
        this._btnAdd = new System.Windows.Forms.Button();
        this._btnEdit = new System.Windows.Forms.Button();
        this._btnDelete = new System.Windows.Forms.Button();
        this._btnExport = new System.Windows.Forms.Button();
        this._toolbarSpacer = new System.Windows.Forms.Panel();
        this._gridCard = new System.Windows.Forms.Panel();
        this._grid = new System.Windows.Forms.DataGridView();
        this._paginationBar = new System.Windows.Forms.Panel();
        this._lblPaginationInfo = new System.Windows.Forms.Label();
        this._btnPrevPage = new System.Windows.Forms.Button();
        this._paginationSpacer = new System.Windows.Forms.Panel();
        this._btnNextPage = new System.Windows.Forms.Button();

        this._toolbar.SuspendLayout();
        this._toolbarFlow.SuspendLayout();
        this._gridCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
        this._paginationBar.SuspendLayout();
        this.SuspendLayout();

        //
        // _toolbar
        //
        this._toolbar.AutoSize = true;
        this._toolbar.BackColor = System.Drawing.Color.White;
        this._toolbar.Controls.Add(this._toolbarFlow);
        this._toolbar.Dock = System.Windows.Forms.DockStyle.Top;
        this._toolbar.Location = new System.Drawing.Point(0, 0);
        this._toolbar.MinimumSize = new System.Drawing.Size(0, 62);
        this._toolbar.Name = "_toolbar";
        this._toolbar.Padding = new System.Windows.Forms.Padding(12);
        this._toolbar.Size = new System.Drawing.Size(960, 62);
        this._toolbar.TabIndex = 0;
        this._toolbar.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);

        //
        // _toolbarFlow
        //
        this._toolbarFlow.AutoSize = true;
        this._toolbarFlow.Controls.Add(this._txtSearch);
        this._toolbarFlow.Controls.Add(this._cboCategory);
        this._toolbarFlow.Controls.Add(this._cboStatus);
        this._toolbarFlow.Controls.Add(this._btnAdd);
        this._toolbarFlow.Controls.Add(this._btnEdit);
        this._toolbarFlow.Controls.Add(this._btnDelete);
        this._toolbarFlow.Controls.Add(this._btnExport);
        this._toolbarFlow.Dock = System.Windows.Forms.DockStyle.Fill;
        this._toolbarFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
        this._toolbarFlow.Location = new System.Drawing.Point(12, 12);
        this._toolbarFlow.Name = "_toolbarFlow";
        this._toolbarFlow.Size = new System.Drawing.Size(936, 42);
        this._toolbarFlow.TabIndex = 0;
        this._toolbarFlow.WrapContents = true;

        //
        // _txtSearch
        //
        this._txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
        this._txtSearch.Location = new System.Drawing.Point(3, 3);
        this._txtSearch.Name = "_txtSearch";
        this._txtSearch.PlaceholderText = "Tìm theo mã sách, tên sách, ISBN...";
        this._txtSearch.Size = new System.Drawing.Size(260, 24);
        this._txtSearch.TabIndex = 0;
        this._txtSearch.TextChanged += new System.EventHandler(this.FilterControl_Changed);

        //
        // _cboCategory
        //
        this._cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboCategory.FormattingEnabled = true;
        this._cboCategory.Location = new System.Drawing.Point(269, 3);
        this._cboCategory.Name = "_cboCategory";
        this._cboCategory.Size = new System.Drawing.Size(170, 23);
        this._cboCategory.TabIndex = 1;
        this._cboCategory.SelectedIndexChanged += new System.EventHandler(this.FilterControl_Changed);

        //
        // _cboStatus
        //
        this._cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboStatus.FormattingEnabled = true;
        this._cboStatus.Items.AddRange(new object[] { "Tất cả", "Còn sách", "Hết hàng" });
        this._cboStatus.Location = new System.Drawing.Point(445, 3);
        this._cboStatus.Name = "_cboStatus";
        this._cboStatus.Size = new System.Drawing.Size(130, 23);
        this._cboStatus.TabIndex = 2;
        this._cboStatus.SelectedIndexChanged += new System.EventHandler(this.FilterControl_Changed);

        //
        // _btnAdd
        //
        this._btnAdd.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnAdd.FlatAppearance.BorderSize = 0;
        this._btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(229, 171, 192);
        this._btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnAdd.ForeColor = System.Drawing.Color.White;
        this._btnAdd.Location = new System.Drawing.Point(581, 3);
        this._btnAdd.Name = "_btnAdd";
        this._btnAdd.Size = new System.Drawing.Size(115, 36);
        this._btnAdd.TabIndex = 3;
        this._btnAdd.Text = "+ Thêm sách";
        this._btnAdd.UseMnemonic = false;
        this._btnAdd.UseVisualStyleBackColor = false;
        this._btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);

        //
        // _btnEdit
        //
        this._btnEdit.BackColor = System.Drawing.Color.White;
        this._btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnEdit.FlatAppearance.BorderSize = 1;
        this._btnEdit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnEdit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
        this._btnEdit.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnEdit.Location = new System.Drawing.Point(702, 3);
        this._btnEdit.Name = "_btnEdit";
        this._btnEdit.Size = new System.Drawing.Size(80, 36);
        this._btnEdit.TabIndex = 4;
        this._btnEdit.Text = "Sửa";
        this._btnEdit.UseMnemonic = false;
        this._btnEdit.UseVisualStyleBackColor = false;
        this._btnEdit.Click += new System.EventHandler(this.BtnEdit_Click);

        //
        // _btnDelete
        //
        this._btnDelete.BackColor = System.Drawing.Color.FromArgb(224, 135, 150);
        this._btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnDelete.FlatAppearance.BorderSize = 0;
        this._btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnDelete.ForeColor = System.Drawing.Color.White;
        this._btnDelete.Location = new System.Drawing.Point(788, 3);
        this._btnDelete.Name = "_btnDelete";
        this._btnDelete.Size = new System.Drawing.Size(80, 36);
        this._btnDelete.TabIndex = 5;
        this._btnDelete.Text = "Xóa";
        this._btnDelete.UseMnemonic = false;
        this._btnDelete.UseVisualStyleBackColor = false;
        this._btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);

        //
        // _btnExport
        //
        this._btnExport.BackColor = System.Drawing.Color.White;
        this._btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnExport.FlatAppearance.BorderSize = 1;
        this._btnExport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnExport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
        this._btnExport.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnExport.Location = new System.Drawing.Point(874, 3);
        this._btnExport.Name = "_btnExport";
        this._btnExport.Size = new System.Drawing.Size(105, 36);
        this._btnExport.TabIndex = 6;
        this._btnExport.Text = "Xuất Excel";
        this._btnExport.UseMnemonic = false;
        this._btnExport.UseVisualStyleBackColor = false;
        this._btnExport.Click += new System.EventHandler(this.BtnExport_Click);

        //
        // _toolbarSpacer
        //
        this._toolbarSpacer.Dock = System.Windows.Forms.DockStyle.Top;
        this._toolbarSpacer.Location = new System.Drawing.Point(0, 62);
        this._toolbarSpacer.Name = "_toolbarSpacer";
        this._toolbarSpacer.Size = new System.Drawing.Size(960, 12);
        this._toolbarSpacer.TabIndex = 1;

        //
        // _gridCard
        //
        this._gridCard.BackColor = System.Drawing.Color.White;
        this._gridCard.Controls.Add(this._grid);
        this._gridCard.Controls.Add(this._paginationBar);
        this._gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this._gridCard.Location = new System.Drawing.Point(0, 74);
        this._gridCard.Name = "_gridCard";
        this._gridCard.Padding = new System.Windows.Forms.Padding(1);
        this._gridCard.Size = new System.Drawing.Size(960, 526);
        this._gridCard.TabIndex = 2;
        this._gridCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);

        //
        // _grid
        //
        this._grid.AllowUserToAddRows = false;
        this._grid.AllowUserToDeleteRows = false;
        this._grid.AllowUserToResizeRows = false;
        alternatingStyle.BackColor = System.Drawing.Color.FromArgb(255, 250, 252);
        this._grid.AlternatingRowsDefaultCellStyle = alternatingStyle;
        this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this._grid.BackgroundColor = System.Drawing.Color.White;
        this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this._grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this._grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        headerStyle.BackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        headerStyle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        headerStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
        headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        this._grid.ColumnHeadersDefaultCellStyle = headerStyle;
        this._grid.ColumnHeadersHeight = 42;
        this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        cellStyle.BackColor = System.Drawing.Color.White;
        cellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
        cellStyle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        cellStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
        cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(252, 229, 239);
        cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        cellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        this._grid.DefaultCellStyle = cellStyle;
        this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
        this._grid.EnableHeadersVisualStyles = false;
        this._grid.GridColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._grid.Location = new System.Drawing.Point(1, 1);
        this._grid.MultiSelect = false;
        this._grid.Name = "_grid";
        this._grid.ReadOnly = true;
        this._grid.RowHeadersVisible = false;
        this._grid.RowTemplate.Height = 38;
        this._grid.ScrollBars = System.Windows.Forms.ScrollBars.Both;
        this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this._grid.Size = new System.Drawing.Size(958, 476);
        this._grid.TabIndex = 0;
        this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Grid_CellDoubleClick);

        //
        // _paginationBar
        //
        this._paginationBar.BackColor = System.Drawing.Color.White;
        this._paginationBar.Controls.Add(this._lblPaginationInfo);
        this._paginationBar.Controls.Add(this._btnPrevPage);
        this._paginationBar.Controls.Add(this._paginationSpacer);
        this._paginationBar.Controls.Add(this._btnNextPage);
        this._paginationBar.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._paginationBar.Location = new System.Drawing.Point(1, 477);
        this._paginationBar.Name = "_paginationBar";
        this._paginationBar.Padding = new System.Windows.Forms.Padding(12, 7, 12, 7);
        this._paginationBar.Size = new System.Drawing.Size(958, 48);
        this._paginationBar.TabIndex = 1;

        //
        // _lblPaginationInfo
        //
        this._lblPaginationInfo.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lblPaginationInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
        this._lblPaginationInfo.ForeColor = System.Drawing.Color.FromArgb(145, 128, 140);
        this._lblPaginationInfo.Location = new System.Drawing.Point(12, 7);
        this._lblPaginationInfo.Name = "_lblPaginationInfo";
        this._lblPaginationInfo.Size = new System.Drawing.Size(700, 34);
        this._lblPaginationInfo.TabIndex = 0;
        this._lblPaginationInfo.Text = "Trang 1 / 1 (0 bản ghi)";
        this._lblPaginationInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        //
        // _btnPrevPage
        //
        this._btnPrevPage.BackColor = System.Drawing.Color.White;
        this._btnPrevPage.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnPrevPage.Dock = System.Windows.Forms.DockStyle.Right;
        this._btnPrevPage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnPrevPage.FlatAppearance.BorderSize = 1;
        this._btnPrevPage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._btnPrevPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnPrevPage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
        this._btnPrevPage.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnPrevPage.Location = new System.Drawing.Point(712, 7);
        this._btnPrevPage.Name = "_btnPrevPage";
        this._btnPrevPage.Size = new System.Drawing.Size(118, 34);
        this._btnPrevPage.TabIndex = 1;
        this._btnPrevPage.Text = "Trang trước";
        this._btnPrevPage.UseMnemonic = false;
        this._btnPrevPage.UseVisualStyleBackColor = false;
        this._btnPrevPage.Click += new System.EventHandler(this.BtnPrevPage_Click);

        //
        // _paginationSpacer
        //
        this._paginationSpacer.Dock = System.Windows.Forms.DockStyle.Right;
        this._paginationSpacer.Location = new System.Drawing.Point(830, 7);
        this._paginationSpacer.Name = "_paginationSpacer";
        this._paginationSpacer.Size = new System.Drawing.Size(8, 34);
        this._paginationSpacer.TabIndex = 2;

        //
        // _btnNextPage
        //
        this._btnNextPage.BackColor = System.Drawing.Color.White;
        this._btnNextPage.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnNextPage.Dock = System.Windows.Forms.DockStyle.Right;
        this._btnNextPage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnNextPage.FlatAppearance.BorderSize = 1;
        this._btnNextPage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._btnNextPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnNextPage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
        this._btnNextPage.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnNextPage.Location = new System.Drawing.Point(838, 7);
        this._btnNextPage.Name = "_btnNextPage";
        this._btnNextPage.Size = new System.Drawing.Size(108, 34);
        this._btnNextPage.TabIndex = 3;
        this._btnNextPage.Text = "Trang sau";
        this._btnNextPage.UseMnemonic = false;
        this._btnNextPage.UseVisualStyleBackColor = false;
        this._btnNextPage.Click += new System.EventHandler(this.BtnNextPage_Click);

        //
        // BooksView
        //
        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.Controls.Add(this._gridCard);
        this.Controls.Add(this._toolbarSpacer);
        this.Controls.Add(this._toolbar);
        this.Name = "BooksView";
        this.Size = new System.Drawing.Size(960, 600);
        this.Load += new System.EventHandler(this.BooksView_Load);

        this._toolbar.ResumeLayout(false);
        this._toolbar.PerformLayout();
        this._toolbarFlow.ResumeLayout(false);
        this._toolbarFlow.PerformLayout();
        this._gridCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
        this._paginationBar.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}

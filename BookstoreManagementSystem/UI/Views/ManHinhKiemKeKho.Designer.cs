#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class WarehouseAuditsView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.TextBox _txtSearch = null!;
    private System.Windows.Forms.Button _btnAdd = null!;
    private System.Windows.Forms.Button _btnExport = null!;
    private System.Windows.Forms.Panel _spacer = null!;
    private System.Windows.Forms.SplitContainer _split = null!;
    private System.Windows.Forms.Panel _topCard = null!;
    private System.Windows.Forms.DataGridView _gridMaster = null!;
    private System.Windows.Forms.Panel _bottomCard = null!;
    private System.Windows.Forms.Label _lblDet = null!;
    private System.Windows.Forms.DataGridView _gridDetail = null!;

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
        this._btnExport = new System.Windows.Forms.Button();
        this._spacer = new System.Windows.Forms.Panel();
        this._split = new System.Windows.Forms.SplitContainer();
        this._topCard = new System.Windows.Forms.Panel();
        this._gridMaster = new System.Windows.Forms.DataGridView();
        this._bottomCard = new System.Windows.Forms.Panel();
        this._lblDet = new System.Windows.Forms.Label();
        this._gridDetail = new System.Windows.Forms.DataGridView();
        this._toolbar.SuspendLayout();
        this._flow.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._split)).BeginInit();
        this._split.Panel1.SuspendLayout();
        this._split.Panel2.SuspendLayout();
        this._split.SuspendLayout();
        this._topCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._gridMaster)).BeginInit();
        this._bottomCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._gridDetail)).BeginInit();
        this.SuspendLayout();


        this._toolbar.BackColor = System.Drawing.Color.White;
        this._toolbar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._toolbar.Controls.Add(this._flow);
        this._toolbar.Dock = System.Windows.Forms.DockStyle.Top;
        this._toolbar.Name = "_toolbar";
        this._toolbar.Padding = new System.Windows.Forms.Padding(12);
        this._toolbar.Size = new System.Drawing.Size(1000, 64);

        this._flow.Controls.Add(this._txtSearch);
        this._flow.Controls.Add(this._btnAdd);
        this._flow.Controls.Add(this._btnExport);
        this._flow.Dock = System.Windows.Forms.DockStyle.Fill;
        this._flow.Name = "_flow";
        this._flow.WrapContents = false;

        this._txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtSearch.Name = "_txtSearch";
        this._txtSearch.PlaceholderText = "Tìm mã kiểm kê, ghi chú...";
        this._txtSearch.Size = new System.Drawing.Size(260, 29);
        this._txtSearch.TextChanged += new System.EventHandler(this._txtSearch_TextChanged);

        this._btnAdd.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnAdd.FlatAppearance.BorderSize = 0;
        this._btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnAdd.ForeColor = System.Drawing.Color.White;
        this._btnAdd.Name = "_btnAdd";
        this._btnAdd.Size = new System.Drawing.Size(155, 34);
        this._btnAdd.Text = "+ Lập phiếu kiểm kê";
        this._btnAdd.UseVisualStyleBackColor = false;
        this._btnAdd.Click += new System.EventHandler(this._btnAdd_Click);

        this._btnExport.BackColor = System.Drawing.Color.White;
        this._btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnExport.FlatAppearance.BorderSize = 1;
        this._btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnExport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnExport.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnExport.Name = "_btnExport";
        this._btnExport.Size = new System.Drawing.Size(105, 34);
        this._btnExport.Text = "Xuất Excel";
        this._btnExport.UseVisualStyleBackColor = false;
        this._btnExport.Click += new System.EventHandler(this._btnExport_Click);

        this._spacer.Dock = System.Windows.Forms.DockStyle.Top;
        this._spacer.Height = 10;
        this._spacer.Name = "_spacer";

        this._gridMaster.AllowUserToAddRows = false;
        this._gridMaster.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this._gridMaster.BackgroundColor = System.Drawing.Color.White;
        this._gridMaster.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this._gridMaster.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._gridMaster.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._gridMaster.Dock = System.Windows.Forms.DockStyle.Fill;
        this._gridMaster.EnableHeadersVisualStyles = false;
        this._gridMaster.Name = "_gridMaster";
        this._gridMaster.ReadOnly = true;
        this._gridMaster.RowHeadersVisible = false;
        this._gridMaster.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this._gridMaster.SelectionChanged += new System.EventHandler(this._gridMaster_SelectionChanged);

        this._topCard.BackColor = System.Drawing.Color.White;
        this._topCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._topCard.Controls.Add(this._gridMaster);
        this._topCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this._topCard.Name = "_topCard";
        this._topCard.Padding = new System.Windows.Forms.Padding(1);

        this._lblDet.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblDet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblDet.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblDet.Height = 26;
        this._lblDet.Name = "_lblDet";
        this._lblDet.Text = "Chi tiết chênh lệch kiểm kê";

        this._gridDetail.AllowUserToAddRows = false;
        this._gridDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this._gridDetail.BackgroundColor = System.Drawing.Color.White;
        this._gridDetail.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this._gridDetail.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._gridDetail.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._gridDetail.Dock = System.Windows.Forms.DockStyle.Fill;
        this._gridDetail.EnableHeadersVisualStyles = false;
        this._gridDetail.Name = "_gridDetail";
        this._gridDetail.ReadOnly = true;
        this._gridDetail.RowHeadersVisible = false;
        this._gridDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        this._bottomCard.BackColor = System.Drawing.Color.White;
        this._bottomCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._bottomCard.Controls.Add(this._gridDetail);
        this._bottomCard.Controls.Add(this._lblDet);
        this._bottomCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this._bottomCard.Name = "_bottomCard";
        this._bottomCard.Padding = new System.Windows.Forms.Padding(10);

        this._split.Dock = System.Windows.Forms.DockStyle.Fill;
        this._split.Name = "_split";
        this._split.Orientation = System.Windows.Forms.Orientation.Horizontal;
        this._split.Panel1.Controls.Add(this._topCard);
        this._split.Panel2.Controls.Add(this._bottomCard);
        this._split.Size = new System.Drawing.Size(1000, 526);
        this._split.SplitterDistance = 260;

        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.Controls.Add(this._split);
        this.Controls.Add(this._spacer);
        this.Controls.Add(this._toolbar);
        this.Name = "WarehouseAuditsView";
        this.Size = new System.Drawing.Size(1000, 600);

        this._toolbar.ResumeLayout(false);
        this._flow.ResumeLayout(false);
        this._flow.PerformLayout();
        this._topCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._gridMaster)).EndInit();
        this._bottomCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._gridDetail)).EndInit();
        this._split.Panel1.ResumeLayout(false);
        this._split.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._split)).EndInit();
        this._split.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}

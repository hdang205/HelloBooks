#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class AuditLogsView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.TextBox _txtSearch = null!;
    private System.Windows.Forms.Button _btnRefresh = null!;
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
        this._toolbar = new System.Windows.Forms.Panel();
        this._flow = new System.Windows.Forms.FlowLayoutPanel();
        this._txtSearch = new System.Windows.Forms.TextBox();
        this._btnRefresh = new System.Windows.Forms.Button();
        this._btnExport = new System.Windows.Forms.Button();
        this._spacer = new System.Windows.Forms.Panel();
        this._card = new System.Windows.Forms.Panel();
        this._grid = new System.Windows.Forms.DataGridView();
        this._toolbar.SuspendLayout();
        this._flow.SuspendLayout();
        this._card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
        this.SuspendLayout();

        this._toolbar.BackColor = System.Drawing.Color.White;
        this._toolbar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._toolbar.Controls.Add(this._flow);
        this._toolbar.Dock = System.Windows.Forms.DockStyle.Top;
        this._toolbar.Name = "_toolbar";
        this._toolbar.Padding = new System.Windows.Forms.Padding(10);
        this._toolbar.Size = new System.Drawing.Size(1000, 60);

        this._flow.Controls.Add(this._txtSearch);
        this._flow.Controls.Add(this._btnRefresh);
        this._flow.Controls.Add(this._btnExport);
        this._flow.Dock = System.Windows.Forms.DockStyle.Fill;
        this._flow.Name = "_flow";
        this._flow.WrapContents = false;

        this._txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtSearch.Name = "_txtSearch";
        this._txtSearch.PlaceholderText = "Tìm theo user, module, chứng từ...";
        this._txtSearch.Size = new System.Drawing.Size(280, 29);
        this._txtSearch.TextChanged += new System.EventHandler(this._txtSearch_TextChanged);

        this._btnRefresh.BackColor = System.Drawing.Color.White;
        this._btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 220, 230);
        this._btnRefresh.FlatAppearance.BorderSize = 1;
        this._btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnRefresh.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._btnRefresh.Name = "_btnRefresh";
        this._btnRefresh.Size = new System.Drawing.Size(95, 34);
        this._btnRefresh.Text = "Làm mới";
        this._btnRefresh.UseVisualStyleBackColor = false;
        this._btnRefresh.Click += new System.EventHandler(this._btnRefresh_Click);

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

        this._grid.AllowUserToAddRows = false;
        this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this._grid.BackgroundColor = System.Drawing.Color.White;
        this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this._grid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(252, 235, 242);
        this._grid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
        this._grid.EnableHeadersVisualStyles = false;
        this._grid.Name = "_grid";
        this._grid.ReadOnly = true;
        this._grid.RowHeadersVisible = false;
        this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        this._card.BackColor = System.Drawing.Color.White;
        this._card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this._card.Controls.Add(this._grid);
        this._card.Dock = System.Windows.Forms.DockStyle.Fill;
        this._card.Name = "_card";
        this._card.Padding = new System.Windows.Forms.Padding(1);

        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.Controls.Add(this._card);
        this.Controls.Add(this._spacer);
        this.Controls.Add(this._toolbar);
        this.Name = "AuditLogsView";
        this.Size = new System.Drawing.Size(1000, 600);

        this._toolbar.ResumeLayout(false);
        this._flow.ResumeLayout(false);
        this._flow.PerformLayout();
        this._card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
        this.ResumeLayout(false);
    }
}

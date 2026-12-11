#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class WarehouseLowStockView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.Button _btnImport = null!;
    private System.Windows.Forms.Button _btnRefresh = null!;
    private System.Windows.Forms.Panel _spacer = null!;
    private System.Windows.Forms.Panel _card = null!;
    private System.Windows.Forms.Label _lblTitle = null!;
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
        this._btnImport = new System.Windows.Forms.Button();
        this._btnRefresh = new System.Windows.Forms.Button();
        this._spacer = new System.Windows.Forms.Panel();
        this._card = new System.Windows.Forms.Panel();
        this._lblTitle = new System.Windows.Forms.Label();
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
        this._toolbar.Size = new System.Drawing.Size(1000, 62);

        this._flow.Controls.Add(this._btnImport);
        this._flow.Controls.Add(this._btnRefresh);
        this._flow.Dock = System.Windows.Forms.DockStyle.Fill;
        this._flow.Name = "_flow";
        this._flow.WrapContents = false;

        this._btnImport.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnImport.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnImport.FlatAppearance.BorderSize = 0;
        this._btnImport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnImport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnImport.ForeColor = System.Drawing.Color.White;
        this._btnImport.Name = "_btnImport";
        this._btnImport.Size = new System.Drawing.Size(185, 34);
        this._btnImport.Text = "+ Lập phiếu nhập bổ sung";
        this._btnImport.UseVisualStyleBackColor = false;
        this._btnImport.Click += new System.EventHandler(this._btnImport_Click);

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

        this._spacer.Dock = System.Windows.Forms.DockStyle.Top;
        this._spacer.Height = 10;
        this._spacer.Name = "_spacer";

        this._lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this._lblTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblTitle.ForeColor = System.Drawing.Color.FromArgb(224, 135, 150);
        this._lblTitle.Height = 26;
        this._lblTitle.Name = "_lblTitle";
        this._lblTitle.Text = "Danh sách sách sắp hết hàng hoặc đã hết hàng (Tồn kho <= 5)";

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
        this._card.Controls.Add(this._lblTitle);
        this._card.Dock = System.Windows.Forms.DockStyle.Fill;
        this._card.Name = "_card";
        this._card.Padding = new System.Windows.Forms.Padding(10);

        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.Controls.Add(this._card);
        this.Controls.Add(this._spacer);
        this.Controls.Add(this._toolbar);
        this.Name = "WarehouseLowStockView";
        this.Size = new System.Drawing.Size(1000, 600);

        this._toolbar.ResumeLayout(false);
        this._flow.ResumeLayout(false);
        this._card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
        this.ResumeLayout(false);
    }
}

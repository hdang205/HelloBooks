#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class StockAuditCreateForm
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _topCard = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.TextBox _txtNotes = null!;
    private System.Windows.Forms.CheckBox _chkApply = null!;
    private System.Windows.Forms.Panel _spacer = null!;
    private System.Windows.Forms.Panel _card = null!;
    private System.Windows.Forms.DataGridView _grid = null!;
    private System.Windows.Forms.Panel _bottomCard = null!;
    private System.Windows.Forms.Button _btnSave = null!;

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
        System.Windows.Forms.DataGridViewCellStyle altStyle = new System.Windows.Forms.DataGridViewCellStyle();

        this._topCard = new System.Windows.Forms.Panel();
        this._flow = new System.Windows.Forms.FlowLayoutPanel();
        this._txtNotes = new System.Windows.Forms.TextBox();
        this._chkApply = new System.Windows.Forms.CheckBox();
        this._spacer = new System.Windows.Forms.Panel();
        this._card = new System.Windows.Forms.Panel();
        this._grid = new System.Windows.Forms.DataGridView();
        this._bottomCard = new System.Windows.Forms.Panel();
        this._btnSave = new System.Windows.Forms.Button();

        this._topCard.SuspendLayout();
        this._flow.SuspendLayout();
        this._card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
        this._bottomCard.SuspendLayout();
        this.SuspendLayout();

        //
        // _topCard
        //
        this._topCard.BackColor = System.Drawing.Color.White;
        this._topCard.Controls.Add(this._flow);
        this._topCard.Dock = System.Windows.Forms.DockStyle.Top;
        this._topCard.Name = "_topCard";
        this._topCard.Padding = new System.Windows.Forms.Padding(12);
        this._topCard.Size = new System.Drawing.Size(904, 64);
        this._topCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);

        this._flow.Controls.Add(this._txtNotes);
        this._flow.Controls.Add(this._chkApply);
        this._flow.Dock = System.Windows.Forms.DockStyle.Fill;
        this._flow.Name = "_flow";
        this._flow.WrapContents = false;

        this._txtNotes.Name = "_txtNotes";
        this._txtNotes.PlaceholderText = "Ghi chú đợt kiểm kê...";
        this._txtNotes.Size = new System.Drawing.Size(320, 23);

        this._chkApply.AutoSize = true;
        this._chkApply.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._chkApply.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._chkApply.Name = "_chkApply";
        this._chkApply.Text = "Cập nhật tồn kho hệ thống theo số lượng thực tế kiểm kê";

        this._spacer.Dock = System.Windows.Forms.DockStyle.Top;
        this._spacer.Name = "_spacer";
        this._spacer.Size = new System.Drawing.Size(904, 10);

        this._card.BackColor = System.Drawing.Color.White;
        this._card.Controls.Add(this._grid);
        this._card.Dock = System.Windows.Forms.DockStyle.Fill;
        this._card.Name = "_card";
        this._card.Padding = new System.Windows.Forms.Padding(1);
        this._card.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);

        this._grid.AllowUserToAddRows = false;
        this._grid.AllowUserToDeleteRows = false;
        this._grid.AllowUserToResizeRows = false;
        altStyle.BackColor = System.Drawing.Color.FromArgb(255, 250, 252);
        this._grid.AlternatingRowsDefaultCellStyle = altStyle;
        this._grid.AutoGenerateColumns = false;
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
        this._grid.MultiSelect = false;
        this._grid.Name = "_grid";
        this._grid.ReadOnly = false;
        this._grid.RowHeadersVisible = false;
        this._grid.RowTemplate.Height = 38;
        this._grid.ScrollBars = System.Windows.Forms.ScrollBars.Both;
        this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        this._bottomCard.BackColor = System.Drawing.Color.White;
        this._bottomCard.Controls.Add(this._btnSave);
        this._bottomCard.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._bottomCard.Name = "_bottomCard";
        this._bottomCard.Padding = new System.Windows.Forms.Padding(10);
        this._bottomCard.Size = new System.Drawing.Size(904, 58);
        this._bottomCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);

        this._btnSave.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnSave.Dock = System.Windows.Forms.DockStyle.Right;
        this._btnSave.FlatAppearance.BorderSize = 0;
        this._btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(229, 171, 192);
        this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnSave.ForeColor = System.Drawing.Color.White;
        this._btnSave.Name = "_btnSave";
        this._btnSave.Size = new System.Drawing.Size(170, 38);
        this._btnSave.Text = "Lưu kết quả kiểm kê";
        this._btnSave.UseMnemonic = false;
        this._btnSave.UseVisualStyleBackColor = false;
        this._btnSave.Click += new System.EventHandler(this.BtnSave_Click);

        //
        // StockAuditCreateForm
        //
        this.BackColor = System.Drawing.Color.FromArgb(255, 247, 250);
        this.ClientSize = new System.Drawing.Size(904, 581);
        this.Controls.Add(this._card);
        this.Controls.Add(this._spacer);
        this.Controls.Add(this._topCard);
        this.Controls.Add(this._bottomCard);
        this.Name = "StockAuditCreateForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Lập phiếu kiểm kê kho";
        this.Load += new System.EventHandler(this.StockAuditCreateForm_Load);

        this._topCard.ResumeLayout(false);
        this._flow.ResumeLayout(false);
        this._flow.PerformLayout();
        this._card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
        this._bottomCard.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}

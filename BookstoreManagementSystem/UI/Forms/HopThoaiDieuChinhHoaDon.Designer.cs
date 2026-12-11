#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class OrderAdjustmentDialog
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _panel = null!;
    private System.Windows.Forms.Label _lblOrderInfo = null!;
    private System.Windows.Forms.Label _lblType = null!;
    private System.Windows.Forms.ComboBox _cboType = null!;
    private System.Windows.Forms.Label _lblMethod = null!;
    private System.Windows.Forms.ComboBox _cboMethod = null!;
    private System.Windows.Forms.Label _lblAmount = null!;
    private System.Windows.Forms.NumericUpDown _numAmount = null!;
    private System.Windows.Forms.Label _lblReason = null!;
    private System.Windows.Forms.TextBox _txtReason = null!;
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
        this._panel = new System.Windows.Forms.Panel();
        this._lblOrderInfo = new System.Windows.Forms.Label();
        this._lblType = new System.Windows.Forms.Label();
        this._cboType = new System.Windows.Forms.ComboBox();
        this._lblMethod = new System.Windows.Forms.Label();
        this._cboMethod = new System.Windows.Forms.ComboBox();
        this._lblAmount = new System.Windows.Forms.Label();
        this._numAmount = new System.Windows.Forms.NumericUpDown();
        this._lblReason = new System.Windows.Forms.Label();
        this._txtReason = new System.Windows.Forms.TextBox();
        this._btnSave = new System.Windows.Forms.Button();

        this._panel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._numAmount)).BeginInit();
        this.SuspendLayout();

        //
        // _panel
        //
        this._panel.BackColor = System.Drawing.Color.White;
        this._panel.Controls.Add(this._lblOrderInfo);
        this._panel.Controls.Add(this._lblType);
        this._panel.Controls.Add(this._cboType);
        this._panel.Controls.Add(this._lblMethod);
        this._panel.Controls.Add(this._cboMethod);
        this._panel.Controls.Add(this._lblAmount);
        this._panel.Controls.Add(this._numAmount);
        this._panel.Controls.Add(this._lblReason);
        this._panel.Controls.Add(this._txtReason);
        this._panel.Controls.Add(this._btnSave);
        this._panel.Dock = System.Windows.Forms.DockStyle.Fill;
        this._panel.Location = new System.Drawing.Point(0, 0);
        this._panel.Name = "_panel";
        this._panel.Padding = new System.Windows.Forms.Padding(22);
        this._panel.Size = new System.Drawing.Size(434, 326);
        this._panel.TabIndex = 0;

        this._lblOrderInfo.AutoSize = true;
        this._lblOrderInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblOrderInfo.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblOrderInfo.Location = new System.Drawing.Point(22, 14);
        this._lblOrderInfo.Name = "_lblOrderInfo";
        this._lblOrderInfo.Text = "Hóa đơn gốc: -  |  Giá trị: 0 đ";

        this._lblType.AutoSize = true;
        this._lblType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblType.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblType.Location = new System.Drawing.Point(22, 46);
        this._lblType.Name = "_lblType";
        this._lblType.Text = "Loại nghiệp vụ";

        this._cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboType.FormattingEnabled = true;
        this._cboType.Items.AddRange(new object[] { "Hoàn tiền một phần", "Hoàn tiền toàn bộ", "Điều chỉnh phí / chiết khấu" });
        this._cboType.Location = new System.Drawing.Point(22, 68);
        this._cboType.Name = "_cboType";
        this._cboType.Size = new System.Drawing.Size(200, 26);
        this._cboType.TabIndex = 0;

        this._lblMethod.AutoSize = true;
        this._lblMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblMethod.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblMethod.Location = new System.Drawing.Point(238, 46);
        this._lblMethod.Name = "_lblMethod";
        this._lblMethod.Text = "Hoàn bằng";

        this._cboMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboMethod.FormattingEnabled = true;
        this._cboMethod.Items.AddRange(new object[] { "CASH", "BANK_TRANSFER_QR" });
        this._cboMethod.Location = new System.Drawing.Point(238, 68);
        this._cboMethod.Name = "_cboMethod";
        this._cboMethod.Size = new System.Drawing.Size(175, 26);
        this._cboMethod.TabIndex = 1;

        this._lblAmount.AutoSize = true;
        this._lblAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblAmount.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblAmount.Location = new System.Drawing.Point(22, 104);
        this._lblAmount.Name = "_lblAmount";
        this._lblAmount.Text = "Số tiền điều chỉnh / hoàn (VNĐ) *";

        this._numAmount.Location = new System.Drawing.Point(22, 126);
        this._numAmount.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
        this._numAmount.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
        this._numAmount.Name = "_numAmount";
        this._numAmount.Size = new System.Drawing.Size(391, 26);
        this._numAmount.TabIndex = 2;
        this._numAmount.ThousandsSeparator = true;
        this._numAmount.Value = new decimal(new int[] { 1000, 0, 0, 0 });

        this._lblReason.AutoSize = true;
        this._lblReason.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblReason.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblReason.Location = new System.Drawing.Point(22, 162);
        this._lblReason.Name = "_lblReason";
        this._lblReason.Text = "Lý do điều chỉnh (bắt buộc để lưu Audit Log) *";

        this._txtReason.Location = new System.Drawing.Point(22, 184);
        this._txtReason.Multiline = true;
        this._txtReason.Name = "_txtReason";
        this._txtReason.Size = new System.Drawing.Size(391, 68);
        this._txtReason.TabIndex = 3;

        this._btnSave.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnSave.FlatAppearance.BorderSize = 0;
        this._btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(229, 171, 192);
        this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnSave.ForeColor = System.Drawing.Color.White;
        this._btnSave.Location = new System.Drawing.Point(228, 268);
        this._btnSave.Name = "_btnSave";
        this._btnSave.Size = new System.Drawing.Size(185, 36);
        this._btnSave.TabIndex = 4;
        this._btnSave.Text = "Xác nhận hoàn/điều chỉnh";
        this._btnSave.UseMnemonic = false;
        this._btnSave.UseVisualStyleBackColor = false;
        this._btnSave.Click += new System.EventHandler(this.BtnSave_Click);

        //
        // OrderAdjustmentDialog
        //
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(434, 326);
        this.Controls.Add(this._panel);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "OrderAdjustmentDialog";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Điều chỉnh / Hoàn tiền hóa đơn";
        this.Load += new System.EventHandler(this.OrderAdjustmentDialog_Load);

        this._panel.ResumeLayout(false);
        this._panel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this._numAmount)).EndInit();
        this.ResumeLayout(false);
    }
}

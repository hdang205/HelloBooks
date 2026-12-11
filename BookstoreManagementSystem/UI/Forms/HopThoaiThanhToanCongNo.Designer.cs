#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class DebtPaymentDialog
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _panel = null!;
    private System.Windows.Forms.Label _lblPartner = null!;
    private System.Windows.Forms.Label _lblRemaining = null!;
    private System.Windows.Forms.Label _lblAmount = null!;
    private System.Windows.Forms.NumericUpDown _numAmount = null!;
    private System.Windows.Forms.Label _lblMethod = null!;
    private System.Windows.Forms.ComboBox _cboMethod = null!;
    private System.Windows.Forms.Label _lblNotes = null!;
    private System.Windows.Forms.TextBox _txtNotes = null!;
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
        this._lblPartner = new System.Windows.Forms.Label();
        this._lblRemaining = new System.Windows.Forms.Label();
        this._lblAmount = new System.Windows.Forms.Label();
        this._numAmount = new System.Windows.Forms.NumericUpDown();
        this._lblMethod = new System.Windows.Forms.Label();
        this._cboMethod = new System.Windows.Forms.ComboBox();
        this._lblNotes = new System.Windows.Forms.Label();
        this._txtNotes = new System.Windows.Forms.TextBox();
        this._btnSave = new System.Windows.Forms.Button();

        this._panel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._numAmount)).BeginInit();
        this.SuspendLayout();

        //
        // _panel
        //
        this._panel.BackColor = System.Drawing.Color.White;
        this._panel.Controls.Add(this._lblPartner);
        this._panel.Controls.Add(this._lblRemaining);
        this._panel.Controls.Add(this._lblAmount);
        this._panel.Controls.Add(this._numAmount);
        this._panel.Controls.Add(this._lblMethod);
        this._panel.Controls.Add(this._cboMethod);
        this._panel.Controls.Add(this._lblNotes);
        this._panel.Controls.Add(this._txtNotes);
        this._panel.Controls.Add(this._btnSave);
        this._panel.Dock = System.Windows.Forms.DockStyle.Fill;
        this._panel.Location = new System.Drawing.Point(0, 0);
        this._panel.Name = "_panel";
        this._panel.Padding = new System.Windows.Forms.Padding(22);
        this._panel.Size = new System.Drawing.Size(424, 301);
        this._panel.TabIndex = 0;

        this._lblPartner.AutoSize = true;
        this._lblPartner.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblPartner.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblPartner.Location = new System.Drawing.Point(22, 14);
        this._lblPartner.Name = "_lblPartner";
        this._lblPartner.Text = "Đối tác: -";

        this._lblRemaining.AutoSize = true;
        this._lblRemaining.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this._lblRemaining.ForeColor = System.Drawing.Color.FromArgb(224, 135, 150);
        this._lblRemaining.Location = new System.Drawing.Point(22, 38);
        this._lblRemaining.Name = "_lblRemaining";
        this._lblRemaining.Text = "Còn phải trả: 0 đ";

        this._lblAmount.AutoSize = true;
        this._lblAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblAmount.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblAmount.Location = new System.Drawing.Point(22, 74);
        this._lblAmount.Name = "_lblAmount";
        this._lblAmount.Text = "Số tiền thanh toán lần này *";

        this._numAmount.Location = new System.Drawing.Point(22, 96);
        this._numAmount.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
        this._numAmount.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
        this._numAmount.Name = "_numAmount";
        this._numAmount.Size = new System.Drawing.Size(200, 26);
        this._numAmount.TabIndex = 0;
        this._numAmount.ThousandsSeparator = true;
        this._numAmount.Value = new decimal(new int[] { 1000, 0, 0, 0 });

        this._lblMethod.AutoSize = true;
        this._lblMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblMethod.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblMethod.Location = new System.Drawing.Point(236, 74);
        this._lblMethod.Name = "_lblMethod";
        this._lblMethod.Text = "Phương thức *";

        this._cboMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboMethod.FormattingEnabled = true;
        this._cboMethod.Items.AddRange(new object[] { "CASH", "BANK_TRANSFER_QR", "BANK_TRANSFER" });
        this._cboMethod.Location = new System.Drawing.Point(236, 96);
        this._cboMethod.Name = "_cboMethod";
        this._cboMethod.Size = new System.Drawing.Size(170, 26);
        this._cboMethod.TabIndex = 1;

        this._lblNotes.AutoSize = true;
        this._lblNotes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblNotes.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblNotes.Location = new System.Drawing.Point(22, 134);
        this._lblNotes.Name = "_lblNotes";
        this._lblNotes.Text = "Ghi chú";

        this._txtNotes.Location = new System.Drawing.Point(22, 156);
        this._txtNotes.Multiline = true;
        this._txtNotes.Name = "_txtNotes";
        this._txtNotes.Size = new System.Drawing.Size(384, 64);
        this._txtNotes.TabIndex = 2;

        this._btnSave.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnSave.FlatAppearance.BorderSize = 0;
        this._btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(229, 171, 192);
        this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnSave.ForeColor = System.Drawing.Color.White;
        this._btnSave.Location = new System.Drawing.Point(241, 240);
        this._btnSave.Name = "_btnSave";
        this._btnSave.Size = new System.Drawing.Size(165, 36);
        this._btnSave.TabIndex = 3;
        this._btnSave.Text = "Xác nhận thanh toán";
        this._btnSave.UseMnemonic = false;
        this._btnSave.UseVisualStyleBackColor = false;
        this._btnSave.Click += new System.EventHandler(this.BtnSave_Click);

        //
        // DebtPaymentDialog
        //
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(424, 301);
        this.Controls.Add(this._panel);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "DebtPaymentDialog";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Thanh toán công nợ";
        this.Load += new System.EventHandler(this.DebtPaymentDialog_Load);

        this._panel.ResumeLayout(false);
        this._panel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this._numAmount)).EndInit();
        this.ResumeLayout(false);
    }
}

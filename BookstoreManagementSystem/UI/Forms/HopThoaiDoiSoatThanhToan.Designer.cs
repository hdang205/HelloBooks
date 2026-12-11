#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class ReconciliationDialog
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _panel = null!;
    private System.Windows.Forms.Label _lblOrderInfo = null!;
    private System.Windows.Forms.Label _lblExpected = null!;
    private System.Windows.Forms.Label _lblActual = null!;
    private System.Windows.Forms.NumericUpDown _numActual = null!;
    private System.Windows.Forms.Label _lblBankRef = null!;
    private System.Windows.Forms.TextBox _txtBankRef = null!;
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
        this._lblOrderInfo = new System.Windows.Forms.Label();
        this._lblExpected = new System.Windows.Forms.Label();
        this._lblActual = new System.Windows.Forms.Label();
        this._numActual = new System.Windows.Forms.NumericUpDown();
        this._lblBankRef = new System.Windows.Forms.Label();
        this._txtBankRef = new System.Windows.Forms.TextBox();
        this._lblNotes = new System.Windows.Forms.Label();
        this._txtNotes = new System.Windows.Forms.TextBox();
        this._btnSave = new System.Windows.Forms.Button();

        this._panel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._numActual)).BeginInit();
        this.SuspendLayout();

        //
        // _panel
        //
        this._panel.BackColor = System.Drawing.Color.White;
        this._panel.Controls.Add(this._lblOrderInfo);
        this._panel.Controls.Add(this._lblExpected);
        this._panel.Controls.Add(this._lblActual);
        this._panel.Controls.Add(this._numActual);
        this._panel.Controls.Add(this._lblBankRef);
        this._panel.Controls.Add(this._txtBankRef);
        this._panel.Controls.Add(this._lblNotes);
        this._panel.Controls.Add(this._txtNotes);
        this._panel.Controls.Add(this._btnSave);
        this._panel.Dock = System.Windows.Forms.DockStyle.Fill;
        this._panel.Location = new System.Drawing.Point(0, 0);
        this._panel.Name = "_panel";
        this._panel.Padding = new System.Windows.Forms.Padding(22);
        this._panel.Size = new System.Drawing.Size(424, 316);
        this._panel.TabIndex = 0;

        this._lblOrderInfo.AutoSize = true;
        this._lblOrderInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblOrderInfo.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblOrderInfo.Location = new System.Drawing.Point(22, 14);
        this._lblOrderInfo.Name = "_lblOrderInfo";
        this._lblOrderInfo.Text = "Hóa đơn: -  |  Hình thức: Tiền mặt";

        this._lblExpected.AutoSize = true;
        this._lblExpected.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this._lblExpected.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblExpected.Location = new System.Drawing.Point(22, 38);
        this._lblExpected.Name = "_lblExpected";
        this._lblExpected.Text = "Số tiền theo hóa đơn: 0 đ";

        this._lblActual.AutoSize = true;
        this._lblActual.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblActual.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblActual.Location = new System.Drawing.Point(22, 74);
        this._lblActual.Name = "_lblActual";
        this._lblActual.Text = "Số tiền thực tế kiểm đếm / sao kê NH nhận (VNĐ) *";

        this._numActual.Location = new System.Drawing.Point(22, 96);
        this._numActual.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
        this._numActual.Name = "_numActual";
        this._numActual.Size = new System.Drawing.Size(384, 26);
        this._numActual.TabIndex = 0;
        this._numActual.ThousandsSeparator = true;

        this._lblBankRef.AutoSize = true;
        this._lblBankRef.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblBankRef.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblBankRef.Location = new System.Drawing.Point(22, 132);
        this._lblBankRef.Name = "_lblBankRef";
        this._lblBankRef.Text = "Mã giao dịch ngân hàng / Tham chiếu sao kê";

        this._txtBankRef.Location = new System.Drawing.Point(22, 154);
        this._txtBankRef.Name = "_txtBankRef";
        this._txtBankRef.Size = new System.Drawing.Size(384, 26);
        this._txtBankRef.TabIndex = 1;

        this._lblNotes.AutoSize = true;
        this._lblNotes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblNotes.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblNotes.Location = new System.Drawing.Point(22, 190);
        this._lblNotes.Name = "_lblNotes";
        this._lblNotes.Text = "Ghi chú đối soát / Chênh lệch (nếu có)";

        this._txtNotes.Location = new System.Drawing.Point(22, 212);
        this._txtNotes.Multiline = true;
        this._txtNotes.Name = "_txtNotes";
        this._txtNotes.Size = new System.Drawing.Size(384, 58);
        this._txtNotes.TabIndex = 2;

        this._btnSave.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnSave.FlatAppearance.BorderSize = 0;
        this._btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(229, 171, 192);
        this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnSave.ForeColor = System.Drawing.Color.White;
        this._btnSave.Location = new System.Drawing.Point(251, 282);
        this._btnSave.Name = "_btnSave";
        this._btnSave.Size = new System.Drawing.Size(155, 36);
        this._btnSave.TabIndex = 3;
        this._btnSave.Text = "Xác nhận đối soát";
        this._btnSave.UseMnemonic = false;
        this._btnSave.UseVisualStyleBackColor = false;
        this._btnSave.Click += new System.EventHandler(this.BtnSave_Click);

        //
        // ReconciliationDialog
        //
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(424, 336);
        this.Controls.Add(this._panel);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "ReconciliationDialog";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Đối soát thanh toán";
        this.Load += new System.EventHandler(this.ReconciliationDialog_Load);

        this._panel.ResumeLayout(false);
        this._panel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this._numActual)).EndInit();
        this.ResumeLayout(false);
    }
}

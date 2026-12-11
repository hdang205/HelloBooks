#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class CashPaymentEditForm
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _panel = null!;
    private System.Windows.Forms.Label _lblDate = null!;
    private System.Windows.Forms.DateTimePicker _dtpDate = null!;
    private System.Windows.Forms.Label _lblCat = null!;
    private System.Windows.Forms.ComboBox _cboCat = null!;
    private System.Windows.Forms.Label _lblReceiver = null!;
    private System.Windows.Forms.TextBox _txtReceiver = null!;
    private System.Windows.Forms.Label _lblAmount = null!;
    private System.Windows.Forms.NumericUpDown _numAmount = null!;
    private System.Windows.Forms.Label _lblMethod = null!;
    private System.Windows.Forms.ComboBox _cboMethod = null!;
    private System.Windows.Forms.Label _lblRefDoc = null!;
    private System.Windows.Forms.TextBox _txtRefDoc = null!;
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
        this._lblDate = new System.Windows.Forms.Label();
        this._dtpDate = new System.Windows.Forms.DateTimePicker();
        this._lblCat = new System.Windows.Forms.Label();
        this._cboCat = new System.Windows.Forms.ComboBox();
        this._lblReceiver = new System.Windows.Forms.Label();
        this._txtReceiver = new System.Windows.Forms.TextBox();
        this._lblAmount = new System.Windows.Forms.Label();
        this._numAmount = new System.Windows.Forms.NumericUpDown();
        this._lblMethod = new System.Windows.Forms.Label();
        this._cboMethod = new System.Windows.Forms.ComboBox();
        this._lblRefDoc = new System.Windows.Forms.Label();
        this._txtRefDoc = new System.Windows.Forms.TextBox();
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
        this._panel.Controls.Add(this._lblDate);
        this._panel.Controls.Add(this._dtpDate);
        this._panel.Controls.Add(this._lblCat);
        this._panel.Controls.Add(this._cboCat);
        this._panel.Controls.Add(this._lblReceiver);
        this._panel.Controls.Add(this._txtReceiver);
        this._panel.Controls.Add(this._lblAmount);
        this._panel.Controls.Add(this._numAmount);
        this._panel.Controls.Add(this._lblMethod);
        this._panel.Controls.Add(this._cboMethod);
        this._panel.Controls.Add(this._lblRefDoc);
        this._panel.Controls.Add(this._txtRefDoc);
        this._panel.Controls.Add(this._lblNotes);
        this._panel.Controls.Add(this._txtNotes);
        this._panel.Controls.Add(this._btnSave);
        this._panel.Dock = System.Windows.Forms.DockStyle.Fill;
        this._panel.Location = new System.Drawing.Point(0, 0);
        this._panel.Name = "_panel";
        this._panel.Padding = new System.Windows.Forms.Padding(22);
        this._panel.Size = new System.Drawing.Size(444, 401);
        this._panel.TabIndex = 0;

        this._lblDate.AutoSize = true;
        this._lblDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblDate.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblDate.Location = new System.Drawing.Point(22, 14);
        this._lblDate.Name = "_lblDate";
        this._lblDate.Text = "Ngày chi";

        this._dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpDate.Location = new System.Drawing.Point(22, 36);
        this._dtpDate.Name = "_dtpDate";
        this._dtpDate.Size = new System.Drawing.Size(170, 26);
        this._dtpDate.TabIndex = 0;

        this._lblCat.AutoSize = true;
        this._lblCat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblCat.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblCat.Location = new System.Drawing.Point(210, 14);
        this._lblCat.Name = "_lblCat";
        this._lblCat.Text = "Khoản mục chi *";

        this._cboCat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboCat.FormattingEnabled = true;
        this._cboCat.Location = new System.Drawing.Point(210, 36);
        this._cboCat.Name = "_cboCat";
        this._cboCat.Size = new System.Drawing.Size(210, 26);
        this._cboCat.TabIndex = 1;

        this._lblReceiver.AutoSize = true;
        this._lblReceiver.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblReceiver.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblReceiver.Location = new System.Drawing.Point(22, 72);
        this._lblReceiver.Name = "_lblReceiver";
        this._lblReceiver.Text = "Người / Đơn vị nhận tiền *";

        this._txtReceiver.Location = new System.Drawing.Point(22, 94);
        this._txtReceiver.Name = "_txtReceiver";
        this._txtReceiver.Size = new System.Drawing.Size(398, 26);
        this._txtReceiver.TabIndex = 2;

        this._lblAmount.AutoSize = true;
        this._lblAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblAmount.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblAmount.Location = new System.Drawing.Point(22, 130);
        this._lblAmount.Name = "_lblAmount";
        this._lblAmount.Text = "Số tiền chi (VNĐ) *";

        this._numAmount.Location = new System.Drawing.Point(22, 152);
        this._numAmount.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
        this._numAmount.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
        this._numAmount.Name = "_numAmount";
        this._numAmount.Size = new System.Drawing.Size(190, 26);
        this._numAmount.TabIndex = 3;
        this._numAmount.ThousandsSeparator = true;
        this._numAmount.Value = new decimal(new int[] { 100000, 0, 0, 0 });

        this._lblMethod.AutoSize = true;
        this._lblMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblMethod.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblMethod.Location = new System.Drawing.Point(230, 130);
        this._lblMethod.Name = "_lblMethod";
        this._lblMethod.Text = "Phương thức *";

        this._cboMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboMethod.FormattingEnabled = true;
        this._cboMethod.Items.AddRange(new object[] { "CASH", "BANK_TRANSFER_QR", "BANK_TRANSFER" });
        this._cboMethod.Location = new System.Drawing.Point(230, 152);
        this._cboMethod.Name = "_cboMethod";
        this._cboMethod.Size = new System.Drawing.Size(190, 26);
        this._cboMethod.TabIndex = 4;

        this._lblRefDoc.AutoSize = true;
        this._lblRefDoc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblRefDoc.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblRefDoc.Location = new System.Drawing.Point(22, 188);
        this._lblRefDoc.Name = "_lblRefDoc";
        this._lblRefDoc.Text = "Chứng từ gốc / Số hóa đơn";

        this._txtRefDoc.Location = new System.Drawing.Point(22, 210);
        this._txtRefDoc.Name = "_txtRefDoc";
        this._txtRefDoc.Size = new System.Drawing.Size(398, 26);
        this._txtRefDoc.TabIndex = 5;

        this._lblNotes.AutoSize = true;
        this._lblNotes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblNotes.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblNotes.Location = new System.Drawing.Point(22, 246);
        this._lblNotes.Name = "_lblNotes";
        this._lblNotes.Text = "Diễn giải / Ghi chú";

        this._txtNotes.Location = new System.Drawing.Point(22, 268);
        this._txtNotes.Multiline = true;
        this._txtNotes.Name = "_txtNotes";
        this._txtNotes.Size = new System.Drawing.Size(398, 58);
        this._txtNotes.TabIndex = 6;

        this._btnSave.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnSave.FlatAppearance.BorderSize = 0;
        this._btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(229, 171, 192);
        this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnSave.ForeColor = System.Drawing.Color.White;
        this._btnSave.Location = new System.Drawing.Point(285, 342);
        this._btnSave.Name = "_btnSave";
        this._btnSave.Size = new System.Drawing.Size(135, 36);
        this._btnSave.TabIndex = 7;
        this._btnSave.Text = "Lưu phiếu chi";
        this._btnSave.UseMnemonic = false;
        this._btnSave.UseVisualStyleBackColor = false;
        this._btnSave.Click += new System.EventHandler(this.BtnSave_Click);

        //
        // CashPaymentEditForm
        //
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(444, 401);
        this.Controls.Add(this._panel);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "CashPaymentEditForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Lập phiếu chi tiền";
        this.Load += new System.EventHandler(this.CashPaymentEditForm_Load);

        this._panel.ResumeLayout(false);
        this._panel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this._numAmount)).EndInit();
        this.ResumeLayout(false);
    }
}

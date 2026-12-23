#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class ReceivableDebtDialog
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _panel = null!;
    private System.Windows.Forms.Label _lblCustomer = null!;
    private System.Windows.Forms.ComboBox _cboCustomer = null!;
    private System.Windows.Forms.Label _lblAmount = null!;
    private System.Windows.Forms.NumericUpDown _numAmount = null!;
    private System.Windows.Forms.Label _lblDueDate = null!;
    private System.Windows.Forms.DateTimePicker _dtpDueDate = null!;
    private System.Windows.Forms.Label _lblReference = null!;
    private System.Windows.Forms.TextBox _txtReference = null!;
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
        this._lblCustomer = new System.Windows.Forms.Label();
        this._cboCustomer = new System.Windows.Forms.ComboBox();
        this._lblAmount = new System.Windows.Forms.Label();
        this._numAmount = new System.Windows.Forms.NumericUpDown();
        this._lblDueDate = new System.Windows.Forms.Label();
        this._dtpDueDate = new System.Windows.Forms.DateTimePicker();
        this._lblReference = new System.Windows.Forms.Label();
        this._txtReference = new System.Windows.Forms.TextBox();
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
        this._panel.Controls.Add(this._lblCustomer);
        this._panel.Controls.Add(this._cboCustomer);
        this._panel.Controls.Add(this._lblAmount);
        this._panel.Controls.Add(this._numAmount);
        this._panel.Controls.Add(this._lblDueDate);
        this._panel.Controls.Add(this._dtpDueDate);
        this._panel.Controls.Add(this._lblReference);
        this._panel.Controls.Add(this._txtReference);
        this._panel.Controls.Add(this._lblNotes);
        this._panel.Controls.Add(this._txtNotes);
        this._panel.Controls.Add(this._btnSave);
        this._panel.Dock = System.Windows.Forms.DockStyle.Fill;
        this._panel.Location = new System.Drawing.Point(0, 0);
        this._panel.Name = "_panel";
        this._panel.Padding = new System.Windows.Forms.Padding(22);
        this._panel.Size = new System.Drawing.Size(460, 420);
        this._panel.TabIndex = 0;

        this._lblCustomer.AutoSize = true;
        this._lblCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblCustomer.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblCustomer.Location = new System.Drawing.Point(22, 14);
        this._lblCustomer.Name = "_lblCustomer";
        this._lblCustomer.Text = "Khách hàng ghi nợ *";

        this._cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cboCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._cboCustomer.FormattingEnabled = true;
        this._cboCustomer.Location = new System.Drawing.Point(22, 36);
        this._cboCustomer.Name = "_cboCustomer";
        this._cboCustomer.Size = new System.Drawing.Size(416, 28);
        this._cboCustomer.TabIndex = 0;

        this._lblAmount.AutoSize = true;
        this._lblAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblAmount.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblAmount.Location = new System.Drawing.Point(22, 78);
        this._lblAmount.Name = "_lblAmount";
        this._lblAmount.Text = "Số tiền khách nợ *";

        this._numAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._numAmount.Location = new System.Drawing.Point(22, 100);
        this._numAmount.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
        this._numAmount.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
        this._numAmount.Name = "_numAmount";
        this._numAmount.Size = new System.Drawing.Size(200, 28);
        this._numAmount.TabIndex = 1;
        this._numAmount.ThousandsSeparator = true;
        this._numAmount.Value = new decimal(new int[] { 100000, 0, 0, 0 });

        this._lblDueDate.AutoSize = true;
        this._lblDueDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblDueDate.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblDueDate.Location = new System.Drawing.Point(238, 78);
        this._lblDueDate.Name = "_lblDueDate";
        this._lblDueDate.Text = "Hạn thanh toán *";

        this._dtpDueDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this._dtpDueDate.Location = new System.Drawing.Point(238, 100);
        this._dtpDueDate.Name = "_dtpDueDate";
        this._dtpDueDate.Size = new System.Drawing.Size(200, 28);
        this._dtpDueDate.TabIndex = 2;

        this._lblReference.AutoSize = true;
        this._lblReference.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblReference.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblReference.Location = new System.Drawing.Point(22, 142);
        this._lblReference.Name = "_lblReference";
        this._lblReference.Text = "Chứng từ / mã hóa đơn (không bắt buộc)";

        this._txtReference.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtReference.Location = new System.Drawing.Point(22, 164);
        this._txtReference.Name = "_txtReference";
        this._txtReference.PlaceholderText = "Ví dụ: HD-20261222-001";
        this._txtReference.Size = new System.Drawing.Size(416, 28);
        this._txtReference.TabIndex = 3;

        this._lblNotes.AutoSize = true;
        this._lblNotes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblNotes.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblNotes.Location = new System.Drawing.Point(22, 206);
        this._lblNotes.Name = "_lblNotes";
        this._lblNotes.Text = "Ghi chú";

        this._txtNotes.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._txtNotes.Location = new System.Drawing.Point(22, 228);
        this._txtNotes.Multiline = true;
        this._txtNotes.Name = "_txtNotes";
        this._txtNotes.PlaceholderText = "Ví dụ: Khách trường học đặt mua sách, thanh toán sau 30 ngày";
        this._txtNotes.Size = new System.Drawing.Size(416, 72);
        this._txtNotes.TabIndex = 4;

        this._btnSave.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnSave.FlatAppearance.BorderSize = 0;
        this._btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(229, 171, 192);
        this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnSave.ForeColor = System.Drawing.Color.White;
        this._btnSave.Location = new System.Drawing.Point(258, 352);
        this._btnSave.Name = "_btnSave";
        this._btnSave.Size = new System.Drawing.Size(180, 38);
        this._btnSave.TabIndex = 5;
        this._btnSave.Text = "Ghi công nợ phải thu";
        this._btnSave.UseMnemonic = false;
        this._btnSave.UseVisualStyleBackColor = false;
        this._btnSave.Click += new System.EventHandler(this.BtnSave_Click);

        //
        // ReceivableDebtDialog
        //
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(460, 420);
        this.Controls.Add(this._panel);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "ReceivableDebtDialog";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Ghi công nợ phải thu khách hàng";
        this.Load += new System.EventHandler(this.ReceivableDebtDialog_Load);

        this._panel.ResumeLayout(false);
        this._panel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this._numAmount)).EndInit();
        this.ResumeLayout(false);
    }
}

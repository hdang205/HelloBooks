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
        _panel = new Panel();
        _lblOrderInfo = new Label();
        _lblExpected = new Label();
        _lblActual = new Label();
        _numActual = new NumericUpDown();
        _lblBankRef = new Label();
        _txtBankRef = new TextBox();
        _lblNotes = new Label();
        _txtNotes = new TextBox();
        _btnSave = new Button();
        _panel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_numActual).BeginInit();
        SuspendLayout();
        // 
        // _panel
        // 
        _panel.BackColor = Color.White;
        _panel.Controls.Add(_lblOrderInfo);
        _panel.Controls.Add(_lblExpected);
        _panel.Controls.Add(_lblActual);
        _panel.Controls.Add(_numActual);
        _panel.Controls.Add(_lblBankRef);
        _panel.Controls.Add(_txtBankRef);
        _panel.Controls.Add(_lblNotes);
        _panel.Controls.Add(_txtNotes);
        _panel.Controls.Add(_btnSave);
        _panel.Dock = DockStyle.Fill;
        _panel.Location = new Point(0, 0);
        _panel.Name = "_panel";
        _panel.Padding = new Padding(22);
        _panel.Size = new Size(427, 336);
        _panel.TabIndex = 0;
        // 
        // _lblOrderInfo
        // 
        _lblOrderInfo.AutoSize = true;
        _lblOrderInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblOrderInfo.ForeColor = Color.FromArgb(73, 59, 70);
        _lblOrderInfo.Location = new Point(22, 14);
        _lblOrderInfo.Name = "_lblOrderInfo";
        _lblOrderInfo.Size = new Size(261, 21);
        _lblOrderInfo.TabIndex = 0;
        _lblOrderInfo.Text = "Hóa đơn: -  |  Hình thức: Tiền mặt";
        _lblOrderInfo.Click += _lblOrderInfo_Click;
        // 
        // _lblExpected
        // 
        _lblExpected.AutoSize = true;
        _lblExpected.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblExpected.ForeColor = Color.FromArgb(73, 59, 70);
        _lblExpected.Location = new Point(22, 38);
        _lblExpected.Name = "_lblExpected";
        _lblExpected.Size = new Size(226, 25);
        _lblExpected.TabIndex = 1;
        _lblExpected.Text = "Số tiền theo hóa đơn: 0 đ";
        // 
        // _lblActual
        // 
        _lblActual.AutoSize = true;
        _lblActual.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblActual.ForeColor = Color.FromArgb(73, 59, 70);
        _lblActual.Location = new Point(22, 74);
        _lblActual.Name = "_lblActual";
        _lblActual.Size = new Size(399, 21);
        _lblActual.TabIndex = 2;
        _lblActual.Text = "Số tiền thực tế kiểm đếm / sao kê NH nhận (VNĐ) *";
        // 
        // _numActual
        // 
        _numActual.Location = new Point(22, 96);
        _numActual.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
        _numActual.Name = "_numActual";
        _numActual.Size = new Size(384, 26);
        _numActual.TabIndex = 0;
        _numActual.ThousandsSeparator = true;
        // 
        // _lblBankRef
        // 
        _lblBankRef.AutoSize = true;
        _lblBankRef.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblBankRef.ForeColor = Color.FromArgb(73, 59, 70);
        _lblBankRef.Location = new Point(22, 132);
        _lblBankRef.Name = "_lblBankRef";
        _lblBankRef.Size = new Size(351, 21);
        _lblBankRef.TabIndex = 3;
        _lblBankRef.Text = "Mã giao dịch ngân hàng / Tham chiếu sao kê";
        // 
        // _txtBankRef
        // 
        _txtBankRef.Location = new Point(22, 154);
        _txtBankRef.Name = "_txtBankRef";
        _txtBankRef.Size = new Size(384, 26);
        _txtBankRef.TabIndex = 1;
        // 
        // _lblNotes
        // 
        _lblNotes.AutoSize = true;
        _lblNotes.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblNotes.ForeColor = Color.FromArgb(73, 59, 70);
        _lblNotes.Location = new Point(22, 190);
        _lblNotes.Name = "_lblNotes";
        _lblNotes.Size = new Size(300, 21);
        _lblNotes.TabIndex = 4;
        _lblNotes.Text = "Ghi chú đối soát / Chênh lệch (nếu có)";
        // 
        // _txtNotes
        // 
        _txtNotes.Location = new Point(22, 212);
        _txtNotes.Multiline = true;
        _txtNotes.Name = "_txtNotes";
        _txtNotes.Size = new Size(384, 58);
        _txtNotes.TabIndex = 2;
        // 
        // _btnSave
        // 
        _btnSave.BackColor = Color.FromArgb(239, 190, 208);
        _btnSave.Cursor = Cursors.Hand;
        _btnSave.FlatAppearance.BorderSize = 0;
        _btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 171, 192);
        _btnSave.FlatStyle = FlatStyle.Flat;
        _btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnSave.ForeColor = Color.White;
        _btnSave.Location = new Point(251, 282);
        _btnSave.Name = "_btnSave";
        _btnSave.Size = new Size(155, 36);
        _btnSave.TabIndex = 3;
        _btnSave.Text = "Xác nhận đối soát";
        _btnSave.UseMnemonic = false;
        _btnSave.UseVisualStyleBackColor = false;
        _btnSave.Click += BtnSave_Click;
        // 
        // ReconciliationDialog
        // 
        BackColor = Color.White;
        ClientSize = new Size(427, 336);
        Controls.Add(_panel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ReconciliationDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Đối soát thanh toán";
        Load += ReconciliationDialog_Load;
        _panel.ResumeLayout(false);
        _panel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_numActual).EndInit();
        ResumeLayout(false);
    }
}

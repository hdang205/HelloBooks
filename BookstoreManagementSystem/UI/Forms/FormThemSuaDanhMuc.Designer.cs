#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class CategoryEditForm
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _panel = null!;
    private System.Windows.Forms.Label _lblCode = null!;
    private System.Windows.Forms.TextBox _txtCode = null!;
    private System.Windows.Forms.Label _lblName = null!;
    private System.Windows.Forms.TextBox _txtName = null!;
    private System.Windows.Forms.Label _lblDesc = null!;
    private System.Windows.Forms.TextBox _txtDesc = null!;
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
        this._lblCode = new System.Windows.Forms.Label();
        this._txtCode = new System.Windows.Forms.TextBox();
        this._lblName = new System.Windows.Forms.Label();
        this._txtName = new System.Windows.Forms.TextBox();
        this._lblDesc = new System.Windows.Forms.Label();
        this._txtDesc = new System.Windows.Forms.TextBox();
        this._btnSave = new System.Windows.Forms.Button();

        this._panel.SuspendLayout();
        this.SuspendLayout();

        //
        // _panel
        //
        this._panel.BackColor = System.Drawing.Color.White;
        this._panel.Controls.Add(this._lblCode);
        this._panel.Controls.Add(this._txtCode);
        this._panel.Controls.Add(this._lblName);
        this._panel.Controls.Add(this._txtName);
        this._panel.Controls.Add(this._lblDesc);
        this._panel.Controls.Add(this._txtDesc);
        this._panel.Controls.Add(this._btnSave);
        this._panel.Dock = System.Windows.Forms.DockStyle.Fill;
        this._panel.Location = new System.Drawing.Point(0, 0);
        this._panel.Name = "_panel";
        this._panel.Padding = new System.Windows.Forms.Padding(22);
        this._panel.Size = new System.Drawing.Size(424, 291);
        this._panel.TabIndex = 0;

        //
        // _lblCode
        //
        this._lblCode.AutoSize = true;
        this._lblCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblCode.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblCode.Location = new System.Drawing.Point(22, 16);
        this._lblCode.Name = "_lblCode";
        this._lblCode.Size = new System.Drawing.Size(108, 17);
        this._lblCode.TabIndex = 0;
        this._lblCode.Text = "Mã danh mục *";

        //
        // _txtCode
        //
        this._txtCode.Location = new System.Drawing.Point(22, 38);
        this._txtCode.Name = "_txtCode";
        this._txtCode.Size = new System.Drawing.Size(380, 23);
        this._txtCode.TabIndex = 1;

        //
        // _lblName
        //
        this._lblName.AutoSize = true;
        this._lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblName.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblName.Location = new System.Drawing.Point(22, 74);
        this._lblName.Name = "_lblName";
        this._lblName.Size = new System.Drawing.Size(113, 17);
        this._lblName.TabIndex = 2;
        this._lblName.Text = "Tên danh mục *";

        //
        // _txtName
        //
        this._txtName.Location = new System.Drawing.Point(22, 96);
        this._txtName.Name = "_txtName";
        this._txtName.Size = new System.Drawing.Size(380, 23);
        this._txtName.TabIndex = 3;

        //
        // _lblDesc
        //
        this._lblDesc.AutoSize = true;
        this._lblDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._lblDesc.ForeColor = System.Drawing.Color.FromArgb(73, 59, 70);
        this._lblDesc.Location = new System.Drawing.Point(22, 132);
        this._lblDesc.Name = "_lblDesc";
        this._lblDesc.Size = new System.Drawing.Size(48, 17);
        this._lblDesc.TabIndex = 4;
        this._lblDesc.Text = "Mô tả";

        //
        // _txtDesc
        //
        this._txtDesc.Location = new System.Drawing.Point(22, 154);
        this._txtDesc.Multiline = true;
        this._txtDesc.Name = "_txtDesc";
        this._txtDesc.Size = new System.Drawing.Size(380, 68);
        this._txtDesc.TabIndex = 5;

        //
        // _btnSave
        //
        this._btnSave.BackColor = System.Drawing.Color.FromArgb(239, 190, 208);
        this._btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btnSave.FlatAppearance.BorderSize = 0;
        this._btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(229, 171, 192);
        this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this._btnSave.ForeColor = System.Drawing.Color.White;
        this._btnSave.Location = new System.Drawing.Point(302, 236);
        this._btnSave.Name = "_btnSave";
        this._btnSave.Size = new System.Drawing.Size(100, 36);
        this._btnSave.TabIndex = 6;
        this._btnSave.Text = "Lưu";
        this._btnSave.UseMnemonic = false;
        this._btnSave.UseVisualStyleBackColor = false;
        this._btnSave.Click += new System.EventHandler(this.BtnSave_Click);

        //
        // CategoryEditForm
        //
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(424, 291);
        this.Controls.Add(this._panel);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "CategoryEditForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Thêm danh mục sách";
        this.Load += new System.EventHandler(this.CategoryEditForm_Load);

        this._panel.ResumeLayout(false);
        this._panel.PerformLayout();
        this.ResumeLayout(false);
    }
}

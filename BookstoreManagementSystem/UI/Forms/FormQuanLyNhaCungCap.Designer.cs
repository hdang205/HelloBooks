#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class SupplierManageForm
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel _formCard = null!;
    private System.Windows.Forms.TableLayoutPanel _tbl = null!;
    private System.Windows.Forms.Label _lblCode = null!;
    private System.Windows.Forms.TextBox _txtCode = null!;
    private System.Windows.Forms.Label _lblName = null!;
    private System.Windows.Forms.TextBox _txtName = null!;
    private System.Windows.Forms.Label _lblPhone = null!;
    private System.Windows.Forms.TextBox _txtPhone = null!;
    private System.Windows.Forms.Label _lblTax = null!;
    private System.Windows.Forms.TextBox _txtTax = null!;
    private System.Windows.Forms.Label _lblAddress = null!;
    private System.Windows.Forms.TextBox _txtAddress = null!;
    private System.Windows.Forms.FlowLayoutPanel _btnFlow = null!;
    private System.Windows.Forms.Button _btnSave = null!;
    private System.Windows.Forms.Button _btnNew = null!;
    private System.Windows.Forms.Panel _spacer = null!;
    private System.Windows.Forms.Panel _gridCard = null!;
    private System.Windows.Forms.DataGridView _grid = null!;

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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        _formCard = new Panel();
        _tbl = new TableLayoutPanel();
        _lblCode = new Label();
        _txtCode = new TextBox();
        _lblName = new Label();
        _txtName = new TextBox();
        _lblPhone = new Label();
        _txtPhone = new TextBox();
        _lblTax = new Label();
        _txtTax = new TextBox();
        _lblAddress = new Label();
        _txtAddress = new TextBox();
        _btnFlow = new FlowLayoutPanel();
        _btnSave = new Button();
        _btnNew = new Button();
        _spacer = new Panel();
        _gridCard = new Panel();
        _grid = new DataGridView();
        _formCard.SuspendLayout();
        _tbl.SuspendLayout();
        _btnFlow.SuspendLayout();
        _gridCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
        SuspendLayout();
        // 
        // _formCard
        // 
        _formCard.BackColor = Color.White;
        _formCard.Controls.Add(_tbl);
        _formCard.Dock = DockStyle.Top;
        _formCard.Location = new Point(0, 0);
        _formCard.Name = "_formCard";
        _formCard.Padding = new Padding(14);
        _formCard.Size = new Size(844, 165);
        _formCard.TabIndex = 0;
        _formCard.Paint += CardPanel_Paint;
        // 
        // _tbl
        // 
        _tbl.ColumnCount = 4;
        _tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        _tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        _tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        _tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        _tbl.Controls.Add(_lblCode, 0, 0);
        _tbl.Controls.Add(_txtCode, 1, 0);
        _tbl.Controls.Add(_lblName, 2, 0);
        _tbl.Controls.Add(_txtName, 3, 0);
        _tbl.Controls.Add(_lblPhone, 0, 1);
        _tbl.Controls.Add(_txtPhone, 1, 1);
        _tbl.Controls.Add(_lblTax, 2, 1);
        _tbl.Controls.Add(_txtTax, 3, 1);
        _tbl.Controls.Add(_lblAddress, 0, 2);
        _tbl.Controls.Add(_txtAddress, 1, 2);
        _tbl.Controls.Add(_btnFlow, 3, 2);
        _tbl.Dock = DockStyle.Fill;
        _tbl.Location = new Point(14, 14);
        _tbl.Name = "_tbl";
        _tbl.RowCount = 3;
        _tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        _tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        _tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        _tbl.Size = new Size(816, 137);
        _tbl.TabIndex = 0;
        // 
        // _lblCode
        // 
        _lblCode.AutoSize = true;
        _lblCode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblCode.ForeColor = Color.FromArgb(73, 59, 70);
        _lblCode.Location = new Point(3, 0);
        _lblCode.Name = "_lblCode";
        _lblCode.Size = new Size(82, 20);
        _lblCode.TabIndex = 0;
        _lblCode.Text = "Mã NCC *";
        // 
        // _txtCode
        // 
        _txtCode.Dock = DockStyle.Fill;
        _txtCode.Location = new Point(166, 3);
        _txtCode.Name = "_txtCode";
        _txtCode.Size = new Size(238, 26);
        _txtCode.TabIndex = 0;
        // 
        // _lblName
        // 
        _lblName.AutoSize = true;
        _lblName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblName.ForeColor = Color.FromArgb(73, 59, 70);
        _lblName.Location = new Point(410, 0);
        _lblName.Name = "_lblName";
        _lblName.Size = new Size(154, 20);
        _lblName.TabIndex = 1;
        _lblName.Text = "Tên nhà cung cấp *";
        // 
        // _txtName
        // 
        _txtName.Dock = DockStyle.Fill;
        _txtName.Location = new Point(573, 3);
        _txtName.Name = "_txtName";
        _txtName.Size = new Size(240, 26);
        _txtName.TabIndex = 1;
        // 
        // _lblPhone
        // 
        _lblPhone.AutoSize = true;
        _lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblPhone.ForeColor = Color.FromArgb(73, 59, 70);
        _lblPhone.Location = new Point(3, 20);
        _lblPhone.Name = "_lblPhone";
        _lblPhone.Size = new Size(90, 20);
        _lblPhone.TabIndex = 2;
        _lblPhone.Text = "Điện thoại";
        // 
        // _txtPhone
        // 
        _txtPhone.Dock = DockStyle.Fill;
        _txtPhone.Location = new Point(166, 23);
        _txtPhone.Name = "_txtPhone";
        _txtPhone.Size = new Size(238, 26);
        _txtPhone.TabIndex = 2;
        // 
        // _lblTax
        // 
        _lblTax.AutoSize = true;
        _lblTax.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblTax.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTax.Location = new Point(410, 20);
        _lblTax.Name = "_lblTax";
        _lblTax.Size = new Size(94, 20);
        _lblTax.TabIndex = 3;
        _lblTax.Text = "Mã số thuế";
        // 
        // _txtTax
        // 
        _txtTax.Dock = DockStyle.Fill;
        _txtTax.Location = new Point(573, 23);
        _txtTax.Name = "_txtTax";
        _txtTax.Size = new Size(240, 26);
        _txtTax.TabIndex = 3;
        // 
        // _lblAddress
        // 
        _lblAddress.AutoSize = true;
        _lblAddress.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblAddress.ForeColor = Color.FromArgb(73, 59, 70);
        _lblAddress.Location = new Point(3, 40);
        _lblAddress.Name = "_lblAddress";
        _lblAddress.Size = new Size(63, 21);
        _lblAddress.TabIndex = 4;
        _lblAddress.Text = "Địa chỉ";
        // 
        // _txtAddress
        // 
        _txtAddress.Dock = DockStyle.Fill;
        _txtAddress.Location = new Point(166, 43);
        _txtAddress.Name = "_txtAddress";
        _txtAddress.Size = new Size(238, 26);
        _txtAddress.TabIndex = 4;
        // 
        // _btnFlow
        // 
        _btnFlow.Controls.Add(_btnSave);
        _btnFlow.Controls.Add(_btnNew);
        _btnFlow.Dock = DockStyle.Fill;
        _btnFlow.FlowDirection = FlowDirection.RightToLeft;
        _btnFlow.Location = new Point(573, 43);
        _btnFlow.Name = "_btnFlow";
        _btnFlow.Size = new Size(240, 91);
        _btnFlow.TabIndex = 5;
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
        _btnSave.Location = new Point(127, 3);
        _btnSave.Name = "_btnSave";
        _btnSave.Size = new Size(110, 36);
        _btnSave.TabIndex = 5;
        _btnSave.Text = "Lưu NCC";
        _btnSave.UseMnemonic = false;
        _btnSave.UseVisualStyleBackColor = false;
        _btnSave.Click += BtnSave_Click;
        // 
        // _btnNew
        // 
        _btnNew.BackColor = Color.White;
        _btnNew.Cursor = Cursors.Hand;
        _btnNew.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnNew.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnNew.FlatStyle = FlatStyle.Flat;
        _btnNew.Font = new Font("Segoe UI", 9.5F);
        _btnNew.ForeColor = Color.FromArgb(73, 59, 70);
        _btnNew.Location = new Point(21, 3);
        _btnNew.Name = "_btnNew";
        _btnNew.Size = new Size(100, 36);
        _btnNew.TabIndex = 6;
        _btnNew.Text = "Làm mới";
        _btnNew.UseMnemonic = false;
        _btnNew.UseVisualStyleBackColor = false;
        _btnNew.Click += BtnNew_Click;
        // 
        // _spacer
        // 
        _spacer.Dock = DockStyle.Top;
        _spacer.Location = new Point(0, 165);
        _spacer.Name = "_spacer";
        _spacer.Size = new Size(844, 10);
        _spacer.TabIndex = 1;
        // 
        // _gridCard
        // 
        _gridCard.BackColor = Color.White;
        _gridCard.Controls.Add(_grid);
        _gridCard.Dock = DockStyle.Fill;
        _gridCard.Location = new Point(0, 175);
        _gridCard.Name = "_gridCard";
        _gridCard.Padding = new Padding(1);
        _gridCard.Size = new Size(844, 346);
        _gridCard.TabIndex = 2;
        _gridCard.Paint += CardPanel_Paint;
        // 
        // _grid
        // 
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 250, 252);
        _grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.None;
        _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle2.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        _grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        _grid.ColumnHeadersHeight = 42;
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle3.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(252, 229, 239);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        _grid.DefaultCellStyle = dataGridViewCellStyle3;
        _grid.Dock = DockStyle.Fill;
        _grid.EnableHeadersVisualStyles = false;
        _grid.GridColor = Color.FromArgb(242, 220, 230);
        _grid.Location = new Point(1, 1);
        _grid.MultiSelect = false;
        _grid.Name = "_grid";
        _grid.ReadOnly = true;
        _grid.RowHeadersVisible = false;
        _grid.RowHeadersWidth = 49;
        _grid.RowTemplate.Height = 38;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Size = new Size(842, 344);
        _grid.TabIndex = 0;
        _grid.SelectionChanged += Grid_SelectionChanged;
        // 
        // SupplierManageForm
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        ClientSize = new Size(844, 521);
        Controls.Add(_gridCard);
        Controls.Add(_spacer);
        Controls.Add(_formCard);
        Name = "SupplierManageForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý Nhà cung cấp sách";
        Load += SupplierManageForm_Load;
        _formCard.ResumeLayout(false);
        _tbl.ResumeLayout(false);
        _tbl.PerformLayout();
        _btnFlow.ResumeLayout(false);
        _gridCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        ResumeLayout(false);
    }
}

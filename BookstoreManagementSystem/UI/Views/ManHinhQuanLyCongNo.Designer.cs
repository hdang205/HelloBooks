#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class DebtManagementView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.ComboBox _cboType = null!;
    private System.Windows.Forms.TextBox _txtSearch = null!;
    private System.Windows.Forms.CheckBox _chkOverdue = null!;
    private System.Windows.Forms.Button _btnCreateReceivable = null!;
    private System.Windows.Forms.Button _btnPay = null!;
    private System.Windows.Forms.Button _btnExport = null!;
    private System.Windows.Forms.Panel _spacer = null!;
    private System.Windows.Forms.SplitContainer _split = null!;
    private System.Windows.Forms.Panel _topCard = null!;
    private System.Windows.Forms.DataGridView _gridDebts = null!;
    private System.Windows.Forms.Panel _bottomCard = null!;
    private System.Windows.Forms.Label _lblHist = null!;
    private System.Windows.Forms.DataGridView _gridHistory = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        _toolbar = new Panel();
        _flow = new FlowLayoutPanel();
        _cboType = new ComboBox();
        _txtSearch = new TextBox();
        _chkOverdue = new CheckBox();
        _btnCreateReceivable = new Button();
        _btnPay = new Button();
        _btnExport = new Button();
        _spacer = new Panel();
        _split = new SplitContainer();
        _topCard = new Panel();
        _gridDebts = new DataGridView();
        _bottomCard = new Panel();
        _gridHistory = new DataGridView();
        _lblHist = new Label();
        _toolbar.SuspendLayout();
        _flow.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_split).BeginInit();
        _split.Panel1.SuspendLayout();
        _split.Panel2.SuspendLayout();
        _split.SuspendLayout();
        _topCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_gridDebts).BeginInit();
        _bottomCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_gridHistory).BeginInit();
        SuspendLayout();
        // 
        // _toolbar
        // 
        _toolbar.BackColor = Color.White;
        _toolbar.BorderStyle = BorderStyle.FixedSingle;
        _toolbar.Controls.Add(_flow);
        _toolbar.Dock = DockStyle.Top;
        _toolbar.Location = new Point(0, 0);
        _toolbar.Name = "_toolbar";
        _toolbar.Padding = new Padding(10);
        _toolbar.Size = new Size(1050, 62);
        _toolbar.TabIndex = 2;
        // 
        // _flow
        // 
        _flow.Controls.Add(_cboType);
        _flow.Controls.Add(_txtSearch);
        _flow.Controls.Add(_chkOverdue);
        _flow.Controls.Add(_btnCreateReceivable);
        _flow.Controls.Add(_btnPay);
        _flow.Controls.Add(_btnExport);
        _flow.Dock = DockStyle.Fill;
        _flow.Location = new Point(10, 10);
        _flow.Name = "_flow";
        _flow.Size = new Size(1028, 40);
        _flow.TabIndex = 0;
        _flow.WrapContents = false;
        // 
        // _cboType
        // 
        _cboType.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboType.Font = new Font("Segoe UI", 9.5F);
        _cboType.FormattingEnabled = true;
        _cboType.Items.AddRange(new object[] { "Tất cả", "PAYABLE", "RECEIVABLE" });
        _cboType.Location = new Point(3, 3);
        _cboType.Name = "_cboType";
        _cboType.Size = new Size(165, 28);
        _cboType.TabIndex = 0;
        _cboType.SelectedIndexChanged += _cboType_SelectedIndexChanged;
        // 
        // _txtSearch
        // 
        _txtSearch.Font = new Font("Segoe UI", 9.5F);
        _txtSearch.Location = new Point(174, 3);
        _txtSearch.Name = "_txtSearch";
        _txtSearch.PlaceholderText = "Tìm mã nợ, NCC, khách hàng...";
        _txtSearch.Size = new Size(220, 28);
        _txtSearch.TabIndex = 1;
        _txtSearch.TextChanged += _txtSearch_TextChanged;
        // 
        // _chkOverdue
        // 
        _chkOverdue.AutoSize = true;
        _chkOverdue.Font = new Font("Segoe UI", 9.5F);
        _chkOverdue.ForeColor = Color.FromArgb(73, 59, 70);
        _chkOverdue.Location = new Point(400, 3);
        _chkOverdue.Name = "_chkOverdue";
        _chkOverdue.Padding = new Padding(6, 8, 6, 0);
        _chkOverdue.Size = new Size(157, 33);
        _chkOverdue.TabIndex = 2;
        _chkOverdue.Text = "Chỉ xem quá hạn";
        _chkOverdue.CheckedChanged += _chkOverdue_CheckedChanged;
        // 
        // _btnCreateReceivable
        // 
        _btnCreateReceivable.BackColor = Color.FromArgb(239, 190, 208);
        _btnCreateReceivable.Cursor = Cursors.Hand;
        _btnCreateReceivable.FlatAppearance.BorderSize = 0;
        _btnCreateReceivable.FlatStyle = FlatStyle.Flat;
        _btnCreateReceivable.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnCreateReceivable.ForeColor = Color.White;
        _btnCreateReceivable.Location = new Point(563, 3);
        _btnCreateReceivable.Name = "_btnCreateReceivable";
        _btnCreateReceivable.Size = new Size(190, 34);
        _btnCreateReceivable.TabIndex = 3;
        _btnCreateReceivable.Text = "+ Ghi công nợ phải thu";
        _btnCreateReceivable.UseVisualStyleBackColor = false;
        _btnCreateReceivable.Click += _btnCreateReceivable_Click;
        // 
        // _btnPay
        // 
        _btnPay.BackColor = Color.FromArgb(239, 190, 208);
        _btnPay.Cursor = Cursors.Hand;
        _btnPay.FlatAppearance.BorderSize = 0;
        _btnPay.FlatStyle = FlatStyle.Flat;
        _btnPay.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnPay.ForeColor = Color.White;
        _btnPay.Location = new Point(563, 3);
        _btnPay.Name = "_btnPay";
        _btnPay.Size = new Size(155, 34);
        _btnPay.TabIndex = 4;
        _btnPay.Text = "Ghi nhận thanh toán";
        _btnPay.UseVisualStyleBackColor = false;
        _btnPay.Click += _btnPay_Click;
        // 
        // _btnExport
        // 
        _btnExport.BackColor = Color.White;
        _btnExport.Cursor = Cursors.Hand;
        _btnExport.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnExport.FlatStyle = FlatStyle.Flat;
        _btnExport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnExport.ForeColor = Color.FromArgb(73, 59, 70);
        _btnExport.Location = new Point(724, 3);
        _btnExport.Name = "_btnExport";
        _btnExport.Size = new Size(100, 34);
        _btnExport.TabIndex = 5;
        _btnExport.Text = "Xuất Excel";
        _btnExport.UseVisualStyleBackColor = false;
        _btnExport.Click += _btnExport_Click;
        // 
        // _spacer
        // 
        _spacer.Dock = DockStyle.Top;
        _spacer.Location = new Point(0, 62);
        _spacer.Name = "_spacer";
        _spacer.Size = new Size(1050, 10);
        _spacer.TabIndex = 1;
        // 
        // _split
        // 
        _split.Dock = DockStyle.Fill;
        _split.Location = new Point(0, 72);
        _split.Name = "_split";
        _split.Orientation = Orientation.Horizontal;
        // 
        // _split.Panel1
        // 
        _split.Panel1.Controls.Add(_topCard);
        // 
        // _split.Panel2
        // 
        _split.Panel2.Controls.Add(_bottomCard);
        _split.Size = new Size(1050, 528);
        _split.SplitterDistance = 280;
        _split.TabIndex = 0;
        // 
        // _topCard
        // 
        _topCard.BackColor = Color.White;
        _topCard.BorderStyle = BorderStyle.FixedSingle;
        _topCard.Controls.Add(_gridDebts);
        _topCard.Dock = DockStyle.Fill;
        _topCard.Location = new Point(0, 0);
        _topCard.Name = "_topCard";
        _topCard.Padding = new Padding(1);
        _topCard.Size = new Size(1050, 280);
        _topCard.TabIndex = 0;
        // 
        // _gridDebts
        // 
        _gridDebts.AllowUserToAddRows = false;
        _gridDebts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _gridDebts.BackgroundColor = Color.White;
        _gridDebts.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.765218F);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        _gridDebts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        _gridDebts.ColumnHeadersHeight = 28;
        _gridDebts.Dock = DockStyle.Fill;
        _gridDebts.EnableHeadersVisualStyles = false;
        _gridDebts.Location = new Point(1, 1);
        _gridDebts.Name = "_gridDebts";
        _gridDebts.ReadOnly = true;
        _gridDebts.RowHeadersVisible = false;
        _gridDebts.RowHeadersWidth = 49;
        _gridDebts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _gridDebts.Size = new Size(1046, 276);
        _gridDebts.TabIndex = 0;
        _gridDebts.SelectionChanged += _gridDebts_SelectionChanged;
        // 
        // _bottomCard
        // 
        _bottomCard.BackColor = Color.White;
        _bottomCard.BorderStyle = BorderStyle.FixedSingle;
        _bottomCard.Controls.Add(_gridHistory);
        _bottomCard.Controls.Add(_lblHist);
        _bottomCard.Dock = DockStyle.Fill;
        _bottomCard.Location = new Point(0, 0);
        _bottomCard.Name = "_bottomCard";
        _bottomCard.Padding = new Padding(10);
        _bottomCard.Size = new Size(1050, 244);
        _bottomCard.TabIndex = 0;
        // 
        // _gridHistory
        // 
        _gridHistory.AllowUserToAddRows = false;
        _gridHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _gridHistory.BackgroundColor = Color.White;
        _gridHistory.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 8.765218F);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        _gridHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        _gridHistory.ColumnHeadersHeight = 28;
        _gridHistory.Dock = DockStyle.Fill;
        _gridHistory.EnableHeadersVisualStyles = false;
        _gridHistory.Location = new Point(10, 34);
        _gridHistory.Name = "_gridHistory";
        _gridHistory.ReadOnly = true;
        _gridHistory.RowHeadersVisible = false;
        _gridHistory.RowHeadersWidth = 49;
        _gridHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _gridHistory.Size = new Size(1028, 198);
        _gridHistory.TabIndex = 0;
        // 
        // _lblHist
        // 
        _lblHist.Dock = DockStyle.Top;
        _lblHist.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblHist.ForeColor = Color.FromArgb(73, 59, 70);
        _lblHist.Location = new Point(10, 10);
        _lblHist.Name = "_lblHist";
        _lblHist.Size = new Size(1028, 24);
        _lblHist.TabIndex = 1;
        _lblHist.Text = "Lịch sử thanh toán của khoản công nợ đang chọn";
        // 
        // DebtManagementView
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_split);
        Controls.Add(_spacer);
        Controls.Add(_toolbar);
        Name = "DebtManagementView";
        Size = new Size(1050, 600);
        _toolbar.ResumeLayout(false);
        _flow.ResumeLayout(false);
        _flow.PerformLayout();
        _split.Panel1.ResumeLayout(false);
        _split.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_split).EndInit();
        _split.ResumeLayout(false);
        _topCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_gridDebts).EndInit();
        _bottomCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_gridHistory).EndInit();
        ResumeLayout(false);
    }
}

#nullable enable
namespace BookstoreManagementSystem.UI.Views;

partial class ManagerTrackAccountingView
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Panel _toolbar = null!;
    private System.Windows.Forms.FlowLayoutPanel _flow = null!;
    private System.Windows.Forms.ComboBox _cboKind = null!;
    private System.Windows.Forms.DateTimePicker _dtpFrom = null!;
    private System.Windows.Forms.DateTimePicker _dtpTo = null!;
    private System.Windows.Forms.Button _btnFilter = null!;
    private System.Windows.Forms.Panel _spacer = null!;
    private System.Windows.Forms.Panel _card = null!;
    private System.Windows.Forms.Label _lblTitle = null!;
    private System.Windows.Forms.DataGridView _grid = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        _toolbar = new Panel();
        _flow = new FlowLayoutPanel();
        _cboKind = new ComboBox();
        _dtpFrom = new DateTimePicker();
        _dtpTo = new DateTimePicker();
        _btnFilter = new Button();
        _spacer = new Panel();
        _card = new Panel();
        _grid = new DataGridView();
        _lblTitle = new Label();
        _toolbar.SuspendLayout();
        _flow.SuspendLayout();
        _card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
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
        _toolbar.Size = new Size(1000, 60);
        _toolbar.TabIndex = 2;
        // 
        // _flow
        // 
        _flow.Controls.Add(_cboKind);
        _flow.Controls.Add(_dtpFrom);
        _flow.Controls.Add(_dtpTo);
        _flow.Controls.Add(_btnFilter);
        _flow.Dock = DockStyle.Fill;
        _flow.Location = new Point(10, 10);
        _flow.Name = "_flow";
        _flow.Size = new Size(978, 38);
        _flow.TabIndex = 0;
        _flow.WrapContents = false;
        // 
        // _cboKind
        // 
        _cboKind.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboKind.Font = new Font("Segoe UI", 9.5F);
        _cboKind.FormattingEnabled = true;
        _cboKind.Items.AddRange(new object[] { "Phiếu thu tiền", "Phiếu chi tiền", "Công nợ hiện hành" });
        _cboKind.Location = new Point(3, 3);
        _cboKind.Name = "_cboKind";
        _cboKind.Size = new Size(185, 28);
        _cboKind.TabIndex = 0;
        _cboKind.SelectedIndexChanged += _cboKind_SelectedIndexChanged;
        // 
        // _dtpFrom
        // 
        _dtpFrom.Font = new Font("Segoe UI", 9.5F);
        _dtpFrom.Format = DateTimePickerFormat.Short;
        _dtpFrom.Location = new Point(194, 3);
        _dtpFrom.Name = "_dtpFrom";
        _dtpFrom.Size = new Size(110, 28);
        _dtpFrom.TabIndex = 1;
        // 
        // _dtpTo
        // 
        _dtpTo.Font = new Font("Segoe UI", 9.5F);
        _dtpTo.Format = DateTimePickerFormat.Short;
        _dtpTo.Location = new Point(310, 3);
        _dtpTo.Name = "_dtpTo";
        _dtpTo.Size = new Size(110, 28);
        _dtpTo.TabIndex = 2;
        // 
        // _btnFilter
        // 
        _btnFilter.BackColor = Color.FromArgb(239, 190, 208);
        _btnFilter.Cursor = Cursors.Hand;
        _btnFilter.FlatAppearance.BorderSize = 0;
        _btnFilter.FlatStyle = FlatStyle.Flat;
        _btnFilter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnFilter.ForeColor = Color.White;
        _btnFilter.Location = new Point(426, 3);
        _btnFilter.Name = "_btnFilter";
        _btnFilter.Size = new Size(125, 34);
        _btnFilter.TabIndex = 3;
        _btnFilter.Text = "Xem sổ kế toán";
        _btnFilter.UseVisualStyleBackColor = false;
        _btnFilter.Click += _btnFilter_Click;
        // 
        // _spacer
        // 
        _spacer.Dock = DockStyle.Top;
        _spacer.Location = new Point(0, 60);
        _spacer.Name = "_spacer";
        _spacer.Size = new Size(1000, 10);
        _spacer.TabIndex = 1;
        // 
        // _card
        // 
        _card.BackColor = Color.White;
        _card.BorderStyle = BorderStyle.FixedSingle;
        _card.Controls.Add(_grid);
        _card.Controls.Add(_lblTitle);
        _card.Dock = DockStyle.Fill;
        _card.Location = new Point(0, 70);
        _card.Name = "_card";
        _card.Padding = new Padding(10);
        _card.Size = new Size(1000, 530);
        _card.TabIndex = 0;
        // 
        // _grid
        // 
        _grid.AllowUserToAddRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.765218F);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        _grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        _grid.ColumnHeadersHeight = 28;
        _grid.Dock = DockStyle.Fill;
        _grid.EnableHeadersVisualStyles = false;
        _grid.Location = new Point(10, 34);
        _grid.Name = "_grid";
        _grid.ReadOnly = true;
        _grid.RowHeadersVisible = false;
        _grid.RowHeadersWidth = 49;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Size = new Size(978, 484);
        _grid.TabIndex = 0;
        // 
        // _lblTitle
        // 
        _lblTitle.Dock = DockStyle.Top;
        _lblTitle.Font = new Font("Segoe UI", 8.5F);
        _lblTitle.ForeColor = Color.FromArgb(145, 128, 140);
        _lblTitle.Location = new Point(10, 10);
        _lblTitle.Name = "_lblTitle";
        _lblTitle.Size = new Size(978, 24);
        _lblTitle.TabIndex = 1;
        _lblTitle.Text = "Theo dõi thu chi & công nợ kế toán (Chỉ xem — Quản lý không trực tiếp sửa chứng từ kế toán)";
        // 
        // ManagerTrackAccountingView
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_card);
        Controls.Add(_spacer);
        Controls.Add(_toolbar);
        Name = "ManagerTrackAccountingView";
        Size = new Size(1000, 600);
        _toolbar.ResumeLayout(false);
        _flow.ResumeLayout(false);
        _card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        ResumeLayout(false);
    }
}

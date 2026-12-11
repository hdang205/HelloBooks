#nullable enable
namespace BookstoreManagementSystem.UI.Views;

public sealed partial class OrderHistoryView
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.TableLayoutPanel _mainLayout = null!;
    private System.Windows.Forms.Panel _topCard = null!;
    private System.Windows.Forms.Panel _topHeader = null!;
    private System.Windows.Forms.Label _lblTop = null!;
    private System.Windows.Forms.TextBox _txtSearch = null!;
    private System.Windows.Forms.Button _btnPrintPdf = null!;
    private System.Windows.Forms.DataGridView _gridOrders = null!;
    private System.Windows.Forms.Panel _bottomCard = null!;
    private System.Windows.Forms.Panel _botHeader = null!;
    private System.Windows.Forms.Label _lblBot = null!;
    private System.Windows.Forms.DataGridView _gridDetails = null!;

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
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        _mainLayout = new TableLayoutPanel();
        _topCard = new Panel();
        _gridOrders = new DataGridView();
        _topHeader = new Panel();
        _lblTop = new Label();
        _txtSearch = new TextBox();
        _btnPrintPdf = new Button();
        _bottomCard = new Panel();
        _gridDetails = new DataGridView();
        _botHeader = new Panel();
        _lblBot = new Label();
        _mainLayout.SuspendLayout();
        _topCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_gridOrders).BeginInit();
        _topHeader.SuspendLayout();
        _bottomCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_gridDetails).BeginInit();
        _botHeader.SuspendLayout();
        SuspendLayout();
        // 
        // _mainLayout
        // 
        _mainLayout.ColumnCount = 1;
        _mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _mainLayout.Controls.Add(_topCard, 0, 0);
        _mainLayout.Controls.Add(_bottomCard, 0, 1);
        _mainLayout.Dock = DockStyle.Fill;
        _mainLayout.Location = new Point(0, 0);
        _mainLayout.Name = "_mainLayout";
        _mainLayout.RowCount = 2;
        _mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
        _mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
        _mainLayout.Size = new Size(960, 600);
        _mainLayout.TabIndex = 0;
        _mainLayout.Paint += _mainLayout_Paint;
        // 
        // _topCard
        // 
        _topCard.BackColor = Color.White;
        _topCard.Controls.Add(_gridOrders);
        _topCard.Controls.Add(_topHeader);
        _topCard.Dock = DockStyle.Fill;
        _topCard.Location = new Point(0, 0);
        _topCard.Margin = new Padding(0, 0, 0, 10);
        _topCard.Name = "_topCard";
        _topCard.Padding = new Padding(16);
        _topCard.Size = new Size(960, 350);
        _topCard.TabIndex = 0;
        _topCard.Paint += CardPanel_Paint;
        // 
        // _gridOrders
        // 
        _gridOrders.AllowUserToAddRows = false;
        _gridOrders.AllowUserToDeleteRows = false;
        _gridOrders.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 250, 252);
        _gridOrders.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        _gridOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _gridOrders.BackgroundColor = Color.White;
        _gridOrders.BorderStyle = BorderStyle.None;
        _gridOrders.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _gridOrders.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle2.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        _gridOrders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        _gridOrders.ColumnHeadersHeight = 42;
        _gridOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle3.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(252, 229, 239);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        _gridOrders.DefaultCellStyle = dataGridViewCellStyle3;
        _gridOrders.Dock = DockStyle.Fill;
        _gridOrders.EnableHeadersVisualStyles = false;
        _gridOrders.GridColor = Color.FromArgb(242, 220, 230);
        _gridOrders.Location = new Point(16, 60);
        _gridOrders.MultiSelect = false;
        _gridOrders.Name = "_gridOrders";
        _gridOrders.ReadOnly = true;
        _gridOrders.RowHeadersVisible = false;
        _gridOrders.RowHeadersWidth = 49;
        _gridOrders.RowTemplate.Height = 38;
        _gridOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _gridOrders.Size = new Size(928, 274);
        _gridOrders.TabIndex = 1;
        _gridOrders.SelectionChanged += GridOrders_SelectionChanged;
        // 
        // _topHeader
        // 
        _topHeader.Controls.Add(_lblTop);
        _topHeader.Controls.Add(_txtSearch);
        _topHeader.Controls.Add(_btnPrintPdf);
        _topHeader.Dock = DockStyle.Top;
        _topHeader.Location = new Point(16, 16);
        _topHeader.Name = "_topHeader";
        _topHeader.Size = new Size(928, 44);
        _topHeader.TabIndex = 0;
        // 
        // _lblTop
        // 
        _lblTop.Dock = DockStyle.Left;
        _lblTop.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblTop.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTop.Location = new Point(0, 0);
        _lblTop.Name = "_lblTop";
        _lblTop.Size = new Size(200, 44);
        _lblTop.TabIndex = 0;
        _lblTop.Text = "Lịch sử đơn hàng";
        _lblTop.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _txtSearch
        // 
        _txtSearch.Dock = DockStyle.Right;
        _txtSearch.Location = new Point(478, 0);
        _txtSearch.Margin = new Padding(0, 6, 0, 0);
        _txtSearch.Name = "_txtSearch";
        _txtSearch.PlaceholderText = "Tìm mã hóa đơn, tên KH, số điện thoại...";
        _txtSearch.Size = new Size(300, 26);
        _txtSearch.TabIndex = 1;
        _txtSearch.TextChanged += TxtSearch_TextChanged;
        // 
        // _btnPrintPdf
        // 
        _btnPrintPdf.BackColor = Color.White;
        _btnPrintPdf.Cursor = Cursors.Hand;
        _btnPrintPdf.Dock = DockStyle.Right;
        _btnPrintPdf.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnPrintPdf.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnPrintPdf.FlatStyle = FlatStyle.Flat;
        _btnPrintPdf.Font = new Font("Segoe UI", 9.5F);
        _btnPrintPdf.ForeColor = Color.FromArgb(73, 59, 70);
        _btnPrintPdf.Location = new Point(778, 0);
        _btnPrintPdf.Name = "_btnPrintPdf";
        _btnPrintPdf.Size = new Size(150, 44);
        _btnPrintPdf.TabIndex = 2;
        _btnPrintPdf.Text = "In lại hóa đơn PDF";
        _btnPrintPdf.UseMnemonic = false;
        _btnPrintPdf.UseVisualStyleBackColor = false;
        _btnPrintPdf.Click += BtnPrintPdf_Click;
        // 
        // _bottomCard
        // 
        _bottomCard.BackColor = Color.White;
        _bottomCard.Controls.Add(_gridDetails);
        _bottomCard.Controls.Add(_botHeader);
        _bottomCard.Dock = DockStyle.Fill;
        _bottomCard.Location = new Point(0, 360);
        _bottomCard.Margin = new Padding(0);
        _bottomCard.Name = "_bottomCard";
        _bottomCard.Padding = new Padding(16);
        _bottomCard.Size = new Size(960, 240);
        _bottomCard.TabIndex = 1;
        _bottomCard.Paint += CardPanel_Paint;
        // 
        // _gridDetails
        // 
        _gridDetails.AllowUserToAddRows = false;
        _gridDetails.AllowUserToDeleteRows = false;
        _gridDetails.AllowUserToResizeRows = false;
        dataGridViewCellStyle4.BackColor = Color.FromArgb(255, 250, 252);
        _gridDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
        _gridDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _gridDetails.BackgroundColor = Color.White;
        _gridDetails.BorderStyle = BorderStyle.None;
        _gridDetails.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _gridDetails.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle5.BackColor = Color.FromArgb(252, 235, 242);
        dataGridViewCellStyle5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle5.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle5.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
        _gridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
        _gridDetails.ColumnHeadersHeight = 42;
        _gridDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = Color.White;
        dataGridViewCellStyle6.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle6.ForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle6.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(252, 229, 239);
        dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(73, 59, 70);
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
        _gridDetails.DefaultCellStyle = dataGridViewCellStyle6;
        _gridDetails.Dock = DockStyle.Fill;
        _gridDetails.EnableHeadersVisualStyles = false;
        _gridDetails.GridColor = Color.FromArgb(242, 220, 230);
        _gridDetails.Location = new Point(16, 52);
        _gridDetails.MultiSelect = false;
        _gridDetails.Name = "_gridDetails";
        _gridDetails.ReadOnly = true;
        _gridDetails.RowHeadersVisible = false;
        _gridDetails.RowHeadersWidth = 49;
        _gridDetails.RowTemplate.Height = 38;
        _gridDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _gridDetails.Size = new Size(928, 172);
        _gridDetails.TabIndex = 1;
        _gridDetails.CellContentClick += _gridDetails_CellContentClick;
        // 
        // _botHeader
        // 
        _botHeader.Controls.Add(_lblBot);
        _botHeader.Dock = DockStyle.Top;
        _botHeader.Location = new Point(16, 16);
        _botHeader.Name = "_botHeader";
        _botHeader.Size = new Size(928, 36);
        _botHeader.TabIndex = 0;
        // 
        // _lblBot
        // 
        _lblBot.Dock = DockStyle.Fill;
        _lblBot.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblBot.ForeColor = Color.FromArgb(73, 59, 70);
        _lblBot.Location = new Point(0, 0);
        _lblBot.Name = "_lblBot";
        _lblBot.Size = new Size(928, 36);
        _lblBot.TabIndex = 0;
        _lblBot.Text = "Chi tiết sản phẩm trong đơn hàng";
        _lblBot.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // OrderHistoryView
        // 
        BackColor = Color.FromArgb(255, 247, 250);
        Controls.Add(_mainLayout);
        Name = "OrderHistoryView";
        Size = new Size(960, 600);
        Load += OrderHistoryView_Load;
        _mainLayout.ResumeLayout(false);
        _topCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_gridOrders).EndInit();
        _topHeader.ResumeLayout(false);
        _topHeader.PerformLayout();
        _bottomCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_gridDetails).EndInit();
        _botHeader.ResumeLayout(false);
        ResumeLayout(false);
    }
}

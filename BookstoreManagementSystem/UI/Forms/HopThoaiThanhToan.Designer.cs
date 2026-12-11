#nullable enable
namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class PaymentDialog
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Label _lblTitle = null!;
    private System.Windows.Forms.Label _lblHeader = null!;
    private System.Windows.Forms.TableLayoutPanel _content = null!;
    private System.Windows.Forms.Panel _leftPanel = null!;
    private System.Windows.Forms.Panel _itemsCard = null!;
    private System.Windows.Forms.ListView _itemList = null!;
    private System.Windows.Forms.ColumnHeader _colBook = null!;
    private System.Windows.Forms.ColumnHeader _colQty = null!;
    private System.Windows.Forms.ColumnHeader _colTotal = null!;
    private System.Windows.Forms.Panel _summaryCard = null!;
    private System.Windows.Forms.FlowLayoutPanel _summaryFlow = null!;
    private System.Windows.Forms.Label _lblSumTotal = null!;
    private System.Windows.Forms.Label _lblSumDiscount = null!;
    private System.Windows.Forms.Label _lblSumPoints = null!;
    private System.Windows.Forms.Label _lblSumFinal = null!;
    private System.Windows.Forms.Panel _rightCard = null!;
    private System.Windows.Forms.FlowLayoutPanel _methodSelection = null!;
    private System.Windows.Forms.RadioButton _rdoCash = null!;
    private System.Windows.Forms.RadioButton _rdoQr = null!;
    private System.Windows.Forms.Panel _methodContent = null!;
    private System.Windows.Forms.Panel _cashPanel = null!;
    private System.Windows.Forms.TableLayoutPanel _cashLayout = null!;
    private System.Windows.Forms.Label _lblCashTitle = null!;
    private System.Windows.Forms.Label _lblCashNeedPay = null!;
    private System.Windows.Forms.NumericUpDown _numAmountReceived = null!;
    private System.Windows.Forms.Label _lblChange = null!;
    private System.Windows.Forms.Label _lblPaymentError = null!;
    private System.Windows.Forms.Panel _qrPanel = null!;
    private System.Windows.Forms.TableLayoutPanel _qrLayout = null!;
    private System.Windows.Forms.Panel _qrImagePanel = null!;
    private System.Windows.Forms.PictureBox _picQr = null!;
    private System.Windows.Forms.Label _lblQrDetails = null!;
    private System.Windows.Forms.Label _lblQrStatus = null!;
    private System.Windows.Forms.Panel _actions = null!;
    private System.Windows.Forms.Button _btnCancel = null!;
    private System.Windows.Forms.Button _btnConfirm = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _picQr.Image?.Dispose();
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _lblTitle = new Label();
        _lblHeader = new Label();
        _content = new TableLayoutPanel();
        _leftPanel = new Panel();
        _itemsCard = new Panel();
        _itemList = new ListView();
        _colBook = new ColumnHeader();
        _colQty = new ColumnHeader();
        _colTotal = new ColumnHeader();
        _summaryCard = new Panel();
        _summaryFlow = new FlowLayoutPanel();
        _lblSumTotal = new Label();
        _lblSumDiscount = new Label();
        _lblSumPoints = new Label();
        _lblSumFinal = new Label();
        _rightCard = new Panel();
        _methodContent = new Panel();
        _qrPanel = new Panel();
        _qrLayout = new TableLayoutPanel();
        _qrImagePanel = new Panel();
        _picQr = new PictureBox();
        _lblQrDetails = new Label();
        _lblQrStatus = new Label();
        _cashPanel = new Panel();
        _cashLayout = new TableLayoutPanel();
        _lblCashTitle = new Label();
        _lblCashNeedPay = new Label();
        _numAmountReceived = new NumericUpDown();
        _lblChange = new Label();
        _lblPaymentError = new Label();
        _actions = new Panel();
        _btnCancel = new Button();
        _btnConfirm = new Button();
        _methodSelection = new FlowLayoutPanel();
        _rdoCash = new RadioButton();
        _rdoQr = new RadioButton();
        _content.SuspendLayout();
        _leftPanel.SuspendLayout();
        _itemsCard.SuspendLayout();
        _summaryCard.SuspendLayout();
        _summaryFlow.SuspendLayout();
        _rightCard.SuspendLayout();
        _methodContent.SuspendLayout();
        _qrPanel.SuspendLayout();
        _qrLayout.SuspendLayout();
        _qrImagePanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_picQr).BeginInit();
        _cashPanel.SuspendLayout();
        _cashLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_numAmountReceived).BeginInit();
        _actions.SuspendLayout();
        _methodSelection.SuspendLayout();
        SuspendLayout();
        // 
        // _lblTitle
        // 
        _lblTitle.Dock = DockStyle.Top;
        _lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        _lblTitle.ForeColor = Color.FromArgb(73, 59, 70);
        _lblTitle.Location = new Point(0, 0);
        _lblTitle.Name = "_lblTitle";
        _lblTitle.Size = new Size(900, 48);
        _lblTitle.TabIndex = 0;
        _lblTitle.Text = "THANH TOÁN ĐƠN HÀNG";
        _lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // _lblHeader
        // 
        _lblHeader.Dock = DockStyle.Top;
        _lblHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblHeader.ForeColor = Color.FromArgb(73, 59, 70);
        _lblHeader.Location = new Point(0, 48);
        _lblHeader.Name = "_lblHeader";
        _lblHeader.Size = new Size(900, 34);
        _lblHeader.TabIndex = 1;
        _lblHeader.Text = "Mã hóa đơn: -     |     Khách hàng: Khách lẻ";
        _lblHeader.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // _content
        // 
        _content.ColumnCount = 2;
        _content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        _content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        _content.Controls.Add(_leftPanel, 0, 0);
        _content.Controls.Add(_rightCard, 1, 0);
        _content.Dock = DockStyle.Fill;
        _content.Location = new Point(0, 82);
        _content.Name = "_content";
        _content.Padding = new Padding(14, 4, 14, 8);
        _content.RowCount = 1;
        _content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _content.Size = new Size(900, 568);
        _content.TabIndex = 2;
        // 
        // _leftPanel
        // 
        _leftPanel.Controls.Add(_itemsCard);
        _leftPanel.Controls.Add(_summaryCard);
        _leftPanel.Dock = DockStyle.Fill;
        _leftPanel.Location = new Point(14, 4);
        _leftPanel.Margin = new Padding(0);
        _leftPanel.Name = "_leftPanel";
        _leftPanel.Padding = new Padding(0, 0, 12, 0);
        _leftPanel.Size = new Size(479, 556);
        _leftPanel.TabIndex = 0;
        // 
        // _itemsCard
        // 
        _itemsCard.BackColor = Color.White;
        _itemsCard.Controls.Add(_itemList);
        _itemsCard.Dock = DockStyle.Fill;
        _itemsCard.Location = new Point(0, 0);
        _itemsCard.Name = "_itemsCard";
        _itemsCard.Padding = new Padding(10);
        _itemsCard.Size = new Size(467, 396);
        _itemsCard.TabIndex = 0;
        _itemsCard.Paint += CardPanel_Paint;
        // 
        // _itemList
        // 
        _itemList.Columns.AddRange(new ColumnHeader[] { _colBook, _colQty, _colTotal });
        _itemList.Dock = DockStyle.Fill;
        _itemList.FullRowSelect = true;
        _itemList.GridLines = true;
        _itemList.Location = new Point(10, 10);
        _itemList.Name = "_itemList";
        _itemList.Size = new Size(447, 376);
        _itemList.TabIndex = 0;
        _itemList.UseCompatibleStateImageBehavior = false;
        _itemList.View = View.Details;
        // 
        // _colBook
        // 
        _colBook.Text = "Sách";
        _colBook.Width = 250;
        // 
        // _colQty
        // 
        _colQty.Text = "SL";
        _colQty.TextAlign = HorizontalAlignment.Center;
        _colQty.Width = 48;
        // 
        // _colTotal
        // 
        _colTotal.Text = "Thành tiền";
        _colTotal.TextAlign = HorizontalAlignment.Right;
        _colTotal.Width = 120;
        // 
        // _summaryCard
        // 
        _summaryCard.BackColor = Color.White;
        _summaryCard.Controls.Add(_summaryFlow);
        _summaryCard.Dock = DockStyle.Bottom;
        _summaryCard.Location = new Point(0, 396);
        _summaryCard.Name = "_summaryCard";
        _summaryCard.Padding = new Padding(14);
        _summaryCard.Size = new Size(467, 160);
        _summaryCard.TabIndex = 1;
        _summaryCard.Paint += CardPanel_Paint;
        // 
        // _summaryFlow
        // 
        _summaryFlow.Controls.Add(_lblSumTotal);
        _summaryFlow.Controls.Add(_lblSumDiscount);
        _summaryFlow.Controls.Add(_lblSumPoints);
        _summaryFlow.Controls.Add(_lblSumFinal);
        _summaryFlow.Dock = DockStyle.Fill;
        _summaryFlow.FlowDirection = FlowDirection.TopDown;
        _summaryFlow.Location = new Point(14, 14);
        _summaryFlow.Name = "_summaryFlow";
        _summaryFlow.Size = new Size(439, 132);
        _summaryFlow.TabIndex = 0;
        _summaryFlow.WrapContents = false;
        // 
        // _lblSumTotal
        // 
        _lblSumTotal.AutoSize = true;
        _lblSumTotal.Font = new Font("Segoe UI", 9.5F);
        _lblSumTotal.ForeColor = Color.FromArgb(73, 59, 70);
        _lblSumTotal.Location = new Point(0, 3);
        _lblSumTotal.Margin = new Padding(0, 3, 0, 5);
        _lblSumTotal.Name = "_lblSumTotal";
        _lblSumTotal.Size = new Size(143, 21);
        _lblSumTotal.TabIndex = 0;
        _lblSumTotal.Text = "Tổng tiền hàng: 0 đ";
        // 
        // _lblSumDiscount
        // 
        _lblSumDiscount.AutoSize = true;
        _lblSumDiscount.Font = new Font("Segoe UI", 9.5F);
        _lblSumDiscount.ForeColor = Color.FromArgb(73, 59, 70);
        _lblSumDiscount.Location = new Point(0, 32);
        _lblSumDiscount.Margin = new Padding(0, 3, 0, 5);
        _lblSumDiscount.Name = "_lblSumDiscount";
        _lblSumDiscount.Size = new Size(101, 21);
        _lblSumDiscount.TabIndex = 1;
        _lblSumDiscount.Text = "Giảm giá: 0 đ";
        // 
        // _lblSumPoints
        // 
        _lblSumPoints.AutoSize = true;
        _lblSumPoints.Font = new Font("Segoe UI", 9.5F);
        _lblSumPoints.ForeColor = Color.FromArgb(73, 59, 70);
        _lblSumPoints.Location = new Point(0, 61);
        _lblSumPoints.Margin = new Padding(0, 3, 0, 5);
        _lblSumPoints.Name = "_lblSumPoints";
        _lblSumPoints.Size = new Size(216, 21);
        _lblSumPoints.TabIndex = 2;
        _lblSumPoints.Text = "Điểm tích lũy sử dụng: 0 điểm";
        // 
        // _lblSumFinal
        // 
        _lblSumFinal.AutoSize = true;
        _lblSumFinal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        _lblSumFinal.ForeColor = Color.FromArgb(73, 59, 70);
        _lblSumFinal.Location = new Point(0, 90);
        _lblSumFinal.Margin = new Padding(0, 3, 0, 5);
        _lblSumFinal.Name = "_lblSumFinal";
        _lblSumFinal.Size = new Size(391, 36);
        _lblSumFinal.TabIndex = 3;
        _lblSumFinal.Text = "TỔNG PHẢI THANH TOÁN: 0 đ";
        // 
        // _rightCard
        // 
        _rightCard.BackColor = Color.White;
        _rightCard.Controls.Add(_methodContent);
        _rightCard.Controls.Add(_actions);
        _rightCard.Controls.Add(_methodSelection);
        _rightCard.Dock = DockStyle.Fill;
        _rightCard.Location = new Point(493, 4);
        _rightCard.Margin = new Padding(0);
        _rightCard.Name = "_rightCard";
        _rightCard.Padding = new Padding(14);
        _rightCard.Size = new Size(393, 556);
        _rightCard.TabIndex = 1;
        _rightCard.Paint += CardPanel_Paint;
        // 
        // _methodContent
        // 
        _methodContent.Controls.Add(_qrPanel);
        _methodContent.Controls.Add(_cashPanel);
        _methodContent.Dock = DockStyle.Fill;
        _methodContent.Location = new Point(14, 52);
        _methodContent.Name = "_methodContent";
        _methodContent.Padding = new Padding(0, 8, 0, 0);
        _methodContent.Size = new Size(365, 436);
        _methodContent.TabIndex = 1;
        // 
        // _qrPanel
        // 
        _qrPanel.Controls.Add(_qrLayout);
        _qrPanel.Dock = DockStyle.Fill;
        _qrPanel.Location = new Point(0, 8);
        _qrPanel.Name = "_qrPanel";
        _qrPanel.Padding = new Padding(12);
        _qrPanel.Size = new Size(365, 428);
        _qrPanel.TabIndex = 1;
        _qrPanel.Visible = false;
        // 
        // _qrLayout
        // 
        _qrLayout.ColumnCount = 1;
        _qrLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _qrLayout.Controls.Add(_qrImagePanel, 0, 0);
        _qrLayout.Controls.Add(_lblQrDetails, 0, 1);
        _qrLayout.Controls.Add(_lblQrStatus, 0, 2);
        _qrLayout.Dock = DockStyle.Fill;
        _qrLayout.Location = new Point(12, 12);
        _qrLayout.Name = "_qrLayout";
        _qrLayout.RowCount = 3;
        _qrLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 230F));
        _qrLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _qrLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        _qrLayout.Size = new Size(341, 404);
        _qrLayout.TabIndex = 0;
        // 
        // _qrImagePanel
        // 
        _qrImagePanel.Controls.Add(_picQr);
        _qrImagePanel.Dock = DockStyle.Fill;
        _qrImagePanel.Location = new Point(3, 3);
        _qrImagePanel.Name = "_qrImagePanel";
        _qrImagePanel.Size = new Size(335, 224);
        _qrImagePanel.TabIndex = 0;
        _qrImagePanel.Resize += QrImagePanel_Resize;
        // 
        // _picQr
        // 
        _picQr.BackColor = Color.White;
        _picQr.Location = new Point(60, 0);
        _picQr.Name = "_picQr";
        _picQr.Size = new Size(220, 220);
        _picQr.SizeMode = PictureBoxSizeMode.Zoom;
        _picQr.TabIndex = 0;
        _picQr.TabStop = false;
        // 
        // _lblQrDetails
        // 
        _lblQrDetails.Dock = DockStyle.Fill;
        _lblQrDetails.Font = new Font("Segoe UI", 9.5F);
        _lblQrDetails.ForeColor = Color.FromArgb(73, 59, 70);
        _lblQrDetails.Location = new Point(3, 230);
        _lblQrDetails.Name = "_lblQrDetails";
        _lblQrDetails.Size = new Size(335, 126);
        _lblQrDetails.TabIndex = 1;
        _lblQrDetails.Text = "Thông tin VietQR sẽ hiển thị tại đây.";
        // 
        // _lblQrStatus
        // 
        _lblQrStatus.AutoSize = true;
        _lblQrStatus.ForeColor = Color.FromArgb(145, 128, 140);
        _lblQrStatus.Location = new Point(3, 356);
        _lblQrStatus.MaximumSize = new Size(360, 0);
        _lblQrStatus.Name = "_lblQrStatus";
        _lblQrStatus.Size = new Size(311, 42);
        _lblQrStatus.TabIndex = 2;
        _lblQrStatus.Text = "Chưa tích hợp API ngân hàng. Chỉ nhấn xác nhận sau khi đã kiểm tra và nhận đủ tiền.";
        // 
        // _cashPanel
        // 
        _cashPanel.Controls.Add(_cashLayout);
        _cashPanel.Dock = DockStyle.Fill;
        _cashPanel.Location = new Point(0, 8);
        _cashPanel.Name = "_cashPanel";
        _cashPanel.Padding = new Padding(12);
        _cashPanel.Size = new Size(365, 428);
        _cashPanel.TabIndex = 0;
        // 
        // _cashLayout
        // 
        _cashLayout.ColumnCount = 1;
        _cashLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _cashLayout.Controls.Add(_lblCashTitle, 0, 0);
        _cashLayout.Controls.Add(_lblCashNeedPay, 0, 1);
        _cashLayout.Controls.Add(_numAmountReceived, 0, 2);
        _cashLayout.Controls.Add(_lblChange, 0, 3);
        _cashLayout.Controls.Add(_lblPaymentError, 0, 4);
        _cashLayout.Dock = DockStyle.Fill;
        _cashLayout.Location = new Point(12, 12);
        _cashLayout.Name = "_cashLayout";
        _cashLayout.RowCount = 5;
        _cashLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        _cashLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        _cashLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        _cashLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        _cashLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _cashLayout.Size = new Size(341, 404);
        _cashLayout.TabIndex = 0;
        // 
        // _lblCashTitle
        // 
        _lblCashTitle.Dock = DockStyle.Fill;
        _lblCashTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblCashTitle.ForeColor = Color.FromArgb(73, 59, 70);
        _lblCashTitle.Location = new Point(3, 0);
        _lblCashTitle.Name = "_lblCashTitle";
        _lblCashTitle.Size = new Size(335, 32);
        _lblCashTitle.TabIndex = 0;
        _lblCashTitle.Text = "Số tiền khách đưa (VNĐ)";
        _lblCashTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _lblCashNeedPay
        // 
        _lblCashNeedPay.Dock = DockStyle.Fill;
        _lblCashNeedPay.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        _lblCashNeedPay.ForeColor = Color.FromArgb(73, 59, 70);
        _lblCashNeedPay.Location = new Point(3, 32);
        _lblCashNeedPay.Name = "_lblCashNeedPay";
        _lblCashNeedPay.Size = new Size(335, 52);
        _lblCashNeedPay.TabIndex = 1;
        _lblCashNeedPay.Text = "Cần thanh toán: 0 đ";
        _lblCashNeedPay.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _numAmountReceived
        // 
        _numAmountReceived.DecimalPlaces = 2;
        _numAmountReceived.Dock = DockStyle.Fill;
        _numAmountReceived.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _numAmountReceived.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
        _numAmountReceived.Location = new Point(3, 87);
        _numAmountReceived.Maximum = new decimal(new int[] { -159383553, 232, 0, 0 });
        _numAmountReceived.Name = "_numAmountReceived";
        _numAmountReceived.Size = new Size(335, 31);
        _numAmountReceived.TabIndex = 2;
        _numAmountReceived.ThousandsSeparator = true;
        _numAmountReceived.ValueChanged += NumAmountReceived_ValueChanged;
        // 
        // _lblChange
        // 
        _lblChange.AutoSize = true;
        _lblChange.Dock = DockStyle.Fill;
        _lblChange.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblChange.ForeColor = Color.FromArgb(73, 59, 70);
        _lblChange.Location = new Point(3, 136);
        _lblChange.Name = "_lblChange";
        _lblChange.Size = new Size(335, 42);
        _lblChange.TabIndex = 3;
        _lblChange.Text = "Tiền thừa: 0 đ";
        // 
        // _lblPaymentError
        // 
        _lblPaymentError.AutoSize = true;
        _lblPaymentError.ForeColor = Color.FromArgb(208, 78, 92);
        _lblPaymentError.Location = new Point(3, 178);
        _lblPaymentError.MaximumSize = new Size(360, 0);
        _lblPaymentError.Name = "_lblPaymentError";
        _lblPaymentError.Size = new Size(0, 21);
        _lblPaymentError.TabIndex = 4;
        // 
        // _actions
        // 
        _actions.Controls.Add(_btnCancel);
        _actions.Controls.Add(_btnConfirm);
        _actions.Dock = DockStyle.Bottom;
        _actions.Location = new Point(14, 488);
        _actions.Name = "_actions";
        _actions.Padding = new Padding(0, 10, 0, 0);
        _actions.Size = new Size(365, 54);
        _actions.TabIndex = 2;
        // 
        // _btnCancel
        // 
        _btnCancel.BackColor = Color.White;
        _btnCancel.Cursor = Cursors.Hand;
        _btnCancel.DialogResult = DialogResult.Cancel;
        _btnCancel.Dock = DockStyle.Right;
        _btnCancel.FlatAppearance.BorderColor = Color.FromArgb(242, 220, 230);
        _btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        _btnCancel.FlatStyle = FlatStyle.Flat;
        _btnCancel.Font = new Font("Segoe UI", 9.5F);
        _btnCancel.ForeColor = Color.FromArgb(73, 59, 70);
        _btnCancel.Location = new Point(55, 10);
        _btnCancel.Name = "_btnCancel";
        _btnCancel.Size = new Size(100, 44);
        _btnCancel.TabIndex = 1;
        _btnCancel.Text = "Hủy";
        _btnCancel.UseMnemonic = false;
        _btnCancel.UseVisualStyleBackColor = false;
        // 
        // _btnConfirm
        // 
        _btnConfirm.BackColor = Color.FromArgb(239, 190, 208);
        _btnConfirm.Cursor = Cursors.Hand;
        _btnConfirm.Dock = DockStyle.Right;
        _btnConfirm.FlatAppearance.BorderSize = 0;
        _btnConfirm.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 171, 192);
        _btnConfirm.FlatStyle = FlatStyle.Flat;
        _btnConfirm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnConfirm.ForeColor = Color.White;
        _btnConfirm.Location = new Point(155, 10);
        _btnConfirm.Margin = new Padding(0, 0, 8, 0);
        _btnConfirm.Name = "_btnConfirm";
        _btnConfirm.Size = new Size(210, 44);
        _btnConfirm.TabIndex = 0;
        _btnConfirm.Text = "Xác nhận thanh toán";
        _btnConfirm.UseMnemonic = false;
        _btnConfirm.UseVisualStyleBackColor = false;
        _btnConfirm.Click += BtnConfirm_Click;
        // 
        // _methodSelection
        // 
        _methodSelection.Controls.Add(_rdoCash);
        _methodSelection.Controls.Add(_rdoQr);
        _methodSelection.Dock = DockStyle.Top;
        _methodSelection.Location = new Point(14, 14);
        _methodSelection.Name = "_methodSelection";
        _methodSelection.Size = new Size(365, 38);
        _methodSelection.TabIndex = 0;
        // 
        // _rdoCash
        // 
        _rdoCash.AutoSize = true;
        _rdoCash.Checked = true;
        _rdoCash.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _rdoCash.ForeColor = Color.FromArgb(73, 59, 70);
        _rdoCash.Location = new Point(3, 3);
        _rdoCash.Name = "_rdoCash";
        _rdoCash.Size = new Size(95, 25);
        _rdoCash.TabIndex = 0;
        _rdoCash.TabStop = true;
        _rdoCash.Text = "Tiền mặt";
        _rdoCash.CheckedChanged += PaymentMethod_CheckedChanged;
        // 
        // _rdoQr
        // 
        _rdoQr.AutoSize = true;
        _rdoQr.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _rdoQr.ForeColor = Color.FromArgb(73, 59, 70);
        _rdoQr.Location = new Point(121, 3);
        _rdoQr.Margin = new Padding(20, 3, 3, 3);
        _rdoQr.Name = "_rdoQr";
        _rdoQr.Size = new Size(231, 25);
        _rdoQr.TabIndex = 1;
        _rdoQr.Text = "QR chuyển khoản (VietQR)";
        _rdoQr.CheckedChanged += PaymentMethod_CheckedChanged;
        // 
        // PaymentDialog
        // 
        AcceptButton = _btnConfirm;
        BackColor = Color.FromArgb(255, 247, 250);
        CancelButton = _btnCancel;
        ClientSize = new Size(900, 650);
        Controls.Add(_content);
        Controls.Add(_lblHeader);
        Controls.Add(_lblTitle);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(900, 650);
        Name = "PaymentDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "THANH TOÁN ĐƠN HÀNG";
        Load += PaymentDialog_Load;
        _content.ResumeLayout(false);
        _leftPanel.ResumeLayout(false);
        _itemsCard.ResumeLayout(false);
        _summaryCard.ResumeLayout(false);
        _summaryFlow.ResumeLayout(false);
        _summaryFlow.PerformLayout();
        _rightCard.ResumeLayout(false);
        _methodContent.ResumeLayout(false);
        _qrPanel.ResumeLayout(false);
        _qrLayout.ResumeLayout(false);
        _qrLayout.PerformLayout();
        _qrImagePanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_picQr).EndInit();
        _cashPanel.ResumeLayout(false);
        _cashLayout.ResumeLayout(false);
        _cashLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_numAmountReceived).EndInit();
        _actions.ResumeLayout(false);
        _methodSelection.ResumeLayout(false);
        _methodSelection.PerformLayout();
        ResumeLayout(false);
    }
}

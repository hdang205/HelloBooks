using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class CustomerPurchaseHistoryView : UserControl
{
    private List<Customer> _allCustomers = new();
    private List<Customer> _filteredCustomers = new();
    private bool _loaded;

    public CustomerPurchaseHistoryView()
    {
        InitializeComponent();
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void CustomerPurchaseHistoryView_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode()) return;

        SessionContext.RequirePermission(ModuleCodes.Orders, PermissionActions.View);
        AppTheme.StyleDataGridView(_grid);
        _grid.RowTemplate.Height = 42;
        _grid.ColumnHeadersHeight = 44;

        LoadCustomers();
        _loaded = true;

        if (_cboCustomer.SelectedItem is Customer selected)
            LoadOrders(selected);
        else
            ShowEmptyState("Chưa có khách hàng nào", "Vui lòng thêm khách hàng ở mục Quản lý khách hàng để xem lịch sử mua hàng.");
    }

    private void CardPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Control panel)
        {
            using var pen = new Pen(AppTheme.BorderColor, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }
    }

    private void GridHeaderPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Control panel)
        {
            using var pen = new Pen(AppTheme.BorderColor, 1);
            e.Graphics.DrawLine(pen, 0, panel.Height - 1, panel.Width, panel.Height - 1);
        }
    }

    private void GridFooterPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Control panel)
        {
            using var pen = new Pen(AppTheme.BorderColor, 1);
            e.Graphics.DrawLine(pen, 0, 0, panel.Width, 0);
        }
    }

    private void TxtQuickSearch_TextChanged(object? sender, EventArgs e)
    {
        if (!_loaded || IsInDesignMode()) return;
        ApplyCustomerFilter();
    }

    private void CboCustomer_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loaded || IsInDesignMode()) return;
        if (_cboCustomer.SelectedItem is Customer customer)
            LoadOrders(customer);
    }

    private void BtnRefresh_Click(object? sender, EventArgs e)
    {
        if (IsInDesignMode()) return;
        int? previousCustomerId = (_cboCustomer.SelectedItem as Customer)?.CustomerId;
        LoadCustomers(previousCustomerId);
        if (_cboCustomer.SelectedItem is Customer customer)
            LoadOrders(customer);
    }

    private void LoadCustomers(int? preserveCustomerId = null)
    {
        _allCustomers = new CustomerRepository().GetAllActive();
        ApplyCustomerFilter(preserveCustomerId);
    }

    private void ApplyCustomerFilter(int? preserveCustomerId = null)
    {
        string kw = _txtQuickSearch.Text.Trim();
        _filteredCustomers = string.IsNullOrEmpty(kw)
            ? _allCustomers.ToList()
            : _allCustomers.Where(c =>
                c.FullName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                c.CustomerCode.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                c.Phone.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

        bool prevLoaded = _loaded;
        _loaded = false;
        _cboCustomer.DataSource = null;
        _cboCustomer.DisplayMember = nameof(Customer.FullName);
        _cboCustomer.ValueMember = nameof(Customer.CustomerId);
        _cboCustomer.DataSource = _filteredCustomers;

        if (_filteredCustomers.Count > 0)
        {
            int targetIdx = preserveCustomerId.HasValue
                ? _filteredCustomers.FindIndex(c => c.CustomerId == preserveCustomerId.Value)
                : 0;
            _cboCustomer.SelectedIndex = targetIdx >= 0 ? targetIdx : 0;
        }
        _loaded = prevLoaded;

        if (_loaded)
        {
            if (_cboCustomer.SelectedItem is Customer customer)
                LoadOrders(customer);
            else
            {
                _lblCustomerMeta.Text = "Không tìm thấy khách hàng phù hợp với từ khóa lọc.";
                ResetSummary();
                _grid.DataSource = null;
                ShowEmptyState("Không tìm thấy khách hàng", "Hãy thử nhập tên, mã khách hàng hoặc số điện thoại khác.");
            }
        }
    }

    private void LoadOrders(Customer customer)
    {
        _lblCustomerMeta.Text = $"Khách hàng: {customer.FullName}  ·  Mã KH: {customer.CustomerCode}  ·  SĐT: {customer.Phone}  ·  Hạng thẻ: {customer.MembershipTier}  ·  Điểm: {customer.Points.ToString("N0", AppTheme.ViCulture)}";

        var orders = new SalesRepository().GetOrdersByCustomer(customer.CustomerId);
        var validOrders = orders
            .Where(o => !string.Equals(o.Status, "CANCELLED", StringComparison.OrdinalIgnoreCase))
            .ToList();

        decimal validTotalSpent = validOrders.Sum(o => o.FinalAmount);
        int validTotalBooks = validOrders.Sum(o => o.TotalItems);

        _lblTotalOrdersValue.Text = $"{orders.Count.ToString("#,##0", AppTheme.ViCulture)} đơn";
        _lblTotalSpentValue.Text = FormatVnd(validTotalSpent);
        _lblTotalBooksValue.Text = $"{validTotalBooks.ToString("#,##0", AppTheme.ViCulture)} cuốn";
        _lblGridCount.Text = $"{orders.Count.ToString("#,##0", AppTheme.ViCulture)} hóa đơn";
        _lblGridFooter.Text = orders.Count > 0
            ? $"Khách hàng {customer.FullName} · {orders.Count.ToString("#,##0", AppTheme.ViCulture)} hóa đơn · Tổng thanh toán hợp lệ: {FormatVnd(validTotalSpent)}"
            : $"Khách hàng {customer.FullName} · Chưa phát sinh hóa đơn nào";

        if (orders.Count == 0)
        {
            _grid.DataSource = null;
            ShowEmptyState(
                "Khách hàng chưa có lịch sử mua hàng",
                $"Khách hàng {customer.FullName} chưa phát sinh hóa đơn nào trong hệ thống.");
            return;
        }

        _pnlEmptyState.Visible = false;
        _grid.Visible = true;
        _grid.DataSource = orders.Select(o => new
        {
            o.OrderId,
            MaHoaDon = o.OrderCode,
            NgayMua = o.OrderDate.ToString("dd/MM/yyyy HH:mm"),
            TienHang = FormatVnd(o.TotalAmount),
            GiamGia = FormatVnd(o.DiscountAmount),
            ThanhToan = FormatVnd(o.FinalAmount),
            TrangThai = FormatOrderStatus(o.Status),
            SoLuongSach = o.TotalItems
        }).ToList();

        ConfigureGridColumns();
    }

    private void ConfigureGridColumns()
    {
        if (_grid.Columns["OrderId"] != null)
            _grid.Columns["OrderId"].Visible = false;

        if (_grid.Columns["MaHoaDon"] != null)
        {
            var col = _grid.Columns["MaHoaDon"]!;
            col.HeaderText = "Mã hóa đơn";
            col.FillWeight = 17;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        }

        if (_grid.Columns["NgayMua"] != null)
        {
            var col = _grid.Columns["NgayMua"]!;
            col.HeaderText = "Ngày mua";
            col.FillWeight = 16;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        }

        if (_grid.Columns["TienHang"] != null)
        {
            var col = _grid.Columns["TienHang"]!;
            col.HeaderText = "Tiền hàng";
            col.FillWeight = 14;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        if (_grid.Columns["GiamGia"] != null)
        {
            var col = _grid.Columns["GiamGia"]!;
            col.HeaderText = "Giảm giá";
            col.FillWeight = 12;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        if (_grid.Columns["ThanhToan"] != null)
        {
            var col = _grid.Columns["ThanhToan"]!;
            col.HeaderText = "Thanh toán";
            col.FillWeight = 15;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            col.DefaultCellStyle.Font = AppTheme.FontBold;
        }

        if (_grid.Columns["TrangThai"] != null)
        {
            var col = _grid.Columns["TrangThai"]!;
            col.HeaderText = "Trạng thái";
            col.FillWeight = 14;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        if (_grid.Columns["SoLuongSach"] != null)
        {
            var col = _grid.Columns["SoLuongSach"]!;
            col.HeaderText = "Số lượng sách";
            col.FillWeight = 12;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            col.DefaultCellStyle.Format = "N0";
        }
    }

    private void ResetSummary()
    {
        _lblTotalOrdersValue.Text = "0 đơn";
        _lblTotalSpentValue.Text = "0 ₫";
        _lblTotalBooksValue.Text = "0 cuốn";
        _lblGridCount.Text = "0 hóa đơn";
        _lblGridFooter.Text = "Chưa có dữ liệu hóa đơn cho khách hàng đang chọn";
    }

    private void ShowEmptyState(string title, string description)
    {
        _lblEmptyTitle.Text = title;
        _lblEmptyDesc.Text = description;
        _grid.Visible = false;
        _pnlEmptyState.Visible = true;
        _pnlEmptyState.BringToFront();
    }

    private static string FormatVnd(decimal amount) =>
        $"{Math.Round(amount, 0, MidpointRounding.AwayFromZero).ToString("#,##0", AppTheme.ViCulture)} ₫";

    private static string FormatOrderStatus(string status) => status?.Trim().ToUpperInvariant() switch
    {
        "COMPLETED" => "Hoàn thành",
        "PAID" => "Đã thanh toán",
        "CANCELLED" => "Đã hủy",
        "RETURNED" => "Đã hoàn trả",
        "REFUNDED" => "Đã hoàn tiền",
        _ => string.IsNullOrWhiteSpace(status) ? "Hoàn thành" : status
    };
}

using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class CustomerMembershipView : UserControl
{
    private bool _loaded;

    public CustomerMembershipView()
    {
        InitializeComponent();
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void CustomerMembershipView_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode()) return;

        SessionContext.RequirePermission(ModuleCodes.Customers, PermissionActions.View);
        AppTheme.StyleDataGridView(_grid);
        _grid.RowTemplate.Height = 42;
        _grid.ColumnHeadersHeight = 44;

        _loaded = false;
        if (_cboTier.Items.Count > 0 && _cboTier.SelectedIndex < 0)
            _cboTier.SelectedIndex = 0;

        _loaded = true;
        LoadData();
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

    private void FilterChanged(object? sender, EventArgs e)
    {
        if (_loaded && !IsInDesignMode())
            LoadData();
    }

    private void BtnRefresh_Click(object? sender, EventArgs e)
    {
        if (!IsInDesignMode())
            LoadData();
    }

    private void LoadData()
    {
        string? tier = _cboTier.SelectedItem?.ToString();
        if (string.Equals(tier, "Tất cả hạng thẻ", StringComparison.Ordinal))
            tier = "Tất cả";

        var page = new CustomerRepository().GetPaged(_txtSearch.Text, tier, 1, 500);
        var items = page.Items;

        _lblTotalCardsValue.Text = $"{items.Count.ToString("#,##0", AppTheme.ViCulture)} thẻ";
        int activeCount = items.Count(c => CustomerValidationAndTierService.IsCardActive(c.CardStatus));
        _lblActiveCardsValue.Text = $"{activeCount.ToString("#,##0", AppTheme.ViCulture)} thẻ";
        _lblTotalPointsValue.Text = $"{items.Sum(c => c.Points).ToString("#,##0", AppTheme.ViCulture)} điểm";

        decimal totalSpend = items.Sum(c => c.TotalSpent);
        _lblGridCount.Text = $"{items.Count.ToString("#,##0", AppTheme.ViCulture)} thẻ thành viên";
        _lblGridFooter.Text = items.Count > 0
            ? $"Hiển thị {items.Count.ToString("#,##0", AppTheme.ViCulture)} thẻ · Tổng chi tiêu tích lũy: {FormatVnd(totalSpend)}"
            : "Không có thẻ thành viên nào khớp điều kiện lọc hiện tại";

        if (items.Count == 0)
        {
            _grid.DataSource = null;
            _grid.Visible = false;
            _pnlEmptyState.Visible = true;
            _pnlEmptyState.BringToFront();
            return;
        }

        _pnlEmptyState.Visible = false;
        _grid.Visible = true;

        _grid.DataSource = items.Select(c => new
        {
            c.CustomerId,
            MaKH = c.CustomerCode,
            HoTen = c.FullName,
            DienThoai = c.Phone,
            DiemTichLuy = c.Points,
            TongChiTieu = FormatVnd(c.TotalSpent),
            HangThanhVien = c.MembershipTier,
            TrangThaiThe = CustomerValidationAndTierService.FormatCardStatusDisplay(c.CardStatus)
        }).ToList();

        ConfigureGridColumns();
    }

    private void ConfigureGridColumns()
    {
        if (_grid.Columns["CustomerId"] != null)
            _grid.Columns["CustomerId"].Visible = false;

        if (_grid.Columns["MaKH"] != null)
        {
            var col = _grid.Columns["MaKH"]!;
            col.HeaderText = "Mã thẻ / KH";
            col.FillWeight = 12;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        }
        if (_grid.Columns["HoTen"] != null)
        {
            var col = _grid.Columns["HoTen"]!;
            col.HeaderText = "Họ và tên";
            col.FillWeight = 22;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        }
        if (_grid.Columns["DienThoai"] != null)
        {
            var col = _grid.Columns["DienThoai"]!;
            col.HeaderText = "Số điện thoại";
            col.FillWeight = 14;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        }
        if (_grid.Columns["DiemTichLuy"] != null)
        {
            var col = _grid.Columns["DiemTichLuy"]!;
            col.HeaderText = "Điểm tích lũy";
            col.FillWeight = 13;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            col.DefaultCellStyle.Format = "N0";
        }
        if (_grid.Columns["TongChiTieu"] != null)
        {
            var col = _grid.Columns["TongChiTieu"]!;
            col.HeaderText = "Tổng chi tiêu";
            col.FillWeight = 15;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            col.DefaultCellStyle.Font = AppTheme.FontBold;
        }
        if (_grid.Columns["HangThanhVien"] != null)
        {
            var col = _grid.Columns["HangThanhVien"]!;
            col.HeaderText = "Hạng thẻ";
            col.FillWeight = 10;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        if (_grid.Columns["TrangThaiThe"] != null)
        {
            var col = _grid.Columns["TrangThaiThe"]!;
            col.HeaderText = "Trạng thái thẻ";
            col.FillWeight = 14;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
    }

    private static string FormatVnd(decimal amount) =>
        $"{Math.Round(amount, 0, MidpointRounding.AwayFromZero).ToString("#,##0", AppTheme.ViCulture)} ₫";
}

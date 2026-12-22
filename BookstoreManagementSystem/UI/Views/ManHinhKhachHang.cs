using System.Diagnostics;
using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Forms;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public sealed partial class CustomersView : UserControl
{
    private CustomerRepository? _repo;
    private int _currentPage = 1;
    private int _totalPages = 1;
    private const int PageSize = 15;
    private List<Customer> _items = new();
    private bool _initialized;
    private bool _isLoading;
    private readonly Label _loadingState;

    public CustomersView()
    {
        InitializeComponent();
        _loadingState = new Label
        {
            Text = "Đang tải danh sách khách hàng...",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = AppTheme.FontSubtitle,
            ForeColor = AppTheme.TextSecondary,
            BackColor = Color.White
        };
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void EnsureRepository()
    {
        _repo ??= new CustomerRepository();
    }

    private async void CustomersView_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(ModuleCodes.Customers, PermissionActions.View);
        EnsureRepository();

        _btnAdd.Visible = SessionContext.HasPermission(ModuleCodes.Customers, PermissionActions.Create);
        _btnNewCard.Visible = SessionContext.HasPermission(ModuleCodes.Customers, PermissionActions.Create);
        _btnEdit.Visible = SessionContext.HasPermission(ModuleCodes.Customers, PermissionActions.Update);
        _btnToggleCard.Visible = SessionContext.HasPermission(ModuleCodes.Customers, PermissionActions.Approve);
        _btnDelete.Visible = SessionContext.HasPermission(ModuleCodes.Customers, PermissionActions.Delete);
        _btnExport.Visible = SessionContext.HasPermission(ModuleCodes.Customers, PermissionActions.Export);

        _initialized = false;
        Controls.Add(_loadingState);
        _loadingState.BringToFront();
        if (_cboTier.Items.Count > 0 && _cboTier.SelectedIndex < 0)
            _cboTier.SelectedIndex = 0;

        _initialized = true;
        await LoadInitialDataAsync();
    }

    private void CardPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Control panel)
        {
            using var pen = new Pen(AppTheme.BorderColor, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }
    }

    private void FilterControl_Changed(object? sender, EventArgs e)
    {
        if (!_initialized || IsInDesignMode())
            return;

        _currentPage = 1;
        LoadData();
    }

    private void BtnPrevPage_Click(object? sender, EventArgs e)
    {
        if (_currentPage > 1)
        {
            _currentPage--;
            LoadData();
        }
    }

    private void BtnNextPage_Click(object? sender, EventArgs e)
    {
        if (_currentPage < _totalPages)
        {
            _currentPage++;
            LoadData();
        }
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var dlg = new CustomerEditForm();
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            LoadData();
            MessageBox.Show("Thêm khách hàng thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void BtnNewCard_Click(object? sender, EventArgs e)
    {
        using var dlg = new CustomerEditForm(null, isNewCardMode: true);
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            LoadData();
            MessageBox.Show($"Đã mở thẻ '{dlg.SavedCustomer.CustomerCode}' cho {dlg.SavedCustomer.FullName} (Trạng thái thẻ: Hoạt động).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        var sel = GetSelected();
        if (sel == null) return;
        using var dlg = new CustomerEditForm(sel);
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            LoadData();
            MessageBox.Show("Cập nhật khách hàng thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void BtnToggleCard_Click(object? sender, EventArgs e)
    {
        EnsureRepository();
        var sel = GetSelected();
        if (sel == null) return;
        bool currentlyActive = CustomerValidationAndTierService.IsCardActive(sel.CardStatus);
        string targetStatus = currentlyActive
            ? CustomerValidationAndTierService.CardStatusLocked
            : CustomerValidationAndTierService.CardStatusActive;
        string verb = currentlyActive ? "khóa" : "mở khóa";
        if (MessageBox.Show($"Bạn có chắc muốn {verb} thẻ thành viên của '{sel.FullName}' ({sel.CustomerCode})?", "Xác nhận trạng thái thẻ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _repo!.SetCardStatus(sel.CustomerId, targetStatus);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không thể đổi trạng thái thẻ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        EnsureRepository();
        var sel = GetSelected();
        if (sel == null) return;
        if (MessageBox.Show($"Bạn có chắc muốn xóa khách hàng '{sel.FullName}'?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _repo!.Delete(sel.CustomerId);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnExport_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = $"DanhSachKhachHang_{DateTime.Now:yyyyMMdd}.xlsx" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        var settings = new ReportSettingsRepository().GetSettings();
        ExcelExportService.ExportDataTable(ExcelExportService.FromDataGridView(_grid), "KhachHang", "DANH SÁCH KHÁCH HÀNG THÂN THIẾT", sfd.FileName, settings);
        MessageBox.Show("Xuất Excel thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private Customer? GetSelected() =>
        _grid.CurrentRow == null
            ? null
            : _items.FirstOrDefault(x => x.CustomerId == Convert.ToInt32(_grid.CurrentRow.Cells["CustomerId"].Value));

    private void LoadData()
    {
        if (IsInDesignMode()) return;
        EnsureRepository();

        var paged = _repo!.GetPaged(_txtSearch.Text, _cboTier.SelectedItem?.ToString(), _currentPage, PageSize);
        BindData(paged);
    }

    private async Task LoadInitialDataAsync()
    {
        if (_isLoading || IsDisposed)
            return;

        _isLoading = true;
        var timer = Stopwatch.StartNew();
        var repository = _repo!;
        string search = _txtSearch.Text;
        string? tier = _cboTier.SelectedItem?.ToString();
        int page = _currentPage;

        try
        {
            var paged = await StartupPerformance.MeasureAsync(
                "Customer service initial database query",
                () => Task.Run(() => repository.GetPaged(search, tier, page, PageSize)));

            if (IsDisposed || Disposing)
                return;

            BindData(paged);
            _loadingState.Visible = false;
        }
        catch (Exception ex)
        {
            StartupPerformance.RecordFailure("Customer service initial load", ex);
            if (IsDisposed || Disposing)
                return;

            _loadingState.Text = $"Không thể tải dữ liệu khách hàng:\n{ex.Message}";
            _loadingState.Visible = true;
            MessageBox.Show($"Không thể tải dữ liệu khách hàng:\n{ex.Message}", "Lỗi truy vấn", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _isLoading = false;
            StartupPerformance.Record("Customer service initial load and binding", timer.Elapsed);
        }
    }

    private void BindData(PagedResult<Customer> paged)
    {
        _items = paged.Items;

        _grid.DataSource = _items.Select(c => new
        {
            c.CustomerId,
            MaKH = c.CustomerCode,
            HoTen = c.FullName,
            GioiTinh = c.Gender,
            DienThoai = c.Phone,
            c.Email,
            DiemTichLuy = c.Points,
            TongChiTieu = $"{Math.Round(c.TotalSpent, 0, MidpointRounding.AwayFromZero).ToString("#,##0", AppTheme.ViCulture)} ₫",
            HangThe = c.MembershipTier,
            TrangThaiKH = c.Status,
            TrangThaiThe = CustomerValidationAndTierService.FormatCardStatusDisplay(c.CardStatus),
            SoDon = c.OrderCount
        }).ToList();

        if (_grid.Columns["CustomerId"] != null) _grid.Columns["CustomerId"].Visible = false;
        if (_grid.Columns["MaKH"] != null) _grid.Columns["MaKH"].HeaderText = "Mã KH";
        if (_grid.Columns["HoTen"] != null) _grid.Columns["HoTen"].HeaderText = "Họ và tên";
        if (_grid.Columns["GioiTinh"] != null) _grid.Columns["GioiTinh"].HeaderText = "Giới tính";
        if (_grid.Columns["DienThoai"] != null) _grid.Columns["DienThoai"].HeaderText = "Điện thoại";
        if (_grid.Columns["DiemTichLuy"] != null) _grid.Columns["DiemTichLuy"].HeaderText = "Điểm tích lũy";
        if (_grid.Columns["TongChiTieu"] != null) _grid.Columns["TongChiTieu"].HeaderText = "Tổng chi tiêu";
        if (_grid.Columns["HangThe"] != null) _grid.Columns["HangThe"].HeaderText = "Hạng thẻ";
        if (_grid.Columns["TrangThaiKH"] != null) _grid.Columns["TrangThaiKH"].HeaderText = "Trạng thái KH";
        if (_grid.Columns["TrangThaiThe"] != null) _grid.Columns["TrangThaiThe"].HeaderText = "Trạng thái thẻ";
        if (_grid.Columns["SoDon"] != null) _grid.Columns["SoDon"].HeaderText = "Đơn hàng";

        _currentPage = paged.PageNumber;
        _totalPages = Math.Max(1, paged.TotalPages);
        _lblPaginationInfo.Text = $"Trang {_currentPage} / {_totalPages} (Tổng {paged.TotalCount:N0} bản ghi)";
        _btnPrevPage.Enabled = _currentPage > 1;
        _btnNextPage.Enabled = _currentPage < _totalPages;
    }
}

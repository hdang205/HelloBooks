using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Forms;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public sealed partial class BooksView : UserControl
{
    private BookRepository? _bookRepo;
    private CatalogRepository? _catalogRepo;

    private int _currentPage = 1;
    private int _totalPages = 1;
    private const int PageSize = 15;
    private List<Book> _currentItems = new();
    private bool _initialized;

    public BooksView()
    {
        InitializeComponent();
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void EnsureRepositories()
    {
        _bookRepo ??= new BookRepository();
        _catalogRepo ??= new CatalogRepository();
    }

    private void BooksView_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(ModuleCodes.Books, PermissionActions.View);
        EnsureRepositories();

        _btnAdd.Visible = SessionContext.HasPermission(ModuleCodes.Books, PermissionActions.Create);
        _btnEdit.Visible = SessionContext.HasPermission(ModuleCodes.Books, PermissionActions.Update);
        _btnDelete.Visible = SessionContext.HasPermission(ModuleCodes.Books, PermissionActions.Delete);
        _btnExport.Visible = SessionContext.HasPermission(ModuleCodes.Books, PermissionActions.Export);

        _initialized = false;
        if (_cboStatus.Items.Count > 0 && _cboStatus.SelectedIndex < 0)
            _cboStatus.SelectedIndex = 0;

        LoadFilters();
        _initialized = true;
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

    private void FilterControl_Changed(object? sender, EventArgs e)
    {
        if (!_initialized || IsInDesignMode())
            return;

        _currentPage = 1;
        LoadData();
    }

    private void Grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (IsInDesignMode()) return;
        if (SessionContext.HasPermission(ModuleCodes.Books, PermissionActions.Update))
            BtnEdit_Click(null, EventArgs.Empty);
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

    private void LoadFilters()
    {
        EnsureRepositories();
        var cats = _catalogRepo!.GetCategories();
        cats.Insert(0, new Category { CategoryId = 0, CategoryName = "Tất cả danh mục" });
        _cboCategory.DisplayMember = "CategoryName";
        _cboCategory.ValueMember = "CategoryId";
        _cboCategory.DataSource = cats;
    }

    private void LoadData()
    {
        if (IsInDesignMode()) return;
        EnsureRepositories();

        try
        {
            int catId = _cboCategory.SelectedValue is int cid ? cid : 0;
            string status = _cboStatus.SelectedItem?.ToString() ?? "Tất cả";

            var paged = _bookRepo!.GetPaged(_txtSearch.Text, catId, status, _currentPage, PageSize);
            _currentItems = paged.Items;

            _grid.DataSource = _currentItems.Select(b => new
            {
                b.BookId,
                MaSach = b.BookCode,
                TenSach = b.Title,
                b.ISBN,
                DanhMuc = b.CategoryName,
                NamXB = b.PublishYear,
                NgonNgu = b.Language,
                GiaSach = b.Price.ToString("N0"),
                TongBan = b.TotalCopies,
                ConKho = b.AvailableCopies,
                KeSach = b.ShelfLocation,
                TrangThai = b.Status
            }).ToList();

            if (_grid.Columns["BookId"] != null) _grid.Columns["BookId"].Visible = false;
            SetHeader("MaSach", "Mã sách", 75);
            SetHeader("TenSach", "Tên sách", 180);
            SetHeader("DanhMuc", "Danh mục", 120);
            SetHeader("NamXB", "Năm XB", 65);
            SetHeader("NgonNgu", "Ngôn ngữ", 85);
            SetHeader("GiaSach", "Giá (VNĐ)", 85);
            SetHeader("TongBan", "Tổng SL", 65);
            SetHeader("ConKho", "Còn kho", 65);
            SetHeader("KeSach", "Vị trí kệ", 80);
            SetHeader("TrangThai", "Trạng thái", 95);

            UpdatePaginationState(paged.PageNumber, paged.TotalPages, paged.TotalCount);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tải danh sách sách: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdatePaginationState(int page, int totalPages, int totalCount)
    {
        _currentPage = page;
        _totalPages = Math.Max(1, totalPages);
        _lblPaginationInfo.Text = $"Trang {_currentPage} / {_totalPages} (Tổng {totalCount:N0} bản ghi)";
        _btnPrevPage.Enabled = _currentPage > 1;
        _btnNextPage.Enabled = _currentPage < _totalPages;
    }

    private void SetHeader(string colName, string header, int fillWeight)
    {
        if (_grid.Columns[colName] is DataGridViewColumn col)
        {
            col.HeaderText = header;
            col.FillWeight = fillWeight;
        }
    }

    private Book? GetSelectedBook()
    {
        if (_grid.CurrentRow == null) return null;
        int id = Convert.ToInt32(_grid.CurrentRow.Cells["BookId"].Value);
        return _currentItems.FirstOrDefault(x => x.BookId == id);
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var dlg = new BookEditForm();
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            LoadData();
            MessageBox.Show("Thêm sách mới thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        var book = GetSelectedBook();
        if (book == null)
        {
            MessageBox.Show("Vui lòng chọn một cuốn sách để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        using var dlg = new BookEditForm(book);
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            LoadData();
            MessageBox.Show("Cập nhật thông tin sách thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        EnsureRepositories();
        var book = GetSelectedBook();
        if (book == null)
        {
            MessageBox.Show("Vui lòng chọn sách cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (MessageBox.Show($"Bạn có chắc muốn xóa sách '{book.Title}'?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _bookRepo!.Delete(book.BookId);
            LoadData();
            MessageBox.Show("Đã xóa sách thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnExport_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = $"DanhSachSach_{DateTime.Now:yyyyMMdd}.xlsx" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        var dt = ExcelExportService.FromDataGridView(_grid);
        var settings = new ReportSettingsRepository().GetSettings();
        ExcelExportService.ExportDataTable(dt, "Sach", "DANH MỤC SÁCH CỬA HÀNG", sfd.FileName, settings);
        MessageBox.Show("Xuất file Excel thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}

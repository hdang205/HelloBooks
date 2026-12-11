using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class BookEditForm : Form
{
    private readonly Book? _existing;
    private Book _book = new();
    private BookRepository? _bookRepo;
    private CatalogRepository? _catalogRepo;
    private string? _pendingImageSourcePath;
    private bool _imageCleared;

    public BookEditForm() : this(null)
    {
    }

    public BookEditForm(Book? existing)
    {
        _existing = existing;
        InitializeComponent();
        if (existing != null)
            Text = "Cập nhật thông tin sách";
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void BookEditForm_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(
            ModuleCodes.Books,
            _existing == null ? PermissionActions.Create : PermissionActions.Update);

        _bookRepo ??= new BookRepository();
        _catalogRepo ??= new CatalogRepository();

        _book = _existing ?? new Book
        {
            BookCode = _bookRepo.GenerateNextCode(),
            PublishYear = DateTime.Today.Year,
            Language = "Tiếng Việt",
            TotalCopies = 5,
            AvailableCopies = 5
        };
        Text = _existing == null ? "Thêm sách mới" : "Cập nhật thông tin sách";

        LoadLookups();
        BindData();
    }

    private void LoadLookups()
    {
        _catalogRepo ??= new CatalogRepository();
        _cboCategory.BindingContext = new BindingContext();
        _cboCategory.DisplayMember = "CategoryName";
        _cboCategory.ValueMember = "CategoryId";
        _cboCategory.DataSource = _catalogRepo.GetCategories();
    }

    private void BtnChooseImg_Click(object? sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Chọn ảnh bìa sách",
            Filter = "Ảnh (*.png;*.jpg;*.jpeg;*.webp;*.bmp)|*.png;*.jpg;*.jpeg;*.webp;*.bmp"
        };
        if (ofd.ShowDialog() != DialogResult.OK) return;

        _pendingImageSourcePath = ofd.FileName;
        _imageCleared = false;
        UpdatePreviewImage(ofd.FileName);
    }

    private void BtnClearImg_Click(object? sender, EventArgs e)
    {
        _pendingImageSourcePath = null;
        _imageCleared = true;
        UpdatePreviewImage(null);
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void UpdatePreviewImage(string? path)
    {
        var old = _picPreview.Image;
        _picPreview.Image = BookImageHelper.CreateDisplayImage(path, _txtTitle.Text, 150, 200);
        old?.Dispose();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _picPreview.Image?.Dispose();
        _picPreview.Image = null;
        base.OnFormClosed(e);
    }

    private void BindData()
    {
        _txtCode.Text = _book.BookCode;
        _txtTitle.Text = _book.Title;
        _txtIsbn.Text = _book.ISBN ?? string.Empty;
        if (_book.CategoryId > 0) _cboCategory.SelectedValue = _book.CategoryId;
        _numYear.Value = Math.Clamp(_book.PublishYear, 1900, 2100);
        _txtLanguage.Text = _book.Language;
        _numPrice.Value = Math.Max(0, _book.Price);
        _numTotal.Value = Math.Max(1, _book.TotalCopies);
        _numAvailable.Value = Math.Clamp(_book.AvailableCopies, 0, _book.TotalCopies);
        _txtShelf.Text = _book.ShelfLocation ?? string.Empty;
        _txtDesc.Text = _book.Description ?? string.Empty;
        UpdatePreviewImage(_book.ImagePath);
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        _bookRepo ??= new BookRepository();
        if (string.IsNullOrWhiteSpace(_txtCode.Text) || string.IsNullOrWhiteSpace(_txtTitle.Text))
        {
            MessageBox.Show("Vui lòng nhập Mã sách và Tên sách.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_cboCategory.SelectedValue == null)
        {
            MessageBox.Show("Vui lòng chọn Danh mục sách.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_numAvailable.Value > _numTotal.Value)
        {
            MessageBox.Show("Số bản còn trong kho không được lớn hơn tổng số bản.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _book.BookCode = _txtCode.Text.Trim();
            _book.Title = _txtTitle.Text.Trim();
            _book.ISBN = _txtIsbn.Text.Trim();
            _book.CategoryId = Convert.ToInt32(_cboCategory.SelectedValue);
            _book.PublishYear = (int)_numYear.Value;
            _book.Language = string.IsNullOrWhiteSpace(_txtLanguage.Text) ? "Tiếng Việt" : _txtLanguage.Text.Trim();
            _book.Price = _numPrice.Value;
            _book.TotalCopies = (int)_numTotal.Value;
            _book.AvailableCopies = (int)_numAvailable.Value;
            _book.ShelfLocation = _txtShelf.Text.Trim();
            _book.Description = _txtDesc.Text.Trim();
            if (!string.IsNullOrWhiteSpace(_pendingImageSourcePath))
                _book.ImagePath = BookImageHelper.SaveBookImage(_pendingImageSourcePath, _book.BookCode);
            else if (_imageCleared)
                _book.ImagePath = null;

            _bookRepo.Save(_book);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể lưu sách: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

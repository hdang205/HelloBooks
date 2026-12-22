using System.Diagnostics;
using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Forms;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public sealed partial class SalesView : UserControl
{
    private CustomerRepository? _customerRepo;
    private CatalogRepository? _catalogRepo;
    private SalesRepository? _salesRepo;
    private ReportSettingsRepository? _settingsRepo;

    private List<Book> _availableBooks = new();
    private readonly List<SalesCartItem> _cart = new();
    private List<Customer> _customers = new();
    private SystemSettingsModel _settings = new();
    private bool _checkoutInProgress;
    private bool _initialized;
    private readonly Label _loadingState;
    private CancellationTokenSource? _bookSearchCancellation;

    public SalesView()
    {
        InitializeComponent();
        _loadingState = new Label
        {
            Text = "Đang tải dữ liệu bán hàng...",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = AppTheme.FontSubtitle,
            ForeColor = AppTheme.TextSecondary,
            BackColor = Color.White
        };
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void EnsureRepositories()
    {
        _customerRepo ??= new CustomerRepository();
        _catalogRepo ??= new CatalogRepository();
        _salesRepo ??= new SalesRepository();
        _settingsRepo ??= new ReportSettingsRepository();
    }

    private async void SalesView_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(ModuleCodes.Pos, PermissionActions.View);
        EnsureRepositories();

        _btnNewCard.Visible = SessionContext.HasPermission(ModuleCodes.Customers, PermissionActions.Create);
        _initialized = false;
        Controls.Add(_loadingState);
        _loadingState.BringToFront();
        await LoadInitialDataAsync();
    }

    private void SalesView_Disposed(object? sender, EventArgs e)
    {
        _bookSearchCancellation?.Cancel();
        ClearBookCards();
    }

    private void CardPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Control panel)
        {
            using var pen = new Pen(AppTheme.BorderColor, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }
    }

    private async void BookFilter_Changed(object? sender, EventArgs e)
    {
        if (!_initialized || IsInDesignMode())
            return;

        await LoadAvailableBooksAsync(debounce: true);
    }

    private void CboCustomer_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_initialized || IsInDesignMode())
            return;

        UpdateCustomerPointsLabel(refreshFromDb: true);
        RecalculateTotals();
    }

    private void TxtCustomerSearch_TextChanged(object? sender, EventArgs e)
    {
        if (!_initialized || IsInDesignMode())
            return;

        int? currentId = _cboCustomer.SelectedValue is int id ? id : null;
        ApplyCustomerSearchFilter(currentId);
    }

    private void GridCart_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_initialized || IsInDesignMode())
            return;

        if (_gridCart.CurrentRow?.Cells["BookId"].Value != null &&
            int.TryParse(_gridCart.CurrentRow.Cells["BookId"].Value.ToString(), out int bookId))
        {
            var book = _availableBooks.FirstOrDefault(b => b.BookId == bookId);
            if (book != null)
            {
                ShowSelectedBookStock(book);
                return;
            }
        }
        ShowSelectedBookStock(null);
    }

    private void ChkUsePoints_CheckedChanged(object? sender, EventArgs e)
    {
        if (!_initialized || IsInDesignMode())
            return;

        RecalculateTotals();
    }

    private void BtnDecreaseQty_Click(object? sender, EventArgs e)
    {
        AdjustSelectedCartQuantity(-1);
    }

    private void BtnIncreaseQty_Click(object? sender, EventArgs e)
    {
        AdjustSelectedCartQuantity(1);
    }

    private void BtnRemoveItem_Click(object? sender, EventArgs e)
    {
        if (_gridCart.SelectedRows.Count == 0)
        {
            MessageBox.Show("Vui lòng chọn sách cần xóa khỏi giỏ hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var bookIds = _gridCart.SelectedRows
            .Cast<DataGridViewRow>()
            .Select(row => Convert.ToInt32(row.Cells["BookId"].Value))
            .ToHashSet();
        string message = bookIds.Count == 1
            ? "Bạn có chắc muốn xóa sách đã chọn khỏi giỏ hàng?"
            : $"Bạn có chắc muốn xóa {bookIds.Count} sách đã chọn khỏi giỏ hàng?";
        if (MessageBox.Show(message, "Xác nhận xóa sách", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        _cart.RemoveAll(c => bookIds.Contains(c.BookId));
        RefreshCartGrid();
    }

    private void GridCart_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        e.ThrowException = false;
        MessageBox.Show("Số lượng phải là số nguyên hợp lệ.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private async Task LoadInitialDataAsync(bool afterCheckout = false)
    {
        if (IsInDesignMode()) return;
        EnsureRepositories();

        _initialized = false;
        var timer = Stopwatch.StartNew();
        _loadingState.Text = "Đang tải dữ liệu bán hàng...";
        _loadingState.Visible = true;
        _loadingState.BringToFront();
        _txtCustomerSearch.Text = string.Empty;

        var customerRepository = _customerRepo!;
        var catalogRepository = _catalogRepo!;
        var salesRepository = _salesRepo!;
        var settingsRepository = _settingsRepo!;
        string bookSearch = _txtBookSearch.Text;

        try
        {
            var data = await StartupPerformance.MeasureAsync(
                "POS initial database queries",
                () => Task.Run(() =>
                {
                    var settings = settingsRepository.GetSettings();
                    var customers = customerRepository.GetAllActive();
                    var categories = catalogRepository.GetCategories();
                    var books = salesRepository.GetBooksForSales(bookSearch);
                    return (Settings: settings, Customers: customers, Categories: categories, Books: books);
                }));

            if (IsDisposed || Disposing)
                return;

            _settings = data.Settings;
            _customers = data.Customers;

            var categories = data.Categories;
            categories.Insert(0, new Category { CategoryId = 0, CategoryName = "Tất cả danh mục" });
            _cboCategory.BindingContext = new BindingContext();
            _cboCategory.DisplayMember = "CategoryName";
            _cboCategory.ValueMember = "CategoryId";
            _cboCategory.DataSource = categories;

            ApplyCustomerSearchFilter(0);
            DisplayAvailableBooks(data.Books);
            RefreshCartGrid();
            UpdateCustomerPointsLabel(refreshFromDb: false);
            ShowSelectedBookStock(null);
            _initialized = true;
            _loadingState.Visible = false;
        }
        catch (Exception ex)
        {
            StartupPerformance.RecordFailure("POS initial load", ex);
            if (IsDisposed || Disposing)
                return;

            string message = afterCheckout
                ? $"Đơn hàng đã thanh toán nhưng không thể tải lại danh sách sách:\n{ex.Message}"
                : $"Không thể tải dữ liệu bán hàng:\n{ex.Message}";
            _loadingState.Text = message;
            _loadingState.Visible = true;
            MessageBox.Show(message, afterCheckout ? "Cảnh báo" : "Lỗi truy vấn", MessageBoxButtons.OK,
                afterCheckout ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
        }
        finally
        {
            StartupPerformance.Record(afterCheckout ? "POS refresh after checkout" : "POS initial load and binding", timer.Elapsed);
        }
    }

    private void LoadCustomersCombo(int selectCustomerId)
    {
        if (IsInDesignMode()) return;
        EnsureRepositories();

        _customers = _customerRepo!.GetAllActive();
        ApplyCustomerSearchFilter(selectCustomerId);
    }

    private void ApplyCustomerSearchFilter(int? selectCustomerId = null)
    {
        if (IsInDesignMode()) return;

        string kw = _txtCustomerSearch.Text.Trim();
        var filtered = string.IsNullOrEmpty(kw)
            ? _customers
            : _customers.Where(c =>
                c.FullName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                c.Phone.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                c.CustomerCode.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

        var guestRow = new[] { new { CustomerId = 0, Display = "Khách lẻ – Khách vãng lai" } };
        var memberRows = filtered.Select(c => new
        {
            c.CustomerId,
            Display = $"{c.FullName} · {c.Phone} ({c.CustomerCode}) [{c.MembershipTier}]"
        });

        var options = string.IsNullOrEmpty(kw)
            ? guestRow.Concat(memberRows).ToList()
            : memberRows.Concat(guestRow).ToList();

        bool prevInit = _initialized;
        _initialized = false;
        _cboCustomer.DisplayMember = "Display";
        _cboCustomer.ValueMember = "CustomerId";
        _cboCustomer.DataSource = options;

        if (selectCustomerId.HasValue && filtered.Any(c => c.CustomerId == selectCustomerId.Value))
            _cboCustomer.SelectedValue = selectCustomerId.Value;
        else if (!string.IsNullOrEmpty(kw) && filtered.Count > 0)
            _cboCustomer.SelectedValue = filtered[0].CustomerId;
        else
            _cboCustomer.SelectedValue = 0;

        _initialized = prevInit;
        UpdateCustomerPointsLabel(refreshFromDb: true);
        RecalculateTotals();
    }

    private void BtnQuickNewCustomerCard_Click(object? sender, EventArgs e)
    {
        using var dlg = new CustomerEditForm(null, isNewCardMode: true);
        if (dlg.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        _txtCustomerSearch.Text = string.Empty;
        LoadCustomersCombo(dlg.SavedCustomerId);
        MessageBox.Show(
            $"Đã mở thẻ khách hàng '{dlg.SavedCustomer.CustomerCode} - {dlg.SavedCustomer.FullName}' (Trạng thái: Hoạt động) và chọn cho hóa đơn hiện tại.",
            "Mở thẻ thành công",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void ClearBookCards()
    {
        foreach (Control c in _bookCardsPanel.Controls)
        {
            foreach (var pb in c.Controls.OfType<PictureBox>())
            {
                pb.Image?.Dispose();
                pb.Image = null;
            }
            c.Dispose();
        }
        _bookCardsPanel.Controls.Clear();
    }

    private async Task LoadAvailableBooksAsync(bool debounce = false)
    {
        if (IsInDesignMode() || IsDisposed) return;
        EnsureRepositories();

        var cancellation = new CancellationTokenSource();
        var previous = _bookSearchCancellation;
        _bookSearchCancellation = cancellation;
        previous?.Cancel();

        string keyword = _txtBookSearch.Text;
        var salesRepository = _salesRepo!;
        try
        {
            if (debounce)
                await Task.Delay(250, cancellation.Token);

            var books = await Task.Run(
                () => salesRepository.GetBooksForSales(keyword),
                cancellation.Token);

            if (cancellation.IsCancellationRequested || IsDisposed || Disposing)
                return;

            DisplayAvailableBooks(books);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            StartupPerformance.RecordFailure("POS book search", ex);
            if (!IsDisposed && !Disposing)
                MessageBox.Show($"Không thể tải danh sách sách:\n{ex.Message}", "Lỗi truy vấn", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (ReferenceEquals(_bookSearchCancellation, cancellation))
                _bookSearchCancellation = null;
            cancellation.Dispose();
        }
    }

    private void DisplayAvailableBooks(List<Book> books)
    {
        _availableBooks = books;
        int selectedCatId = _cboCategory.SelectedValue is int cid ? cid : 0;
        var filtered = selectedCatId > 0
            ? _availableBooks.Where(b => b.CategoryId == selectedCatId).ToList()
            : _availableBooks;

        _bookCardsPanel.SuspendLayout();
        ClearBookCards();

        if (filtered.Count == 0)
        {
            _bookCardsPanel.Controls.Add(new Label
            {
                Text = "Không tìm thấy sách phù hợp còn trong kho.",
                Font = AppTheme.FontRegular,
                ForeColor = AppTheme.TextSecondary,
                AutoSize = true,
                Padding = new Padding(12)
            });
        }
        else
        {
            foreach (var book in filtered)
            {
                _bookCardsPanel.Controls.Add(CreateBookCard(book));
            }
        }

        _bookCardsPanel.ResumeLayout(true);
    }

    private Panel CreateBookCard(Book book)
    {
        var card = new Panel
        {
            Width = 176,
            Height = 278,
            BackColor = Color.White,
            Margin = new Padding(6),
            Cursor = Cursors.Hand
        };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(AppTheme.BorderColor, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        var pic = new PictureBox
        {
            Location = new Point(12, 10),
            Size = new Size(152, 136),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = AppTheme.ContentBg,
            Image = BookImageHelper.CreateDisplayImage(book.ImagePath, book.Title, 152, 136),
            Cursor = Cursors.Hand
        };

        var lblTitle = new Label
        {
            Text = book.Title,
            UseMnemonic = false,
            Font = AppTheme.FontBold,
            ForeColor = AppTheme.TextPrimary,
            Location = new Point(10, 152),
            Size = new Size(156, 36),
            AutoEllipsis = true
        };

        var lblMeta = new Label
        {
            Text = $"{book.BookCode} · Tồn: {book.AvailableCopies}",
            UseMnemonic = false,
            Font = AppTheme.FontSmall,
            ForeColor = book.AvailableCopies <= 5 ? AppTheme.WarningPeach : AppTheme.TextSecondary,
            Location = new Point(10, 190),
            Size = new Size(156, 18),
            AutoEllipsis = true
        };

        var lblPrice = new Label
        {
            Text = $"{book.Price:N0} đ",
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = AppTheme.PrimaryRose,
            Location = new Point(10, 210),
            Size = new Size(156, 22)
        };

        var btnAdd = AppTheme.CreatePrimaryButton("+ Thêm vào giỏ", 156);
        btnAdd.Height = 30;
        btnAdd.Location = new Point(10, 238);
        btnAdd.Click += (_, _) => AddBookToCart(book);

        pic.Click += (_, _) => AddBookToCart(book);
        card.Click += (_, _) => ShowSelectedBookStock(book);
        lblTitle.Click += (_, _) => ShowSelectedBookStock(book);
        lblMeta.Click += (_, _) => ShowSelectedBookStock(book);
        card.DoubleClick += (_, _) => AddBookToCart(book);
        lblTitle.DoubleClick += (_, _) => AddBookToCart(book);

        card.Controls.AddRange(new Control[] { pic, lblTitle, lblMeta, lblPrice, btnAdd });
        return card;
    }

    private void ShowSelectedBookStock(Book? book)
    {
        if (book == null)
        {
            _lblSelectedBookStock.ForeColor = AppTheme.TextSecondary;
            _lblSelectedBookStock.Text = "Tồn kho sản phẩm đang chọn: Chưa chọn sản phẩm";
            return;
        }

        _lblSelectedBookStock.ForeColor = book.AvailableCopies <= 5 ? AppTheme.WarningPeach : AppTheme.TextPrimary;
        _lblSelectedBookStock.Text = $"Tồn kho '{book.Title}': còn {book.AvailableCopies:N0} cuốn";
    }

    private Book? ResolveLatestBook(int bookId)
    {
        EnsureRepositories();
        var fresh = _salesRepo!.GetBooksForSales(null).FirstOrDefault(b => b.BookId == bookId);
        if (fresh != null)
        {
            int idx = _availableBooks.FindIndex(b => b.BookId == bookId);
            if (idx >= 0) _availableBooks[idx] = fresh;
            return fresh;
        }
        return _availableBooks.FirstOrDefault(b => b.BookId == bookId);
    }

    private void AddBookToCart(Book book)
    {
        Book currentBook = ResolveLatestBook(book.BookId) ?? book;
        ShowSelectedBookStock(currentBook);

        if (currentBook.AvailableCopies <= 0)
        {
            MessageBox.Show($"Sản phẩm '{currentBook.Title}' hiện đã hết hàng trong kho.", "Không đủ tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var existing = _cart.FirstOrDefault(c => c.BookId == currentBook.BookId);
        if (existing != null)
        {
            if (existing.Quantity + 1 > currentBook.AvailableCopies)
            {
                MessageBox.Show(
                    $"Số lượng đặt mua ({existing.Quantity + 1}) cho '{currentBook.Title}' vượt quá số lượng tồn kho khả dụng ({currentBook.AvailableCopies} cuốn).",
                    "Vượt quá tồn kho",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            existing.Quantity++;
        }
        else
        {
            _cart.Add(new SalesCartItem
            {
                BookId = currentBook.BookId,
                BookCode = currentBook.BookCode,
                Title = currentBook.Title,
                UnitPrice = currentBook.Price,
                Quantity = 1
            });
        }
        RefreshCartGrid(currentBook.BookId);
    }

    private void AdjustSelectedCartQuantity(int delta)
    {
        if (_gridCart.CurrentRow == null || _gridCart.CurrentRow.Cells["BookId"].Value == null)
        {
            MessageBox.Show("Vui lòng chọn sách trong giỏ hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int bookId = Convert.ToInt32(_gridCart.CurrentRow.Cells["BookId"].Value);
        var item = _cart.FirstOrDefault(c => c.BookId == bookId);
        if (item == null) return;

        int newQty = item.Quantity + delta;
        if (newQty <= 0)
        {
            if (MessageBox.Show($"Số lượng sách '{item.Title}' về 0. Bạn muốn xóa khỏi giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _cart.Remove(item);
                RefreshCartGrid();
            }
            return;
        }

        var book = ResolveLatestBook(bookId);
        if (book != null) ShowSelectedBookStock(book);
        if (delta > 0 && (book == null || newQty > book.AvailableCopies))
        {
            int available = book?.AvailableCopies ?? 0;
            MessageBox.Show(
                $"Số lượng đặt mua ({newQty}) vượt quá số lượng tồn kho khả dụng ({available} cuốn).",
                "Vượt quá tồn kho",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        item.Quantity = newQty;
        RefreshCartGrid(bookId);
    }

    private void GridCart_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || _gridCart.Columns[e.ColumnIndex].Name != "SoLuong")
            return;

        var row = _gridCart.Rows[e.RowIndex];
        if (row.Cells["BookId"].Value == null) return;
        int bookId = Convert.ToInt32(row.Cells["BookId"].Value);
        var item = _cart.FirstOrDefault(c => c.BookId == bookId);
        if (item == null) return;

        string? raw = row.Cells["SoLuong"].Value?.ToString();
        if (!int.TryParse(raw, out int parsedQty) || parsedQty <= 0)
        {
            MessageBox.Show("Số lượng phải là số nguyên lớn hơn 0.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            RefreshCartGrid(bookId);
            return;
        }

        var book = ResolveLatestBook(bookId);
        if (book != null) ShowSelectedBookStock(book);
        if (book == null || parsedQty > book.AvailableCopies)
        {
            int available = book?.AvailableCopies ?? 0;
            MessageBox.Show(
                $"Số lượng đặt mua ({parsedQty}) vượt quá số lượng tồn kho khả dụng ({available} cuốn).",
                "Vượt quá tồn kho",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            RefreshCartGrid(bookId);
            return;
        }

        item.Quantity = parsedQty;
        if (IsHandleCreated)
            BeginInvoke(() => RefreshCartGrid(bookId));
        else
            RefreshCartGrid(bookId);
    }

    private sealed class CartGridRow
    {
        public int BookId { get; set; }
        public string MaSach { get; set; } = string.Empty;
        public string TenSach { get; set; } = string.Empty;
        public decimal DonGia { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien { get; set; }
    }

    private void RefreshCartGrid(int? selectBookId = null)
    {
        _gridCart.DataSource = _cart.Select(c => new CartGridRow
        {
            BookId = c.BookId,
            MaSach = c.BookCode,
            TenSach = c.Title,
            DonGia = c.UnitPrice,
            SoLuong = c.Quantity,
            ThanhTien = c.TotalPrice
        }).ToList();

        if (_gridCart.Columns["BookId"] != null) _gridCart.Columns["BookId"].Visible = false;
        if (_gridCart.Columns["MaSach"] != null) { _gridCart.Columns["MaSach"].HeaderText = "Mã sách"; _gridCart.Columns["MaSach"].ReadOnly = true; }
        if (_gridCart.Columns["TenSach"] != null) { _gridCart.Columns["TenSach"].HeaderText = "Tên sách"; _gridCart.Columns["TenSach"].ReadOnly = true; }
        if (_gridCart.Columns["DonGia"] != null) { _gridCart.Columns["DonGia"].HeaderText = "Đơn giá"; _gridCart.Columns["DonGia"].DefaultCellStyle.Format = "N0"; _gridCart.Columns["DonGia"].ReadOnly = true; }
        if (_gridCart.Columns["SoLuong"] != null) { _gridCart.Columns["SoLuong"].HeaderText = "SL"; _gridCart.Columns["SoLuong"].ReadOnly = false; }
        if (_gridCart.Columns["ThanhTien"] != null) { _gridCart.Columns["ThanhTien"].HeaderText = "Thành tiền"; _gridCart.Columns["ThanhTien"].DefaultCellStyle.Format = "N0"; _gridCart.Columns["ThanhTien"].ReadOnly = true; }

        if (selectBookId.HasValue)
        {
            foreach (DataGridViewRow row in _gridCart.Rows)
            {
                if (row.Cells["BookId"].Value != null && Convert.ToInt32(row.Cells["BookId"].Value) == selectBookId.Value)
                {
                    row.Selected = true;
                    _gridCart.CurrentCell = row.Cells["SoLuong"];
                    break;
                }
            }
        }

        RecalculateTotals();
    }

    private Customer? GetSelectedCustomer(bool refreshFromDb = false)
    {
        if (_cboCustomer.SelectedValue is not int id || id == 0) return null;
        if (refreshFromDb && !IsInDesignMode())
        {
            EnsureRepositories();
            var fresh = _customerRepo!.GetById(id);
            if (fresh != null)
            {
                int idx = _customers.FindIndex(c => c.CustomerId == id);
                if (idx >= 0) _customers[idx] = fresh;
                else _customers.Add(fresh);
                return fresh;
            }
        }
        return _customers.FirstOrDefault(c => c.CustomerId == id);
    }

    private void UpdateCustomerPointsLabel(bool refreshFromDb = false)
    {
        var cust = GetSelectedCustomer(refreshFromDb);
        if (cust == null)
        {
            if (_chkUsePoints.Checked)
                _chkUsePoints.Checked = false;
            _chkUsePoints.Enabled = false;
            _lblCustomerPoints.Text = "Khách lẻ – Khách vãng lai | Không tích điểm";
            return;
        }

        if (!CustomerValidationAndTierService.IsCardActive(cust.CardStatus))
        {
            if (_chkUsePoints.Checked)
                _chkUsePoints.Checked = false;
            _chkUsePoints.Enabled = false;
            _lblCustomerPoints.Text = $"{cust.FullName} · {cust.Phone} · Điểm: {cust.Points:N0} (Thẻ ĐANG KHÓA)";
            return;
        }

        if (cust.Points <= 0 && _chkUsePoints.Checked)
            _chkUsePoints.Checked = false;
        _chkUsePoints.Enabled = cust.Points > 0;
        _lblCustomerPoints.Text = $"{cust.FullName} · {cust.Phone} · Điểm: {cust.Points:N0} ({cust.MembershipTier})";
    }

    private void RecalculateTotals()
    {
        decimal total = _cart.Sum(c => c.TotalPrice);
        decimal discount = CalculateDiscount(total, GetSelectedCustomer(), out _);

        decimal final = total - discount;
        _lblTotalAmount.Text = $"Tổng tiền hàng: {total:N0} đ";
        _lblDiscount.Text = $"Giảm giá tích điểm: -{discount:N0} đ";
        _lblFinalAmount.Text = $"Thanh toán: {final:N0} đ";
    }

    private decimal CalculateDiscount(decimal total, Customer? customer, out int pointsUsed)
    {
        pointsUsed = 0;
        if (!_chkUsePoints.Checked ||
            customer == null ||
            !CustomerValidationAndTierService.IsCardActive(customer.CardStatus) ||
            customer.Points <= 0 ||
            _settings.PointRedeemValue <= 0 ||
            total <= 0)
            return 0;

        int maxPointsByTotal = (int)Math.Floor(total / _settings.PointRedeemValue);
        pointsUsed = Math.Min(customer.Points, maxPointsByTotal);
        return pointsUsed * _settings.PointRedeemValue;
    }

    private async void BtnCheckout_Click(object? sender, EventArgs e)
    {
        if (_checkoutInProgress) return;
        _checkoutInProgress = true;
        if (sender is Button checkoutButton) checkoutButton.Enabled = false;

        try
        {
            await CompleteCheckoutAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể mở quy trình thanh toán:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _checkoutInProgress = false;
            if (sender is Button button && !button.IsDisposed) button.Enabled = true;
        }
    }

    private async Task CompleteCheckoutAsync()
    {
        EnsureRepositories();
        if (_cart.Count == 0)
        {
            MessageBox.Show("Giỏ hàng đang trống.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Refresh latest stock from DB before opening payment dialog so insufficient stock is caught before payment.
        var latestBooks = _salesRepo!.GetBooksForSales(null).ToDictionary(b => b.BookId);
        foreach (var item in _cart)
        {
            if (!latestBooks.TryGetValue(item.BookId, out var latestBook) || item.Quantity > latestBook.AvailableCopies)
            {
                int available = latestBook?.AvailableCopies ?? 0;
                MessageBox.Show($"Sách '{item.Title}' chỉ còn {available} cuốn trong kho.", "Không đủ tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await LoadAvailableBooksAsync();
                return;
            }
        }

        var selectedCust = GetSelectedCustomer();
        var cust = selectedCust != null ? _customerRepo!.GetById(selectedCust.CustomerId) : null;
        if (selectedCust != null && (cust == null || !string.Equals(cust.Status, CustomerValidationAndTierService.CustomerStatusActive, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show("Khách hàng đã ngừng giao dịch hoặc không còn tồn tại. Vui lòng chọn lại khách hàng.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            LoadCustomersCombo(0);
            return;
        }

        _settings = _settingsRepo!.GetSettings();
        decimal total = _cart.Sum(c => c.TotalPrice);
        decimal discount = CalculateDiscount(total, cust, out int pointsUsed);

        decimal final = total - discount;
        int pointsEarned = cust != null && CustomerValidationAndTierService.IsCardActive(cust.CardStatus) && _settings.PointEarnRate > 0
            ? (int)(final / _settings.PointEarnRate)
            : 0;
        string orderCode = $"HD{DateTime.Now:yyMMddHHmmss}{Guid.NewGuid():N}"[..18].ToUpperInvariant();

        using var paymentDialog = new PaymentDialog(
            orderCode,
            cust,
            _cart.ToList(),
            total,
            discount,
            final,
            pointsUsed,
            _settings);
        if (paymentDialog.ShowDialog(FindForm()) != DialogResult.OK || paymentDialog.Confirmation == null)
            return;

        try
        {
            int staffUserId = SessionContext.CurrentUser?.UserId
                ?? throw new InvalidOperationException("Không xác định được nhân viên đang đăng nhập.");
            PaymentConfirmation confirmation = paymentDialog.Confirmation;
            _salesRepo.CreateOrder(
                orderCode,
                cust?.CustomerId,
                staffUserId,
                total,
                discount,
                final,
                pointsEarned,
                pointsUsed,
                _txtNotes.Text,
                confirmation.PaymentMethod,
                confirmation.AmountReceived,
                confirmation.TransactionReference,
                _cart);

            var summary = new OrderSummary
            {
                OrderCode = orderCode,
                CustomerId = cust?.CustomerId,
                CustomerCode = cust?.CustomerCode ?? "KHLE",
                CustomerName = cust?.FullName ?? "Khách lẻ",
                CustomerPhone = cust?.Phone ?? string.Empty,
                OrderDate = DateTime.Now,
                TotalAmount = total,
                DiscountAmount = discount,
                FinalAmount = final,
                PointsEarned = pointsEarned,
                PointsUsed = pointsUsed,
                PaymentMethod = confirmation.PaymentMethod,
                PaymentStatus = "PAID",
                AmountReceived = confirmation.AmountReceived,
                ChangeAmount = confirmation.ChangeAmount,
                PaymentDate = DateTime.Now
            };
            var details = _cart.Select(c => new OrderDetailItem
            {
                BookCode = c.BookCode,
                BookTitle = c.Title,
                UnitPrice = c.UnitPrice,
                Quantity = c.Quantity,
                TotalPrice = c.TotalPrice
            }).ToList();

            _cart.Clear();
            _txtNotes.Clear();
            _chkUsePoints.Checked = false;
            RefreshCartGrid();
            await LoadInitialDataAsync(afterCheckout: true);
            MessageBox.Show($"Thanh toán đơn hàng '{orderCode}' thành công.\nTích lũy: +{pointsEarned} điểm.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            using var sfd = new SaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = $"HoaDon_{orderCode}.pdf" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    PdfExportService.ExportOrderInvoicePdf(summary, details, _settings, sfd.FileName);
                    MessageBox.Show("Xuất hóa đơn PDF thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Đơn hàng đã lưu nhưng không thể xuất PDF:\n{ex.Message}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể thanh toán đơn hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

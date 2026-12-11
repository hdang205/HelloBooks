using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class StockExportCreateForm : Form
{
    private WarehouseRepository? _repo;
    private readonly List<StockExportDetailItem> _lines = new();
    private List<Book> _books = new();

    public StockExportCreateForm()
    {
        InitializeComponent();
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void StockExportCreateForm_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(ModuleCodes.WarehouseExports, PermissionActions.Create);
        _repo ??= new WarehouseRepository();

        if (_cboType.Items.Count > 0 && _cboType.SelectedIndex < 0)
            _cboType.SelectedIndex = 0;

        _books = _repo.GetAllBooksSnapshot().Where(b => b.AvailableCopies > 0).ToList();
        _cboBook.BindingContext = new BindingContext();
        _cboBook.DisplayMember = "Title";
        _cboBook.ValueMember = "BookId";
        _cboBook.DataSource = _books;
    }

    private void CardPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Control panel)
        {
            using var pen = new Pen(AppTheme.BorderColor, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }
    }

    private void BtnAdd_Click(object? sender, EventArgs e) => AddLine();
    private void BtnDel_Click(object? sender, EventArgs e) => RemoveLine();
    private void BtnSave_Click(object? sender, EventArgs e) => SaveExport();

    private void AddLine()
    {
        if (_cboBook.SelectedItem is not Book b) return;
        int qty = (int)_numQty.Value;
        var existing = _lines.FirstOrDefault(x => x.BookId == b.BookId);
        int newQty = qty + (existing?.Quantity ?? 0);
        if (newQty > b.AvailableCopies)
        {
            MessageBox.Show($"Tồn kho '{b.Title}' chỉ còn {b.AvailableCopies} cuốn.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (existing != null)
        {
            existing.Quantity = newQty;
            existing.TotalValue = existing.Quantity * existing.UnitValue;
        }
        else
        {
            _lines.Add(new StockExportDetailItem
            {
                BookId = b.BookId,
                BookCode = b.BookCode,
                BookTitle = b.Title,
                Quantity = qty,
                UnitValue = b.Price,
                TotalValue = qty * b.Price
            });
        }
        RefreshGrid();
    }

    private void RemoveLine()
    {
        if (_gridLines.CurrentRow == null) return;
        int bookId = Convert.ToInt32(_gridLines.CurrentRow.Cells["BookId"].Value);
        _lines.RemoveAll(x => x.BookId == bookId);
        RefreshGrid();
    }

    private void RefreshGrid()
    {
        _gridLines.DataSource = _lines.Select(x => new
        {
            x.BookId,
            MaSach = x.BookCode,
            TenSach = x.BookTitle,
            SoLuong = x.Quantity,
            GiaTriUocTinh = x.TotalValue.ToString("N0")
        }).ToList();
        if (_gridLines.Columns["BookId"] != null) _gridLines.Columns["BookId"].Visible = false;
        _lblSummary.Text = $"Tổng SL xuất: {_lines.Sum(x => x.Quantity):N0}   |   Giá trị ước tính: {_lines.Sum(x => x.TotalValue):N0} đ";
    }

    private void SaveExport()
    {
        _repo ??= new WarehouseRepository();
        if (_lines.Count == 0)
        {
            MessageBox.Show("Vui lòng thêm ít nhất một sách.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            string code = _repo.CreateStockExport(_cboType.SelectedItem?.ToString() ?? "Khác", _dtpDate.Value, _txtReason.Text, _lines);
            MessageBox.Show($"Đã lập phiếu xuất '{code}' và cập nhật giảm tồn kho.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi lập phiếu xuất: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

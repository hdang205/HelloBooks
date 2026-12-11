using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class PurchaseImportCreateForm : Form
{
    private WarehouseRepository? _repo;
    private readonly List<PurchaseImportDetailItem> _lines = new();
    private List<Book> _books = new();

    public PurchaseImportCreateForm()
    {
        InitializeComponent();
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void PurchaseImportCreateForm_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(ModuleCodes.WarehouseImports, PermissionActions.Create);
        _repo ??= new WarehouseRepository();
        _dtpDueDate.Value = DateTime.Today.AddDays(30);
        LoadLookups();
    }

    private void CardPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Control panel)
        {
            using var pen = new Pen(AppTheme.BorderColor, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }
    }

    private void CboBook_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (IsInDesignMode()) return;
        if (_cboBook.SelectedItem is Book b)
            _numCost.Value = Math.Clamp(Math.Round(b.Price * 0.7m, 0), 0, 50_000_000);
    }

    private void BtnAddLine_Click(object? sender, EventArgs e) => AddLine();
    private void BtnRemoveLine_Click(object? sender, EventArgs e) => RemoveSelectedLine();
    private void BtnSave_Click(object? sender, EventArgs e) => SaveImport();

    private void LoadLookups()
    {
        _repo ??= new WarehouseRepository();
        var suppliers = _repo.GetSuppliers(activeOnly: true);
        _cboSupplier.BindingContext = new BindingContext();
        _cboSupplier.DisplayMember = "SupplierName";
        _cboSupplier.ValueMember = "SupplierId";
        _cboSupplier.DataSource = suppliers;

        _books = _repo.GetAllBooksSnapshot();
        _cboBook.BindingContext = new BindingContext();
        _cboBook.DisplayMember = "Title";
        _cboBook.ValueMember = "BookId";
        _cboBook.DataSource = _books;
    }

    private void AddLine()
    {
        if (_cboBook.SelectedItem is not Book b) return;
        int qty = (int)_numQty.Value;
        decimal cost = _numCost.Value;

        var existing = _lines.FirstOrDefault(x => x.BookId == b.BookId);
        if (existing != null)
        {
            existing.Quantity += qty;
            existing.UnitCost = cost;
            existing.TotalCost = existing.Quantity * existing.UnitCost;
        }
        else
        {
            _lines.Add(new PurchaseImportDetailItem
            {
                BookId = b.BookId,
                BookCode = b.BookCode,
                BookTitle = b.Title,
                Quantity = qty,
                UnitCost = cost,
                TotalCost = qty * cost
            });
        }
        RefreshGrid();
    }

    private void RemoveSelectedLine()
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
            DonGiaNhap = x.UnitCost.ToString("N0"),
            ThanhTien = x.TotalCost.ToString("N0")
        }).ToList();

        if (_gridLines.Columns["BookId"] != null) _gridLines.Columns["BookId"].Visible = false;
        if (_gridLines.Columns["MaSach"] != null) _gridLines.Columns["MaSach"].HeaderText = "Mã sách";
        if (_gridLines.Columns["TenSach"] != null) _gridLines.Columns["TenSach"].HeaderText = "Tên sách";
        if (_gridLines.Columns["SoLuong"] != null) _gridLines.Columns["SoLuong"].HeaderText = "Số lượng";
        if (_gridLines.Columns["DonGiaNhap"] != null) _gridLines.Columns["DonGiaNhap"].HeaderText = "Đơn giá nhập";
        if (_gridLines.Columns["ThanhTien"] != null) _gridLines.Columns["ThanhTien"].HeaderText = "Thành tiền";

        _lblTotal.Text = $"Tổng tiền nhập: {_lines.Sum(x => x.TotalCost):N0} đ";
    }

    private void SaveImport()
    {
        _repo ??= new WarehouseRepository();
        if (_cboSupplier.SelectedItem is not Supplier sup)
        {
            MessageBox.Show("Vui lòng chọn Nhà cung cấp.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_lines.Count == 0)
        {
            MessageBox.Show("Vui lòng thêm ít nhất 1 sách vào phiếu nhập.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            string code = _repo.CreatePurchaseImport(sup.SupplierId, _dtpDate.Value, _dtpDueDate.Value.Date, _txtNotes.Text, _lines);
            MessageBox.Show(
                $"Đã lập phiếu nhập '{code}'.\nTồn kho sách đã được cập nhật và công nợ NCC được ghi nhận ở trạng thái CHƯA THANH TOÁN.",
                "Thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi lập phiếu nhập: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

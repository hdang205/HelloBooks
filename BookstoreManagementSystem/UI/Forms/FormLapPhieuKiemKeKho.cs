using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class StockAuditCreateForm : Form
{
    private WarehouseRepository? _repo;
    private List<AuditEditRow> _rows = new();

    public StockAuditCreateForm()
    {
        InitializeComponent();
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void StockAuditCreateForm_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(ModuleCodes.WarehouseAudits, PermissionActions.Create);
        _repo ??= new WarehouseRepository();

        _chkApply.Enabled = SessionContext.HasPermission(ModuleCodes.WarehouseAudits, PermissionActions.Approve);

        _rows = _repo.GetAllBooksSnapshot()
            .Select(b => new AuditEditRow
            {
                BookId = b.BookId,
                BookCode = b.BookCode,
                BookTitle = b.Title,
                SystemQuantity = b.AvailableCopies,
                ActualQuantity = b.AvailableCopies
            }).ToList();

        _grid.Columns.Clear();
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(AuditEditRow.BookCode), HeaderText = "Mã sách", ReadOnly = true, FillWeight = 70 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(AuditEditRow.BookTitle), HeaderText = "Tên sách", ReadOnly = true, FillWeight = 180 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(AuditEditRow.SystemQuantity), HeaderText = "Tồn hệ thống", ReadOnly = true, FillWeight = 85 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(AuditEditRow.ActualQuantity), HeaderText = "Thực tế kiểm kê", ReadOnly = false, FillWeight = 95 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(AuditEditRow.Note), HeaderText = "Ghi chú chênh lệch", ReadOnly = false, FillWeight = 140 });
        _grid.DataSource = _rows;
    }

    private void CardPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Control panel)
        {
            using var pen = new Pen(AppTheme.BorderColor, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e) => SaveAudit();

    private void SaveAudit()
    {
        _repo ??= new WarehouseRepository();
        _grid.EndEdit();
        if (_rows.Any(r => r.ActualQuantity < 0))
        {
            MessageBox.Show("Số lượng thực tế không được âm.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            var items = _rows.Select(r => new StockAuditDetailItem
            {
                BookId = r.BookId,
                BookCode = r.BookCode,
                BookTitle = r.BookTitle,
                SystemQuantity = r.SystemQuantity,
                ActualQuantity = r.ActualQuantity,
                Note = r.Note
            }).ToList();

            string code = _repo.CreateStockAudit(DateTime.Now, _chkApply.Checked, _txtNotes.Text, items);
            MessageBox.Show($"Đã lưu phiếu kiểm kê '{code}'.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi lưu kiểm kê: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private sealed class AuditEditRow
    {
        public int BookId { get; set; }
        public string BookCode { get; set; } = string.Empty;
        public string BookTitle { get; set; } = string.Empty;
        public int SystemQuantity { get; set; }
        public int ActualQuantity { get; set; }
        public string? Note { get; set; }
    }
}

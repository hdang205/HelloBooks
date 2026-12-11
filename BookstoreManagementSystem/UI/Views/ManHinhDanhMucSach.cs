using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Forms;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public sealed partial class CategoriesView : UserControl
{
    private CatalogRepository? _repo;
    private List<Category> _items = new();
    private bool _initialized;

    public CategoriesView()
    {
        InitializeComponent();
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void EnsureRepository()
    {
        _repo ??= new CatalogRepository();
    }

    private void CategoriesView_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(ModuleCodes.Categories, PermissionActions.View);
        EnsureRepository();

        _btnAdd.Visible = SessionContext.HasPermission(ModuleCodes.Categories, PermissionActions.Create);
        _btnEdit.Visible = SessionContext.HasPermission(ModuleCodes.Categories, PermissionActions.Update);
        _btnDel.Visible = SessionContext.HasPermission(ModuleCodes.Categories, PermissionActions.Delete);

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

    private void TxtSearch_TextChanged(object? sender, EventArgs e)
    {
        if (!_initialized || IsInDesignMode())
            return;

        LoadData();
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var f = new CategoryEditForm();
        if (f.ShowDialog() == DialogResult.OK)
            LoadData();
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        var sel = Selected();
        if (sel == null) return;
        using var f = new CategoryEditForm(sel);
        if (f.ShowDialog() == DialogResult.OK)
            LoadData();
    }

    private void BtnDel_Click(object? sender, EventArgs e)
    {
        EnsureRepository();
        var sel = Selected();
        if (sel == null) return;
        if (MessageBox.Show($"Xác nhận xóa danh mục '{sel.CategoryName}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _repo!.DeleteCategory(sel.CategoryId);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private Category? Selected() =>
        _grid.CurrentRow == null
            ? null
            : _items.FirstOrDefault(x => x.CategoryId == Convert.ToInt32(_grid.CurrentRow.Cells["CategoryId"].Value));

    private void LoadData()
    {
        if (IsInDesignMode()) return;
        EnsureRepository();

        _items = _repo!.GetCategories(_txtSearch.Text);
        _grid.DataSource = _items.Select(x => new
        {
            x.CategoryId,
            MaDM = x.CategoryCode,
            TenDM = x.CategoryName,
            MoTa = x.Description,
            SoDauSach = x.BookCount
        }).ToList();

        if (_grid.Columns["CategoryId"] != null) _grid.Columns["CategoryId"].Visible = false;
        if (_grid.Columns["MaDM"] != null) _grid.Columns["MaDM"].HeaderText = "Mã danh mục";
        if (_grid.Columns["TenDM"] != null) _grid.Columns["TenDM"].HeaderText = "Tên danh mục";
        if (_grid.Columns["MoTa"] != null) _grid.Columns["MoTa"].HeaderText = "Mô tả";
        if (_grid.Columns["SoDauSach"] != null) _grid.Columns["SoDauSach"].HeaderText = "Số đầu sách";
    }
}

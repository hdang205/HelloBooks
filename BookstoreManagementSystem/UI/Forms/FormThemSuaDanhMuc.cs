using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;

namespace BookstoreManagementSystem.UI.Forms;

public sealed partial class CategoryEditForm : Form
{
    private readonly Category? _existing;
    private Category _item = new();
    private CatalogRepository? _repo;

    public CategoryEditForm() : this(null)
    {
    }

    public CategoryEditForm(Category? existing)
    {
        _existing = existing;
        InitializeComponent();
        if (existing != null)
            Text = "Cập nhật danh mục sách";
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void CategoryEditForm_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode())
            return;

        SessionContext.RequirePermission(
            ModuleCodes.Categories,
            _existing == null ? PermissionActions.Create : PermissionActions.Update);
        _repo ??= new CatalogRepository();
        _item = _existing ?? new Category();
        Text = _existing == null ? "Thêm danh mục sách" : "Cập nhật danh mục sách";

        _txtCode.Text = _item.CategoryCode;
        _txtName.Text = _item.CategoryName;
        _txtDesc.Text = _item.Description ?? string.Empty;
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        _repo ??= new CatalogRepository();
        if (string.IsNullOrWhiteSpace(_txtCode.Text) || string.IsNullOrWhiteSpace(_txtName.Text))
        {
            MessageBox.Show("Vui lòng nhập Mã và Tên danh mục.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            _item.CategoryCode = _txtCode.Text.Trim();
            _item.CategoryName = _txtName.Text.Trim();
            _item.Description = _txtDesc.Text.Trim();
            _repo.SaveCategory(_item);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi lưu danh mục: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class CustomerCareView : UserControl
{
    private bool _loaded;

    public CustomerCareView()
    {
        InitializeComponent();
    }

    private bool IsInDesignMode() =>
        DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime || Site?.DesignMode == true;

    private void CustomerCareView_Load(object? sender, EventArgs e)
    {
        if (IsInDesignMode()) return;

        SessionContext.RequirePermission(ModuleCodes.CustomerCare, PermissionActions.View);
        AppTheme.StyleDataGridView(_grid);

        _loaded = false;
        _cboCustomer.DataSource = new CustomerRepository().GetAllActive();
        _cboCustomer.DisplayMember = nameof(Customer.FullName);
        _cboCustomer.ValueMember = nameof(Customer.CustomerId);
        if (_cboContact.Items.Count > 0 && _cboContact.SelectedIndex < 0)
            _cboContact.SelectedIndex = 0;

        _loaded = true;
        if (_cboCustomer.SelectedItem is Customer selected)
            LoadNotes(selected);

        _btnSave.Enabled = SessionContext.HasPermission(ModuleCodes.CustomerCare, PermissionActions.Create);
    }

    private void CardPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Control panel)
        {
            using var pen = new Pen(AppTheme.BorderColor, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }
    }

    private void CboCustomer_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loaded || IsInDesignMode() || _cboCustomer.SelectedItem is not Customer customer) return;
        LoadNotes(customer);
    }

    private void LoadNotes(Customer customer)
    {
        _lblCustomerMeta.Text = $"Mã KH: {customer.CustomerCode}  ·  SĐT: {customer.Phone}  ·  Hạng thẻ: {customer.MembershipTier}";
        var notes = new CustomerCareRepository().GetByCustomer(customer.CustomerId);

        if (notes.Count == 0)
        {
            _grid.DataSource = null;
            _grid.Visible = false;
            _pnlEmptyState.Visible = true;
            _pnlEmptyState.BringToFront();
            return;
        }

        _pnlEmptyState.Visible = false;
        _grid.Visible = true;
        _grid.DataSource = notes.Select(n => new
        {
            HinhThuc = n.ContactType,
            NoiDung = n.Content,
            NhanVien = n.StaffName,
            ThoiGian = n.CreatedAt.ToString("dd/MM/yyyy HH:mm")
        }).ToList();

        if (_grid.Columns["HinhThuc"] != null)
        {
            _grid.Columns["HinhThuc"]!.HeaderText = "Hình thức";
            _grid.Columns["HinhThuc"]!.FillWeight = 18;
        }
        if (_grid.Columns["NoiDung"] != null)
        {
            _grid.Columns["NoiDung"]!.HeaderText = "Nội dung chăm sóc";
            _grid.Columns["NoiDung"]!.FillWeight = 46;
        }
        if (_grid.Columns["NhanVien"] != null)
        {
            _grid.Columns["NhanVien"]!.HeaderText = "Nhân viên thực hiện";
            _grid.Columns["NhanVien"]!.FillWeight = 18;
        }
        if (_grid.Columns["ThoiGian"] != null)
        {
            _grid.Columns["ThoiGian"]!.HeaderText = "Thời gian";
            _grid.Columns["ThoiGian"]!.FillWeight = 18;
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (_cboCustomer.SelectedItem is not Customer customer) return;
        try
        {
            new CustomerCareRepository().Save(customer.CustomerId, _cboContact.Text, _txtContent.Text);
            _txtContent.Clear();
            LoadNotes(customer);
            MessageBox.Show("Đã lưu ghi chú chăm sóc khách hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không thể lưu ghi chú", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

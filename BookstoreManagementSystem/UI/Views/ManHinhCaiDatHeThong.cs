using System.ComponentModel;
using BookstoreManagementSystem.Data;
using BookstoreManagementSystem.Models;
using BookstoreManagementSystem.Services;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.UI.Views;

public partial class SettingsView : UserControl
{
    private ReportSettingsRepository? _repo;
    private ReportSettingsRepository Repo => _repo ??= new ReportSettingsRepository();
    private bool _loaded;

    public SettingsView()
    {
        InitializeComponent();
        Load += SettingsView_Load;
    }

    private static bool IsInDesignMode() => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private void SettingsView_Load(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode() || _loaded) return;
        _loaded = true;

        SessionContext.RequirePermission(ModuleCodes.Settings, PermissionActions.View);
        _btnSave.Visible = SessionContext.HasPermission(ModuleCodes.Settings, PermissionActions.Update);
        LoadSettings();
    }

    private void _btnTestDb_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;
        bool ok = DbConnectionFactory.TestConnection(_txtConnString.Text, out string msg);
        MessageBox.Show(msg, ok ? "Thành công" : "Lỗi kết nối", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }

    private void _btnSave_Click(object? sender, EventArgs e)
    {
        if (DesignMode || IsInDesignMode()) return;

        if (string.IsNullOrWhiteSpace(_txtStoreName.Text))
        {
            MessageBox.Show("Vui lòng nhập Tên cửa hàng sách.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtStoreName.Focus();
            return;
        }

        if (!(_numTierBronze.Value < _numTierSilver.Value && _numTierSilver.Value < _numTierGold.Value && _numTierGold.Value < _numTierDiamond.Value))
        {
            MessageBox.Show("Ngưỡng điểm các hạng thẻ phải tăng dần: Đồng < Bạc < Vàng < Kim cương.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _numTierSilver.Focus();
            return;
        }

        try
        {
            var model = new SystemSettingsModel
            {
                StoreName = _txtStoreName.Text.Trim(),
                StoreAddress = _txtStoreAddress.Text.Trim(),
                StorePhone = _txtStorePhone.Text.Trim(),
                StoreEmail = _txtStoreEmail.Text.Trim(),
                PointEarnRate = _numPointEarn.Value,
                PointRedeemValue = _numPointRedeem.Value,
                TierBronzeMinPoints = (int)_numTierBronze.Value,
                TierSilverMinPoints = (int)_numTierSilver.Value,
                TierGoldMinPoints = (int)_numTierGold.Value,
                TierDiamondMinPoints = (int)_numTierDiamond.Value,
                BankName = _txtBankName.Text.Trim(),
                BankBin = _txtBankBin.Text.Trim(),
                BankAccountNumber = _txtBankAccountNumber.Text.Trim(),
                BankAccountHolder = _txtBankAccountHolder.Text.Trim(),
                BankTransferTemplate = _txtBankTransferTemplate.Text.Trim()
            };
            Repo.SaveSettings(model);

            if (!string.IsNullOrWhiteSpace(_txtConnString.Text) && _txtConnString.Text != DbConnectionFactory.GetConnectionString())
                DbConnectionFactory.UpdateConnectionString(_txtConnString.Text);

            LoadSettings();
            MessageBox.Show("Lưu cài đặt cửa hàng thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi lưu cài đặt: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadSettings()
    {
        var s = Repo.GetSettings();
        _txtStoreName.Text = s.StoreName;
        _txtStoreAddress.Text = s.StoreAddress;
        _txtStorePhone.Text = s.StorePhone;
        _txtStoreEmail.Text = s.StoreEmail;
        _numPointEarn.Value = Math.Clamp(s.PointEarnRate, 1000, 1_000_000);
        _numPointRedeem.Value = Math.Clamp(s.PointRedeemValue, 100, 100_000);
        _numTierBronze.Value = Math.Clamp(s.TierBronzeMinPoints, 0, 100_000);
        _numTierSilver.Value = Math.Clamp(s.TierSilverMinPoints, 1, 100_000);
        _numTierGold.Value = Math.Clamp(s.TierGoldMinPoints, 2, 500_000);
        _numTierDiamond.Value = Math.Clamp(s.TierDiamondMinPoints, 3, 1_000_000);
        _txtBankName.Text = s.BankName;
        _txtBankBin.Text = s.BankBin;
        _txtBankAccountNumber.Text = s.BankAccountNumber;
        _txtBankAccountHolder.Text = s.BankAccountHolder;
        _txtBankTransferTemplate.Text = s.BankTransferTemplate;
        _txtConnString.Text = DbConnectionFactory.GetConnectionString();
    }
}

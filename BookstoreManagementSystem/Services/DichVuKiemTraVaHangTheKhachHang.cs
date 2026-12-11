using BookstoreManagementSystem.Models;
using System.Text.RegularExpressions;

namespace BookstoreManagementSystem.Services;

public static partial class CustomerValidationAndTierService
{
    public const string TierBronze = "Đồng";
    public const string TierSilver = "Bạc";
    public const string TierGold = "Vàng";
    public const string TierDiamond = "Kim cương";

    public const string CardStatusActive = "ACTIVE";
    public const string CardStatusLocked = "LOCKED";

    public const string CustomerStatusActive = "Đang hoạt động";
    public const string CustomerStatusInactive = "Ngừng giao dịch";

    public static string ResolveMembershipTier(int points, SystemSettingsModel settings)
    {
        int p = Math.Max(0, points);
        if (p >= settings.TierDiamondMinPoints) return TierDiamond;
        if (p >= settings.TierGoldMinPoints) return TierGold;
        if (p >= settings.TierSilverMinPoints) return TierSilver;
        return TierBronze;
    }

    public static string FormatCardStatusDisplay(string? cardStatus) =>
        string.Equals(cardStatus, CardStatusLocked, StringComparison.OrdinalIgnoreCase)
            ? "Đang khóa (LOCKED)"
            : "Hoạt động (ACTIVE)";

    public static bool IsCardActive(string? cardStatus) =>
        !string.Equals(cardStatus, CardStatusLocked, StringComparison.OrdinalIgnoreCase);

    public static string NormalizeVietnamPhone(string? rawPhone)
    {
        if (string.IsNullOrWhiteSpace(rawPhone)) return string.Empty;
        string cleaned = Regex.Replace(rawPhone.Trim(), @"[\s\.\-]", string.Empty);
        if (cleaned.StartsWith("+84", StringComparison.Ordinal))
            cleaned = "0" + cleaned[3..];
        else if (cleaned.StartsWith("84", StringComparison.Ordinal) && cleaned.Length >= 10)
            cleaned = "0" + cleaned[2..];
        return cleaned;
    }

    public static bool TryValidatePhone(string? rawPhone, out string normalizedPhone, out string error)
    {
        normalizedPhone = string.Empty;
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(rawPhone))
        {
            error = "Số điện thoại không được để trống hoặc chỉ chứa khoảng trắng.";
            return false;
        }

        normalizedPhone = NormalizeVietnamPhone(rawPhone);
        // Vietnam mobile (03/05/07/08/09 + 8 digits = 10 digits) or landline (02 + 8-9 digits = 10-11 digits)
        if (!VietnamPhoneRegex().IsMatch(normalizedPhone))
        {
            error = "Số điện thoại không đúng định dạng Việt Nam (VD: 0901234567 hoặc +84901234567).";
            return false;
        }
        return true;
    }

    public static bool TryValidateEmail(string? rawEmail, out string? normalizedEmail, out string error)
    {
        normalizedEmail = null;
        error = string.Empty;

        if (rawEmail == null || rawEmail.Length == 0)
            return true;

        if (string.IsNullOrWhiteSpace(rawEmail))
        {
            error = "Email không được chỉ chứa khoảng trắng (hãy để trống hoặc nhập email hợp lệ).";
            return false;
        }

        string trimmed = rawEmail.Trim();
        if (!EmailRegex().IsMatch(trimmed))
        {
            error = "Email không đúng định dạng (VD: ten@domain.com).";
            return false;
        }

        normalizedEmail = trimmed;
        return true;
    }

    public static bool TryValidateRequiredText(string? value, string fieldLabel, out string cleaned, out string error)
    {
        cleaned = string.Empty;
        error = string.Empty;
        if (string.IsNullOrWhiteSpace(value))
        {
            error = $"{fieldLabel} không được để trống hoặc chỉ chứa khoảng trắng.";
            return false;
        }
        cleaned = value.Trim();
        return true;
    }

    [GeneratedRegex(@"^(0(3|5|7|8|9)\d{8}|02\d{8,9})$", RegexOptions.Compiled)]
    private static partial Regex VietnamPhoneRegex();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled)]
    private static partial Regex EmailRegex();
}

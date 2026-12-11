using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using QRCoder;
using BookstoreManagementSystem.Models;

namespace BookstoreManagementSystem.Services;

public static class VietQrPaymentService
{
    public static bool IsConfigured(SystemSettingsModel settings)
    {
        return !string.IsNullOrWhiteSpace(settings.BankName)
            && Regex.IsMatch(settings.BankBin.Trim(), @"^\d{6}$")
            && Regex.IsMatch(settings.BankAccountNumber.Trim(), @"^\d+$")
            && !string.IsNullOrWhiteSpace(settings.BankAccountHolder);
    }

    public static string BuildTransferContent(string template, string orderCode)
    {
        string content = template.Replace("{OrderCode}", orderCode, StringComparison.OrdinalIgnoreCase).Trim();
        if (!template.Contains("{OrderCode}", StringComparison.OrdinalIgnoreCase))
            content = $"{content} {orderCode}".Trim();
        return content;
    }

    public static byte[] CreateQrPng(SystemSettingsModel settings, decimal amount, string orderCode)
    {
        if (!IsConfigured(settings))
            throw new InvalidOperationException("Vui lòng cấu hình ngân hàng, mã BIN, số tài khoản và tên chủ tài khoản trong phần Cài đặt.");
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Số tiền chuyển không được âm.");

        string transferContent = NormalizeQrText(BuildTransferContent(settings.BankTransferTemplate, orderCode));
        string accountInfo = Tlv("00", "A000000727")
            + Tlv("01", Tlv("00", settings.BankBin.Trim())
                + Tlv("01", settings.BankAccountNumber.Trim()))
            + Tlv("02", "QRIBFTTA");
        string additionalData = Tlv("08", transferContent);
        string payload = Tlv("00", "01")
            + Tlv("01", "12")
            + Tlv("38", accountInfo)
            + Tlv("53", "704")
            + Tlv("54", amount.ToString("0.##", CultureInfo.InvariantCulture))
            + Tlv("58", "VN")
            + Tlv("59", NormalizeAccountHolder(settings.BankAccountHolder))
            + Tlv("62", additionalData)
            + "6304";
        payload += Crc16Xmodem(Encoding.ASCII.GetBytes(payload)).ToString("X4", CultureInfo.InvariantCulture);

        using var generator = new QRCodeGenerator();
        using var qrData = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.M);
        var png = new PngByteQRCode(qrData);
        return png.GetGraphic(8);
    }

    private static string Tlv(string id, string value)
    {
        if (value.Length > 99)
            throw new ArgumentException($"Nội dung trường QR {id} vượt quá giới hạn.");
        return id + value.Length.ToString("D2", CultureInfo.InvariantCulture) + value;
    }

    private static string NormalizeAccountHolder(string value)
    {
        string asciiName = NormalizeQrText(value).ToUpperInvariant();
        if (asciiName.Length > 25)
            asciiName = asciiName[..25];
        if (string.IsNullOrWhiteSpace(asciiName))
            throw new ArgumentException("Tên chủ tài khoản không hợp lệ.", nameof(value));
        return asciiName;
    }

    private static string NormalizeQrText(string value)
    {
        string normalized = value.Trim().Replace('Đ', 'D').Replace('đ', 'd')
            .Normalize(NormalizationForm.FormD);
        var result = new StringBuilder(normalized.Length);
        foreach (char character in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
                result.Append(character);
        }

        return new string(result.ToString().Normalize(NormalizationForm.FormC)
            .Where(character => character <= 0x7F && !char.IsControl(character))
            .ToArray());
    }

    private static ushort Crc16Xmodem(byte[] bytes)
    {
        ushort crc = 0xFFFF;
        foreach (byte value in bytes)
        {
            crc ^= (ushort)(value << 8);
            for (int bit = 0; bit < 8; bit++)
                crc = (crc & 0x8000) != 0 ? (ushort)((crc << 1) ^ 0x1021) : (ushort)(crc << 1);
        }
        return crc;
    }
}

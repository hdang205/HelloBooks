using System.Drawing.Drawing2D;
using BookstoreManagementSystem.UI.Theme;

namespace BookstoreManagementSystem.Services;

public static class BookImageHelper
{
    public static string? ResolvePath(string? imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath)) return null;
        if (Path.IsPathRooted(imagePath) && File.Exists(imagePath))
            return imagePath;

        string rel = imagePath.Trim().TrimStart('\\', '/');
        string fromBase = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rel);
        if (File.Exists(fromBase))
            return fromBase;

        return null;
    }

    public static Image CreateDisplayImage(string? imagePath, string title, int width = 152, int height = 142)
    {
        string? resolved = ResolvePath(imagePath);
        if (resolved != null)
        {
            try
            {
                byte[] bytes = File.ReadAllBytes(resolved);
                using var ms = new MemoryStream(bytes);
                using var src = Image.FromStream(ms);
                var bmp = new Bitmap(width, height);
                using var g = Graphics.FromImage(bmp);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.Clear(Color.FromArgb(250, 246, 243));

                float scale = Math.Min((float)width / src.Width, (float)height / src.Height);
                int drawW = Math.Max(1, (int)(src.Width * scale));
                int drawH = Math.Max(1, (int)(src.Height * scale));
                int drawX = (width - drawW) / 2;
                int drawY = (height - drawH) / 2;
                g.DrawImage(src, drawX, drawY, drawW, drawH);
                return bmp;
            }
            catch
            {
                // Fall back to pastel placeholder cover if image file is unreadable
            }
        }

        return CreatePlaceholderCover(title, width, height);
    }

    public static Image CreatePlaceholderCover(string title, int width, int height)
    {
        var bmp = new Bitmap(width, height);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.FromArgb(253, 242, 238));

        using var borderPen = new Pen(AppTheme.BorderColor, 1.5f);
        g.DrawRectangle(borderPen, 1, 1, width - 3, height - 3);

        using var spineBrush = new SolidBrush(Color.FromArgb(224, 122, 95));
        g.FillRectangle(spineBrush, 0, 0, 10, height);

        string displayTitle = string.IsNullOrWhiteSpace(title) ? "Chưa có ảnh" : title.Trim();
        using var font = new Font("Segoe UI", 9f, FontStyle.Bold);
        using var textBrush = new SolidBrush(AppTheme.TextPrimary);
        var rect = new RectangleF(16, 14, width - 24, height - 28);
        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisWord };
        g.DrawString(displayTitle, font, textBrush, rect, sf);
        return bmp;
    }

    public static string SaveBookImage(string sourceFilePath, string bookCode)
    {
        string ext = Path.GetExtension(sourceFilePath);
        if (string.IsNullOrWhiteSpace(ext)) ext = ".png";

        string safeCode = string.Concat((bookCode ?? "BOOK").Trim().Where(ch => char.IsLetterOrDigit(ch) || ch == '_' || ch == '-'));
        if (string.IsNullOrWhiteSpace(safeCode)) safeCode = "BOOK";

        string fileName = $"{safeCode}_{DateTime.Now:yyyyMMddHHmmss}{ext.ToLowerInvariant()}";
        string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Books");
        Directory.CreateDirectory(folder);

        string destPath = Path.Combine(folder, fileName);
        File.Copy(sourceFilePath, destPath, true);

        return Path.Combine("Assets", "Books", fileName);
    }
}

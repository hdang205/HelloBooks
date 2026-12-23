using BookstoreManagementSystem.Models;
using System.Drawing.Drawing2D;

namespace BookstoreManagementSystem.UI.Theme;

public sealed class CardPanel : Panel
{
    public CardPanel()
    {
        BackColor = Color.White;
        Padding = new Padding(16);
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(AppTheme.BorderColor, 1);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}

public sealed class KpiCard : Panel
{
    private readonly Label _lblTitle;
    private readonly Label _lblValue;
    private readonly Label _lblSub;
    private Color _accentColor = AppTheme.PrimaryRose;

    public KpiCard(string title, string value, string subtext, Color accentColor)
    {
        _accentColor = accentColor;
        BackColor = Color.White;
        Padding = new Padding(14, 10, 12, 9);
        Margin = new Padding(0, 0, 10, 10);
        Height = 84;
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);

        _lblTitle = new Label
        {
            Text = title,
            UseMnemonic = false,
            Font = AppTheme.FontSmall,
            ForeColor = AppTheme.TextSecondary,
            Dock = DockStyle.Top,
            Height = 17,
            AutoEllipsis = true
        };

        _lblValue = new Label
        {
            Text = value,
            UseMnemonic = false,
            Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
            ForeColor = AppTheme.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _lblSub = new Label
        {
            Text = subtext,
            UseMnemonic = false,
            Font = new Font("Segoe UI", 8f, FontStyle.Regular),
            ForeColor = accentColor,
            Dock = DockStyle.Bottom,
            Height = 16,
            Visible = !string.IsNullOrWhiteSpace(subtext),
            AutoEllipsis = true
        };

        Controls.Add(_lblValue);
        Controls.Add(_lblSub);
        Controls.Add(_lblTitle);

        Resize += (_, _) => AdjustValueFont();
        AdjustValueFont();
    }

    public void UpdateValue(string value, string? subtext = null)
    {
        _lblValue.Text = value;
        if (subtext != null)
        {
            _lblSub.Text = subtext;
            _lblSub.Visible = !string.IsNullOrWhiteSpace(subtext);
        }
        AdjustValueFont();
    }

    private void AdjustValueFont()
    {
        if (string.IsNullOrEmpty(_lblValue.Text)) return;
        int availWidth = Math.Max(60, Width - Padding.Horizontal - 4);
        float[] candidates = [14.5f, 13.5f, 12.5f, 11.5f, 10.5f];
        foreach (float size in candidates)
        {
            using var probeFont = new Font("Segoe UI", size, FontStyle.Bold);
            var measured = TextRenderer.MeasureText(_lblValue.Text, probeFont);
            if (measured.Width <= availWidth || size <= 10.5f)
            {
                if (Math.Abs(_lblValue.Font.Size - size) > 0.1f)
                    _lblValue.Font = new Font("Segoe UI", size, FontStyle.Bold);
                break;
            }
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var borderPen = new Pen(AppTheme.BorderColor, 1);
        e.Graphics.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
        using var topBrush = new SolidBrush(_accentColor);
        e.Graphics.FillRectangle(topBrush, 0, 0, Width, 3);
    }
}

public sealed class BarChartPanel : Panel
{
    private string _title = string.Empty;
    private List<ChartPoint> _data = new();
    private Color _barColor = AppTheme.PrimaryRose;
    private bool _horizontal;

    public BarChartPanel()
    {
        BackColor = Color.White;
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);
        Resize += (_, _) => Invalidate();
    }

    public void SetData(string title, List<ChartPoint> data, Color barColor, bool horizontal = false)
    {
        _title = title;
        _data = data;
        _barColor = barColor;
        _horizontal = horizontal;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Render(e.Graphics, Width, Height, _title, _data, _barColor, _horizontal);
    }

    public static void Render(Graphics g, int width, int height, string title, IReadOnlyList<ChartPoint> data, Color barColor, bool horizontal)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var borderPen = new Pen(AppTheme.BorderColor, 1);
        g.DrawRectangle(borderPen, 0, 0, width - 1, height - 1);

        using var titleBrush = new SolidBrush(AppTheme.TextPrimary);
        g.DrawString(title, AppTheme.FontSubtitle, titleBrush, 14, 12);

        if (data.Count == 0)
        {
            using var emptyBrush = new SolidBrush(AppTheme.TextSecondary);
            using var sfEmpty = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("Chưa có dữ liệu thống kê trong khoảng thời gian đã chọn.", AppTheme.FontRegular, emptyBrush, new RectangleF(16, 40, Math.Max(40, width - 32), Math.Max(40, height - 56)), sfEmpty);
            return;
        }

        decimal maxVal = Math.Max(1, data.Max(d => d.Value));
        using var labelBrush = new SolidBrush(AppTheme.TextSecondary);
        using var valBrush = new SolidBrush(AppTheme.TextPrimary);
        using var barBrush = new SolidBrush(barColor);
        using var gridPen = new Pen(Color.FromArgb(248, 240, 235), 1);

        if (horizontal)
        {
            int top = 46;
            int left = 150;
            int right = 45;
            int availW = Math.Max(40, width - left - right);
            int rowH = Math.Max(22, (height - top - 16) / data.Count);

            for (int i = 0; i < data.Count; i++)
            {
                int y = top + i * rowH;
                int barH = Math.Min(20, rowH - 8);
                int barW = (int)Math.Round((double)(data[i].Value / maxVal) * availW);

                var labelRect = new RectangleF(12, y, left - 18, barH + 4);
                var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
                g.DrawString(data[i].Label, AppTheme.FontSmall, labelBrush, labelRect, sf);

                g.FillRectangle(barBrush, left, y + 2, Math.Max(2, barW), barH);
                g.DrawString(data[i].Value.ToString("N0"), AppTheme.FontSmall, valBrush, left + Math.Max(2, barW) + 6, y + 2);
            }
        }
        else
        {
            int top = 48;
            int bottom = 36;
            int left = 24;
            int right = 20;
            int chartH = Math.Max(40, height - top - bottom);
            int chartW = Math.Max(60, width - left - right);

            for (int i = 0; i <= 3; i++)
            {
                int gy = top + chartH * i / 3;
                g.DrawLine(gridPen, left, gy, width - right, gy);
            }

            float slotW = (float)chartW / data.Count;
            int barW = Math.Max(4, Math.Min(44, (int)Math.Floor(slotW - Math.Max(4f, slotW * 0.25f))));
            int labelStep = slotW >= 48f ? 1 : Math.Max(2, (int)Math.Ceiling(48f / Math.Max(1f, slotW)));

            for (int i = 0; i < data.Count; i++)
            {
                float cx = left + i * slotW + (slotW - barW) / 2f;
                int bh = (int)Math.Round((double)(data[i].Value / maxVal) * (chartH - 18));
                int by = top + chartH - bh;

                g.FillRectangle(barBrush, cx, by, barW, Math.Max(2, bh));

                bool showLabel = i % labelStep == 0 || i == data.Count - 1;
                if (showLabel)
                {
                    string vStr = AppTheme.FormatNumber(data[i].Value);
                    var vSize = g.MeasureString(vStr, AppTheme.FontSmall);
                    g.DrawString(vStr, AppTheme.FontSmall, valBrush, cx + (barW - vSize.Width) / 2f, by - 16);

                    var lSize = g.MeasureString(data[i].Label, AppTheme.FontSmall);
                    g.DrawString(data[i].Label, AppTheme.FontSmall, labelBrush, cx + (barW - lSize.Width) / 2f, top + chartH + 6);
                }
            }
        }
    }
}

public sealed class DonutChartPanel : Panel
{
    private string _title = string.Empty;
    private List<ChartPoint> _data = new();
    private static readonly Color[] Palette =
    [
        Color.FromArgb(224, 122, 95),
        Color.FromArgb(129, 178, 154),
        Color.FromArgb(244, 162, 97),
        Color.FromArgb(42, 157, 143),
        Color.FromArgb(141, 110, 133),
        Color.FromArgb(233, 196, 106)
    ];

    public DonutChartPanel()
    {
        BackColor = Color.White;
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);
        Resize += (_, _) => Invalidate();
    }

    public void SetData(string title, List<ChartPoint> data)
    {
        _title = title;
        _data = data.Where(d => d.Value > 0).ToList();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Render(e.Graphics, Width, Height, _title, _data);
    }

    public static void Render(Graphics g, int width, int height, string title, IReadOnlyList<ChartPoint> data)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var borderPen = new Pen(AppTheme.BorderColor, 1);
        g.DrawRectangle(borderPen, 0, 0, width - 1, height - 1);

        using var titleBrush = new SolidBrush(AppTheme.TextPrimary);
        g.DrawString(title, AppTheme.FontSubtitle, titleBrush, 14, 12);

        if (data.Count == 0)
        {
            using var emptyBrush = new SolidBrush(AppTheme.TextSecondary);
            g.DrawString("Chưa có dữ liệu.", AppTheme.FontRegular, emptyBrush, 14, 52);
            return;
        }

        int diameter = Math.Min(142, Math.Max(76, height - 68));
        var pieRect = new Rectangle(20, 48, diameter, diameter);
        decimal total = data.Sum(d => d.Value);
        float startAngle = -90f;

        for (int i = 0; i < data.Count; i++)
        {
            float sweep = (float)(data[i].Value / total * 360m);
            using var brush = new SolidBrush(Palette[i % Palette.Length]);
            g.FillPie(brush, pieRect, startAngle, sweep);
            startAngle += sweep;
        }

        int hole = diameter / 2;
        var holeRect = new Rectangle(pieRect.X + (diameter - hole) / 2, pieRect.Y + (diameter - hole) / 2, hole, hole);
        g.FillEllipse(Brushes.White, holeRect);

        int legendX = pieRect.Right + 20;
        int legendY = 50;
        int legendWidth = Math.Max(60, width - legendX - 14);
        using var textBrush = new SolidBrush(AppTheme.TextPrimary);
        using var legendSf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
        for (int i = 0; i < data.Count && i < 7; i++)
        {
            using var b = new SolidBrush(Palette[i % Palette.Length]);
            int rowY = legendY + i * 25;
            g.FillRectangle(b, legendX, rowY + 3, 10, 10);
            string text = $"{data[i].Label} ({AppTheme.FormatNumber(data[i].Value)})";
            g.DrawString(text, AppTheme.FontSmall, textBrush, new RectangleF(legendX + 16, rowY, legendWidth - 16, 20), legendSf);
        }
    }
}

public sealed class PaginationBar : Panel
{
    private readonly Button _btnPrev;
    private readonly Button _btnNext;
    private readonly Label _lblInfo;
    public event Action<int>? PageChanged;

    private int _currentPage = 1;
    private int _totalPages = 1;

    public PaginationBar()
    {
        Height = 48;
        Dock = DockStyle.Bottom;
        BackColor = Color.White;
        Padding = new Padding(12, 7, 12, 7);

        _btnPrev = AppTheme.CreateSecondaryButton("Trang trước", 118);
        _btnPrev.Height = 32;
        _btnPrev.Dock = DockStyle.Right;
        _btnPrev.Click += (_, _) => { if (_currentPage > 1) PageChanged?.Invoke(_currentPage - 1); };

        _btnNext = AppTheme.CreateSecondaryButton("Trang sau", 108);
        _btnNext.Height = 32;
        _btnNext.Dock = DockStyle.Right;
        _btnNext.Click += (_, _) => { if (_currentPage < _totalPages) PageChanged?.Invoke(_currentPage + 1); };

        _lblInfo = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = AppTheme.FontSmall,
            ForeColor = AppTheme.TextSecondary,
            Text = "Trang 1 / 1 (0 bản ghi)"
        };

        var spacer = new Panel { Width = 8, Dock = DockStyle.Right };

        Controls.Add(_lblInfo);
        Controls.Add(_btnPrev);
        Controls.Add(spacer);
        Controls.Add(_btnNext);
    }

    public void UpdateState(int page, int totalPages, int totalCount)
    {
        _currentPage = page;
        _totalPages = Math.Max(1, totalPages);
        _lblInfo.Text = $"Trang {_currentPage} / {_totalPages} (Tổng {totalCount:N0} bản ghi)";
        _btnPrev.Enabled = _currentPage > 1;
        _btnNext.Enabled = _currentPage < _totalPages;
    }
}

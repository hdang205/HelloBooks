
namespace BookstoreManagementSystem.UI.Theme;

public static class AppTheme
{
    // Tông màu Pastel Hồng Phấn & Kem Ấm (Pastel Pink & Soft Cream)
    public static readonly Color SidebarBg = Color.FromArgb(250, 231, 239);           // Soft Pastel Pink
    public static readonly Color SidebarHover = Color.FromArgb(255, 242, 247);        // Light Pink
    public static readonly Color SidebarActive = Color.FromArgb(239, 190, 208);       // Muted Pastel Pink
    public static readonly Color SidebarText = Color.FromArgb(89, 70, 83);             // Dark Plum

    public static readonly Color ContentBg = Color.FromArgb(255, 247, 250);           // Pink White
    public static readonly Color SurfaceBg = Color.White;
    public static readonly Color BorderColor = Color.FromArgb(242, 220, 230);         // Soft Pink Border

    public static readonly Color PrimaryRose = Color.FromArgb(239, 190, 208);          // Pastel Pink
    public static readonly Color PrimaryRoseHover = Color.FromArgb(229, 171, 192);    // Darker Pastel Pink
    public static readonly Color PrimaryRoseLight = Color.FromArgb(252, 235, 242);    // Light Pink

    public static readonly Color TextPrimary = Color.FromArgb(73, 59, 70);            // Dark Plum Gray
    public static readonly Color TextSecondary = Color.FromArgb(145, 128, 140);       // Soft Gray

    public static readonly Color SuccessMint = Color.FromArgb(177, 211, 190);         // Pastel Mint
    public static readonly Color WarningPeach = Color.FromArgb(248, 210, 169);        // Pastel Peach
    public static readonly Color DangerCoral = Color.FromArgb(224, 135, 150);         // Soft Coral

    // Semantic dashboard accents
    public static readonly Color AccentGreen = Color.FromArgb(34, 150, 100);
    public static readonly Color AccentBlue = Color.FromArgb(52, 128, 205);
    public static readonly Color AccentOrange = Color.FromArgb(217, 119, 46);
    public static readonly Color AccentRed = Color.FromArgb(208, 78, 92);
    public static readonly Color AccentPurple = Color.FromArgb(132, 102, 196);

    public static readonly System.Globalization.CultureInfo ViCulture = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");

    public static string FormatNumber(decimal value) => Math.Round(value, 0, MidpointRounding.AwayFromZero).ToString("#,##0", ViCulture);
    public static string FormatCurrency(decimal value) => $"{FormatNumber(value)} đ";

    public static readonly Font FontTitle = new("Segoe UI", 16f, FontStyle.Bold);
    public static readonly Font FontSubtitle = new("Segoe UI", 11f, FontStyle.Bold);
    public static readonly Font FontRegular = new("Segoe UI", 9.5f, FontStyle.Regular);
    public static readonly Font FontBold = new("Segoe UI", 9.5f, FontStyle.Bold);
    public static readonly Font FontSmall = new("Segoe UI", 8.5f, FontStyle.Regular);
    public static readonly Font FontKpiValue = new("Segoe UI", 18f, FontStyle.Bold);

    public static void StyleDataGridView(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.ScrollBars = ScrollBars.Both;
        grid.BackgroundColor = SurfaceBg;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = BorderColor;
        grid.EnableHeadersVisualStyles = false;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowTemplate.Height = 38;

        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeight = 42;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(252, 235, 242);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = TextPrimary;
        grid.ColumnHeadersDefaultCellStyle.Font = FontBold;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

        grid.DefaultCellStyle.BackColor = SurfaceBg;
        grid.DefaultCellStyle.ForeColor = TextPrimary;
        grid.DefaultCellStyle.Font = FontRegular;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(252, 229, 239);
        grid.DefaultCellStyle.SelectionForeColor = TextPrimary;
        grid.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 250, 252);
    }

    public static Button CreatePrimaryButton(string text, int width = 120)
    {
        var btn = new Button
        {
            Text = text,
            UseMnemonic = false,
            Width = width,
            Height = 36,
            FlatStyle = FlatStyle.Flat,
            BackColor = PrimaryRose,
            ForeColor = Color.White,
            Font = FontBold,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = PrimaryRoseHover;
        return btn;
    }

    public static Button CreateSecondaryButton(string text, int width = 110)
    {
        var btn = new Button
        {
            Text = text,
            UseMnemonic = false,
            Width = width,
            Height = 36,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = TextPrimary,
            Font = FontRegular,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderColor = BorderColor;
        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 235, 242);
        return btn;
    }

    public static Button CreateDangerButton(string text, int width = 100)
    {
        var btn = new Button
        {
            Text = text,
            UseMnemonic = false,
            Width = width,
            Height = 36,
            FlatStyle = FlatStyle.Flat,
            BackColor = DangerCoral,
            ForeColor = Color.White,
            Font = FontBold,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }
}

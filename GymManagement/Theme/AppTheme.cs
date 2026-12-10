using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GymManagement.Controls;

namespace GymManagement.Styling;

/// <summary>
/// Centralized design tokens (colors, fonts, spacing, radii) for IronPulse,
/// matching the Tailwind configuration in the UI reference mockups.
/// </summary>
public static class AppTheme
{
    public static class Colors
    {
        public static readonly Color DarkNavy = ColorTranslator.FromHtml("#1F2A44");
        public static readonly Color OnDarkNavy = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color DarkNavyHover = ColorTranslator.FromHtml("#25304A");
        public static readonly Color DarkNavyActive = ColorTranslator.FromHtml("#3B4662");

        public static readonly Color AccentOrange = ColorTranslator.FromHtml("#FF7A1A");
        public static readonly Color OnAccentOrange = ColorTranslator.FromHtml("#0F1B34");
        public static readonly Color AccentOrangeHover = ColorTranslator.FromHtml("#EB6B01");
        public static readonly Color AccentOrangeTint = ColorTranslator.FromHtml("#FFEDE5");

        public static readonly Color Background = ColorTranslator.FromHtml("#F4F6FA");
        public static readonly Color Surface = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color SurfaceSubtle = ColorTranslator.FromHtml("#EFF1F5");

        public static readonly Color Text = ColorTranslator.FromHtml("#191C1F");
        public static readonly Color MutedText = ColorTranslator.FromHtml("#5B5F62");

        public static readonly Color Border = ColorTranslator.FromHtml("#D9DEE5");
        public static readonly Color BorderStrong = ColorTranslator.FromHtml("#C4C7CA");

        public static readonly Color Primary = ColorTranslator.FromHtml("#1F2A44");
        public static readonly Color OnPrimary = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color PrimaryHover = ColorTranslator.FromHtml("#3B4662");
        public static readonly Color PrimaryTint = ColorTranslator.FromHtml("#EEF0FF");

        public static readonly Color Success = ColorTranslator.FromHtml("#197A45");
        public static readonly Color OnSuccess = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color SuccessContainer = ColorTranslator.FromHtml("#E7F5EC");
        public static readonly Color OnSuccessContainer = ColorTranslator.FromHtml("#155B35");

        public static readonly Color Danger = ColorTranslator.FromHtml("#BF0715");
        public static readonly Color OnDanger = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color DangerContainer = ColorTranslator.FromHtml("#FDECEC");
        public static readonly Color OnDangerContainer = ColorTranslator.FromHtml("#8F1D18");

        public static readonly Color Warning = ColorTranslator.FromHtml("#9C5A00");
        public static readonly Color OnWarning = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color WarningContainer = ColorTranslator.FromHtml("#FFF3D8");
        public static readonly Color OnWarningContainer = ColorTranslator.FromHtml("#704000");
    }

    public static class Spacing
    {
        public const int Xs = 4;
        public const int Sm = 8;
        public const int Md = 16;
        public const int Lg = 24;
        public const int Xl = 24;
        public const int Section = 24;
        public const int PageMargin = 24;
        public const int SidebarWidth = 224;
        public const int TopBarHeight = 56;
    }

    public static class Radius
    {
        public const int Sm = 4;
        public const int Default = 8;
        public const int Md = 12;
        public const int Lg = 16;
    }

    public static class Fonts
    {
        private static Font Create(float pointSize, FontStyle style = FontStyle.Regular) =>
            new("Segoe UI", pointSize, style, GraphicsUnit.Point);
        private static Font CreateLabel() =>
            new("Segoe UI Semibold", 9f, FontStyle.Regular, GraphicsUnit.Point);

        public static readonly Font DisplayLg = Create(24f);
        public static readonly Font HeadlineLg = Create(16f, FontStyle.Bold);
        public static readonly Font HeadlineMd = Create(16f, FontStyle.Bold);
        public static readonly Font TitleMd = Create(12f, FontStyle.Bold);
        public static readonly Font BodyMd = Create(10f);
        public static readonly Font BodySm = Create(9.5f);
        public static readonly Font LabelLg = CreateLabel();
        public static readonly Font LabelMd = CreateLabel();
        public static readonly Font LabelSm = CreateLabel();
        public static readonly Font MonoMd = Create(10f);
        public static readonly Font MonoSm = Create(9.5f);
    }

    public static void StyleCard(Control card)
    {
        if (card is RoundedCard rounded)
        {
            rounded.BorderColor = Colors.Border;
            rounded.CardBackColor = Colors.Surface;
            rounded.CornerRadius = Radius.Md;
            rounded.Padding = new Padding(24);
        }
        else
        {
            card.BackColor = Colors.Surface;
        }
    }

    public static void StyleInput(Control input)
    {
        input.Font = Fonts.BodyMd;
        if (input is TextBox textBox)
        {
            textBox.BackColor = Colors.Surface;
            textBox.ForeColor = Colors.Text;
        }
        else if (input is ComboBox comboBox)
        {
            comboBox.BackColor = Colors.Surface;
            comboBox.ForeColor = Colors.Text;
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        else if (input is DateTimePicker datePicker)
        {
            datePicker.CalendarMonthBackground = Colors.Surface;
            datePicker.CalendarForeColor = Colors.Text;
        }
        if (input is not Label) input.Height = 36;
    }

    public static void StylePrimaryButton(Button button, bool preserveSize = false) => StyleButton(button, Colors.AccentOrange, Colors.OnAccentOrange, preserveSize);
    public static void StyleSecondaryButton(Button button, bool preserveSize = false) => StyleButton(button, Colors.Primary, Colors.OnPrimary, preserveSize);
    public static void StyleDangerButton(Button button, bool preserveSize = false) => StyleButton(button, Colors.Danger, Colors.OnDanger, preserveSize);

    private static void StyleButton(Button button, Color backColor, Color foreColor, bool preserveSize)
    {
        button.Font = Fonts.LabelLg;
        if (!preserveSize)
        {
            button.Height = 40;
            button.MinimumSize = new Size(88, 40);
        }
        button.Cursor = Cursors.Hand;
        if (button is ThemedButton) return;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = backColor;
        button.ForeColor = foreColor;
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Colors.Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Colors.Border;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeight = 40;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Colors.DarkNavy,
            ForeColor = Colors.OnDarkNavy,
            Font = Fonts.LabelMd,
            Padding = new Padding(12, 0, 12, 0),
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };
        grid.RowTemplate.Height = 40;
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Colors.Surface,
            ForeColor = Colors.Text,
            Font = Fonts.BodySm,
            SelectionBackColor = Colors.AccentOrangeTint,
            SelectionForeColor = Colors.Text,
            Padding = new Padding(12, 0, 12, 0)
        };
        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Colors.Background,
            ForeColor = Colors.Text,
            Font = Fonts.BodySm,
            SelectionBackColor = Colors.AccentOrangeTint,
            SelectionForeColor = Colors.Text,
            Padding = new Padding(12, 0, 12, 0)
        };
        grid.CellFormatting -= StyleStatusCell;
        grid.CellFormatting += StyleStatusCell;
    }

    private static void StyleStatusCell(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (sender is not DataGridView grid || e.RowIndex < 0 || e.ColumnIndex < 0) return;
        string value = e.Value?.ToString()?.Trim() ?? string.Empty;
        Color? color = value.ToLowerInvariant() switch
        {
            "active" or "in gym" or "available" => Colors.Success,
            "expired" or "cancelled" => Colors.Danger,
            "checked out" or "inactive" => Colors.MutedText,
            "expiring soon" or "on leave" => Colors.Warning,
            _ => null
        };
        if (color.HasValue && e.CellStyle is not null)
        {
            e.CellStyle.ForeColor = color.Value;
            e.CellStyle.Font = Fonts.LabelSm;
        }
    }

    /// <summary>
    /// Creates a rounded-rectangle GraphicsPath for custom-painted controls.
    /// </summary>
    public static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        if (radius <= 0 || rect.Width <= 0 || rect.Height <= 0)
        {
            path.AddRectangle(rect);
            return path;
        }

        int d = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
        var arc = new Rectangle(rect.Location, new Size(d, d));

        path.AddArc(arc, 180, 90);
        arc.X = rect.Right - d;
        path.AddArc(arc, 270, 90);
        arc.Y = rect.Bottom - d;
        path.AddArc(arc, 0, 90);
        arc.X = rect.Left;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();
        return path;
    }
}

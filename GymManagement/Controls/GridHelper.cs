using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;
using GymManagement.Styling;

namespace GymManagement.Controls;

/// <summary>
/// Configures DataGridView instances with double buffering, theme colors,
/// clean borders, and optional pill-badge cell rendering for status/method columns.
/// </summary>
public static class GridHelper
{
    public static void Style(DataGridView grid, params string[] badgeColumnNames)
    {
        EnableDoubleBuffering(grid);

        grid.BackgroundColor = AppTheme.Colors.Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = AppTheme.Colors.Border;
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
        grid.ColumnHeadersHeight = 38;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = AppTheme.Colors.DarkNavy,
            ForeColor = AppTheme.Colors.OnDarkNavy,
            Font = AppTheme.Fonts.LabelMd,
            Padding = new Padding(AppTheme.Spacing.Md, 0, AppTheme.Spacing.Md, 0),
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };

        grid.RowTemplate.Height = 38;
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = AppTheme.Colors.Surface,
            ForeColor = AppTheme.Colors.Text,
            Font = AppTheme.Fonts.BodyMd,
            SelectionBackColor = AppTheme.Colors.PrimaryTint,
            SelectionForeColor = AppTheme.Colors.Text,
            Padding = new Padding(AppTheme.Spacing.Md, 0, AppTheme.Spacing.Md, 0)
        };

        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = AppTheme.Colors.SurfaceSubtle,
            ForeColor = AppTheme.Colors.Text,
            Font = AppTheme.Fonts.BodyMd,
            SelectionBackColor = AppTheme.Colors.PrimaryTint,
            SelectionForeColor = AppTheme.Colors.Text,
            Padding = new Padding(AppTheme.Spacing.Md, 0, AppTheme.Spacing.Md, 0)
        };

        if (badgeColumnNames.Length > 0)
        {
            AttachBadgePainting(grid, badgeColumnNames);
        }
    }

    public static void EnableDoubleBuffering(Control control)
    {
        typeof(Control)
            .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.SetValue(control, true, null);
    }

    private static void AttachBadgePainting(DataGridView grid, string[] badgeColumnNames)
    {
        grid.CellPainting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string colName = grid.Columns[e.ColumnIndex].Name;
            string headerText = grid.Columns[e.ColumnIndex].HeaderText;
            bool isBadgeCol = Array.Exists(badgeColumnNames,
                c => c.Equals(colName, StringComparison.OrdinalIgnoreCase) ||
                     c.Equals(headerText, StringComparison.OrdinalIgnoreCase));
            if (!isBadgeCol) return;

            e.PaintBackground(e.CellBounds, true);

            string text = e.FormattedValue?.ToString() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(text))
            {
                (Color bg, Color fg) = ResolveBadgeColors(text);
                e.Graphics!.SmoothingMode = SmoothingMode.AntiAlias;

                Size measured = TextRenderer.MeasureText(text, AppTheme.Fonts.LabelSm);
                int pillW = Math.Min(e.CellBounds.Width - 16, measured.Width + 16);
                int pillH = 22;
                int x = e.CellBounds.X + AppTheme.Spacing.Md;
                int y = e.CellBounds.Y + (e.CellBounds.Height - pillH) / 2;

                var pillRect = new Rectangle(x, y, pillW, pillH);
                using var path = AppTheme.CreateRoundedPath(pillRect, pillH / 2);
                using var fill = new SolidBrush(bg);
                e.Graphics.FillPath(fill, path);

                TextRenderer.DrawText(
                    e.Graphics,
                    text,
                    AppTheme.Fonts.LabelSm,
                    pillRect,
                    fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            e.Handled = true;
        };
    }

    private static (Color bg, Color fg) ResolveBadgeColors(string value)
    {
        string v = value.Trim().ToLowerInvariant();
        if (v is "active" or "available" or "in gym" or "cash")
            return (AppTheme.Colors.SuccessContainer, AppTheme.Colors.OnSuccessContainer);

        if (v is "1 day left" or "expired" or "cancelled")
            return (AppTheme.Colors.DangerContainer, AppTheme.Colors.OnDangerContainer);

        if (v.Contains("days left") || v is "expiring soon" or "on leave")
            return (AppTheme.Colors.WarningContainer, AppTheme.Colors.OnWarningContainer);

        if (v is "card")
            return (AppTheme.Colors.PrimaryTint, AppTheme.Colors.Primary);

        return (AppTheme.Colors.SurfaceSubtle, AppTheme.Colors.MutedText);
    }
}

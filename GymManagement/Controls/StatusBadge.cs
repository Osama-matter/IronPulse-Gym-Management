using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GymManagement.Styling;

namespace GymManagement.Controls;

public enum BadgeVariant
{
    Success,
    Danger,
    Warning,
    Primary,
    Neutral
}

/// <summary>
/// Pill-shaped status badge matching the HTML rounded-full container tokens.
/// </summary>
public class StatusBadge : Control
{
    private BadgeVariant _variant = BadgeVariant.Success;

    [Category("Appearance")]
    public BadgeVariant Variant
    {
        get => _variant;
        set { _variant = value; Invalidate(); }
    }

    public StatusBadge()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);
        BackColor = Color.Transparent;
        Font = AppTheme.Fonts.LabelSm;
        Height = 22;
        AutoSize = false;
    }

    [AllowNull]
    public override string Text
    {
        get => base.Text;
        set
        {
            base.Text = value ?? string.Empty;
            UpdatePreferredSize();
            Invalidate();
        }
    }

    private void UpdatePreferredSize()
    {
        if (string.IsNullOrEmpty(Text)) return;
        Size measured = TextRenderer.MeasureText(Text, Font);
        Width = measured.Width + AppTheme.Spacing.Lg;
        Height = 22;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width <= 1 || Height <= 1) return;

        (Color bg, Color fg) = _variant switch
        {
            BadgeVariant.Success => (AppTheme.Colors.SuccessContainer, AppTheme.Colors.OnSuccessContainer),
            BadgeVariant.Danger => (AppTheme.Colors.DangerContainer, AppTheme.Colors.OnDangerContainer),
            BadgeVariant.Warning => (AppTheme.Colors.WarningContainer, AppTheme.Colors.OnWarningContainer),
            BadgeVariant.Primary => (AppTheme.Colors.PrimaryTint, AppTheme.Colors.Primary),
            _ => (AppTheme.Colors.SurfaceSubtle, AppTheme.Colors.MutedText)
        };

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = AppTheme.CreateRoundedPath(rect, Height / 2);
        using var fill = new SolidBrush(bg);
        e.Graphics.FillPath(fill, path);

        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            rect,
            fg,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}

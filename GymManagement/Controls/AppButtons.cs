using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GymManagement.Helpers;
using GymManagement.Styling;

namespace GymManagement.Controls;

/// <summary>
/// Base double-buffered rounded button with hover and press feedback.
/// </summary>
public class ThemedButton : Button
{
    private bool _isHovered;
    private bool _isPressed;

    protected Color NormalBackColor { get; set; }
    protected Color HoverBackColor { get; set; }
    protected Color NormalForeColor { get; set; }
    protected Color BorderColor { get; set; } = Color.Transparent;
    protected int CornerRadius { get; set; } = AppTheme.Radius.Default;
    protected int IconSize { get; set; } = 16;

    private AppIconKind? _iconKind;

    [Category("Appearance")]
    public AppIconKind? IconKind
    {
        get => _iconKind;
        set { _iconKind = value; Invalidate(); }
    }

    public ThemedButton()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        Font = AppTheme.Fonts.LabelMd;
        Height = 40;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _isHovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _isHovered = false;
        _isPressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        _isPressed = true;
        Invalidate();
        base.OnMouseDown(mevent);
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        _isPressed = false;
        Invalidate();
        base.OnMouseUp(mevent);
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        var g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? AppTheme.Colors.Surface);

        Color bg = _isPressed || _isHovered ? HoverBackColor : NormalBackColor;
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);

        using var path = AppTheme.CreateRoundedPath(rect, CornerRadius);
        using var fill = new SolidBrush(bg);
        g.FillPath(fill, path);

        if (BorderColor != Color.Transparent)
        {
            using var pen = new Pen(BorderColor, 1f);
            g.DrawPath(pen, path);
        }

        DrawContent(g, rect);
    }

    protected virtual void DrawContent(Graphics g, Rectangle rect)
    {
        if (_iconKind.HasValue)
        {
            Size textSize = TextRenderer.MeasureText(Text, Font);
            int gap = AppTheme.Spacing.Sm;
            int totalW = IconSize + gap + textSize.Width;
            int startX = Math.Max(AppTheme.Spacing.Md, (rect.Width - totalW) / 2);
            int iconY = (rect.Height - IconSize) / 2;

            using var iconBmp = AppIcons.Get(_iconKind.Value, NormalForeColor, IconSize);
            g.DrawImage(iconBmp, startX, iconY, IconSize, IconSize);

            var textRect = new Rectangle(startX + IconSize + gap, 0, rect.Width - (startX + IconSize + gap), rect.Height);
            TextRenderer.DrawText(g, Text, Font, textRect, NormalForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
        else
        {
            TextRenderer.DrawText(g, Text, Font, rect, NormalForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}

public class PrimaryButton : ThemedButton
{
    public PrimaryButton()
    {
        NormalBackColor = AppTheme.Colors.AccentOrange;
        HoverBackColor = AppTheme.Colors.AccentOrangeHover;
        NormalForeColor = AppTheme.Colors.OnAccentOrange;
        Font = AppTheme.Fonts.LabelLg;
    }
}

public class SecondaryButton : ThemedButton
{
    private bool _outlined;

    [Category("Appearance")]
    public bool Outlined
    {
        get => _outlined;
        set
        {
            _outlined = value;
            ApplyStyle();
            Invalidate();
        }
    }

    public SecondaryButton() : this(false)
    {
    }

    public SecondaryButton(bool outlined)
    {
        _outlined = outlined;
        ApplyStyle();
    }

    private void ApplyStyle()
    {
        if (_outlined)
        {
            NormalBackColor = AppTheme.Colors.Surface;
            HoverBackColor = AppTheme.Colors.SurfaceSubtle;
            NormalForeColor = AppTheme.Colors.Text;
            BorderColor = AppTheme.Colors.BorderStrong;
        }
        else
        {
            NormalBackColor = AppTheme.Colors.Primary;
            HoverBackColor = AppTheme.Colors.PrimaryHover;
            NormalForeColor = AppTheme.Colors.OnPrimary;
            BorderColor = Color.Transparent;
        }
    }
}

public class DangerButton : ThemedButton
{
    public DangerButton()
    {
        NormalBackColor = AppTheme.Colors.Danger;
        HoverBackColor = Color.FromArgb(165, 6, 18);
        NormalForeColor = AppTheme.Colors.OnDanger;
    }
}

public class SuccessButton : ThemedButton
{
    public SuccessButton()
    {
        NormalBackColor = AppTheme.Colors.Success;
        HoverBackColor = Color.FromArgb(0, 92, 38);
        NormalForeColor = AppTheme.Colors.OnSuccess;
    }
}

/// <summary>
/// Sidebar navigation item with left-aligned icon, hover state, and orange active state.
/// </summary>
public class SidebarButton : ThemedButton
{
    private bool _isActive;

    [Category("Appearance")]
    public bool IsActive
    {
        get => _isActive;
        set
        {
            _isActive = value;
            UpdateColors();
            Invalidate();
        }
    }

    public SidebarButton()
    {
        Height = 40;
        CornerRadius = AppTheme.Radius.Default;
        IconSize = 18;
        UpdateColors();
    }

    private void UpdateColors()
    {
        if (_isActive)
        {
            NormalBackColor = AppTheme.Colors.AccentOrange;
            HoverBackColor = AppTheme.Colors.AccentOrange;
            NormalForeColor = AppTheme.Colors.OnAccentOrange;
            Font = AppTheme.Fonts.LabelMd;
        }
        else
        {
            NormalBackColor = AppTheme.Colors.DarkNavy;
            HoverBackColor = AppTheme.Colors.DarkNavyHover;
            NormalForeColor = AppTheme.Colors.OnDarkNavy;
            Font = AppTheme.Fonts.LabelMd;
        }
    }

    protected override void DrawContent(Graphics g, Rectangle rect)
    {
        int leftPad = AppTheme.Spacing.Md;
        int iconSize = IconSize;

        if (IconKind.HasValue)
        {
            int iconY = (rect.Height - iconSize) / 2;
            using var iconBmp = AppIcons.Get(IconKind.Value, NormalForeColor, iconSize);
            g.DrawImage(iconBmp, leftPad, iconY, iconSize, iconSize);
            leftPad += iconSize + AppTheme.Spacing.Md;
        }

        var textRect = new Rectangle(leftPad, 0, rect.Width - leftPad - AppTheme.Spacing.Sm, rect.Height);
        TextRenderer.DrawText(g, Text, Font, textRect, NormalForeColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}

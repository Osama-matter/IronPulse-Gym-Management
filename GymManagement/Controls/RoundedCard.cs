using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GymManagement.Styling;

namespace GymManagement.Controls;

/// <summary>
/// Double-buffered surface container with rounded corners and a 1px outline border.
/// </summary>
public class RoundedCard : Panel
{
    private int _cornerRadius = AppTheme.Radius.Md;
    private Color _borderColor = AppTheme.Colors.Border;
    private Color _cardBackColor = AppTheme.Colors.Surface;

    [Category("Appearance")]
    public int CornerRadius
    {
        get => _cornerRadius;
        set { _cornerRadius = value; Invalidate(); }
    }

    [Category("Appearance")]
    public Color BorderColor
    {
        get => _borderColor;
        set { _borderColor = value; Invalidate(); }
    }

    [Category("Appearance")]
    public Color CardBackColor
    {
        get => _cardBackColor;
        set { _cardBackColor = value; Invalidate(); }
    }

    public RoundedCard()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);
        BackColor = Color.Transparent;
        Padding = new Padding(AppTheme.Spacing.Lg);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        if (Width <= 1 || Height <= 1) return;

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);

        using var path = AppTheme.CreateRoundedPath(rect, _cornerRadius);
        using var fill = new SolidBrush(_cardBackColor);
        using var pen = new Pen(_borderColor, 1f);
        e.Graphics.FillPath(fill, path);
        e.Graphics.DrawPath(pen, path);
    }
}

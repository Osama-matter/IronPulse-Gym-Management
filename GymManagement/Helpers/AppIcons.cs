using System.Drawing;
using System.Drawing.Drawing2D;

namespace GymManagement.Helpers;

public enum AppIconKind
{
    FitnessCenter,
    Dashboard,
    Group,
    CardMembership,
    Autorenew,
    Payments,
    SportsGymnastics,
    HowToReg,
    Logout,
    Search,
    Print,
    Visibility,
    CheckCircle,
    Login,
    Verified,
    VerifiedUser,
    QrCodeScanner
}

/// <summary>
/// Renders crisp vector-drawn icons matching the Material Symbols used in the HTML mockups.
/// </summary>
public static class AppIcons
{
    public static Bitmap Get(AppIconKind kind, Color color, int size = 18)
    {
        var bmp = new Bitmap(size, size);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.Clear(Color.Transparent);

        float s = size / 24f;
        using var pen = new Pen(color, Math.Max(1.6f, 2f * s))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };
        using var brush = new SolidBrush(color);

        switch (kind)
        {
            case AppIconKind.FitnessCenter:
                g.DrawLine(pen, 7 * s, 12 * s, 17 * s, 12 * s);
                g.FillRectangle(brush, 4.5f * s, 7.5f * s, 2.5f * s, 9f * s);
                g.FillRectangle(brush, 2f * s, 9.5f * s, 2f * s, 5f * s);
                g.FillRectangle(brush, 17f * s, 7.5f * s, 2.5f * s, 9f * s);
                g.FillRectangle(brush, 20f * s, 9.5f * s, 2f * s, 5f * s);
                break;

            case AppIconKind.Dashboard:
                g.FillRectangle(brush, 3 * s, 3 * s, 8 * s, 10 * s);
                g.FillRectangle(brush, 13 * s, 3 * s, 8 * s, 6 * s);
                g.FillRectangle(brush, 13 * s, 11 * s, 8 * s, 10 * s);
                g.FillRectangle(brush, 3 * s, 15 * s, 8 * s, 6 * s);
                break;

            case AppIconKind.Group:
                g.DrawEllipse(pen, 6 * s, 5 * s, 6 * s, 6 * s);
                g.DrawArc(pen, 3 * s, 13 * s, 12 * s, 7 * s, 180, 180);
                g.DrawEllipse(pen, 14 * s, 6 * s, 4.5f * s, 4.5f * s);
                g.DrawArc(pen, 13 * s, 13.5f * s, 8 * s, 6 * s, 200, 140);
                break;

            case AppIconKind.CardMembership:
                g.DrawRectangle(pen, 3 * s, 5 * s, 18 * s, 12 * s);
                g.DrawLine(pen, 3 * s, 10 * s, 21 * s, 10 * s);
                g.FillRectangle(brush, 6 * s, 13 * s, 5 * s, 2 * s);
                break;

            case AppIconKind.Autorenew:
                g.DrawArc(pen, 5 * s, 5 * s, 14 * s, 14 * s, 20, 140);
                g.DrawArc(pen, 5 * s, 5 * s, 14 * s, 14 * s, 200, 140);
                g.DrawLine(pen, 16 * s, 4 * s, 19 * s, 7 * s);
                g.DrawLine(pen, 19 * s, 7 * s, 15 * s, 8 * s);
                g.DrawLine(pen, 8 * s, 20 * s, 5 * s, 17 * s);
                g.DrawLine(pen, 5 * s, 17 * s, 9 * s, 16 * s);
                break;

            case AppIconKind.Payments:
                g.DrawRectangle(pen, 3 * s, 6 * s, 18 * s, 12 * s);
                g.DrawEllipse(pen, 9.5f * s, 9.5f * s, 5 * s, 5 * s);
                break;

            case AppIconKind.SportsGymnastics:
                g.FillEllipse(brush, 10 * s, 3 * s, 4 * s, 4 * s);
                g.DrawLine(pen, 4 * s, 9 * s, 20 * s, 9 * s);
                g.DrawLine(pen, 12 * s, 9 * s, 12 * s, 15 * s);
                g.DrawLine(pen, 12 * s, 15 * s, 8 * s, 21 * s);
                g.DrawLine(pen, 12 * s, 15 * s, 16 * s, 21 * s);
                break;

            case AppIconKind.HowToReg:
                g.DrawEllipse(pen, 6 * s, 4 * s, 6 * s, 6 * s);
                g.DrawArc(pen, 3 * s, 13 * s, 11 * s, 7 * s, 180, 180);
                g.DrawLine(pen, 14 * s, 14 * s, 16.5f * s, 17 * s);
                g.DrawLine(pen, 16.5f * s, 17 * s, 21 * s, 11 * s);
                break;

            case AppIconKind.Logout:
                g.DrawLine(pen, 11 * s, 4 * s, 5 * s, 4 * s);
                g.DrawLine(pen, 5 * s, 4 * s, 5 * s, 20 * s);
                g.DrawLine(pen, 5 * s, 20 * s, 11 * s, 20 * s);
                g.DrawLine(pen, 10 * s, 12 * s, 20 * s, 12 * s);
                g.DrawLine(pen, 16 * s, 8 * s, 20 * s, 12 * s);
                g.DrawLine(pen, 16 * s, 16 * s, 20 * s, 12 * s);
                break;

            case AppIconKind.Login:
                g.DrawLine(pen, 13 * s, 4 * s, 19 * s, 4 * s);
                g.DrawLine(pen, 19 * s, 4 * s, 19 * s, 20 * s);
                g.DrawLine(pen, 19 * s, 20 * s, 13 * s, 20 * s);
                g.DrawLine(pen, 4 * s, 12 * s, 14 * s, 12 * s);
                g.DrawLine(pen, 10 * s, 8 * s, 14 * s, 12 * s);
                g.DrawLine(pen, 10 * s, 16 * s, 14 * s, 12 * s);
                break;

            case AppIconKind.Search:
                g.DrawEllipse(pen, 4 * s, 4 * s, 11 * s, 11 * s);
                g.DrawLine(pen, 13.5f * s, 13.5f * s, 20 * s, 20 * s);
                break;

            case AppIconKind.Print:
                g.DrawRectangle(pen, 6 * s, 4 * s, 12 * s, 5 * s);
                g.DrawRectangle(pen, 3 * s, 9 * s, 18 * s, 8 * s);
                g.FillRectangle(brush, 7 * s, 14 * s, 10 * s, 6 * s);
                break;

            case AppIconKind.Visibility:
                g.DrawArc(pen, 3 * s, 6 * s, 18 * s, 12 * s, 180, 180);
                g.DrawArc(pen, 3 * s, 6 * s, 18 * s, 12 * s, 0, 180);
                g.FillEllipse(brush, 9.5f * s, 9.5f * s, 5 * s, 5 * s);
                break;

            case AppIconKind.CheckCircle:
            case AppIconKind.Verified:
                g.DrawEllipse(pen, 3 * s, 3 * s, 18 * s, 18 * s);
                g.DrawLine(pen, 8 * s, 12.5f * s, 11 * s, 15.5f * s);
                g.DrawLine(pen, 11 * s, 15.5f * s, 16.5f * s, 9.5f * s);
                break;

            case AppIconKind.VerifiedUser:
                g.DrawPolygon(pen, new[]
                {
                    new PointF(12 * s, 3 * s),
                    new PointF(20 * s, 6.5f * s),
                    new PointF(19 * s, 14.5f * s),
                    new PointF(12 * s, 21 * s),
                    new PointF(5 * s, 14.5f * s),
                    new PointF(4 * s, 6.5f * s)
                });
                g.DrawLine(pen, 8.5f * s, 12.5f * s, 11 * s, 15 * s);
                g.DrawLine(pen, 11 * s, 15 * s, 15.5f * s, 9.5f * s);
                break;

            case AppIconKind.QrCodeScanner:
                g.DrawLines(pen, new[] { new PointF(4 * s, 8 * s), new PointF(4 * s, 4 * s), new PointF(8 * s, 4 * s) });
                g.DrawLines(pen, new[] { new PointF(16 * s, 4 * s), new PointF(20 * s, 4 * s), new PointF(20 * s, 8 * s) });
                g.DrawLines(pen, new[] { new PointF(4 * s, 16 * s), new PointF(4 * s, 20 * s), new PointF(8 * s, 20 * s) });
                g.DrawLines(pen, new[] { new PointF(16 * s, 20 * s), new PointF(20 * s, 20 * s), new PointF(20 * s, 16 * s) });
                g.FillRectangle(brush, 7 * s, 7 * s, 4 * s, 4 * s);
                g.FillRectangle(brush, 13 * s, 7 * s, 4 * s, 4 * s);
                g.FillRectangle(brush, 7 * s, 13 * s, 4 * s, 4 * s);
                g.FillRectangle(brush, 14 * s, 14 * s, 3 * s, 3 * s);
                break;
        }

        return bmp;
    }
}

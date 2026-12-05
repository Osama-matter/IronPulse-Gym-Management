using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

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

        public static readonly Color Border = ColorTranslator.FromHtml("#E0E3E6");
        public static readonly Color BorderStrong = ColorTranslator.FromHtml("#C4C7CA");

        public static readonly Color Primary = ColorTranslator.FromHtml("#1F2A44");
        public static readonly Color OnPrimary = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color PrimaryHover = ColorTranslator.FromHtml("#3B4662");
        public static readonly Color PrimaryTint = ColorTranslator.FromHtml("#EEF0FF");

        public static readonly Color Success = ColorTranslator.FromHtml("#006E2D");
        public static readonly Color OnSuccess = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color SuccessContainer = ColorTranslator.FromHtml("#C5FFC8");
        public static readonly Color OnSuccessContainer = ColorTranslator.FromHtml("#002109");

        public static readonly Color Danger = ColorTranslator.FromHtml("#BF0715");
        public static readonly Color OnDanger = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color DangerContainer = ColorTranslator.FromHtml("#FFEDEA");
        public static readonly Color OnDangerContainer = ColorTranslator.FromHtml("#410002");

        public static readonly Color Warning = ColorTranslator.FromHtml("#9C4500");
        public static readonly Color OnWarning = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color WarningContainer = ColorTranslator.FromHtml("#FFEDE5");
        public static readonly Color OnWarningContainer = ColorTranslator.FromHtml("#331200");
    }

    public static class Spacing
    {
        public const int Xs = 4;
        public const int Sm = 8;
        public const int Md = 12;
        public const int Lg = 16;
        public const int Xl = 20;
        public const int Section = 24;
        public const int PageMargin = 20;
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
        private static readonly PrivateFontCollection FontCollection = new();
        private static readonly FontFamily? AlataFamily;
        private static readonly FontFamily? InstrumentSansFamily;
        private static readonly FontFamily? SourceCodeProFamily;

        static Fonts()
        {
            LoadEmbeddedFonts();
            AlataFamily = FindFamily("Alata");
            InstrumentSansFamily = FindFamily("Instrument Sans");
            SourceCodeProFamily = FindFamily("Source Code Pro");
        }

        private static void LoadEmbeddedFonts()
        {
            try
            {
                var asm = Assembly.GetExecutingAssembly();
                var fontResources = asm.GetManifestResourceNames()
                    .Where(n => n.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase) ||
                                n.EndsWith(".otf", StringComparison.OrdinalIgnoreCase));

                foreach (string resourceName in fontResources)
                {
                    using Stream? stream = asm.GetManifestResourceStream(resourceName);
                    if (stream == null) continue;

                    byte[] data = new byte[stream.Length];
                    int read = 0;
                    while (read < data.Length)
                    {
                        int chunk = stream.Read(data, read, data.Length - read);
                        if (chunk == 0) break;
                        read += chunk;
                    }

                    IntPtr ptr = Marshal.AllocCoTaskMem(data.Length);
                    try
                    {
                        Marshal.Copy(data, 0, ptr, data.Length);
                        FontCollection.AddMemoryFont(ptr, data.Length);
                    }
                    finally
                    {
                        Marshal.FreeCoTaskMem(ptr);
                    }
                }
            }
            catch
            {
                // Fall back safely to system fonts if embedded fonts are absent or fail to load.
            }
        }

        private static FontFamily? FindFamily(string name)
        {
            return FontCollection.Families.FirstOrDefault(
                f => f.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        private static Font Create(FontFamily? family, string fallback, float pixelSize, FontStyle style = FontStyle.Regular)
        {
            if (family != null && family.IsStyleAvailable(style))
            {
                return new Font(family, pixelSize, style, GraphicsUnit.Pixel);
            }
            return new Font(fallback, pixelSize, style, GraphicsUnit.Pixel);
        }

        public static readonly Font DisplayLg = Create(AlataFamily, "Segoe UI", 28f, FontStyle.Regular);
        public static readonly Font HeadlineLg = Create(AlataFamily, "Segoe UI", 22f, FontStyle.Regular);
        public static readonly Font HeadlineMd = Create(AlataFamily, "Segoe UI", 18f, FontStyle.Regular);
        public static readonly Font TitleMd = Create(InstrumentSansFamily, "Segoe UI", 15f, FontStyle.Bold);
        public static readonly Font BodyMd = Create(InstrumentSansFamily, "Segoe UI", 13f, FontStyle.Regular);
        public static readonly Font BodySm = Create(InstrumentSansFamily, "Segoe UI", 12f, FontStyle.Regular);
        public static readonly Font LabelLg = Create(InstrumentSansFamily, "Segoe UI", 13f, FontStyle.Bold);
        public static readonly Font LabelMd = Create(InstrumentSansFamily, "Segoe UI", 12f, FontStyle.Bold);
        public static readonly Font LabelSm = Create(InstrumentSansFamily, "Segoe UI", 11f, FontStyle.Bold);
        public static readonly Font MonoMd = Create(SourceCodeProFamily, "Consolas", 13f, FontStyle.Regular);
        public static readonly Font MonoSm = Create(SourceCodeProFamily, "Consolas", 11f, FontStyle.Regular);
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

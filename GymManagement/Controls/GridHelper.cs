using System.Reflection;
using System.Windows.Forms;
using GymManagement.Styling;

namespace GymManagement.Controls;

/// <summary>
/// Compatibility wrapper for the shared application grid style.
/// </summary>
public static class GridHelper
{
    public static void Style(DataGridView grid, params string[] badgeColumnNames)
    {
        EnableDoubleBuffering(grid);
        AppTheme.StyleGrid(grid);
    }

    public static void EnableDoubleBuffering(Control control)
    {
        typeof(Control)
            .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.SetValue(control, true, null);
    }

}

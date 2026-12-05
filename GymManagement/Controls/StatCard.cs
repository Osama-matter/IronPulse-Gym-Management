using System.Drawing;
using System.Windows.Forms;
using GymManagement.Styling;

namespace GymManagement.Controls;

/// <summary>
/// Dashboard KPI card displaying a metric title, large value label, and status pill.
/// </summary>
public class StatCard : RoundedCard
{
    public Label TitleLabel { get; }
    public Label ValueLabel { get; }
    public StatusBadge TrendBadge { get; }

    public StatCard() : this("Metric", "0", "+0%", BadgeVariant.Success, "lblMetric")
    {
    }

    public StatCard(string title, string value, string badgeText, BadgeVariant badgeVariant, string valueControlName)
    {
        Padding = new Padding(AppTheme.Spacing.Lg);
        Height = 108;
        Margin = new Padding(0);

        TitleLabel = new Label
        {
            Text = title,
            Font = AppTheme.Fonts.LabelMd,
            ForeColor = AppTheme.Colors.MutedText,
            AutoSize = true,
            Dock = DockStyle.Top
        };

        var bottomRow = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 40,
            BackColor = Color.Transparent
        };

        ValueLabel = new Label
        {
            Name = valueControlName,
            Text = value,
            Font = AppTheme.Fonts.DisplayLg,
            ForeColor = AppTheme.Colors.Text,
            AutoSize = true,
            Location = new Point(0, 4)
        };

        TrendBadge = new StatusBadge
        {
            Text = badgeText,
            Variant = badgeVariant,
            Anchor = AnchorStyles.Right | AnchorStyles.Bottom
        };
        TrendBadge.Location = new Point(bottomRow.Width - TrendBadge.Width, 12);

        bottomRow.Resize += (_, _) =>
        {
            TrendBadge.Location = new Point(bottomRow.Width - TrendBadge.Width, 12);
        };

        bottomRow.Controls.Add(ValueLabel);
        bottomRow.Controls.Add(TrendBadge);

        Controls.Add(bottomRow);
        Controls.Add(TitleLabel);
    }
}

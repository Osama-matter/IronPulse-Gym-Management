using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GymManagement.Controls;
using GymManagement.Data;
using GymManagement.Styling;

namespace GymManagement.Screens;

public partial class ucDashboard : UserControl
{
    public ucDashboard()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ApplyTheme();
        Load += ucDashboard_Load;
    }

    private void ApplyTheme()
    {
        ConfigureStatCard(cardMembers, "Total Members", "482", "+18 this mo", BadgeVariant.Success, "lblTotalMembers");
        ConfigureStatCard(cardSubs, "Active Subscriptions", "419", "14 expiring", BadgeVariant.Warning, "lblActiveSubs");
        ConfigureStatCard(cardRev, "Monthly Revenue", "$24,860", "+12.4%", BadgeVariant.Success, "lblMonthlyRev");
        ConfigureStatCard(cardCheckIns, "Today's Check-Ins", "128", "42 in gym", BadgeVariant.Primary, "lblTodayCheckIns");

        lblTotalMembers = cardMembers.ValueLabel;
        lblActiveSubs = cardSubs.ValueLabel;
        lblMonthlyRev = cardRev.ValueLabel;
        lblTodayCheckIns = cardCheckIns.ValueLabel;

        lblExpiringTitle.Font = AppTheme.Fonts.TitleMd;
        lblExpiringSub.Font = AppTheme.Fonts.BodySm;
        lblChartTitle.Font = AppTheme.Fonts.TitleMd;
        lblChartSub.Font = AppTheme.Fonts.BodySm;
        lblChartPeak.Font = AppTheme.Fonts.BodySm;
        lblChartGrowth.Font = AppTheme.Fonts.LabelSm;

        GridHelper.Style(dgvExpiringSubs, "Status");
        GridHelper.EnableDoubleBuffering(chtMonthlyRevenue);
        chtMonthlyRevenue.Resize += (_, _) => chtMonthlyRevenue.Invalidate();
        chtMonthlyRevenue.Paint += PaintRevenueChart;
    }

    private static void ConfigureStatCard(StatCard card, string title, string value, string badgeText, BadgeVariant variant, string valueName)
    {
        card.TitleLabel.Text = title;
        card.ValueLabel.Name = valueName;
        card.ValueLabel.Text = value;
        card.TrendBadge.Text = badgeText;
        card.TrendBadge.Variant = variant;
    }

    private static void PaintRevenueChart(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel canvas || canvas.Width < 60 || canvas.Height < 80) return;

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(AppTheme.Colors.Surface);

        var series = SampleData.GetMonthlyRevenueSeries();
        int count = series.Count;
        if (count == 0) return;

        int topPad = 28;
        int bottomPad = 32;
        int chartH = canvas.Height - topPad - bottomPad;
        int baselineY = canvas.Height - bottomPad;

        using var axisPen = new Pen(AppTheme.Colors.Border, 1f);
        g.DrawLine(axisPen, 0, baselineY, canvas.Width, baselineY);

        decimal maxVal = 26m;
        int gap = 14;
        int barWidth = Math.Max(20, (canvas.Width - gap * (count + 1)) / count);

        for (int i = 0; i < count; i++)
        {
            var item = series[i];
            int x = gap + i * (barWidth + gap);
            int barH = Math.Max(12, (int)(chartH * (double)(item.Amount / maxVal)));
            int y = baselineY - barH;

            Color barColor = item.IsPeak ? AppTheme.Colors.AccentOrange : AppTheme.Colors.DarkNavy;
            var barRect = new Rectangle(x, y, barWidth, barH);
            using var path = AppTheme.CreateRoundedPath(barRect, AppTheme.Radius.Sm);
            using var brush = new SolidBrush(barColor);
            g.FillPath(brush, path);

            TextRenderer.DrawText(
                g, item.Label, AppTheme.Fonts.MonoSm,
                new Rectangle(x - 6, y - 20, barWidth + 12, 18),
                item.IsPeak ? AppTheme.Colors.Text : AppTheme.Colors.MutedText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom | TextFormatFlags.NoPadding);

            TextRenderer.DrawText(
                g, item.Month, AppTheme.Fonts.LabelSm,
                new Rectangle(x - 4, baselineY + 6, barWidth + 8, 18),
                item.IsPeak ? AppTheme.Colors.Text : AppTheme.Colors.MutedText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPadding);
        }
    }

    private void ucDashboard_Load(object? s, EventArgs e)
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        /* TODO [Owner: أسامة ممدوح] [Task: T17] - Call dashboard SPs and bind cards, expiring table, and chart. */
        dgvExpiringSubs.DataSource = SampleData.GetExpiringSubscriptions();
    }
}

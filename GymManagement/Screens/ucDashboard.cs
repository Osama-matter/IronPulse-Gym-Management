using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GymManagement.Controls;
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
        lblMembersTitle.Font = AppTheme.Fonts.LabelMd;
        lblSubsTitle.Font = AppTheme.Fonts.LabelMd;
        lblRevTitle.Font = AppTheme.Fonts.LabelMd;
        lblCheckInsTitle.Font = AppTheme.Fonts.LabelMd;

        lblTotalMembers.Font = AppTheme.Fonts.DisplayLg;
        lblActiveSubs.Font = AppTheme.Fonts.DisplayLg;
        lblMonthlyRev.Font = AppTheme.Fonts.DisplayLg;
        lblTodayCheckIns.Font = AppTheme.Fonts.DisplayLg;

        lblExpiringTitle.Font = AppTheme.Fonts.TitleMd;
        lblExpiringSub.Font = AppTheme.Fonts.BodySm;
        lblChartTitle.Font = AppTheme.Fonts.TitleMd;
        lblChartSub.Font = AppTheme.Fonts.BodySm;
        lblChartPeak.Font = AppTheme.Fonts.BodySm;
        lblChartGrowth.Font = AppTheme.Fonts.LabelSm;

        GridHelper.Style(dgvExpiringSubs, "Status");
        foreach (RoundedCard card in new[] { cardMembers, cardSubs, cardRev, cardCheckIns, expiringCard, chartCard })
            AppTheme.StyleCard(card);
        GridHelper.EnableDoubleBuffering(chtMonthlyRevenue);
        chtMonthlyRevenue.Resize += (_, _) => chtMonthlyRevenue.Invalidate();
        chtMonthlyRevenue.Paint += PaintRevenueChart;

        KeepBadgeRightAligned(cardMembers, bdgMembers);
        KeepBadgeRightAligned(cardSubs, bdgSubs);
        KeepBadgeRightAligned(cardRev, bdgRev);
        KeepBadgeRightAligned(cardCheckIns, bdgCheckIns);
    }

    private static void KeepBadgeRightAligned(RoundedCard card, StatusBadge badge)
    {
        void Align() => badge.Location = new Point(Math.Max(16, card.Width - badge.Width - 16), Math.Max(16, card.Height - badge.Height - 18));
        card.Resize += (_, _) => Align();
        Align();
    }

    private static void PaintRevenueChart(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel canvas || canvas.Width < 60 || canvas.Height < 80) return;

        var g = e.Graphics;
        g.Clear(AppTheme.Colors.Surface);

        int bottomPad = 32;
        int baselineY = canvas.Height - bottomPad;
        using var axisPen = new Pen(AppTheme.Colors.Border, 1f);
        g.DrawLine(axisPen, 0, baselineY, canvas.Width, baselineY);

        TextRenderer.DrawText(
            g, "No revenue data", AppTheme.Fonts.BodySm,
            new Rectangle(0, 0, canvas.Width, baselineY),
            AppTheme.Colors.MutedText,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }

    private void ucDashboard_Load(object? s, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        /* TODO [Owner: أسامة ممدوح] [Task: T17] - Call dashboard SPs and bind cards, expiring table, and chart. */
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using GymManagement.Controls;
using GymManagement.Repositories.Dashboard;
using GymManagement.Styling;

namespace GymManagement.Screens;

public partial class ucDashboard : UserControl
{
    private readonly IDashboardRepository _dashboardRepository = new DashboardRepository();
    private List<MonthlyRevenue> _monthlyRevenue = new();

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
        badge.SizeChanged += (_, _) => Align();
        Align();
    }

    private void PaintRevenueChart(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel canvas || canvas.Width < 60 || canvas.Height < 80) return;

        var g = e.Graphics;
        g.Clear(AppTheme.Colors.Surface);

        int leftPad = 48;
        int rightPad = 12;
        int topPad = 18;
        int bottomPad = 34;
        int chartWidth = canvas.Width - leftPad - rightPad;
        int chartHeight = canvas.Height - topPad - bottomPad;
        int baselineY = topPad + chartHeight;

        if (_monthlyRevenue.Count == 0 || _monthlyRevenue.All(x => x.Revenue <= 0))
        {
            using var emptyAxisPen = new Pen(AppTheme.Colors.Border, 1f);
            g.DrawLine(emptyAxisPen, leftPad, baselineY, canvas.Width - rightPad, baselineY);
            TextRenderer.DrawText(
                g, "No revenue data", AppTheme.Fonts.BodySm,
                new Rectangle(0, 0, canvas.Width, baselineY),
                AppTheme.Colors.MutedText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            return;
        }

        decimal maxRevenue = _monthlyRevenue.Max(x => x.Revenue);
        decimal scaleMax = maxRevenue <= 0 ? 1 : maxRevenue * 1.15m;
        int barSlot = Math.Max(1, chartWidth / _monthlyRevenue.Count);
        int barWidth = Math.Max(8, Math.Min(34, barSlot / 2));

        using var axisPen = new Pen(AppTheme.Colors.Border, 1f);
        using var gridPen = new Pen(AppTheme.Colors.Border, 1f);
        using var barBrush = new SolidBrush(AppTheme.Colors.AccentOrange);
        using var labelBrush = new SolidBrush(AppTheme.Colors.MutedText);

        for (int line = 0; line <= 4; line++)
        {
            int y = topPad + (chartHeight * line / 4);
            g.DrawLine(gridPen, leftPad, y, canvas.Width - rightPad, y);
            decimal value = scaleMax * (4 - line) / 4m;
            string label = value >= 1000 ? $"{value / 1000m:0.#}k" : $"{value:0}";
            TextRenderer.DrawText(g, label, AppTheme.Fonts.BodySm,
                new Rectangle(0, y - 8, leftPad - 6, 16), labelBrush.Color,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        g.DrawLine(axisPen, leftPad, baselineY, canvas.Width - rightPad, baselineY);

        for (int i = 0; i < _monthlyRevenue.Count; i++)
        {
            MonthlyRevenue item = _monthlyRevenue[i];
            int barHeight = (int)Math.Round((double)(item.Revenue / scaleMax * chartHeight));
            int x = leftPad + i * barSlot + (barSlot - barWidth) / 2;
            int y = baselineY - barHeight;
            if (barHeight > 0)
                g.FillRectangle(barBrush, x, y, barWidth, barHeight);

            string month = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(item.Month);
            TextRenderer.DrawText(g, month, AppTheme.Fonts.BodySm,
                new Rectangle(leftPad + i * barSlot, baselineY + 5, barSlot, 20),
                labelBrush.Color, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
        }

    }

    private void ucDashboard_Load(object? s, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        try
        {
            int year = DateTime.Today.Year;
            DashboardStats stats = _dashboardRepository.GetStats();

            lblTotalMembers.Text = stats.MembersCount.ToString("N0");
            lblActiveSubs.Text = stats.ActiveSubscriptions.ToString("N0");
            lblMonthlyRev.Text = $"{stats.MonthlyRevenue:N0} EGP";
            lblTodayCheckIns.Text = stats.TodayCheckIns.ToString("N0");

            bdgMembers.Text = $"{stats.PlansCount:N0} plans";
            bdgSubs.Text = $"{stats.ExpiringCount:N0} expiring";
            bdgRev.Text = year.ToString(CultureInfo.InvariantCulture);
            bdgCheckIns.Text = $"{stats.InGymCount:N0} in gym";

            BindExpiringSubscriptions();
            BindMonthlyRevenue(year);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Could not load dashboard data. Make sure the dashboard stored procedures are installed in the GymManagement database.\n\n{ex.Message}",
                "Load Dashboard",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void BindExpiringSubscriptions()
    {
        dgvExpiringSubs.AutoGenerateColumns = true;
        dgvExpiringSubs.DataSource = _dashboardRepository.GetExpiringSubscriptions();

        if (dgvExpiringSubs.Columns[nameof(ExpiringSubscription.SubscriptionID)] is { } subscriptionIdColumn)
            subscriptionIdColumn.Visible = false;
        if (dgvExpiringSubs.Columns[nameof(ExpiringSubscription.MemberID)] is { } memberIdColumn)
            memberIdColumn.Visible = false;

        SetColumn(nameof(ExpiringSubscription.FullName), "Member");
        SetColumn(nameof(ExpiringSubscription.PlanName), "Plan");
        SetColumn(nameof(ExpiringSubscription.EndDate), "Expires", "d MMM yyyy");
        SetColumn(nameof(ExpiringSubscription.DaysLeft), "Days Left");
    }

    private void BindMonthlyRevenue(int year)
    {
        List<DateTime> months = Enumerable.Range(0, 6)
            .Select(offset => DateTime.Today.AddMonths(offset - 5))
            .ToList();
        var years = months.Select(date => date.Year).Distinct();
        var revenueByPeriod = years
            .SelectMany(revenueYear => _dashboardRepository.GetMonthlyRevenue(revenueYear))
            .ToDictionary(x => (x.Year, x.Month), x => x.Revenue);

        _monthlyRevenue = months
            .Select(date => new MonthlyRevenue
            {
                Year = date.Year,
                Month = date.Month,
                Revenue = revenueByPeriod.TryGetValue((date.Year, date.Month), out decimal amount) ? amount : 0m
            })
            .ToList();

        lblChartSub.Text = $"Last 6 months in EGP ({year})";
        MonthlyRevenue? peak = _monthlyRevenue.OrderByDescending(x => x.Revenue).FirstOrDefault();
        lblChartPeak.Text = peak is null || peak.Revenue <= 0
            ? ""
            : $"Peak: {CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(peak.Month)} ({peak.Revenue:N0} EGP)";

        MonthlyRevenue? first = _monthlyRevenue.FirstOrDefault();
        MonthlyRevenue? last = _monthlyRevenue.LastOrDefault();
        if (first is not null && last is not null && first.Revenue > 0)
        {
            decimal growth = (last.Revenue - first.Revenue) / first.Revenue * 100m;
            lblChartGrowth.Text = $"{(growth >= 0 ? "+" : "")}{growth:N0}% vs 6 months ago";
            lblChartGrowth.ForeColor = growth >= 0 ? AppTheme.Colors.Success : AppTheme.Colors.Danger;
        }
        else
        {
            lblChartGrowth.Text = "";
        }

        chtMonthlyRevenue.Invalidate();
    }

    private void SetColumn(string propertyName, string headerText, string? format = null)
    {
        if (dgvExpiringSubs.Columns[propertyName] is not { } column) return;
        column.HeaderText = headerText;
        if (format is not null)
            column.DefaultCellStyle.Format = format;
    }
}
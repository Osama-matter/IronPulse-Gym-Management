using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GymManagement.Controls;
using GymManagement.Helpers;
using GymManagement.Screens;
using GymManagement.Styling;

namespace GymManagement.Forms;

public partial class frmMain : Form
{
    private readonly List<SidebarButton> _navButtons = new();

    public frmMain()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ApplyTheme();

        if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
        {
            NavigateTo("Dashboard", () => new ucDashboard());
        }
    }

    private void ApplyTheme()
    {
        lblBrand.Font = AppTheme.Fonts.HeadlineMd;
        lblPageTitle.Font = AppTheme.Fonts.HeadlineMd;
        lblUserName.Font = AppTheme.Fonts.LabelMd;
        lblUserRole.Font = AppTheme.Fonts.BodySm;

        picLogo.Image = AppIcons.Get(AppIconKind.FitnessCenter, AppTheme.Colors.OnAccentOrange, 18);

        btnNavDashboard.IconKind = AppIconKind.Dashboard;
        btnNavMembers.IconKind = AppIconKind.Group;
        btnNavPlans.IconKind = AppIconKind.CardMembership;
        btnNavSubscriptions.IconKind = AppIconKind.Autorenew;
        btnNavPayments.IconKind = AppIconKind.Payments;
        btnNavTrainers.IconKind = AppIconKind.SportsGymnastics;
        btnNavAttendance.IconKind = AppIconKind.HowToReg;
        btnLogout.IconKind = AppIconKind.Logout;

        _navButtons.AddRange(new[]
        {
            btnNavDashboard, btnNavMembers, btnNavPlans,
            btnNavSubscriptions, btnNavPayments, btnNavTrainers, btnNavAttendance
        });

        btnNavDashboard.Click += (_, _) => NavigateTo("Dashboard", () => new ucDashboard());
        btnNavMembers.Click += (_, _) => NavigateTo("Members", () => new ucMembers());
        btnNavPlans.Click += (_, _) => NavigateTo("Plans", () => new ucPlans());
        btnNavSubscriptions.Click += (_, _) => NavigateTo("Subscriptions", () => new ucSubscriptions());
        btnNavPayments.Click += (_, _) => NavigateTo("Payments", () => new ucPayments());
        btnNavTrainers.Click += (_, _) => NavigateTo("Trainers", () => new ucTrainers());
        btnNavAttendance.Click += (_, _) => NavigateTo("Attendance", () => new ucAttendance());
        btnLogout.Click += (_, _) => Close();

        pnlAvatar.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(AppTheme.Colors.DarkNavy);
            e.Graphics.FillEllipse(brush, 0, 0, 35, 35);
            TextRenderer.DrawText(e.Graphics, "", AppTheme.Fonts.LabelMd,
                new Rectangle(0, 0, 36, 36), AppTheme.Colors.OnDarkNavy,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        };
    }

    private void NavigateTo(string title, Func<UserControl> createView)
    {
        lblPageTitle.Text = title;
        foreach (var btn in _navButtons)
        {
            btn.IsActive = btn.Text.Equals(title, StringComparison.OrdinalIgnoreCase);
        }
        ShowScreen(createView());
    }

    public void ShowScreen(UserControl screen)
    {
        pnlMain.SuspendLayout();
        while (pnlMain.Controls.Count > 0)
        {
            Control old = pnlMain.Controls[0];
            pnlMain.Controls.RemoveAt(0);
            old.Dispose();
        }
        screen.Dock = DockStyle.Fill;
        pnlMain.Controls.Add(screen);
        pnlMain.ResumeLayout();
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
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
            NavigateTo("Dashboard", "Overview of memberships, revenue, and today's visits.", () => new ucDashboard());
        }
    }

    private void ApplyTheme()
    {
        lblBrand.Font = AppTheme.Fonts.HeadlineMd;
        lblPageTitle.Font = AppTheme.Fonts.HeadlineMd;
        lblPageSubtitle.Font = AppTheme.Fonts.BodySm;
        lblUserName.Font = AppTheme.Fonts.LabelMd;
        lblUserRole.Font = AppTheme.Fonts.BodySm;
        userPanel.Visible = false;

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

        foreach (SidebarButton button in _navButtons)
            AppTheme.StyleSecondaryButton(button);
        AppTheme.StyleSecondaryButton(btnLogout);

        btnNavDashboard.Click += (_, _) => NavigateTo("Dashboard", "Overview of memberships, revenue, and today's visits.", () => new ucDashboard());
        btnNavMembers.Click += (_, _) => NavigateTo("Members", "Manage member profiles and contact details.", () => new ucMembers());
        btnNavPlans.Click += (_, _) => NavigateTo("Plans", "Manage membership options and pricing.", () => new ucPlans());
        btnNavSubscriptions.Click += (_, _) => NavigateTo("Subscriptions", "Create and manage member subscriptions.", () => new ucSubscriptions());
        btnNavPayments.Click += (_, _) => NavigateTo("Payments", "Record and review payment transactions.", () => new ucPayments());
        btnNavTrainers.Click += (_, _) => NavigateTo("Trainers", "Manage trainer profiles and availability.", () => new ucTrainers());
        btnNavAttendance.Click += (_, _) => NavigateTo("Attendance", "Check members in and review today's attendance.", () => new ucAttendance());
        btnLogout.Click += (_, _) => Close();

    }

    private void NavigateTo(string title, string subtitle, Func<UserControl> createView)
    {
        lblPageTitle.Text = title;
        lblPageSubtitle.Text = subtitle;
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

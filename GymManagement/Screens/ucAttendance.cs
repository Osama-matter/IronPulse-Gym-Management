using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GymManagement.Controls;
using GymManagement.Data;
using GymManagement.Helpers;
using GymManagement.Styling;

namespace GymManagement.Screens;

public partial class ucAttendance : UserControl
{
    public ucAttendance()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ApplyTheme();

        btnCheckIn.Click += btnCheckIn_Click;
        btnCheckOut.Click += btnCheckOut_Click;
        Load += ucAttendance_Load;
    }

    private void ApplyTheme()
    {
        lblMemberId.Font = AppTheme.Fonts.TitleMd;
        txtMemberId.Font = new Font(AppTheme.Fonts.MonoMd.FontFamily, 26f, FontStyle.Bold, GraphicsUnit.Pixel);
        btnCheckIn.IconKind = AppIconKind.Login;
        btnCheckIn.Font = AppTheme.Fonts.LabelLg;
        btnCheckOut.IconKind = AppIconKind.Logout;
        btnCheckOut.Font = AppTheme.Fonts.LabelLg;

        picVerified.Image = AppIcons.Get(AppIconKind.Verified, AppTheme.Colors.OnSuccessContainer, 22);
        lblCheckInMessage.Font = AppTheme.Fonts.TitleMd;
        lblSubInfo.Font = AppTheme.Fonts.BodySm;

        lblLogTitle.Font = AppTheme.Fonts.TitleMd;
        lblLogSub.Font = AppTheme.Fonts.BodySm;

        txtMemberId.Enter += (_, _) => idBox.BorderColor = AppTheme.Colors.AccentOrange;
        txtMemberId.Leave += (_, _) => idBox.BorderColor = AppTheme.Colors.DarkNavy;

        GridHelper.Style(dgvTodayAttendance, "Status");
    }

    private void ucAttendance_Load(object? s, EventArgs e)
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        /* TODO [Owner: أسامة ممدوح] [Task: T15] - Load today's attendance with sp_GetTodayAttendance. */
        dgvTodayAttendance.DataSource = SampleData.GetTodayAttendance();
    }

    private void btnCheckIn_Click(object? s, EventArgs e)
    {
        /* TODO [Owner: أسامة ممدوح] [Task: T15] - Record check-in via sp_CheckIn using txtMemberId. */
    }

    private void btnCheckOut_Click(object? s, EventArgs e)
    {
        /* TODO [Owner: أسامة ممدوح] [Task: T15] - Record check-out via sp_CheckOut using txtMemberId. */
    }
}

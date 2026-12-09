using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using GymManagement.Controls;
using GymManagement.Helpers;
using GymManagement.Repositories;
using GymManagement.Services;
using GymManagement.Styling;

namespace GymManagement.Screens;

public partial class ucAttendance : UserControl
{
    private IAttendanceService? _attendanceService;

    public ucAttendance()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ApplyTheme();

        if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
        {
            _attendanceService = new AttendanceService(new AttendanceRepository());
        }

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

    private void LoadToday()
    {
        if (_attendanceService == null) return;

        try
        {
            DataTable table = _attendanceService.GetToday();
            dgvTodayAttendance.DataSource = table;
            lblLogSub.Text = $"{table.Rows.Count} check-ins today";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Database error: {ex.Message}", "Load Attendance", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ShowFeedback(bool success, string message, string subInfo)
    {
        Color text = success ? AppTheme.Colors.OnSuccessContainer : AppTheme.Colors.OnDangerContainer;

        feedbackCard.CardBackColor = success ? AppTheme.Colors.SuccessContainer : AppTheme.Colors.DangerContainer;
        feedbackCard.BorderColor = success ? AppTheme.Colors.Success : AppTheme.Colors.Danger;
        picVerified.Image = AppIcons.Get(success ? AppIconKind.Verified : AppIconKind.Visibility, text, 22);

        lblCheckInMessage.ForeColor = text;
        lblSubInfo.ForeColor = text;
        lblCheckInMessage.Text = message;
        lblSubInfo.Text = subInfo;

        feedbackCard.Invalidate();
    }

    private void ucAttendance_Load(object? s, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        lblCheckInMessage.Text = "Enter a member ID and press Check-In or Check-Out.";
        LoadToday();
    }

    private void btnCheckIn_Click(object? s, EventArgs e)
    {
        if (_attendanceService == null) return;

        try
        {
            int memberId = _attendanceService.CheckIn(txtMemberId.Text);
            ShowFeedback(true, $"Member MEM-{memberId} checked in", $"Time: {DateTime.Now:hh:mm tt}");
            txtMemberId.Clear();
            LoadToday();
        }
        catch (InvalidOperationException ex)
        {
            ShowFeedback(false, "Check-in refused", ex.Message);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Unexpected error: {ex.Message}", "Check-In", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnCheckOut_Click(object? s, EventArgs e)
    {
        if (_attendanceService == null) return;

        try
        {
            int memberId = _attendanceService.CheckOut(txtMemberId.Text);
            ShowFeedback(true, $"Member MEM-{memberId} checked out", $"Time: {DateTime.Now:hh:mm tt}");
            txtMemberId.Clear();
            LoadToday();
        }
        catch (InvalidOperationException ex)
        {
            ShowFeedback(false, "Check-out refused", ex.Message);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Unexpected error: {ex.Message}", "Check-Out", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
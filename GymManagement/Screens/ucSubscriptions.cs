using System;
using System.ComponentModel;
using System.Windows.Forms;
using GymManagement.Controls;
using GymManagement.Data;
using GymManagement.Styling;

namespace GymManagement.Screens;

public partial class ucSubscriptions : UserControl
{
    public ucSubscriptions()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ApplyTheme();

        cmbMember.SelectedIndex = 0;
        cmbPlan.SelectedIndex = 0;
        dtpStartDate.Value = new DateTime(2026, 12, 4);

        cmbPlan.SelectedIndexChanged += (_, _) => UpdateAutoPreview();
        dtpStartDate.ValueChanged += (_, _) => UpdateAutoPreview();
        UpdateAutoPreview();

        btnNew.Click += btnNew_Click;
        btnRenew.Click += btnRenew_Click;
        btnCancel.Click += btnCancel_Click;
        Load += ucSubscriptions_Load;
    }

    private void ApplyTheme()
    {
        lblFormTitle.Font = AppTheme.Fonts.TitleMd;
        lblMember.Font = AppTheme.Fonts.LabelMd;
        lblPlan.Font = AppTheme.Fonts.LabelMd;
        lblStartDate.Font = AppTheme.Fonts.LabelMd;
        lblEndDate.Font = AppTheme.Fonts.LabelMd;
        lblPrice.Font = AppTheme.Fonts.LabelMd;
        lblGridTitle.Font = AppTheme.Fonts.TitleMd;

        cmbMember.Font = AppTheme.Fonts.BodyMd;
        cmbPlan.Font = AppTheme.Fonts.BodyMd;
        dtpStartDate.Font = AppTheme.Fonts.MonoMd;
        txtEndDate.Font = AppTheme.Fonts.MonoMd;
        txtPrice.Font = AppTheme.Fonts.MonoMd;

        cmbMember.Enter += (_, _) => boxMember.BorderColor = AppTheme.Colors.AccentOrange;
        cmbMember.Leave += (_, _) => boxMember.BorderColor = AppTheme.Colors.BorderStrong;
        cmbPlan.Enter += (_, _) => boxPlan.BorderColor = AppTheme.Colors.AccentOrange;
        cmbPlan.Leave += (_, _) => boxPlan.BorderColor = AppTheme.Colors.BorderStrong;
        dtpStartDate.Enter += (_, _) => boxStartDate.BorderColor = AppTheme.Colors.AccentOrange;
        dtpStartDate.Leave += (_, _) => boxStartDate.BorderColor = AppTheme.Colors.BorderStrong;

        GridHelper.Style(dgvSubscriptions, "Status");
    }

    private void UpdateAutoPreview()
    {
        (int days, decimal price) = cmbPlan.SelectedIndex switch
        {
            0 => (365, 380.00m),
            1 => (90, 105.00m),
            2 => (30, 39.00m),
            3 => (30, 149.00m),
            _ => (30, 39.00m)
        };
        txtEndDate.Text = dtpStartDate.Value.AddDays(days).ToString("yyyy-MM-dd");
        txtPrice.Text = $"${price:0.00}";
    }

    private void ucSubscriptions_Load(object? s, EventArgs e)
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        /* TODO [Owner: أسامة ممدوح] [Task: T11] - Load subscriptions with sp_GetAllSubscriptions. */
        dgvSubscriptions.DataSource = SampleData.GetSubscriptions();
    }

    private void btnNew_Click(object? s, EventArgs e) { /* TODO [Owner: أسامة ممدوح] [Task: T11] - Create subscription via sp_CreateSubscription. */ }
    private void btnRenew_Click(object? s, EventArgs e) { /* TODO [Owner: أسامة ممدوح] [Task: T11] - Renew selected subscription. */ }
    private void btnCancel_Click(object? s, EventArgs e) { /* TODO [Owner: أسامة ممدوح] [Task: T11] - Cancel selected subscription. */ }
}

using System;
using System.ComponentModel;
using System.Windows.Forms;
using GymManagement.Controls;
using GymManagement.Models;
using GymManagement.Models.Dtos;
using GymManagement.Repositories;
using GymManagement.Services;
using GymManagement.Styling;

namespace GymManagement.Screens;

public partial class ucSubscriptions : UserControl
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly IMemberService _memberService;
    private readonly IPlanService _planService;
    private int? _selectedSubscriptionId;
    private bool _loadingGrid;

    public ucSubscriptions()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ApplyTheme();
        _subscriptionService = new SubscriptionService(new SubscriptionRepository());
        _memberService = new MemberService(new MemberRepository());
        _planService = new PlanService(new PlanRepository());
        btnNew.Click += btnNew_Click;
        btnRenew.Click += btnRenew_Click;
        btnCancel.Click += btnCancel_Click;
        dgvSubscriptions.SelectionChanged += DgvSubscriptions_SelectionChanged;
        cmbPlan.SelectedIndexChanged += (_, _) => UpdatePlanPreview();
        dtpStartDate.ValueChanged += (_, _) => UpdatePlanPreview();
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
        foreach (Control input in new Control[] { cmbMember, cmbPlan, dtpStartDate })
            AppTheme.StyleInput(input);
        cmbMember.Enter += (_, _) => boxMember.BorderColor = AppTheme.Colors.AccentOrange;
        cmbMember.Leave += (_, _) => boxMember.BorderColor = AppTheme.Colors.BorderStrong;
        cmbPlan.Enter += (_, _) => boxPlan.BorderColor = AppTheme.Colors.AccentOrange;
        cmbPlan.Leave += (_, _) => boxPlan.BorderColor = AppTheme.Colors.BorderStrong;
        dtpStartDate.Enter += (_, _) => boxStartDate.BorderColor = AppTheme.Colors.AccentOrange;
        dtpStartDate.Leave += (_, _) => boxStartDate.BorderColor = AppTheme.Colors.BorderStrong;
        GridHelper.Style(dgvSubscriptions, "Status");
        AppTheme.StyleCard(topCard);
        AppTheme.StyleCard(bottomCard);
        AppTheme.StylePrimaryButton(btnNew);
        AppTheme.StyleSecondaryButton(btnRenew);
        AppTheme.StyleDangerButton(btnCancel);
        dgvSubscriptions.AutoGenerateColumns = false;
        dgvSubscriptions.Columns.Add(Column("Member", nameof(SubscriptionListItem.MemberName)));
        dgvSubscriptions.Columns.Add(Column("Plan", nameof(SubscriptionListItem.PlanName)));
        dgvSubscriptions.Columns.Add(Column("Start Date", nameof(SubscriptionListItem.StartDate), "yyyy-MM-dd"));
        dgvSubscriptions.Columns.Add(Column("End Date", nameof(SubscriptionListItem.EndDate), "yyyy-MM-dd"));
        dgvSubscriptions.Columns.Add(Column("Price", nameof(SubscriptionListItem.Price), "N2 'EGP'"));
        dgvSubscriptions.Columns.Add(Column("Status", nameof(SubscriptionListItem.DisplayStatus)));
    }

    private static DataGridViewTextBoxColumn Column(string header, string property, string? format = null) => new()
    {
        HeaderText = header,
        Name = header,
        DataPropertyName = property,
        DefaultCellStyle = new DataGridViewCellStyle { Format = format ?? string.Empty }
    };

    private void ucSubscriptions_Load(object? s, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        try { LoadLookups(); LoadGrid(); }
        catch (InvalidOperationException ex) { ShowWarning(ex.Message); }
        catch { ShowUnexpectedError(); }
    }

    private void LoadLookups()
    {
        cmbMember.DisplayMember = nameof(Member.FullName);
        cmbMember.ValueMember = nameof(Member.MemberID);
        cmbMember.DataSource = _memberService.GetAll().FindAll(member => member.IsActive);
        cmbMember.SelectedIndex = -1;
        cmbPlan.DisplayMember = nameof(Plan.PlanName);
        cmbPlan.ValueMember = nameof(Plan.PlanID);
        cmbPlan.DataSource = _planService.GetAll();
        cmbPlan.SelectedIndex = -1;
        UpdatePlanPreview();
    }

    private void LoadGrid()
    {
        _loadingGrid = true;
        try
        {
            dgvSubscriptions.DataSource = _subscriptionService.GetAll();
            dgvSubscriptions.ClearSelection();
            _selectedSubscriptionId = null;
        }
        finally { _loadingGrid = false; }
    }

    private void UpdatePlanPreview()
    {
        if (cmbPlan.SelectedItem is not Plan plan)
        {
            txtEndDate.Text = string.Empty;
            txtPrice.Text = string.Empty;
            return;
        }
        txtEndDate.Text = dtpStartDate.Value.Date.AddDays(plan.DurationDays).ToString("yyyy-MM-dd");
        txtPrice.Text = $"{plan.Price:N2} EGP";
    }

    private void DgvSubscriptions_SelectionChanged(object? sender, EventArgs e)
    {
        if (_loadingGrid || dgvSubscriptions.CurrentRow?.DataBoundItem is not SubscriptionListItem item) return;
        _selectedSubscriptionId = item.SubscriptionID;
        cmbMember.SelectedValue = item.MemberID;
        cmbPlan.SelectedValue = item.PlanID;
        dtpStartDate.Value = item.StartDate;
        UpdatePlanPreview();
    }

    private void btnNew_Click(object? s, EventArgs e)
    {
        if (!ReadInputs(out int memberId, out int planId, out DateTime startDate)) return;
        if (!ValidateInputs(memberId, planId, startDate)) return;
        try
        {
            _subscriptionService.Add(memberId, planId, startDate);
            MessageBox.Show("Subscription created successfully.", "Subscriptions", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearInputs();
            LoadGrid();
        }
        catch (InvalidOperationException ex) { ShowWarning(ex.Message); }
        catch { ShowUnexpectedError(); }
    }

    private void btnRenew_Click(object? s, EventArgs e)
    {
        if (!ValidateSelectedSubscription()) return;
        if (!ReadInputs(out int memberId, out int planId, out DateTime startDate)) return;
        if (!ValidateInputs(memberId, planId, startDate)) return;
        try
        {
            _subscriptionService.Renew(_selectedSubscriptionId!.Value, startDate);
            MessageBox.Show("Subscription renewed successfully.", "Subscriptions", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearInputs();
            LoadGrid();
        }
        catch (InvalidOperationException ex) { ShowWarning(ex.Message); }
        catch { ShowUnexpectedError(); }
    }

    private void btnCancel_Click(object? s, EventArgs e)
    {
        if (!ValidateSelectedSubscription()) return;
        if (MessageBox.Show("Cancel the selected subscription?", "Confirm Cancellation",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            _subscriptionService.Cancel(_selectedSubscriptionId!.Value);
            MessageBox.Show("Subscription cancelled successfully.", "Subscriptions", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearInputs();
            LoadGrid();
        }
        catch (InvalidOperationException ex) { ShowWarning(ex.Message); }
        catch { ShowUnexpectedError(); }
    }

    private bool ReadInputs(out int memberId, out int planId, out DateTime startDate)
    {
        memberId = 0;
        planId = 0;
        startDate = dtpStartDate.Value.Date;
        if (!TryReadComboId(cmbMember, out memberId)) { ShowWarning("Please select a member."); return false; }
        if (!TryReadComboId(cmbPlan, out planId)) { ShowWarning("Please select a plan."); return false; }
        return true;
    }

    private bool ValidateInputs(int memberId, int planId, DateTime startDate)
    {
        if (memberId <= 0 || planId <= 0) { ShowWarning("Please select a valid member and plan."); return false; }
        if (cmbPlan.SelectedItem is not Plan plan || startDate.Date.AddDays(plan.DurationDays) <= startDate.Date)
        {
            ShowWarning("The subscription end date must be after the start date.");
            return false;
        }
        return true;
    }

    private bool ValidateSelectedSubscription()
    {
        if (_selectedSubscriptionId is > 0) return true;
        ShowWarning("Please select a subscription from the grid.");
        return false;
    }

    private static bool TryReadComboId(ComboBox combo, out int value)
    {
        value = 0;
        return combo.SelectedValue is not null && int.TryParse(combo.SelectedValue.ToString(), out value);
    }

    private void ClearInputs()
    {
        _selectedSubscriptionId = null;
        cmbMember.SelectedIndex = -1;
        cmbPlan.SelectedIndex = -1;
        dtpStartDate.Value = DateTime.Today;
        txtEndDate.Text = string.Empty;
        txtPrice.Text = string.Empty;
        dgvSubscriptions.ClearSelection();
    }

    private static void ShowWarning(string message) =>
        MessageBox.Show(message, "Subscriptions", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private static void ShowUnexpectedError() =>
        MessageBox.Show("Something went wrong.", "Subscriptions", MessageBoxButtons.OK, MessageBoxIcon.Error);
}

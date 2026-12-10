using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using GymManagement.Controls;
using GymManagement.Helpers;
using GymManagement.Styling;

namespace GymManagement.Screens;

public partial class ucPlans : UserControl
{
    private DataTable _plansTable = new();

    public ucPlans()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ApplyTheme();

        dgvPlans.SelectionChanged += DgvPlans_SelectionChanged;
        txtSearch.TextChanged += txtSearch_TextChanged;
        btnAdd.Click += btnAdd_Click;
        btnUpdate.Click += btnUpdate_Click;
        btnDelete.Click += btnDelete_Click;
        btnClear.Click += btnClear_Click;
        Load += ucPlans_Load;
    }

    private void ApplyTheme()
    {
        lblSearch.Font = AppTheme.Fonts.LabelMd;
        txtSearch.Font = AppTheme.Fonts.BodyMd;
        picSearch.Image = AppIcons.Get(AppIconKind.Search, AppTheme.Colors.MutedText, 16);

        lblFormTitle.Font = AppTheme.Fonts.TitleMd;
        lblSelectedId.Font = AppTheme.Fonts.BodySm;
        lblPlanName.Font = AppTheme.Fonts.LabelMd;
        lblDays.Font = AppTheme.Fonts.LabelMd;
        lblPrice.Font = AppTheme.Fonts.LabelMd;
        lblDescription.Font = AppTheme.Fonts.LabelMd;

        txtPlanName.Font = AppTheme.Fonts.BodyMd;
        numDurationDays.Font = AppTheme.Fonts.MonoMd;
        numPrice.Font = AppTheme.Fonts.MonoMd;
        txtDescription.Font = AppTheme.Fonts.BodyMd;
        chkIsActive.Font = AppTheme.Fonts.BodyMd;

        BindFocusBorder(txtSearch, searchBox);
        BindFocusBorder(txtPlanName, boxPlanName);
        BindFocusBorder(numDurationDays, boxDays);
        BindFocusBorder(numPrice, boxPrice);
        BindFocusBorder(txtDescription, boxDescription);

        foreach (Control input in new Control[]
        {
            txtSearch, txtPlanName, numDurationDays, numPrice, txtDescription
        }) AppTheme.StyleInput(input);

        GridHelper.Style(dgvPlans, "Status");
        AppTheme.StyleCard(leftCard);
        AppTheme.StyleCard(rightCard);
        AppTheme.StylePrimaryButton(btnAdd);
        AppTheme.StyleSecondaryButton(btnUpdate);
        AppTheme.StyleSecondaryButton(btnClear);
        AppTheme.StyleDangerButton(btnDelete);
    }

    private static void BindFocusBorder(Control input, RoundedCard box)
    {
        input.Enter += (_, _) => box.BorderColor = AppTheme.Colors.AccentOrange;
        input.Leave += (_, _) => box.BorderColor = AppTheme.Colors.BorderStrong;
    }

    private void DgvPlans_SelectionChanged(object? sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (dgvPlans.CurrentRow == null || dgvPlans.CurrentRow.Index < 0) return;
        if (!dgvPlans.Columns.Contains("Plan ID")) return;
        var row = dgvPlans.CurrentRow;
        lblSelectedId.Text = $"Selected: {row.Cells["Plan ID"].Value}";
        txtPlanName.Text = row.Cells["Plan Name"].Value?.ToString() ?? string.Empty;
        txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? string.Empty;
        if (int.TryParse(row.Cells["Days"].Value?.ToString(), out int days))
        {
            numDurationDays.Value = Math.Clamp(days, numDurationDays.Minimum, numDurationDays.Maximum);
        }
        if (decimal.TryParse(row.Cells["NumericPrice"].Value?.ToString(), out decimal price))
        {
            numPrice.Value = Math.Clamp(price, numPrice.Minimum, numPrice.Maximum);
        }
        chkIsActive.Checked = (row.Cells["Status"].Value?.ToString() ?? "") == "Active";
    }

    private void ucPlans_Load(object? s, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        /* TODO [Owner: أسامة ممدوح] [Task: T09] - Load plans with sp_GetAllPlans. */
    }

    private void btnAdd_Click(object? s, EventArgs e) { /* TODO [Owner: أسامة ممدوح] [Task: T09] - Validate and call sp_AddPlan. */ }
    private void btnUpdate_Click(object? s, EventArgs e) { /* TODO [Owner: أسامة ممدوح] [Task: T09] - Validate and call sp_UpdatePlan. */ }
    private void btnDelete_Click(object? s, EventArgs e) { /* TODO [Owner: أسامة ممدوح] [Task: T09] - Confirm and call sp_DeletePlan. */ }

    private void btnClear_Click(object? s, EventArgs e)
    {
        /* TODO [Owner: أسامة ممدوح] [Task: T09] - Clear plan fields. */
        lblSelectedId.Text = "New Plan";
        txtPlanName.Clear();
        txtDescription.Clear();
        numDurationDays.Value = 30;
        numPrice.Value = 39.00m;
        chkIsActive.Checked = true;
        dgvPlans.ClearSelection();
    }

    private void txtSearch_TextChanged(object? s, EventArgs e)
    {
        if (_plansTable.Columns.Count == 0) return;
        string q = txtSearch.Text.Trim().Replace("'", "''");
        _plansTable.DefaultView.RowFilter = string.IsNullOrEmpty(q)
            ? string.Empty
            : $"[Plan Name] LIKE '%{q}%' OR [Plan ID] LIKE '%{q}%'";
    }
}

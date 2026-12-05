using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using GymManagement.Controls;
using GymManagement.Data;
using GymManagement.Helpers;
using GymManagement.Styling;

namespace GymManagement.Screens;

public partial class ucTrainers : UserControl
{
    private DataTable _trainersTable = new();

    public ucTrainers()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ApplyTheme();

        dgvTrainers.SelectionChanged += DgvTrainers_SelectionChanged;
        txtSearch.TextChanged += txtSearch_TextChanged;
        btnAdd.Click += btnAdd_Click;
        btnUpdate.Click += btnUpdate_Click;
        btnDelete.Click += btnDelete_Click;
        btnClear.Click += btnClear_Click;
        Load += ucTrainers_Load;
    }

    private void ApplyTheme()
    {
        lblSearch.Font = AppTheme.Fonts.LabelMd;
        txtSearch.Font = AppTheme.Fonts.BodyMd;
        picSearch.Image = AppIcons.Get(AppIconKind.Search, AppTheme.Colors.MutedText, 16);

        lblFormTitle.Font = AppTheme.Fonts.TitleMd;
        lblSelectedId.Font = AppTheme.Fonts.BodySm;
        lblFullName.Font = AppTheme.Fonts.LabelMd;
        lblPhone.Font = AppTheme.Fonts.LabelMd;
        lblRate.Font = AppTheme.Fonts.LabelMd;
        lblEmail.Font = AppTheme.Fonts.LabelMd;
        lblSpecialty.Font = AppTheme.Fonts.LabelMd;

        txtFullName.Font = AppTheme.Fonts.BodyMd;
        txtPhone.Font = AppTheme.Fonts.BodyMd;
        numHourlyRate.Font = AppTheme.Fonts.MonoMd;
        txtEmail.Font = AppTheme.Fonts.BodyMd;
        cmbSpecialty.Font = AppTheme.Fonts.BodyMd;
        chkAvailable.Font = AppTheme.Fonts.BodyMd;

        BindFocusBorder(txtSearch, searchBox);
        BindFocusBorder(txtFullName, boxFullName);
        BindFocusBorder(txtPhone, boxPhone);
        BindFocusBorder(numHourlyRate, boxRate);
        BindFocusBorder(txtEmail, boxEmail);
        BindFocusBorder(cmbSpecialty, boxSpecialty);

        GridHelper.Style(dgvTrainers, "Status");
    }

    private static void BindFocusBorder(Control input, RoundedCard box)
    {
        input.Enter += (_, _) => box.BorderColor = AppTheme.Colors.AccentOrange;
        input.Leave += (_, _) => box.BorderColor = AppTheme.Colors.BorderStrong;
    }

    private void DgvTrainers_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvTrainers.CurrentRow == null || dgvTrainers.CurrentRow.Index < 0) return;
        var row = dgvTrainers.CurrentRow;
        lblSelectedId.Text = $"Selected: {row.Cells["ID"].Value}";
        txtFullName.Text = row.Cells["Full Name"].Value?.ToString() ?? string.Empty;
        txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? string.Empty;
        txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? string.Empty;
        cmbSpecialty.SelectedItem = row.Cells["Specialty"].Value?.ToString() ?? "Strength & Conditioning";
        if (decimal.TryParse(row.Cells["NumericRate"].Value?.ToString(), out decimal rate))
        {
            numHourlyRate.Value = Math.Clamp(rate, numHourlyRate.Minimum, numHourlyRate.Maximum);
        }
        chkAvailable.Checked = (row.Cells["Status"].Value?.ToString() ?? "") == "Available";
    }

    private void ucTrainers_Load(object? s, EventArgs e)
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        /* TODO [Owner: أسامة ممدوح] [Task: T14] - Load trainers with sp_GetAllTrainers. */
        _trainersTable = SampleData.GetTrainers();
        dgvTrainers.DataSource = _trainersTable;
        if (dgvTrainers.Columns.Contains("Phone")) dgvTrainers.Columns["Phone"].Visible = false;
        if (dgvTrainers.Columns.Contains("Email")) dgvTrainers.Columns["Email"].Visible = false;
        if (dgvTrainers.Columns.Contains("NumericRate")) dgvTrainers.Columns["NumericRate"].Visible = false;
    }

    private void btnAdd_Click(object? s, EventArgs e) { /* TODO [Owner: أسامة ممدوح] [Task: T14] - Validate and call sp_AddTrainer. */ }
    private void btnUpdate_Click(object? s, EventArgs e) { /* TODO [Owner: أسامة ممدوح] [Task: T14] - Validate and call sp_UpdateTrainer. */ }
    private void btnDelete_Click(object? s, EventArgs e) { /* TODO [Owner: أسامة ممدوح] [Task: T14] - Confirm and call sp_DeleteTrainer. */ }

    private void btnClear_Click(object? s, EventArgs e)
    {
        /* TODO [Owner: أسامة ممدوح] [Task: T14] - Clear trainer fields. */
        lblSelectedId.Text = "New Trainer";
        txtFullName.Clear();
        txtPhone.Clear();
        txtEmail.Clear();
        numHourlyRate.Value = 50.00m;
        cmbSpecialty.SelectedIndex = 0;
        chkAvailable.Checked = true;
        dgvTrainers.ClearSelection();
    }

    private void txtSearch_TextChanged(object? s, EventArgs e)
    {
        string q = txtSearch.Text.Trim().Replace("'", "''");
        _trainersTable.DefaultView.RowFilter = string.IsNullOrEmpty(q)
            ? string.Empty
            : $"[Full Name] LIKE '%{q}%' OR [Specialty] LIKE '%{q}%' OR [ID] LIKE '%{q}%'";
    }
}

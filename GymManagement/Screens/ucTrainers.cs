using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using GymManagement.Controls;
using GymManagement.Helpers;
using GymManagement.Models;
using GymManagement.Repositories;
using GymManagement.Services;
using GymManagement.Styling;

namespace GymManagement.Screens;

public partial class ucTrainers : UserControl
{
    private ITrainerService? _trainerService;
    private int? _selectedTrainerId;

    public ucTrainers()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ApplyTheme();

        if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
        {
            _trainerService = new TrainerService(new TrainerRepository());
        }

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

        foreach (Control input in new Control[]
        {
            txtSearch, txtFullName, txtPhone, numHourlyRate, txtEmail, cmbSpecialty
        }) AppTheme.StyleInput(input);

        GridHelper.Style(dgvTrainers, "Status");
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

    private void LoadTrainers(string? search = null)
    {
        if (_trainerService == null) return;

        try
        {
            List<Trainer> trainers = _trainerService.GetAll(search);
            dgvTrainers.DataSource = trainers;
            ConfigureGridColumns();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Trainers", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Database error: {ex.Message}", "Load Trainers", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ConfigureGridColumns()
    {
        HideColumn(nameof(Trainer.IsActive));

        RenameColumn(nameof(Trainer.TrainerID), "ID");
        RenameColumn(nameof(Trainer.FullName), "Full Name");
        RenameColumn(nameof(Trainer.HourlyRate), "Hourly Rate");
        RenameColumn(nameof(Trainer.IsAvailable), "Available");
        if (dgvTrainers.Columns.Contains(nameof(Trainer.HourlyRate)))
            dgvTrainers.Columns[nameof(Trainer.HourlyRate)].DefaultCellStyle.Format = "N2 'EGP'";
        if (dgvTrainers.Columns.Contains(nameof(Trainer.HourlyRate)))
            dgvTrainers.Columns[nameof(Trainer.HourlyRate)].DefaultCellStyle.Format = "N2 'EGP'";
    }

    private void HideColumn(string name)
    {
        if (dgvTrainers.Columns.Contains(name))
            dgvTrainers.Columns[name].Visible = false;
    }

    private void RenameColumn(string name, string header)
    {
        if (dgvTrainers.Columns.Contains(name))
            dgvTrainers.Columns[name].HeaderText = header;
    }

    private string GetSelectedSpecialty() =>
        cmbSpecialty.SelectedItem?.ToString() ?? string.Empty;

    private void DgvTrainers_SelectionChanged(object? sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (dgvTrainers.CurrentRow?.DataBoundItem is not Trainer t) return;

        _selectedTrainerId = t.TrainerID;
        lblSelectedId.Text = $"Selected: TR-{t.TrainerID}";
        txtFullName.Text = t.FullName;
        txtPhone.Text = t.Phone;
        txtEmail.Text = t.Email ?? string.Empty;

        if (!cmbSpecialty.Items.Contains(t.Specialty))
            cmbSpecialty.Items.Add(t.Specialty);
        cmbSpecialty.SelectedItem = t.Specialty;

        numHourlyRate.Value = Math.Clamp(t.HourlyRate, numHourlyRate.Minimum, numHourlyRate.Maximum);
        chkAvailable.Checked = t.IsAvailable;
    }

    private void ucTrainers_Load(object? s, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        LoadTrainers();
    }

    private void btnAdd_Click(object? s, EventArgs e)
    {
        if (_trainerService == null) return;

        try
        {
            int newId = _trainerService.Add(
                txtFullName.Text,
                txtPhone.Text,
                txtEmail.Text,
                GetSelectedSpecialty(),
                numHourlyRate.Value,
                chkAvailable.Checked);

            LoadTrainers(txtSearch.Text);
            ClearEditor();
            MessageBox.Show($"Trainer added successfully (ID: {newId}).", "Trainers", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Add Trainer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Unexpected error: {ex.Message}", "Add Trainer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnUpdate_Click(object? s, EventArgs e)
    {
        if (_trainerService == null) return;
        if (!_selectedTrainerId.HasValue)
        {
            MessageBox.Show("Please select a trainer to update.", "Update Trainer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _trainerService.Update(
                _selectedTrainerId.Value,
                txtFullName.Text,
                txtPhone.Text,
                txtEmail.Text,
                GetSelectedSpecialty(),
                numHourlyRate.Value,
                chkAvailable.Checked);

            LoadTrainers(txtSearch.Text);
            MessageBox.Show("Trainer updated successfully.", "Trainers", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Update Trainer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Unexpected error: {ex.Message}", "Update Trainer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDelete_Click(object? s, EventArgs e)
    {
        if (_trainerService == null) return;
        if (!_selectedTrainerId.HasValue)
        {
            MessageBox.Show("Please select a trainer to delete.", "Delete Trainer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Are you sure you want to delete this trainer?", "Confirm Delete",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _trainerService.Delete(_selectedTrainerId.Value);
            LoadTrainers(txtSearch.Text);
            ClearEditor();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Delete Trainer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Unexpected error: {ex.Message}", "Delete Trainer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnClear_Click(object? s, EventArgs e)
    {
        ClearEditor();
    }

    private void ClearEditor()
    {
        _selectedTrainerId = null;
        lblSelectedId.Text = "New Trainer";
        txtFullName.Clear();
        txtPhone.Clear();
        txtEmail.Clear();
        numHourlyRate.Value = 50.00m;
        if (cmbSpecialty.Items.Count > 0) cmbSpecialty.SelectedIndex = 0;
        chkAvailable.Checked = true;
        dgvTrainers.ClearSelection();
    }

    private void txtSearch_TextChanged(object? s, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        LoadTrainers(txtSearch.Text);
    }
}

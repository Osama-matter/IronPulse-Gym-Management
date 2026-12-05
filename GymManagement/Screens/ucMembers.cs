using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using GymManagement.Controls;
using GymManagement.Data;
using GymManagement.Helpers;
using GymManagement.Styling;

namespace GymManagement.Screens;

public partial class ucMembers : UserControl
{
    private DataTable _membersTable = new();

    public ucMembers()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ApplyTheme();

        dgvMembers.SelectionChanged += DgvMembers_SelectionChanged;
        txtSearch.TextChanged += txtSearch_TextChanged;
        btnAdd.Click += btnAdd_Click;
        btnUpdate.Click += btnUpdate_Click;
        btnDelete.Click += btnDelete_Click;
        btnClear.Click += btnClear_Click;
        Load += ucMembers_Load;
    }

    private void ApplyTheme()
    {
        lblSearch.Font = AppTheme.Fonts.LabelMd;
        txtSearch.Font = AppTheme.Fonts.BodyMd;
        picSearch.Image = AppIcons.Get(AppIconKind.Search, AppTheme.Colors.MutedText, 16);
        lblCount.Font = AppTheme.Fonts.BodySm;

        lblFormTitle.Font = AppTheme.Fonts.TitleMd;
        lblSelectedId.Font = AppTheme.Fonts.BodySm;
        lblFullName.Font = AppTheme.Fonts.LabelMd;
        lblPhone.Font = AppTheme.Fonts.LabelMd;
        lblGender.Font = AppTheme.Fonts.LabelMd;
        lblEmail.Font = AppTheme.Fonts.LabelMd;
        lblBirth.Font = AppTheme.Fonts.LabelMd;
        lblAddress.Font = AppTheme.Fonts.LabelMd;

        txtFullName.Font = AppTheme.Fonts.BodyMd;
        txtPhone.Font = AppTheme.Fonts.BodyMd;
        cmbGender.Font = AppTheme.Fonts.BodyMd;
        txtEmail.Font = AppTheme.Fonts.BodyMd;
        dtpBirthDate.Font = AppTheme.Fonts.MonoMd;
        txtAddress.Font = AppTheme.Fonts.BodyMd;

        BindFocusBorder(txtSearch, searchBox);
        BindFocusBorder(txtFullName, boxFullName);
        BindFocusBorder(txtPhone, boxPhone);
        BindFocusBorder(cmbGender, boxGender);
        BindFocusBorder(txtEmail, boxEmail);
        BindFocusBorder(dtpBirthDate, boxBirth);
        BindFocusBorder(txtAddress, boxAddress);

        GridHelper.Style(dgvMembers);
    }

    private static void BindFocusBorder(Control input, RoundedCard box)
    {
        input.Enter += (_, _) => box.BorderColor = AppTheme.Colors.AccentOrange;
        input.Leave += (_, _) => box.BorderColor = AppTheme.Colors.BorderStrong;
    }

    private void DgvMembers_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvMembers.CurrentRow == null || dgvMembers.CurrentRow.Index < 0) return;
        var row = dgvMembers.CurrentRow;
        lblSelectedId.Text = $"Selected: {row.Cells["ID"].Value}";
        txtFullName.Text = row.Cells["Full Name"].Value?.ToString() ?? string.Empty;
        txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? string.Empty;
        cmbGender.SelectedItem = row.Cells["Gender"].Value?.ToString() ?? "Male";
        txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? string.Empty;
        txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? string.Empty;
        if (DateTime.TryParse(row.Cells["Birth Date"].Value?.ToString(), out var dob))
        {
            dtpBirthDate.Value = dob;
        }
    }

    private void ucMembers_Load(object? s, EventArgs e)
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        /* TODO [Owner: أسامة ممدوح] [Task: T07] - Load members with sp_GetAllMembers. */
        _membersTable = SampleData.GetMembers();
        dgvMembers.DataSource = _membersTable;
        if (dgvMembers.Columns.Contains("Email")) dgvMembers.Columns["Email"].Visible = false;
        if (dgvMembers.Columns.Contains("Address")) dgvMembers.Columns["Address"].Visible = false;
    }

    private void btnAdd_Click(object? s, EventArgs e) { /* TODO [Owner: أسامة ممدوح] [Task: T07] - Validate and call sp_AddMember. */ }
    private void btnUpdate_Click(object? s, EventArgs e) { /* TODO [Owner: أسامة ممدوح] [Task: T07] - Validate and call sp_UpdateMember. */ }
    private void btnDelete_Click(object? s, EventArgs e) { /* TODO [Owner: أسامة ممدوح] [Task: T07] - Confirm and call sp_DeleteMember for soft delete. */ }

    private void btnClear_Click(object? s, EventArgs e)
    {
        /* TODO [Owner: أسامة ممدوح] [Task: T07] - Clear fields. */
        lblSelectedId.Text = "New Member";
        txtFullName.Clear();
        txtPhone.Clear();
        txtEmail.Clear();
        txtAddress.Clear();
        cmbGender.SelectedIndex = 0;
        dtpBirthDate.Value = DateTime.Today.AddYears(-20);
        dgvMembers.ClearSelection();
    }

    private void txtSearch_TextChanged(object? s, EventArgs e)
    {
        /* TODO [Owner: أسامة ممدوح] [Task: T07] - Call sp_SearchMembers with txtSearch. */
        string q = txtSearch.Text.Trim().Replace("'", "''");
        _membersTable.DefaultView.RowFilter = string.IsNullOrEmpty(q)
            ? string.Empty
            : $"[Full Name] LIKE '%{q}%' OR [Phone] LIKE '%{q}%' OR [Email] LIKE '%{q}%' OR [ID] LIKE '%{q}%'";
    }
}

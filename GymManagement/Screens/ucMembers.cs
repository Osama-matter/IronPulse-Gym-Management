using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using GymManagement.Controls;
using GymManagement.Helpers;
using GymManagement.Models;
using GymManagement.Models.Enum;
using GymManagement.Repositories;
using GymManagement.Services;
using GymManagement.Styling;

namespace GymManagement.Screens;

public partial class ucMembers : UserControl
{
    private IMemberService? _memberService;
    private int? _selectedMemberId;

    public ucMembers()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ApplyTheme();

        if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
        {
            _memberService = new MemberService(new MemberRepository());
            cmbGender.DataSource = Enum.GetValues(typeof(Gender));
        }

        dgvMembers.SelectionChanged += DgvMembers_SelectionChanged;
        txtSearch.TextChanged += txtSearch_TextChanged;
        btnAdd.Click += btnAdd_Click;
        btnUpdate.Click += btnUpdate_Click;
        btnDelete.Click += btnDelete_Click;
        btnClear.Click += btnClear_Click;
        Load += ucMembers_Load;
    }

    public void Init(IMemberService service)
    {
        _memberService = service ?? throw new ArgumentNullException(nameof(service));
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

        foreach (Control input in new Control[]
        {
            txtSearch, txtFullName, txtPhone, cmbGender, txtEmail, dtpBirthDate, txtAddress
        }) AppTheme.StyleInput(input);

        GridHelper.Style(dgvMembers);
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

    private void LoadMembers(string? search = null)
    {
        if (_memberService == null) return;

        try
        {
            List<Member> members = _memberService.GetAll(search);
            dgvMembers.DataSource = members;
            ConfigureGridColumns();
            lblCount.Text = $"Showing {members.Count} members • Click a row to populate the editor";
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Members", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Database error: {ex.Message}", "Load Members", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ConfigureGridColumns()
    {
        HideColumn(nameof(Member.Email));
        HideColumn(nameof(Member.Address));
        HideColumn(nameof(Member.JoinDate));
        HideColumn(nameof(Member.IsActive));
        HideColumn(nameof(Member.Subscriptions));
        HideColumn(nameof(Member.Attendances));

        RenameColumn(nameof(Member.MemberID), "ID");
        RenameColumn(nameof(Member.FullName), "Full Name");
        RenameColumn(nameof(Member.BirthDate), "Birth Date");
    }

    private void HideColumn(string name)
    {
        if (dgvMembers.Columns.Contains(name))
            dgvMembers.Columns[name].Visible = false;
    }

    private void RenameColumn(string name, string header)
    {
        if (dgvMembers.Columns.Contains(name))
            dgvMembers.Columns[name].HeaderText = header;
    }

    private Gender GetSelectedGender() =>
        cmbGender.SelectedItem is Gender g ? g : Gender.Male;

    private static string GetUserFacingMessage(InvalidOperationException ex) =>
        ex.Message == "رقم التليفون ده مسجل لعضو تاني"
            ? "This phone number is already assigned to another member."
            : ex.Message;

    private void DgvMembers_SelectionChanged(object? sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (dgvMembers.CurrentRow?.DataBoundItem is not Member m) return;

        _selectedMemberId = m.MemberID;
        lblSelectedId.Text = $"Selected: MEM-{m.MemberID}";
        txtFullName.Text = m.FullName;
        txtPhone.Text = m.Phone;
        cmbGender.SelectedItem = m.Gender;
        txtEmail.Text = m.Email ?? string.Empty;
        txtAddress.Text = m.Address ?? string.Empty;
        dtpBirthDate.Value = m.BirthDate >= dtpBirthDate.MinDate ? m.BirthDate : DateTime.Today.AddYears(-20);
    }

    private void ucMembers_Load(object? s, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        LoadMembers();
    }

    private void btnAdd_Click(object? s, EventArgs e)
    {
        if (_memberService == null) return;

        try
        {
            int newId = _memberService.Add(
                txtFullName.Text,
                txtPhone.Text,
                GetSelectedGender(),
                txtEmail.Text,
                dtpBirthDate.Value,
                txtAddress.Text);

            LoadMembers(txtSearch.Text);
            ClearEditor();
            MessageBox.Show($"Member added successfully (ID: {newId}).", "Members", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(GetUserFacingMessage(ex), "Add Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Unexpected error: {ex.Message}", "Add Member", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnUpdate_Click(object? s, EventArgs e)
    {
        if (_memberService == null) return;
        if (!_selectedMemberId.HasValue)
        {
            MessageBox.Show("Please select a member to update.", "Update Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _memberService.Update(
                _selectedMemberId.Value,
                txtFullName.Text,
                txtPhone.Text,
                GetSelectedGender(),
                txtEmail.Text,
                dtpBirthDate.Value,
                txtAddress.Text);

            LoadMembers(txtSearch.Text);
            MessageBox.Show("Member updated successfully.", "Members", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(GetUserFacingMessage(ex), "Update Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Unexpected error: {ex.Message}", "Update Member", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDelete_Click(object? s, EventArgs e)
    {
        if (_memberService == null) return;
        if (!_selectedMemberId.HasValue)
        {
            MessageBox.Show("Please select a member to delete.", "Delete Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Are you sure you want to delete this member?", "Confirm Delete",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _memberService.Delete(_selectedMemberId.Value);
            LoadMembers(txtSearch.Text);
            ClearEditor();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(GetUserFacingMessage(ex), "Delete Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Unexpected error: {ex.Message}", "Delete Member", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnClear_Click(object? s, EventArgs e)
    {
        ClearEditor();
    }

    private void ClearEditor()
    {
        _selectedMemberId = null;
        lblSelectedId.Text = "New Member";
        txtFullName.Clear();
        txtPhone.Clear();
        txtEmail.Clear();
        txtAddress.Clear();
        if (cmbGender.Items.Count > 0) cmbGender.SelectedIndex = 0;
        dtpBirthDate.Value = DateTime.Today.AddYears(-20);
        dgvMembers.ClearSelection();
    }

    private void txtSearch_TextChanged(object? s, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        LoadMembers(txtSearch.Text);
    }

 
}

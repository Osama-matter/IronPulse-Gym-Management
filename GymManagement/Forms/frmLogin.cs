using System;
using System.Windows.Forms;
using GymManagement.Helpers;
using GymManagement.Styling;

namespace GymManagement.Forms;

public partial class frmLogin : Form
{
    public frmLogin()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ApplyTheme();

        btnLogin.Click += btnLogin_Click;
        Load += frmLogin_Load;
    }

    private void ApplyTheme()
    {
        lblBrand.Font = AppTheme.Fonts.HeadlineLg;
        lblSubtitle.Font = AppTheme.Fonts.BodySm;
        lblDesc.Font = AppTheme.Fonts.BodyMd;
        lblHighlight1.Font = AppTheme.Fonts.BodySm;
        lblHighlight2.Font = AppTheme.Fonts.BodySm;
        lblVersion.Font = AppTheme.Fonts.MonoSm;

        lblTitle.Font = AppTheme.Fonts.HeadlineLg;
        lblSub.Font = AppTheme.Fonts.BodyMd;
        lblUser.Font = AppTheme.Fonts.LabelMd;
        lblPass.Font = AppTheme.Fonts.LabelMd;
        txtUsername.Font = AppTheme.Fonts.BodyMd;
        txtPassword.Font = AppTheme.Fonts.BodyMd;
        lnkForgot.Font = AppTheme.Fonts.LabelSm;
        lnkForgot.LinkColor = AppTheme.Colors.Primary;
        lnkForgot.ActiveLinkColor = AppTheme.Colors.AccentOrange;
        lblStatus.Font = AppTheme.Fonts.BodySm;
        AppTheme.StyleInput(txtUsername);
        AppTheme.StyleInput(txtPassword);
        AppTheme.StylePrimaryButton(btnLogin);

        picLogo.Image = AppIcons.Get(AppIconKind.FitnessCenter, AppTheme.Colors.OnAccentOrange, 22);
        picHighlight1.Image = AppIcons.Get(AppIconKind.VerifiedUser, AppTheme.Colors.AccentOrange, 16);
        picHighlight2.Image = AppIcons.Get(AppIconKind.QrCodeScanner, AppTheme.Colors.AccentOrange, 16);
        picStatus.Image = AppIcons.Get(AppIconKind.CheckCircle, AppTheme.Colors.OnSuccessContainer, 16);
        btnTogglePassword.Image = AppIcons.Get(AppIconKind.Visibility, AppTheme.Colors.MutedText, 16);
        btnLogin.IconKind = AppIconKind.Login;

        txtUsername.Enter += (_, _) => boxUsername.BorderColor = AppTheme.Colors.AccentOrange;
        txtUsername.Leave += (_, _) => boxUsername.BorderColor = AppTheme.Colors.BorderStrong;
        txtPassword.Enter += (_, _) => boxPassword.BorderColor = AppTheme.Colors.AccentOrange;
        txtPassword.Leave += (_, _) => boxPassword.BorderColor = AppTheme.Colors.BorderStrong;

        btnTogglePassword.Click += (_, _) => txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
        lnkForgot.LinkClicked += (_, _) =>
        {
            MessageBox.Show("Please contact your gym administrator to reset your password.",
                "Password Reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };
    }

    private void frmLogin_Load(object? s, EventArgs e)
    {
        statusCard.Visible = !string.IsNullOrWhiteSpace(lblStatus.Text);
        /* TODO [Owner: أسامة أحمد] [Task: T04] - Prepare login screen and initial state. */
    }

    private void ShowLoginStatus(string message, bool success)
    {
        lblStatus.Text = message;
        statusCard.CardBackColor = success ? AppTheme.Colors.SuccessContainer : AppTheme.Colors.DangerContainer;
        statusCard.BorderColor = success ? AppTheme.Colors.Success : AppTheme.Colors.Danger;
        lblStatus.ForeColor = success ? AppTheme.Colors.OnSuccessContainer : AppTheme.Colors.OnDangerContainer;
        picStatus.Image = AppIcons.Get(AppIconKind.CheckCircle, lblStatus.ForeColor, 18);
        picStatus.Visible = success;
        statusCard.Visible = !string.IsNullOrWhiteSpace(message);
    }

    private void btnLogin_Click(object? s, EventArgs e)
    {
        /* TODO [Owner: أسامة أحمد] [Task: T04] - Call sp_Login with txtUsername and txtPassword, then open frmMain. */
        Hide();
        using var main = new frmMain();
        main.ShowDialog();
        Close();
    }
}

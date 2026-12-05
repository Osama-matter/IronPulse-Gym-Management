#nullable enable
namespace GymManagement.Forms;

partial class frmLogin
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.TableLayoutPanel outerTable = null!;
    private GymManagement.Controls.RoundedCard splitCard = null!;
    private System.Windows.Forms.TableLayoutPanel splitTable = null!;
    private System.Windows.Forms.Panel pnlBrand = null!;
    private GymManagement.Controls.RoundedCard logoBox = null!;
    private System.Windows.Forms.PictureBox picLogo = null!;
    private System.Windows.Forms.Label lblBrand = null!;
    private System.Windows.Forms.Label lblSubtitle = null!;
    private System.Windows.Forms.Label lblDesc = null!;
    private System.Windows.Forms.Panel pnlHighlights = null!;
    private System.Windows.Forms.Panel pnlHighlightDivider = null!;
    private System.Windows.Forms.PictureBox picHighlight1 = null!;
    private System.Windows.Forms.Label lblHighlight1 = null!;
    private System.Windows.Forms.PictureBox picHighlight2 = null!;
    private System.Windows.Forms.Label lblHighlight2 = null!;
    private System.Windows.Forms.Label lblVersion = null!;
    private System.Windows.Forms.Panel pnlForm = null!;
    private System.Windows.Forms.Label lblTitle = null!;
    private System.Windows.Forms.Label lblSub = null!;
    private System.Windows.Forms.Label lblUser = null!;
    private GymManagement.Controls.RoundedCard boxUsername = null!;
    private System.Windows.Forms.Label lblPass = null!;
    private GymManagement.Controls.RoundedCard boxPassword = null!;
    private System.Windows.Forms.Button btnTogglePassword = null!;
    private System.Windows.Forms.LinkLabel lnkForgot = null!;
    private GymManagement.Controls.RoundedCard statusCard = null!;
    private System.Windows.Forms.PictureBox picStatus = null!;

    public System.Windows.Forms.TextBox txtUsername = null!;
    public System.Windows.Forms.TextBox txtPassword = null!;
    public System.Windows.Forms.CheckBox chkRemember = null!;
    public System.Windows.Forms.Label lblStatus = null!;
    public GymManagement.Controls.PrimaryButton btnLogin = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.outerTable = new System.Windows.Forms.TableLayoutPanel();
        this.splitCard = new GymManagement.Controls.RoundedCard();
        this.splitTable = new System.Windows.Forms.TableLayoutPanel();
        this.pnlBrand = new System.Windows.Forms.Panel();
        this.logoBox = new GymManagement.Controls.RoundedCard();
        this.picLogo = new System.Windows.Forms.PictureBox();
        this.lblBrand = new System.Windows.Forms.Label();
        this.lblSubtitle = new System.Windows.Forms.Label();
        this.lblDesc = new System.Windows.Forms.Label();
        this.pnlHighlights = new System.Windows.Forms.Panel();
        this.pnlHighlightDivider = new System.Windows.Forms.Panel();
        this.picHighlight1 = new System.Windows.Forms.PictureBox();
        this.lblHighlight1 = new System.Windows.Forms.Label();
        this.picHighlight2 = new System.Windows.Forms.PictureBox();
        this.lblHighlight2 = new System.Windows.Forms.Label();
        this.lblVersion = new System.Windows.Forms.Label();
        this.pnlForm = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblSub = new System.Windows.Forms.Label();
        this.lblUser = new System.Windows.Forms.Label();
        this.boxUsername = new GymManagement.Controls.RoundedCard();
        this.txtUsername = new System.Windows.Forms.TextBox();
        this.lblPass = new System.Windows.Forms.Label();
        this.boxPassword = new GymManagement.Controls.RoundedCard();
        this.txtPassword = new System.Windows.Forms.TextBox();
        this.btnTogglePassword = new System.Windows.Forms.Button();
        this.chkRemember = new System.Windows.Forms.CheckBox();
        this.lnkForgot = new System.Windows.Forms.LinkLabel();
        this.statusCard = new GymManagement.Controls.RoundedCard();
        this.picStatus = new System.Windows.Forms.PictureBox();
        this.lblStatus = new System.Windows.Forms.Label();
        this.btnLogin = new GymManagement.Controls.PrimaryButton();

        this.outerTable.SuspendLayout();
        this.splitCard.SuspendLayout();
        this.splitTable.SuspendLayout();
        this.pnlBrand.SuspendLayout();
        this.logoBox.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
        this.pnlHighlights.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picHighlight1)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.picHighlight2)).BeginInit();
        this.pnlForm.SuspendLayout();
        this.boxUsername.SuspendLayout();
        this.boxPassword.SuspendLayout();
        this.statusCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picStatus)).BeginInit();
        this.SuspendLayout();

        // outerTable
        this.outerTable.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
        this.outerTable.ColumnCount = 3;
        this.outerTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.outerTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 880F));
        this.outerTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.outerTable.Controls.Add(this.splitCard, 1, 1);
        this.outerTable.Dock = System.Windows.Forms.DockStyle.Fill;
        this.outerTable.Location = new System.Drawing.Point(0, 0);
        this.outerTable.Name = "outerTable";
        this.outerTable.RowCount = 3;
        this.outerTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.outerTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 480F));
        this.outerTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.outerTable.Size = new System.Drawing.Size(1200, 720);

        // splitCard
        this.splitCard.BorderColor = System.Drawing.Color.FromArgb(224, 227, 230);
        this.splitCard.CardBackColor = System.Drawing.Color.White;
        this.splitCard.Controls.Add(this.splitTable);
        this.splitCard.CornerRadius = 12;
        this.splitCard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splitCard.Name = "splitCard";
        this.splitCard.Padding = new System.Windows.Forms.Padding(1);

        // splitTable
        this.splitTable.ColumnCount = 2;
        this.splitTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.splitTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.splitTable.Controls.Add(this.pnlBrand, 0, 0);
        this.splitTable.Controls.Add(this.pnlForm, 1, 0);
        this.splitTable.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splitTable.Margin = new System.Windows.Forms.Padding(0);
        this.splitTable.Name = "splitTable";
        this.splitTable.RowCount = 1;
        this.splitTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

        // pnlBrand
        this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(31, 42, 68);
        this.pnlBrand.Controls.Add(this.pnlHighlights);
        this.pnlBrand.Controls.Add(this.lblDesc);
        this.pnlBrand.Controls.Add(this.lblSubtitle);
        this.pnlBrand.Controls.Add(this.lblBrand);
        this.pnlBrand.Controls.Add(this.logoBox);
        this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlBrand.Name = "pnlBrand";
        this.pnlBrand.Padding = new System.Windows.Forms.Padding(24);

        // logoBox
        this.logoBox.BorderColor = System.Drawing.Color.FromArgb(255, 122, 26);
        this.logoBox.CardBackColor = System.Drawing.Color.FromArgb(255, 122, 26);
        this.logoBox.Controls.Add(this.picLogo);
        this.logoBox.CornerRadius = 8;
        this.logoBox.Location = new System.Drawing.Point(24, 24);
        this.logoBox.Name = "logoBox";
        this.logoBox.Padding = new System.Windows.Forms.Padding(0);
        this.logoBox.Size = new System.Drawing.Size(44, 44);

        // picLogo
        this.picLogo.BackColor = System.Drawing.Color.Transparent;
        this.picLogo.Dock = System.Windows.Forms.DockStyle.Fill;
        this.picLogo.Name = "picLogo";
        this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;

        // lblBrand
        this.lblBrand.AutoSize = true;
        this.lblBrand.ForeColor = System.Drawing.Color.White;
        this.lblBrand.Location = new System.Drawing.Point(80, 24);
        this.lblBrand.Name = "lblBrand";
        this.lblBrand.Text = "IronPulse";

        // lblSubtitle
        this.lblSubtitle.AutoSize = true;
        this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(238, 240, 255);
        this.lblSubtitle.Location = new System.Drawing.Point(80, 52);
        this.lblSubtitle.Name = "lblSubtitle";
        this.lblSubtitle.Text = "Gym Management System";

        // lblDesc
        this.lblDesc.ForeColor = System.Drawing.Color.FromArgb(238, 240, 255);
        this.lblDesc.Location = new System.Drawing.Point(24, 86);
        this.lblDesc.Name = "lblDesc";
        this.lblDesc.Size = new System.Drawing.Size(388, 72);
        this.lblDesc.Text = "Front-desk operations, member subscriptions, trainer schedules, equipment maintenance, and daily check-ins in one desktop workspace.";

        // pnlHighlights
        this.pnlHighlights.BackColor = System.Drawing.Color.Transparent;
        this.pnlHighlights.Controls.Add(this.lblVersion);
        this.pnlHighlights.Controls.Add(this.lblHighlight2);
        this.pnlHighlights.Controls.Add(this.picHighlight2);
        this.pnlHighlights.Controls.Add(this.lblHighlight1);
        this.pnlHighlights.Controls.Add(this.picHighlight1);
        this.pnlHighlights.Controls.Add(this.pnlHighlightDivider);
        this.pnlHighlights.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlHighlights.Location = new System.Drawing.Point(24, 342);
        this.pnlHighlights.Name = "pnlHighlights";
        this.pnlHighlights.Size = new System.Drawing.Size(391, 112);

        this.pnlHighlightDivider.BackColor = System.Drawing.Color.FromArgb(59, 70, 98);
        this.pnlHighlightDivider.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHighlightDivider.Size = new System.Drawing.Size(391, 1);

        this.picHighlight1.Location = new System.Drawing.Point(0, 18);
        this.picHighlight1.Size = new System.Drawing.Size(18, 18);
        this.picHighlight1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;

        this.lblHighlight1.AutoSize = true;
        this.lblHighlight1.ForeColor = System.Drawing.Color.White;
        this.lblHighlight1.Location = new System.Drawing.Point(26, 19);
        this.lblHighlight1.Text = "Role-based access for Managers & Front Desk";

        this.picHighlight2.Location = new System.Drawing.Point(0, 48);
        this.picHighlight2.Size = new System.Drawing.Size(18, 18);
        this.picHighlight2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;

        this.lblHighlight2.AutoSize = true;
        this.lblHighlight2.ForeColor = System.Drawing.Color.White;
        this.lblHighlight2.Location = new System.Drawing.Point(26, 49);
        this.lblHighlight2.Text = "Instant Member ID check-in & receipt printing";

        this.lblVersion.AutoSize = true;
        this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(238, 240, 255);
        this.lblVersion.Location = new System.Drawing.Point(0, 78);
        this.lblVersion.Text = "v2.4.0 • Windows Forms Desktop";

        // pnlForm
        this.pnlForm.BackColor = System.Drawing.Color.White;
        this.pnlForm.Controls.Add(this.btnLogin);
        this.pnlForm.Controls.Add(this.statusCard);
        this.pnlForm.Controls.Add(this.lnkForgot);
        this.pnlForm.Controls.Add(this.chkRemember);
        this.pnlForm.Controls.Add(this.boxPassword);
        this.pnlForm.Controls.Add(this.lblPass);
        this.pnlForm.Controls.Add(this.boxUsername);
        this.pnlForm.Controls.Add(this.lblUser);
        this.pnlForm.Controls.Add(this.lblSub);
        this.pnlForm.Controls.Add(this.lblTitle);
        this.pnlForm.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlForm.Name = "pnlForm";
        this.pnlForm.Padding = new System.Windows.Forms.Padding(24);

        this.lblTitle.AutoSize = true;
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(25, 28, 31);
        this.lblTitle.Location = new System.Drawing.Point(24, 26);
        this.lblTitle.Text = "Staff Sign In";

        this.lblSub.AutoSize = true;
        this.lblSub.ForeColor = System.Drawing.Color.FromArgb(91, 95, 98);
        this.lblSub.Location = new System.Drawing.Point(24, 58);
        this.lblSub.Text = "Enter your staff credentials to open the dashboard.";

        this.lblUser.AutoSize = true;
        this.lblUser.ForeColor = System.Drawing.Color.FromArgb(25, 28, 31);
        this.lblUser.Location = new System.Drawing.Point(24, 94);
        this.lblUser.Text = "Username";

        this.boxUsername.BorderColor = System.Drawing.Color.FromArgb(196, 199, 202);
        this.boxUsername.CardBackColor = System.Drawing.Color.White;
        this.boxUsername.Controls.Add(this.txtUsername);
        this.boxUsername.CornerRadius = 8;
        this.boxUsername.Location = new System.Drawing.Point(24, 116);
        this.boxUsername.Padding = new System.Windows.Forms.Padding(12, 8, 12, 6);
        this.boxUsername.Size = new System.Drawing.Size(390, 38);

        this.txtUsername.BackColor = System.Drawing.Color.White;
        this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.txtUsername.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtUsername.Name = "txtUsername";
        this.txtUsername.PlaceholderText = "Enter staff username";
        this.txtUsername.Text = "elena.vance";

        this.lblPass.AutoSize = true;
        this.lblPass.ForeColor = System.Drawing.Color.FromArgb(25, 28, 31);
        this.lblPass.Location = new System.Drawing.Point(24, 166);
        this.lblPass.Text = "Password";

        this.boxPassword.BorderColor = System.Drawing.Color.FromArgb(196, 199, 202);
        this.boxPassword.CardBackColor = System.Drawing.Color.White;
        this.boxPassword.Controls.Add(this.txtPassword);
        this.boxPassword.Controls.Add(this.btnTogglePassword);
        this.boxPassword.CornerRadius = 8;
        this.boxPassword.Location = new System.Drawing.Point(24, 188);
        this.boxPassword.Padding = new System.Windows.Forms.Padding(12, 8, 12, 6);
        this.boxPassword.Size = new System.Drawing.Size(390, 38);

        this.txtPassword.BackColor = System.Drawing.Color.White;
        this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.txtPassword.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.PlaceholderText = "Enter password";
        this.txtPassword.Text = "password1234";
        this.txtPassword.UseSystemPasswordChar = true;

        this.btnTogglePassword.BackColor = System.Drawing.Color.White;
        this.btnTogglePassword.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnTogglePassword.Dock = System.Windows.Forms.DockStyle.Right;
        this.btnTogglePassword.FlatAppearance.BorderSize = 0;
        this.btnTogglePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnTogglePassword.Size = new System.Drawing.Size(30, 24);
        this.btnTogglePassword.TabStop = false;

        this.chkRemember.AutoSize = true;
        this.chkRemember.Checked = true;
        this.chkRemember.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkRemember.Location = new System.Drawing.Point(24, 236);
        this.chkRemember.Name = "chkRemember";
        this.chkRemember.Text = "Remember username";

        this.lnkForgot.AutoSize = true;
        this.lnkForgot.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
        this.lnkForgot.Location = new System.Drawing.Point(312, 238);
        this.lnkForgot.Text = "Forgot password?";

        this.statusCard.BorderColor = System.Drawing.Color.FromArgb(197, 255, 200);
        this.statusCard.CardBackColor = System.Drawing.Color.FromArgb(197, 255, 200);
        this.statusCard.Controls.Add(this.lblStatus);
        this.statusCard.Controls.Add(this.picStatus);
        this.statusCard.CornerRadius = 8;
        this.statusCard.Location = new System.Drawing.Point(24, 270);
        this.statusCard.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
        this.statusCard.Size = new System.Drawing.Size(390, 38);

        this.picStatus.Location = new System.Drawing.Point(12, 10);
        this.picStatus.Size = new System.Drawing.Size(18, 18);
        this.picStatus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;

        this.lblStatus.AutoSize = true;
        this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(0, 33, 9);
        this.lblStatus.Location = new System.Drawing.Point(36, 11);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Text = "Database connected (SQL Server LocalDB)";

        this.btnLogin.Location = new System.Drawing.Point(24, 322);
        this.btnLogin.Name = "btnLogin";
        this.btnLogin.Size = new System.Drawing.Size(390, 42);
        this.btnLogin.Text = "Sign In";

        // frmLogin
        this.AcceptButton = this.btnLogin;
        this.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
        this.ClientSize = new System.Drawing.Size(1200, 720);
        this.Controls.Add(this.outerTable);
        this.MinimumSize = new System.Drawing.Size(920, 600);
        this.Name = "frmLogin";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "IronPulse Gym Management — Sign In";

        this.outerTable.ResumeLayout(false);
        this.splitCard.ResumeLayout(false);
        this.splitTable.ResumeLayout(false);
        this.pnlBrand.ResumeLayout(false);
        this.pnlBrand.PerformLayout();
        this.logoBox.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
        this.pnlHighlights.ResumeLayout(false);
        this.pnlHighlights.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picHighlight1)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.picHighlight2)).EndInit();
        this.pnlForm.ResumeLayout(false);
        this.pnlForm.PerformLayout();
        this.boxUsername.ResumeLayout(false);
        this.boxUsername.PerformLayout();
        this.boxPassword.ResumeLayout(false);
        this.boxPassword.PerformLayout();
        this.statusCard.ResumeLayout(false);
        this.statusCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picStatus)).EndInit();
        this.ResumeLayout(false);
    }
}

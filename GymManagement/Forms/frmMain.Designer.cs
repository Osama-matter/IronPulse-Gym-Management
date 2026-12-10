#nullable enable
namespace GymManagement.Forms;

partial class frmMain
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel rightShell = null!;
    private System.Windows.Forms.Panel pnlSidebarBorder = null!;
    private System.Windows.Forms.Panel brandPanel = null!;
    private GymManagement.Controls.RoundedCard logoBox = null!;
    private System.Windows.Forms.PictureBox picLogo = null!;
    private System.Windows.Forms.Label lblBrand = null!;
    private System.Windows.Forms.Panel brandDivider = null!;
    private System.Windows.Forms.Panel navContainer = null!;
    private System.Windows.Forms.Panel logoutContainer = null!;
    private System.Windows.Forms.Panel logoutDivider = null!;
    private GymManagement.Controls.SidebarButton btnNavDashboard = null!;
    private GymManagement.Controls.SidebarButton btnNavMembers = null!;
    private GymManagement.Controls.SidebarButton btnNavPlans = null!;
    private GymManagement.Controls.SidebarButton btnNavSubscriptions = null!;
    private GymManagement.Controls.SidebarButton btnNavPayments = null!;
    private GymManagement.Controls.SidebarButton btnNavTrainers = null!;
    private GymManagement.Controls.SidebarButton btnNavAttendance = null!;
    private GymManagement.Controls.SidebarButton btnLogout = null!;
    private System.Windows.Forms.Panel topBarDivider = null!;
    private System.Windows.Forms.Label lblPageTitle = null!;
    private System.Windows.Forms.Label lblPageSubtitle = null!;
    private System.Windows.Forms.Panel userPanel = null!;
    private System.Windows.Forms.Label lblUserName = null!;
    private System.Windows.Forms.Label lblUserRole = null!;
    private System.Windows.Forms.Panel pnlAvatar = null!;

    public System.Windows.Forms.Panel pnlSidebar = null!;
    public System.Windows.Forms.Panel pnlTopBar = null!;
    public System.Windows.Forms.Panel pnlMain = null!;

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
        this.rightShell = new System.Windows.Forms.Panel();
        this.pnlMain = new System.Windows.Forms.Panel();
        this.pnlTopBar = new System.Windows.Forms.Panel();
        this.lblPageTitle = new System.Windows.Forms.Label();
        this.lblPageSubtitle = new System.Windows.Forms.Label();
        this.userPanel = new System.Windows.Forms.Panel();
        this.lblUserName = new System.Windows.Forms.Label();
        this.lblUserRole = new System.Windows.Forms.Label();
        this.pnlAvatar = new System.Windows.Forms.Panel();
        this.topBarDivider = new System.Windows.Forms.Panel();
        this.pnlSidebar = new System.Windows.Forms.Panel();
        this.pnlSidebarBorder = new System.Windows.Forms.Panel();
        this.brandPanel = new System.Windows.Forms.Panel();
        this.logoBox = new GymManagement.Controls.RoundedCard();
        this.picLogo = new System.Windows.Forms.PictureBox();
        this.lblBrand = new System.Windows.Forms.Label();
        this.brandDivider = new System.Windows.Forms.Panel();
        this.navContainer = new System.Windows.Forms.Panel();
        this.btnNavAttendance = new GymManagement.Controls.SidebarButton();
        this.btnNavTrainers = new GymManagement.Controls.SidebarButton();
        this.btnNavPayments = new GymManagement.Controls.SidebarButton();
        this.btnNavSubscriptions = new GymManagement.Controls.SidebarButton();
        this.btnNavPlans = new GymManagement.Controls.SidebarButton();
        this.btnNavMembers = new GymManagement.Controls.SidebarButton();
        this.btnNavDashboard = new GymManagement.Controls.SidebarButton();
        this.logoutContainer = new System.Windows.Forms.Panel();
        this.btnLogout = new GymManagement.Controls.SidebarButton();
        this.logoutDivider = new System.Windows.Forms.Panel();

        this.rightShell.SuspendLayout();
        this.pnlTopBar.SuspendLayout();
        this.userPanel.SuspendLayout();
        this.pnlSidebar.SuspendLayout();
        this.brandPanel.SuspendLayout();
        this.logoBox.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
        this.navContainer.SuspendLayout();
        this.logoutContainer.SuspendLayout();
        this.SuspendLayout();

        // rightShell
        this.rightShell.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
        this.rightShell.Controls.Add(this.pnlMain);
        this.rightShell.Controls.Add(this.pnlTopBar);
        this.rightShell.Dock = System.Windows.Forms.DockStyle.Fill;
        this.rightShell.Name = "rightShell";

        // pnlMain
        this.pnlMain.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
        this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlMain.Name = "pnlMain";
        this.pnlMain.Padding = new System.Windows.Forms.Padding(24);

        // pnlTopBar
        this.pnlTopBar.BackColor = System.Drawing.Color.White;
        this.pnlTopBar.Controls.Add(this.lblPageTitle);
        this.pnlTopBar.Controls.Add(this.lblPageSubtitle);
        this.pnlTopBar.Controls.Add(this.userPanel);
        this.pnlTopBar.Controls.Add(this.topBarDivider);
        this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlTopBar.Name = "pnlTopBar";
        this.pnlTopBar.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
        this.pnlTopBar.Size = new System.Drawing.Size(1056, 72);

        this.lblPageTitle.AutoSize = true;
        this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(25, 28, 31);
        this.lblPageTitle.Location = new System.Drawing.Point(24, 8);
        this.lblPageTitle.Text = "Dashboard";

        this.lblPageSubtitle.AutoSize = true;
        this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(91, 95, 98);
        this.lblPageSubtitle.Location = new System.Drawing.Point(24, 40);
        this.lblPageSubtitle.Name = "lblPageSubtitle";
        this.lblPageSubtitle.Text = "Overview of memberships, revenue, and today's visits.";

        this.userPanel.BackColor = System.Drawing.Color.White;
        this.userPanel.Controls.Add(this.lblUserName);
        this.userPanel.Controls.Add(this.lblUserRole);
        this.userPanel.Controls.Add(this.pnlAvatar);
        this.userPanel.Dock = System.Windows.Forms.DockStyle.Right;
        this.userPanel.Size = new System.Drawing.Size(190, 55);

        this.lblUserName.Location = new System.Drawing.Point(6, 10);
        this.lblUserName.Size = new System.Drawing.Size(132, 18);
        this.lblUserName.Text = "";
        this.lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(91, 95, 98);
        this.lblUserRole.Location = new System.Drawing.Point(6, 28);
        this.lblUserRole.Size = new System.Drawing.Size(132, 16);
        this.lblUserRole.Text = "";
        this.lblUserRole.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        this.pnlAvatar.Location = new System.Drawing.Point(146, 10);
        this.pnlAvatar.Size = new System.Drawing.Size(36, 36);

        this.topBarDivider.BackColor = System.Drawing.Color.FromArgb(224, 227, 230);
        this.topBarDivider.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.topBarDivider.Size = new System.Drawing.Size(1056, 1);

        // pnlSidebar
        this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(31, 42, 68);
        this.pnlSidebar.Controls.Add(this.navContainer);
        this.pnlSidebar.Controls.Add(this.logoutContainer);
        this.pnlSidebar.Controls.Add(this.brandPanel);
        this.pnlSidebar.Controls.Add(this.pnlSidebarBorder);
        this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
        this.pnlSidebar.Name = "pnlSidebar";
        this.pnlSidebar.Size = new System.Drawing.Size(224, 800);

        this.pnlSidebarBorder.BackColor = System.Drawing.Color.FromArgb(59, 70, 98);
        this.pnlSidebarBorder.Dock = System.Windows.Forms.DockStyle.Right;
        this.pnlSidebarBorder.Size = new System.Drawing.Size(1, 800);

        this.brandPanel.BackColor = System.Drawing.Color.FromArgb(31, 42, 68);
        this.brandPanel.Controls.Add(this.logoBox);
        this.brandPanel.Controls.Add(this.lblBrand);
        this.brandPanel.Controls.Add(this.brandDivider);
        this.brandPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.brandPanel.Size = new System.Drawing.Size(223, 68);

        this.logoBox.BorderColor = System.Drawing.Color.FromArgb(255, 122, 26);
        this.logoBox.CardBackColor = System.Drawing.Color.FromArgb(255, 122, 26);
        this.logoBox.Controls.Add(this.picLogo);
        this.logoBox.CornerRadius = 8;
        this.logoBox.Location = new System.Drawing.Point(16, 16);
        this.logoBox.Padding = new System.Windows.Forms.Padding(0);
        this.logoBox.Size = new System.Drawing.Size(36, 36);

        this.picLogo.Dock = System.Windows.Forms.DockStyle.Fill;
        this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;

        this.lblBrand.AutoSize = true;
        this.lblBrand.ForeColor = System.Drawing.Color.White;
        this.lblBrand.Location = new System.Drawing.Point(64, 21);
        this.lblBrand.Text = "IronPulse";

        this.brandDivider.BackColor = System.Drawing.Color.FromArgb(59, 70, 98);
        this.brandDivider.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.brandDivider.Size = new System.Drawing.Size(223, 1);

        this.navContainer.BackColor = System.Drawing.Color.FromArgb(31, 42, 68);
        this.navContainer.Controls.Add(this.btnNavAttendance);
        this.navContainer.Controls.Add(this.btnNavTrainers);
        this.navContainer.Controls.Add(this.btnNavPayments);
        this.navContainer.Controls.Add(this.btnNavSubscriptions);
        this.navContainer.Controls.Add(this.btnNavPlans);
        this.navContainer.Controls.Add(this.btnNavMembers);
        this.navContainer.Controls.Add(this.btnNavDashboard);
        this.navContainer.Dock = System.Windows.Forms.DockStyle.Fill;
        this.navContainer.Padding = new System.Windows.Forms.Padding(8);

        this.btnNavDashboard.Dock = System.Windows.Forms.DockStyle.Top;
        this.btnNavDashboard.IsActive = true;
        this.btnNavDashboard.Size = new System.Drawing.Size(207, 42);
        this.btnNavDashboard.Text = "Dashboard";

        this.btnNavMembers.Dock = System.Windows.Forms.DockStyle.Top;
        this.btnNavMembers.Size = new System.Drawing.Size(207, 42);
        this.btnNavMembers.Text = "Members";

        this.btnNavPlans.Dock = System.Windows.Forms.DockStyle.Top;
        this.btnNavPlans.Size = new System.Drawing.Size(207, 42);
        this.btnNavPlans.Text = "Plans";

        this.btnNavSubscriptions.Dock = System.Windows.Forms.DockStyle.Top;
        this.btnNavSubscriptions.Size = new System.Drawing.Size(207, 42);
        this.btnNavSubscriptions.Text = "Subscriptions";

        this.btnNavPayments.Dock = System.Windows.Forms.DockStyle.Top;
        this.btnNavPayments.Size = new System.Drawing.Size(207, 42);
        this.btnNavPayments.Text = "Payments";

        this.btnNavTrainers.Dock = System.Windows.Forms.DockStyle.Top;
        this.btnNavTrainers.Size = new System.Drawing.Size(207, 42);
        this.btnNavTrainers.Text = "Trainers";

        this.btnNavAttendance.Dock = System.Windows.Forms.DockStyle.Top;
        this.btnNavAttendance.Size = new System.Drawing.Size(207, 42);
        this.btnNavAttendance.Text = "Attendance";

        this.logoutContainer.BackColor = System.Drawing.Color.FromArgb(31, 42, 68);
        this.logoutContainer.Controls.Add(this.btnLogout);
        this.logoutContainer.Controls.Add(this.logoutDivider);
        this.logoutContainer.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.logoutContainer.Padding = new System.Windows.Forms.Padding(8);
        this.logoutContainer.Size = new System.Drawing.Size(223, 56);

        this.btnLogout.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnLogout.Text = "Logout";

        this.logoutDivider.BackColor = System.Drawing.Color.FromArgb(59, 70, 98);
        this.logoutDivider.Dock = System.Windows.Forms.DockStyle.Top;
        this.logoutDivider.Size = new System.Drawing.Size(207, 1);

        // frmMain
        this.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
        this.ClientSize = new System.Drawing.Size(1280, 800);
        this.Controls.Add(this.rightShell);
        this.Controls.Add(this.pnlSidebar);
        this.MinimumSize = new System.Drawing.Size(1080, 680);
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.Name = "frmMain";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "IronPulse — Gym Management";

        this.rightShell.ResumeLayout(false);
        this.pnlTopBar.ResumeLayout(false);
        this.pnlTopBar.PerformLayout();
        this.userPanel.ResumeLayout(false);
        this.pnlSidebar.ResumeLayout(false);
        this.brandPanel.ResumeLayout(false);
        this.brandPanel.PerformLayout();
        this.logoBox.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
        this.navContainer.ResumeLayout(false);
        this.logoutContainer.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}

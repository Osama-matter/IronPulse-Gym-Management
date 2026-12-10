#nullable enable
namespace GymManagement.Screens;

partial class ucDashboard
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.TableLayoutPanel rootTable = null!;
    private System.Windows.Forms.TableLayoutPanel kpiGrid = null!;

    private GymManagement.Controls.RoundedCard cardMembers = null!;
    private System.Windows.Forms.Label lblMembersTitle = null!;
    private GymManagement.Controls.StatusBadge bdgMembers = null!;

    private GymManagement.Controls.RoundedCard cardSubs = null!;
    private System.Windows.Forms.Label lblSubsTitle = null!;
    private GymManagement.Controls.StatusBadge bdgSubs = null!;

    private GymManagement.Controls.RoundedCard cardRev = null!;
    private System.Windows.Forms.Label lblRevTitle = null!;
    private GymManagement.Controls.StatusBadge bdgRev = null!;

    private GymManagement.Controls.RoundedCard cardCheckIns = null!;
    private System.Windows.Forms.Label lblCheckInsTitle = null!;
    private GymManagement.Controls.StatusBadge bdgCheckIns = null!;

    private System.Windows.Forms.TableLayoutPanel bottomSplit = null!;
    private GymManagement.Controls.RoundedCard expiringCard = null!;
    private System.Windows.Forms.Panel expiringHeader = null!;
    private System.Windows.Forms.Label lblExpiringTitle = null!;
    private System.Windows.Forms.Label lblExpiringSub = null!;
    private GymManagement.Controls.RoundedCard expiringGridHost = null!;
    private GymManagement.Controls.RoundedCard chartCard = null!;
    private System.Windows.Forms.Panel chartHeader = null!;
    private System.Windows.Forms.Label lblChartTitle = null!;
    private System.Windows.Forms.Label lblChartSub = null!;
    private System.Windows.Forms.Panel chartFooter = null!;
    private System.Windows.Forms.Label lblChartPeak = null!;
    private System.Windows.Forms.Label lblChartGrowth = null!;

    public System.Windows.Forms.Label lblTotalMembers = null!;
    public System.Windows.Forms.Label lblActiveSubs = null!;
    public System.Windows.Forms.Label lblMonthlyRev = null!;
    public System.Windows.Forms.Label lblTodayCheckIns = null!;
    public System.Windows.Forms.DataGridView dgvExpiringSubs = null!;
    public System.Windows.Forms.Panel chtMonthlyRevenue = null!;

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
        rootTable = new TableLayoutPanel();
        kpiGrid = new TableLayoutPanel();
        cardMembers = new GymManagement.Controls.RoundedCard();
        bdgMembers = new GymManagement.Controls.StatusBadge();
        lblTotalMembers = new Label();
        lblMembersTitle = new Label();
        cardSubs = new GymManagement.Controls.RoundedCard();
        bdgSubs = new GymManagement.Controls.StatusBadge();
        lblActiveSubs = new Label();
        lblSubsTitle = new Label();
        cardRev = new GymManagement.Controls.RoundedCard();
        bdgRev = new GymManagement.Controls.StatusBadge();
        lblMonthlyRev = new Label();
        lblRevTitle = new Label();
        cardCheckIns = new GymManagement.Controls.RoundedCard();
        bdgCheckIns = new GymManagement.Controls.StatusBadge();
        lblTodayCheckIns = new Label();
        lblCheckInsTitle = new Label();
        bottomSplit = new TableLayoutPanel();
        expiringCard = new GymManagement.Controls.RoundedCard();
        expiringGridHost = new GymManagement.Controls.RoundedCard();
        dgvExpiringSubs = new DataGridView();
        expiringHeader = new Panel();
        lblExpiringSub = new Label();
        lblExpiringTitle = new Label();
        chartCard = new GymManagement.Controls.RoundedCard();
        chtMonthlyRevenue = new Panel();
        chartFooter = new Panel();
        lblChartGrowth = new Label();
        lblChartPeak = new Label();
        chartHeader = new Panel();
        lblChartSub = new Label();
        lblChartTitle = new Label();
        rootTable.SuspendLayout();
        kpiGrid.SuspendLayout();
        cardMembers.SuspendLayout();
        cardSubs.SuspendLayout();
        cardRev.SuspendLayout();
        cardCheckIns.SuspendLayout();
        bottomSplit.SuspendLayout();
        expiringCard.SuspendLayout();
        expiringGridHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvExpiringSubs).BeginInit();
        expiringHeader.SuspendLayout();
        chartCard.SuspendLayout();
        chartFooter.SuspendLayout();
        chartHeader.SuspendLayout();
        SuspendLayout();
        // 
        // rootTable
        // 
        rootTable.BackColor = Color.FromArgb(244, 246, 250);
        rootTable.ColumnCount = 1;
        rootTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootTable.Controls.Add(kpiGrid, 0, 0);
        rootTable.Controls.Add(bottomSplit, 0, 1);
        rootTable.Dock = DockStyle.Fill;
        rootTable.Location = new Point(0, 0);
        rootTable.Name = "rootTable";
        rootTable.RowCount = 2;
        rootTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 124F));
        rootTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootTable.Size = new Size(1016, 704);
        rootTable.TabIndex = 0;
        // 
        // kpiGrid
        // 
        kpiGrid.ColumnCount = 4;
        kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        kpiGrid.Controls.Add(cardMembers, 0, 0);
        kpiGrid.Controls.Add(cardSubs, 1, 0);
        kpiGrid.Controls.Add(cardRev, 2, 0);
        kpiGrid.Controls.Add(cardCheckIns, 3, 0);
        kpiGrid.Dock = DockStyle.Fill;
        kpiGrid.Location = new Point(0, 0);
        kpiGrid.Margin = new Padding(0, 0, 0, 16);
        kpiGrid.Name = "kpiGrid";
        kpiGrid.RowCount = 1;
        kpiGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        kpiGrid.Size = new Size(1016, 108);
        kpiGrid.TabIndex = 0;
        // 
        // cardMembers
        // 
        cardMembers.BackColor = Color.Transparent;
        cardMembers.BorderColor = Color.FromArgb(224, 227, 230);
        cardMembers.CardBackColor = Color.FromArgb(255, 255, 255);
        cardMembers.Controls.Add(bdgMembers);
        cardMembers.Controls.Add(lblTotalMembers);
        cardMembers.Controls.Add(lblMembersTitle);
        cardMembers.CornerRadius = 12;
        cardMembers.Dock = DockStyle.Fill;
        cardMembers.Location = new Point(0, 0);
        cardMembers.Margin = new Padding(0, 0, 12, 0);
        cardMembers.Name = "cardMembers";
        cardMembers.Padding = new Padding(16);
        cardMembers.Size = new Size(242, 108);
        cardMembers.TabIndex = 0;
        // 
        // bdgMembers
        // 
        bdgMembers.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        bdgMembers.BackColor = Color.Transparent;
        bdgMembers.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel);
        bdgMembers.Location = new Point(140, 66);
        bdgMembers.Name = "bdgMembers";
        bdgMembers.Size = new Size(34, 22);
        bdgMembers.TabIndex = 0;
        bdgMembers.Text = "—";
        bdgMembers.Variant = GymManagement.Controls.BadgeVariant.Success;
        // 
        // lblTotalMembers
        // 
        lblTotalMembers.AutoSize = true;
        lblTotalMembers.ForeColor = Color.FromArgb(25, 28, 31);
        lblTotalMembers.Location = new Point(16, 52);
        lblTotalMembers.Name = "lblTotalMembers";
        lblTotalMembers.Size = new Size(13, 15);
        lblTotalMembers.TabIndex = 1;
        lblTotalMembers.Text = "0";
        // 
        // lblMembersTitle
        // 
        lblMembersTitle.AutoSize = true;
        lblMembersTitle.ForeColor = Color.FromArgb(91, 95, 98);
        lblMembersTitle.Location = new Point(16, 16);
        lblMembersTitle.Name = "lblMembersTitle";
        lblMembersTitle.Size = new Size(86, 15);
        lblMembersTitle.TabIndex = 2;
        lblMembersTitle.Text = "Total Members";
        // 
        // cardSubs
        // 
        cardSubs.BackColor = Color.Transparent;
        cardSubs.BorderColor = Color.FromArgb(224, 227, 230);
        cardSubs.CardBackColor = Color.FromArgb(255, 255, 255);
        cardSubs.Controls.Add(bdgSubs);
        cardSubs.Controls.Add(lblActiveSubs);
        cardSubs.Controls.Add(lblSubsTitle);
        cardSubs.CornerRadius = 12;
        cardSubs.Dock = DockStyle.Fill;
        cardSubs.Location = new Point(258, 0);
        cardSubs.Margin = new Padding(4, 0, 8, 0);
        cardSubs.Name = "cardSubs";
        cardSubs.Padding = new Padding(16);
        cardSubs.Size = new Size(242, 108);
        cardSubs.TabIndex = 1;
        // 
        // bdgSubs
        // 
        bdgSubs.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        bdgSubs.BackColor = Color.Transparent;
        bdgSubs.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel);
        bdgSubs.Location = new Point(140, 66);
        bdgSubs.Name = "bdgSubs";
        bdgSubs.Size = new Size(34, 22);
        bdgSubs.TabIndex = 0;
        bdgSubs.Text = "—";
        bdgSubs.Variant = GymManagement.Controls.BadgeVariant.Warning;
        // 
        // lblActiveSubs
        // 
        lblActiveSubs.AutoSize = true;
        lblActiveSubs.ForeColor = Color.FromArgb(25, 28, 31);
        lblActiveSubs.Location = new Point(16, 52);
        lblActiveSubs.Name = "lblActiveSubs";
        lblActiveSubs.Size = new Size(13, 15);
        lblActiveSubs.TabIndex = 1;
        lblActiveSubs.Text = "0";
        // 
        // lblSubsTitle
        // 
        lblSubsTitle.AutoSize = true;
        lblSubsTitle.ForeColor = Color.FromArgb(91, 95, 98);
        lblSubsTitle.Location = new Point(16, 16);
        lblSubsTitle.Name = "lblSubsTitle";
        lblSubsTitle.Size = new Size(114, 15);
        lblSubsTitle.TabIndex = 2;
        lblSubsTitle.Text = "Active Subscriptions";
        // 
        // cardRev
        // 
        cardRev.BackColor = Color.Transparent;
        cardRev.BorderColor = Color.FromArgb(224, 227, 230);
        cardRev.CardBackColor = Color.FromArgb(255, 255, 255);
        cardRev.Controls.Add(bdgRev);
        cardRev.Controls.Add(lblMonthlyRev);
        cardRev.Controls.Add(lblRevTitle);
        cardRev.CornerRadius = 12;
        cardRev.Dock = DockStyle.Fill;
        cardRev.Location = new Point(516, 0);
        cardRev.Margin = new Padding(8, 0, 4, 0);
        cardRev.Name = "cardRev";
        cardRev.Padding = new Padding(16);
        cardRev.Size = new Size(242, 108);
        cardRev.TabIndex = 2;
        // 
        // bdgRev
        // 
        bdgRev.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        bdgRev.BackColor = Color.Transparent;
        bdgRev.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel);
        bdgRev.Location = new Point(156, 66);
        bdgRev.Name = "bdgRev";
        bdgRev.Size = new Size(34, 22);
        bdgRev.TabIndex = 0;
        bdgRev.Text = "—";
        bdgRev.Variant = GymManagement.Controls.BadgeVariant.Success;
        // 
        // lblMonthlyRev
        // 
        lblMonthlyRev.AutoSize = true;
        lblMonthlyRev.ForeColor = Color.FromArgb(25, 28, 31);
        lblMonthlyRev.Location = new Point(16, 52);
        lblMonthlyRev.Name = "lblMonthlyRev";
        lblMonthlyRev.Size = new Size(19, 15);
        lblMonthlyRev.TabIndex = 1;
        lblMonthlyRev.Text = "0 EGP";
        // 
        // lblRevTitle
        // 
        lblRevTitle.AutoSize = true;
        lblRevTitle.ForeColor = Color.FromArgb(91, 95, 98);
        lblRevTitle.Location = new Point(16, 16);
        lblRevTitle.Name = "lblRevTitle";
        lblRevTitle.Size = new Size(100, 15);
        lblRevTitle.TabIndex = 2;
        lblRevTitle.Text = "Monthly Revenue";
        // 
        // cardCheckIns
        // 
        cardCheckIns.BackColor = Color.Transparent;
        cardCheckIns.BorderColor = Color.FromArgb(224, 227, 230);
        cardCheckIns.CardBackColor = Color.FromArgb(255, 255, 255);
        cardCheckIns.Controls.Add(bdgCheckIns);
        cardCheckIns.Controls.Add(lblTodayCheckIns);
        cardCheckIns.Controls.Add(lblCheckInsTitle);
        cardCheckIns.CornerRadius = 12;
        cardCheckIns.Dock = DockStyle.Fill;
        cardCheckIns.Location = new Point(774, 0);
        cardCheckIns.Margin = new Padding(12, 0, 0, 0);
        cardCheckIns.Name = "cardCheckIns";
        cardCheckIns.Padding = new Padding(16);
        cardCheckIns.Size = new Size(242, 108);
        cardCheckIns.TabIndex = 3;
        // 
        // bdgCheckIns
        // 
        bdgCheckIns.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        bdgCheckIns.BackColor = Color.Transparent;
        bdgCheckIns.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel);
        bdgCheckIns.Location = new Point(144, 66);
        bdgCheckIns.Name = "bdgCheckIns";
        bdgCheckIns.Size = new Size(34, 22);
        bdgCheckIns.TabIndex = 0;
        bdgCheckIns.Text = "—";
        bdgCheckIns.Variant = GymManagement.Controls.BadgeVariant.Primary;
        // 
        // lblTodayCheckIns
        // 
        lblTodayCheckIns.AutoSize = true;
        lblTodayCheckIns.ForeColor = Color.FromArgb(25, 28, 31);
        lblTodayCheckIns.Location = new Point(16, 52);
        lblTodayCheckIns.Name = "lblTodayCheckIns";
        lblTodayCheckIns.Size = new Size(13, 15);
        lblTodayCheckIns.TabIndex = 1;
        lblTodayCheckIns.Text = "0";
        // 
        // lblCheckInsTitle
        // 
        lblCheckInsTitle.AutoSize = true;
        lblCheckInsTitle.ForeColor = Color.FromArgb(91, 95, 98);
        lblCheckInsTitle.Location = new Point(16, 16);
        lblCheckInsTitle.Name = "lblCheckInsTitle";
        lblCheckInsTitle.Size = new Size(103, 15);
        lblCheckInsTitle.TabIndex = 2;
        lblCheckInsTitle.Text = "Today's Check-Ins";
        // 
        // bottomSplit
        // 
        bottomSplit.ColumnCount = 2;
        bottomSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        bottomSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        bottomSplit.Controls.Add(expiringCard, 0, 0);
        bottomSplit.Controls.Add(chartCard, 1, 0);
        bottomSplit.Dock = DockStyle.Fill;
        bottomSplit.Location = new Point(0, 124);
        bottomSplit.Margin = new Padding(0);
        bottomSplit.Name = "bottomSplit";
        bottomSplit.RowCount = 1;
        bottomSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        bottomSplit.Size = new Size(1016, 580);
        bottomSplit.TabIndex = 1;
        // 
        // expiringCard
        // 
        expiringCard.BackColor = Color.Transparent;
        expiringCard.BorderColor = Color.FromArgb(224, 227, 230);
        expiringCard.CardBackColor = Color.FromArgb(255, 255, 255);
        expiringCard.Controls.Add(expiringGridHost);
        expiringCard.Controls.Add(expiringHeader);
        expiringCard.CornerRadius = 12;
        expiringCard.Dock = DockStyle.Fill;
        expiringCard.Location = new Point(0, 0);
        expiringCard.Margin = new Padding(0, 0, 8, 0);
        expiringCard.Name = "expiringCard";
        expiringCard.Padding = new Padding(16);
        expiringCard.Size = new Size(581, 580);
        expiringCard.TabIndex = 0;
        // 
        // expiringGridHost
        // 
        expiringGridHost.BackColor = Color.Transparent;
        expiringGridHost.BorderColor = Color.FromArgb(224, 227, 230);
        expiringGridHost.CardBackColor = Color.FromArgb(255, 255, 255);
        expiringGridHost.Controls.Add(dgvExpiringSubs);
        expiringGridHost.CornerRadius = 8;
        expiringGridHost.Dock = DockStyle.Fill;
        expiringGridHost.Location = new Point(16, 62);
        expiringGridHost.Name = "expiringGridHost";
        expiringGridHost.Padding = new Padding(1);
        expiringGridHost.Size = new Size(549, 502);
        expiringGridHost.TabIndex = 0;
        // 
        // dgvExpiringSubs
        // 
        dgvExpiringSubs.Dock = DockStyle.Fill;
        dgvExpiringSubs.Location = new Point(1, 1);
        dgvExpiringSubs.Name = "dgvExpiringSubs";
        dgvExpiringSubs.Size = new Size(547, 500);
        dgvExpiringSubs.TabIndex = 0;
        // 
        // expiringHeader
        // 
        expiringHeader.Controls.Add(lblExpiringSub);
        expiringHeader.Controls.Add(lblExpiringTitle);
        expiringHeader.Dock = DockStyle.Top;
        expiringHeader.Location = new Point(16, 16);
        expiringHeader.Name = "expiringHeader";
        expiringHeader.Size = new Size(549, 46);
        expiringHeader.TabIndex = 1;
        // 
        // lblExpiringSub
        // 
        lblExpiringSub.AutoSize = true;
        lblExpiringSub.ForeColor = Color.FromArgb(91, 95, 98);
        lblExpiringSub.Location = new Point(0, 22);
        lblExpiringSub.Name = "lblExpiringSub";
        lblExpiringSub.Size = new Size(194, 15);
        lblExpiringSub.TabIndex = 0;
        lblExpiringSub.Text = "Members due for renewal this week";
        // 
        // lblExpiringTitle
        // 
        lblExpiringTitle.AutoSize = true;
        lblExpiringTitle.Location = new Point(0, 0);
        lblExpiringTitle.Name = "lblExpiringTitle";
        lblExpiringTitle.Size = new Size(195, 15);
        lblExpiringTitle.TabIndex = 1;
        lblExpiringTitle.Text = "Expiring Subscriptions (Next 7 Days)";
        // 
        // chartCard
        // 
        chartCard.BackColor = Color.Transparent;
        chartCard.BorderColor = Color.FromArgb(224, 227, 230);
        chartCard.CardBackColor = Color.FromArgb(255, 255, 255);
        chartCard.Controls.Add(chtMonthlyRevenue);
        chartCard.Controls.Add(chartFooter);
        chartCard.Controls.Add(chartHeader);
        chartCard.CornerRadius = 12;
        chartCard.Dock = DockStyle.Fill;
        chartCard.Location = new Point(597, 0);
        chartCard.Margin = new Padding(8, 0, 0, 0);
        chartCard.Name = "chartCard";
        chartCard.Padding = new Padding(16);
        chartCard.Size = new Size(419, 580);
        chartCard.TabIndex = 1;
        // 
        // chtMonthlyRevenue
        // 
        chtMonthlyRevenue.BackColor = Color.White;
        chtMonthlyRevenue.Dock = DockStyle.Fill;
        chtMonthlyRevenue.Location = new Point(16, 62);
        chtMonthlyRevenue.Name = "chtMonthlyRevenue";
        chtMonthlyRevenue.Size = new Size(387, 478);
        chtMonthlyRevenue.TabIndex = 0;
        // 
        // chartFooter
        // 
        chartFooter.Controls.Add(lblChartGrowth);
        chartFooter.Controls.Add(lblChartPeak);
        chartFooter.Dock = DockStyle.Bottom;
        chartFooter.Location = new Point(16, 540);
        chartFooter.Name = "chartFooter";
        chartFooter.Size = new Size(387, 24);
        chartFooter.TabIndex = 1;
        // 
        // lblChartGrowth
        // 
        lblChartGrowth.AutoSize = true;
        lblChartGrowth.Dock = DockStyle.Right;
        lblChartGrowth.ForeColor = Color.FromArgb(0, 110, 45);
        lblChartGrowth.Location = new Point(387, 0);
        lblChartGrowth.Name = "lblChartGrowth";
        lblChartGrowth.Size = new Size(0, 15);
        lblChartGrowth.TabIndex = 0;
        // 
        // lblChartPeak
        // 
        lblChartPeak.AutoSize = true;
        lblChartPeak.Dock = DockStyle.Left;
        lblChartPeak.ForeColor = Color.FromArgb(91, 95, 98);
        lblChartPeak.Location = new Point(0, 0);
        lblChartPeak.Name = "lblChartPeak";
        lblChartPeak.Size = new Size(0, 15);
        lblChartPeak.TabIndex = 1;
        // 
        // chartHeader
        // 
        chartHeader.Controls.Add(lblChartSub);
        chartHeader.Controls.Add(lblChartTitle);
        chartHeader.Dock = DockStyle.Top;
        chartHeader.Location = new Point(16, 16);
        chartHeader.Name = "chartHeader";
        chartHeader.Size = new Size(387, 46);
        chartHeader.TabIndex = 2;
        // 
        // lblChartSub
        // 
        lblChartSub.AutoSize = true;
        lblChartSub.ForeColor = Color.FromArgb(91, 95, 98);
        lblChartSub.Location = new Point(0, 22);
        lblChartSub.Name = "lblChartSub";
        lblChartSub.Size = new Size(119, 15);
        lblChartSub.TabIndex = 0;
        lblChartSub.Text = "Last 6 months in EGP";
        // 
        // lblChartTitle
        // 
        lblChartTitle.AutoSize = true;
        lblChartTitle.Location = new Point(0, 0);
        lblChartTitle.Name = "lblChartTitle";
        lblChartTitle.Size = new Size(135, 15);
        lblChartTitle.TabIndex = 1;
        lblChartTitle.Text = "Monthly Revenue (2026)";
        // 
        // ucDashboard
        // 
        BackColor = Color.FromArgb(244, 246, 250);
        Controls.Add(rootTable);
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Name = "ucDashboard";
        Size = new Size(1016, 704);
        rootTable.ResumeLayout(false);
        kpiGrid.ResumeLayout(false);
        cardMembers.ResumeLayout(false);
        cardMembers.PerformLayout();
        cardSubs.ResumeLayout(false);
        cardSubs.PerformLayout();
        cardRev.ResumeLayout(false);
        cardRev.PerformLayout();
        cardCheckIns.ResumeLayout(false);
        cardCheckIns.PerformLayout();
        bottomSplit.ResumeLayout(false);
        expiringCard.ResumeLayout(false);
        expiringGridHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvExpiringSubs).EndInit();
        expiringHeader.ResumeLayout(false);
        expiringHeader.PerformLayout();
        chartCard.ResumeLayout(false);
        chartFooter.ResumeLayout(false);
        chartFooter.PerformLayout();
        chartHeader.ResumeLayout(false);
        chartHeader.PerformLayout();
        ResumeLayout(false);
    }
}

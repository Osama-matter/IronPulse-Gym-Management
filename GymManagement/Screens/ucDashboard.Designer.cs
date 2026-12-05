#nullable enable
namespace GymManagement.Screens;

partial class ucDashboard
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.TableLayoutPanel rootTable = null!;
    private System.Windows.Forms.TableLayoutPanel kpiGrid = null!;
    private GymManagement.Controls.StatCard cardMembers = null!;
    private GymManagement.Controls.StatCard cardSubs = null!;
    private GymManagement.Controls.StatCard cardRev = null!;
    private GymManagement.Controls.StatCard cardCheckIns = null!;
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
        kpiGrid.Dock = DockStyle.Fill;
        kpiGrid.Location = new Point(0, 0);
        kpiGrid.Margin = new Padding(0, 0, 0, 16);
        kpiGrid.Name = "kpiGrid";
        kpiGrid.RowCount = 1;
        kpiGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        kpiGrid.Size = new Size(1016, 108);
        kpiGrid.TabIndex = 0;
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
        lblChartGrowth.Location = new Point(310, 0);
        lblChartGrowth.Name = "lblChartGrowth";
        lblChartGrowth.Size = new Size(77, 15);
        lblChartGrowth.TabIndex = 0;
        lblChartGrowth.Text = "+36.8% vs Jul";
        // 
        // lblChartPeak
        // 
        lblChartPeak.AutoSize = true;
        lblChartPeak.Dock = DockStyle.Left;
        lblChartPeak.ForeColor = Color.FromArgb(91, 95, 98);
        lblChartPeak.Location = new Point(0, 0);
        lblChartPeak.Name = "lblChartPeak";
        lblChartPeak.Size = new Size(196, 15);
        lblChartPeak.TabIndex = 1;
        lblChartPeak.Text = "Peak month: December ($24,860.00)";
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
        lblChartSub.Text = "Last 6 months in USD";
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
        Name = "ucDashboard";
        Size = new Size(1016, 704);
        rootTable.ResumeLayout(false);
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

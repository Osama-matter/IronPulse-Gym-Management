#nullable enable
namespace GymManagement.Screens;

partial class ucAttendance
{
    private System.ComponentModel.IContainer? components = null;

    private GymManagement.Controls.RoundedCard terminalCard = null!;
    private System.Windows.Forms.TableLayoutPanel topRow = null!;
    private System.Windows.Forms.Panel idPanel = null!;
    private System.Windows.Forms.Label lblMemberId = null!;
    private GymManagement.Controls.RoundedCard idBox = null!;
    private System.Windows.Forms.TableLayoutPanel btnRow = null!;
    private GymManagement.Controls.RoundedCard feedbackCard = null!;
    private System.Windows.Forms.PictureBox picVerified = null!;
    private System.Windows.Forms.Label lblSubInfo = null!;
    private System.Windows.Forms.Panel spacer = null!;
    private GymManagement.Controls.RoundedCard logCard = null!;
    private System.Windows.Forms.Panel logHeader = null!;
    private System.Windows.Forms.Label lblLogTitle = null!;
    private System.Windows.Forms.Label lblLogSub = null!;
    private GymManagement.Controls.RoundedCard gridHost = null!;

    public System.Windows.Forms.TextBox txtMemberId = null!;
    public GymManagement.Controls.SuccessButton btnCheckIn = null!;
    public GymManagement.Controls.SecondaryButton btnCheckOut = null!;
    public System.Windows.Forms.Label lblCheckInMessage = null!;
    public System.Windows.Forms.DataGridView dgvTodayAttendance = null!;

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
        terminalCard = new GymManagement.Controls.RoundedCard();
        feedbackCard = new GymManagement.Controls.RoundedCard();
        lblSubInfo = new Label();
        lblCheckInMessage = new Label();
        picVerified = new PictureBox();
        topRow = new TableLayoutPanel();
        idPanel = new Panel();
        idBox = new GymManagement.Controls.RoundedCard();
        txtMemberId = new TextBox();
        lblMemberId = new Label();
        btnRow = new TableLayoutPanel();
        btnCheckIn = new GymManagement.Controls.SuccessButton();
        btnCheckOut = new GymManagement.Controls.SecondaryButton();
        spacer = new Panel();
        logCard = new GymManagement.Controls.RoundedCard();
        gridHost = new GymManagement.Controls.RoundedCard();
        dgvTodayAttendance = new DataGridView();
        logHeader = new Panel();
        lblLogSub = new Label();
        lblLogTitle = new Label();
        terminalCard.SuspendLayout();
        feedbackCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picVerified).BeginInit();
        topRow.SuspendLayout();
        idPanel.SuspendLayout();
        idBox.SuspendLayout();
        btnRow.SuspendLayout();
        logCard.SuspendLayout();
        gridHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTodayAttendance).BeginInit();
        logHeader.SuspendLayout();
        SuspendLayout();
        // 
        // terminalCard
        // 
        terminalCard.BackColor = Color.Transparent;
        terminalCard.BorderColor = Color.FromArgb(224, 227, 230);
        terminalCard.CardBackColor = Color.FromArgb(255, 255, 255);
        terminalCard.Controls.Add(feedbackCard);
        terminalCard.Controls.Add(topRow);
        terminalCard.CornerRadius = 12;
        terminalCard.Dock = DockStyle.Top;
        terminalCard.Location = new Point(0, 0);
        terminalCard.Name = "terminalCard";
        terminalCard.Padding = new Padding(20);
        terminalCard.Size = new Size(1016, 204);
        terminalCard.TabIndex = 2;
        // 
        // feedbackCard
        // 
        feedbackCard.BackColor = Color.Transparent;
        feedbackCard.BorderColor = Color.FromArgb(0, 110, 45);
        feedbackCard.CardBackColor = Color.FromArgb(197, 255, 200);
        feedbackCard.Controls.Add(lblSubInfo);
        feedbackCard.Controls.Add(lblCheckInMessage);
        feedbackCard.Controls.Add(picVerified);
        feedbackCard.CornerRadius = 8;
        feedbackCard.Dock = DockStyle.Bottom;
        feedbackCard.Location = new Point(20, 122);
        feedbackCard.Name = "feedbackCard";
        feedbackCard.Padding = new Padding(16, 8, 16, 8);
        feedbackCard.Size = new Size(976, 62);
        feedbackCard.TabIndex = 0;
        // 
        // lblSubInfo
        // 
        lblSubInfo.AutoSize = true;
        lblSubInfo.ForeColor = Color.FromArgb(0, 33, 9);
        lblSubInfo.Location = new Point(52, 34);
        lblSubInfo.Name = "lblSubInfo";
        lblSubInfo.Size = new Size(0, 20);
        lblSubInfo.TabIndex = 0;
        // 
        // lblCheckInMessage
        // 
        lblCheckInMessage.AutoSize = true;
        lblCheckInMessage.ForeColor = Color.FromArgb(0, 33, 9);
        lblCheckInMessage.Location = new Point(52, 10);
        lblCheckInMessage.Name = "lblCheckInMessage";
        lblCheckInMessage.Size = new Size(0, 20);
        lblCheckInMessage.TabIndex = 1;
        // 
        // picVerified
        // 
        picVerified.Location = new Point(16, 19);
        picVerified.Name = "picVerified";
        picVerified.Size = new Size(24, 24);
        picVerified.SizeMode = PictureBoxSizeMode.CenterImage;
        picVerified.TabIndex = 2;
        picVerified.TabStop = false;
        // 
        // topRow
        // 
        topRow.ColumnCount = 2;
        topRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        topRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        topRow.Controls.Add(idPanel, 0, 0);
        topRow.Controls.Add(btnRow, 1, 0);
        topRow.Dock = DockStyle.Top;
        topRow.Location = new Point(20, 20);
        topRow.Name = "topRow";
        topRow.RowCount = 1;
        topRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        topRow.Size = new Size(976, 88);
        topRow.TabIndex = 1;
        // 
        // idPanel
        // 
        idPanel.Controls.Add(idBox);
        idPanel.Controls.Add(lblMemberId);
        idPanel.Dock = DockStyle.Fill;
        idPanel.Location = new Point(3, 3);
        idPanel.Name = "idPanel";
        idPanel.Padding = new Padding(0, 0, 12, 0);
        idPanel.Size = new Size(482, 82);
        idPanel.TabIndex = 0;
        // 
        // idBox
        // 
        idBox.BackColor = Color.Transparent;
        idBox.BorderColor = Color.FromArgb(31, 42, 68);
        idBox.CardBackColor = Color.White;
        idBox.Controls.Add(txtMemberId);
        idBox.CornerRadius = 8;
        idBox.Dock = DockStyle.Fill;
        idBox.Location = new Point(0, 24);
        idBox.Name = "idBox";
        idBox.Padding = new Padding(16, 10, 16, 8);
        idBox.Size = new Size(470, 58);
        idBox.TabIndex = 0;
        // 
        // txtMemberId
        // 
        txtMemberId.BackColor = Color.White;
        txtMemberId.BorderStyle = BorderStyle.None;
        txtMemberId.Dock = DockStyle.Fill;
        txtMemberId.Location = new Point(16, 10);
        txtMemberId.Name = "txtMemberId";
        txtMemberId.PlaceholderText = "MEM-XXXX";
        txtMemberId.Size = new Size(438, 20);
        txtMemberId.TabIndex = 0;
        // 
        // lblMemberId
        // 
        lblMemberId.Dock = DockStyle.Top;
        lblMemberId.Location = new Point(0, 0);
        lblMemberId.Name = "lblMemberId";
        lblMemberId.Size = new Size(470, 24);
        lblMemberId.TabIndex = 1;
        lblMemberId.Text = "Scan or Enter Member ID";
        // 
        // btnRow
        // 
        btnRow.ColumnCount = 2;
        btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        btnRow.Controls.Add(btnCheckIn, 0, 0);
        btnRow.Controls.Add(btnCheckOut, 1, 0);
        btnRow.Dock = DockStyle.Fill;
        btnRow.Location = new Point(491, 3);
        btnRow.Name = "btnRow";
        btnRow.Padding = new Padding(12, 24, 0, 0);
        btnRow.RowCount = 1;
        btnRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        btnRow.Size = new Size(482, 82);
        btnRow.TabIndex = 1;
        // 
        // btnCheckIn
        // 
        btnCheckIn.Dock = DockStyle.Fill;
        btnCheckIn.FlatStyle = FlatStyle.Flat;
        btnCheckIn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
        btnCheckIn.IconKind = null;
        btnCheckIn.Location = new Point(12, 24);
        btnCheckIn.Margin = new Padding(0, 0, 6, 0);
        btnCheckIn.Name = "btnCheckIn";
        btnCheckIn.Size = new Size(229, 58);
        btnCheckIn.TabIndex = 0;
        btnCheckIn.Text = "Check-In";
        // 
        // btnCheckOut
        // 
        btnCheckOut.Dock = DockStyle.Fill;
        btnCheckOut.FlatStyle = FlatStyle.Flat;
        btnCheckOut.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
        btnCheckOut.IconKind = null;
        btnCheckOut.Location = new Point(253, 24);
        btnCheckOut.Margin = new Padding(6, 0, 0, 0);
        btnCheckOut.Name = "btnCheckOut";
        btnCheckOut.Outlined = false;
        btnCheckOut.Size = new Size(229, 58);
        btnCheckOut.TabIndex = 1;
        btnCheckOut.Text = "Check-Out";
        // 
        // spacer
        // 
        spacer.Dock = DockStyle.Top;
        spacer.Location = new Point(0, 204);
        spacer.Name = "spacer";
        spacer.Size = new Size(1016, 16);
        spacer.TabIndex = 1;
        // 
        // logCard
        // 
        logCard.BackColor = Color.Transparent;
        logCard.BorderColor = Color.FromArgb(224, 227, 230);
        logCard.CardBackColor = Color.FromArgb(255, 255, 255);
        logCard.Controls.Add(gridHost);
        logCard.Controls.Add(logHeader);
        logCard.CornerRadius = 12;
        logCard.Dock = DockStyle.Fill;
        logCard.Location = new Point(0, 220);
        logCard.Name = "logCard";
        logCard.Padding = new Padding(16);
        logCard.Size = new Size(1016, 484);
        logCard.TabIndex = 0;
        // 
        // gridHost
        // 
        gridHost.BackColor = Color.Transparent;
        gridHost.BorderColor = Color.FromArgb(224, 227, 230);
        gridHost.CardBackColor = Color.FromArgb(255, 255, 255);
        gridHost.Controls.Add(dgvTodayAttendance);
        gridHost.CornerRadius = 8;
        gridHost.Dock = DockStyle.Fill;
        gridHost.Location = new Point(16, 62);
        gridHost.Name = "gridHost";
        gridHost.Padding = new Padding(1);
        gridHost.Size = new Size(984, 406);
        gridHost.TabIndex = 0;
        // 
        // dgvTodayAttendance
        // 
        dgvTodayAttendance.ColumnHeadersHeight = 29;
        dgvTodayAttendance.Dock = DockStyle.Fill;
        dgvTodayAttendance.Location = new Point(1, 1);
        dgvTodayAttendance.Name = "dgvTodayAttendance";
        dgvTodayAttendance.RowHeadersWidth = 51;
        dgvTodayAttendance.Size = new Size(982, 404);
        dgvTodayAttendance.TabIndex = 0;
        // 
        // logHeader
        // 
        logHeader.Controls.Add(lblLogSub);
        logHeader.Controls.Add(lblLogTitle);
        logHeader.Dock = DockStyle.Top;
        logHeader.Location = new Point(16, 16);
        logHeader.Name = "logHeader";
        logHeader.Size = new Size(984, 46);
        logHeader.TabIndex = 1;
        // 
        // lblLogSub
        // 
        lblLogSub.AutoSize = true;
        lblLogSub.ForeColor = Color.FromArgb(91, 95, 98);
        lblLogSub.Location = new Point(0, 22);
        lblLogSub.Name = "lblLogSub";
        lblLogSub.Size = new Size(0, 20);
        lblLogSub.TabIndex = 0;
        // 
        // lblLogTitle
        // 
        lblLogTitle.AutoSize = true;
        lblLogTitle.Location = new Point(0, 0);
        lblLogTitle.Name = "lblLogTitle";
        lblLogTitle.Size = new Size(167, 20);
        lblLogTitle.TabIndex = 1;
        lblLogTitle.Text = "Today's Attendance Log";
        // 
        // ucAttendance
        // 
        BackColor = Color.FromArgb(244, 246, 250);
        Controls.Add(logCard);
        Controls.Add(spacer);
        Controls.Add(terminalCard);
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Name = "ucAttendance";
        Size = new Size(1016, 704);
        terminalCard.ResumeLayout(false);
        feedbackCard.ResumeLayout(false);
        feedbackCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picVerified).EndInit();
        topRow.ResumeLayout(false);
        idPanel.ResumeLayout(false);
        idBox.ResumeLayout(false);
        idBox.PerformLayout();
        btnRow.ResumeLayout(false);
        logCard.ResumeLayout(false);
        gridHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvTodayAttendance).EndInit();
        logHeader.ResumeLayout(false);
        logHeader.PerformLayout();
        ResumeLayout(false);
    }
}

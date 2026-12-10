#nullable enable
namespace GymManagement.Screens;

partial class ucSubscriptions
{
    private System.ComponentModel.IContainer? components = null;

    private GymManagement.Controls.RoundedCard topCard = null!;
    private System.Windows.Forms.Panel formHeader = null!;
    private System.Windows.Forms.Label lblFormTitle = null!;
    private System.Windows.Forms.Panel formHeaderDivider = null!;
    private System.Windows.Forms.TableLayoutPanel fieldsRow = null!;
    private System.Windows.Forms.Panel pMember = null!;
    private System.Windows.Forms.Label lblMember = null!;
    private GymManagement.Controls.RoundedCard boxMember = null!;
    private System.Windows.Forms.Panel pPlan = null!;
    private System.Windows.Forms.Label lblPlan = null!;
    private GymManagement.Controls.RoundedCard boxPlan = null!;
    private System.Windows.Forms.Panel pStartDate = null!;
    private System.Windows.Forms.Label lblStartDate = null!;
    private GymManagement.Controls.RoundedCard boxStartDate = null!;
    private System.Windows.Forms.Panel pEndDate = null!;
    private System.Windows.Forms.Label lblEndDate = null!;
    private GymManagement.Controls.RoundedCard boxEndDate = null!;
    private System.Windows.Forms.Panel pPrice = null!;
    private System.Windows.Forms.Label lblPrice = null!;
    private GymManagement.Controls.RoundedCard boxPrice = null!;
    private System.Windows.Forms.TableLayoutPanel footerFlow = null!;
    private System.Windows.Forms.Panel spacer = null!;
    private GymManagement.Controls.RoundedCard bottomCard = null!;
    private System.Windows.Forms.Panel gridHeader = null!;
    private System.Windows.Forms.Label lblGridTitle = null!;
    private GymManagement.Controls.RoundedCard gridHost = null!;

    public System.Windows.Forms.Panel grpSubscriptionForm = null!;
    public System.Windows.Forms.ComboBox cmbMember = null!;
    public System.Windows.Forms.ComboBox cmbPlan = null!;
    public System.Windows.Forms.DateTimePicker dtpStartDate = null!;
    public System.Windows.Forms.Label txtEndDate = null!;
    public System.Windows.Forms.Label txtPrice = null!;
    public GymManagement.Controls.PrimaryButton btnNew = null!;
    public GymManagement.Controls.SecondaryButton btnRenew = null!;
    public GymManagement.Controls.DangerButton btnCancel = null!;
    public System.Windows.Forms.DataGridView dgvSubscriptions = null!;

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
        topCard = new GymManagement.Controls.RoundedCard();
        grpSubscriptionForm = new Panel();
        footerFlow = new TableLayoutPanel();
        btnNew = new GymManagement.Controls.PrimaryButton();
        btnRenew = new GymManagement.Controls.SecondaryButton();
        btnCancel = new GymManagement.Controls.DangerButton();
        fieldsRow = new TableLayoutPanel();
        pMember = new Panel();
        boxMember = new GymManagement.Controls.RoundedCard();
        cmbMember = new ComboBox();
        lblMember = new Label();
        pPlan = new Panel();
        boxPlan = new GymManagement.Controls.RoundedCard();
        cmbPlan = new ComboBox();
        lblPlan = new Label();
        pStartDate = new Panel();
        boxStartDate = new GymManagement.Controls.RoundedCard();
        dtpStartDate = new DateTimePicker();
        lblStartDate = new Label();
        pEndDate = new Panel();
        boxEndDate = new GymManagement.Controls.RoundedCard();
        txtEndDate = new Label();
        lblEndDate = new Label();
        pPrice = new Panel();
        boxPrice = new GymManagement.Controls.RoundedCard();
        txtPrice = new Label();
        lblPrice = new Label();
        formHeader = new Panel();
        lblFormTitle = new Label();
        formHeaderDivider = new Panel();
        spacer = new Panel();
        bottomCard = new GymManagement.Controls.RoundedCard();
        gridHost = new GymManagement.Controls.RoundedCard();
        dgvSubscriptions = new DataGridView();
        gridHeader = new Panel();
        lblGridTitle = new Label();
        topCard.SuspendLayout();
        grpSubscriptionForm.SuspendLayout();
        footerFlow.SuspendLayout();
        fieldsRow.SuspendLayout();
        pMember.SuspendLayout();
        boxMember.SuspendLayout();
        pPlan.SuspendLayout();
        boxPlan.SuspendLayout();
        pStartDate.SuspendLayout();
        boxStartDate.SuspendLayout();
        pEndDate.SuspendLayout();
        boxEndDate.SuspendLayout();
        pPrice.SuspendLayout();
        boxPrice.SuspendLayout();
        formHeader.SuspendLayout();
        bottomCard.SuspendLayout();
        gridHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSubscriptions).BeginInit();
        gridHeader.SuspendLayout();
        SuspendLayout();
        // 
        // topCard
        // 
        topCard.BackColor = Color.Transparent;
        topCard.BorderColor = Color.FromArgb(224, 227, 230);
        topCard.CardBackColor = Color.FromArgb(255, 255, 255);
        topCard.Controls.Add(grpSubscriptionForm);
        topCard.CornerRadius = 12;
        topCard.Dock = DockStyle.Top;
        topCard.Location = new Point(0, 0);
        topCard.Name = "topCard";
        topCard.Padding = new Padding(16);
        topCard.Size = new Size(1016, 204);
        topCard.TabIndex = 2;
        // 
        // grpSubscriptionForm
        // 
        grpSubscriptionForm.BackColor = Color.White;
        grpSubscriptionForm.Controls.Add(footerFlow);
        grpSubscriptionForm.Controls.Add(fieldsRow);
        grpSubscriptionForm.Controls.Add(formHeader);
        grpSubscriptionForm.Dock = DockStyle.Fill;
        grpSubscriptionForm.Location = new Point(16, 16);
        grpSubscriptionForm.Name = "grpSubscriptionForm";
        grpSubscriptionForm.Size = new Size(984, 172);
        grpSubscriptionForm.TabIndex = 0;
        // 
        // footerFlow
        // 
        footerFlow.ColumnCount = 4;
        footerFlow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 156F));
        footerFlow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        footerFlow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footerFlow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 164F));
        footerFlow.Controls.Add(btnNew, 0, 0);
        footerFlow.Controls.Add(btnRenew, 1, 0);
        footerFlow.Controls.Add(btnCancel, 3, 0);
        footerFlow.Dock = DockStyle.Bottom;
        footerFlow.Location = new Point(0, 126);
        footerFlow.Name = "footerFlow";
        footerFlow.Padding = new Padding(0, 4, 0, 0);
        footerFlow.RowCount = 1;
        footerFlow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        footerFlow.Size = new Size(984, 46);
        footerFlow.TabIndex = 0;
        // 
        // btnNew
        // 
        btnNew.Dock = DockStyle.Fill;
        btnNew.FlatStyle = FlatStyle.Flat;
        btnNew.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
        btnNew.IconKind = null;
        btnNew.Location = new Point(0, 4);
        btnNew.Margin = new Padding(0, 0, 8, 0);
        btnNew.Name = "btnNew";
        btnNew.Size = new Size(148, 42);
        btnNew.TabIndex = 0;
        btnNew.Text = "New Subscription";
        // 
        // btnRenew
        // 
        btnRenew.Dock = DockStyle.Fill;
        btnRenew.FlatStyle = FlatStyle.Flat;
        btnRenew.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
        btnRenew.IconKind = null;
        btnRenew.Location = new Point(156, 4);
        btnRenew.Margin = new Padding(0, 0, 8, 0);
        btnRenew.Name = "btnRenew";
        btnRenew.Outlined = false;
        btnRenew.Size = new Size(102, 42);
        btnRenew.TabIndex = 1;
        btnRenew.Text = "Renew";
        // 
        // btnCancel
        // 
        btnCancel.Dock = DockStyle.Fill;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
        btnCancel.IconKind = null;
        btnCancel.Location = new Point(820, 4);
        btnCancel.Margin = new Padding(0);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(164, 42);
        btnCancel.TabIndex = 2;
        btnCancel.Text = "Cancel Subscription";
        // 
        // fieldsRow
        // 
        fieldsRow.ColumnCount = 5;
        fieldsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        fieldsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        fieldsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        fieldsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        fieldsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        fieldsRow.Controls.Add(pMember, 0, 0);
        fieldsRow.Controls.Add(pPlan, 1, 0);
        fieldsRow.Controls.Add(pStartDate, 2, 0);
        fieldsRow.Controls.Add(pEndDate, 3, 0);
        fieldsRow.Controls.Add(pPrice, 4, 0);
        fieldsRow.Dock = DockStyle.Top;
        fieldsRow.Location = new Point(0, 36);
        fieldsRow.Name = "fieldsRow";
        fieldsRow.Padding = new Padding(0, 12, 0, 8);
        fieldsRow.RowCount = 1;
        fieldsRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        fieldsRow.Size = new Size(984, 90);
        fieldsRow.TabIndex = 1;
        // 
        // pMember
        // 
        pMember.Controls.Add(boxMember);
        pMember.Controls.Add(lblMember);
        pMember.Dock = DockStyle.Fill;
        pMember.Location = new Point(3, 15);
        pMember.Name = "pMember";
        pMember.Padding = new Padding(0, 0, 6, 0);
        pMember.Size = new Size(190, 64);
        pMember.TabIndex = 0;
        // 
        // boxMember
        // 
        boxMember.BackColor = Color.Transparent;
        boxMember.BorderColor = Color.FromArgb(196, 199, 202);
        boxMember.CardBackColor = Color.White;
        boxMember.Controls.Add(cmbMember);
        boxMember.CornerRadius = 8;
        boxMember.Dock = DockStyle.Fill;
        boxMember.Location = new Point(0, 20);
        boxMember.Name = "boxMember";
        boxMember.Padding = new Padding(8, 4, 8, 4);
        boxMember.Size = new Size(184, 44);
        boxMember.TabIndex = 0;
        // 
        // cmbMember
        // 
        cmbMember.BackColor = Color.White;
        cmbMember.Dock = DockStyle.Fill;
        cmbMember.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMember.FlatStyle = FlatStyle.Flat;
        cmbMember.Location = new Point(8, 4);
        cmbMember.Name = "cmbMember";
        cmbMember.Size = new Size(168, 23);
        cmbMember.TabIndex = 0;
        // 
        // lblMember
        // 
        lblMember.Dock = DockStyle.Top;
        lblMember.Location = new Point(0, 0);
        lblMember.Name = "lblMember";
        lblMember.Size = new Size(184, 20);
        lblMember.TabIndex = 1;
        lblMember.Text = "Member";
        // 
        // pPlan
        // 
        pPlan.Controls.Add(boxPlan);
        pPlan.Controls.Add(lblPlan);
        pPlan.Dock = DockStyle.Fill;
        pPlan.Location = new Point(199, 15);
        pPlan.Name = "pPlan";
        pPlan.Padding = new Padding(6, 0, 6, 0);
        pPlan.Size = new Size(190, 64);
        pPlan.TabIndex = 1;
        // 
        // boxPlan
        // 
        boxPlan.BackColor = Color.Transparent;
        boxPlan.BorderColor = Color.FromArgb(196, 199, 202);
        boxPlan.CardBackColor = Color.White;
        boxPlan.Controls.Add(cmbPlan);
        boxPlan.CornerRadius = 8;
        boxPlan.Dock = DockStyle.Fill;
        boxPlan.Location = new Point(6, 20);
        boxPlan.Name = "boxPlan";
        boxPlan.Padding = new Padding(8, 4, 8, 4);
        boxPlan.Size = new Size(178, 44);
        boxPlan.TabIndex = 0;
        // 
        // cmbPlan
        // 
        cmbPlan.BackColor = Color.White;
        cmbPlan.Dock = DockStyle.Fill;
        cmbPlan.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPlan.FlatStyle = FlatStyle.Flat;
        cmbPlan.Location = new Point(8, 4);
        cmbPlan.Name = "cmbPlan";
        cmbPlan.Size = new Size(162, 23);
        cmbPlan.TabIndex = 0;
        // 
        // lblPlan
        // 
        lblPlan.Dock = DockStyle.Top;
        lblPlan.Location = new Point(6, 0);
        lblPlan.Name = "lblPlan";
        lblPlan.Size = new Size(178, 20);
        lblPlan.TabIndex = 1;
        lblPlan.Text = "Plan";
        // 
        // pStartDate
        // 
        pStartDate.Controls.Add(boxStartDate);
        pStartDate.Controls.Add(lblStartDate);
        pStartDate.Dock = DockStyle.Fill;
        pStartDate.Location = new Point(395, 15);
        pStartDate.Name = "pStartDate";
        pStartDate.Padding = new Padding(6, 0, 6, 0);
        pStartDate.Size = new Size(190, 64);
        pStartDate.TabIndex = 2;
        // 
        // boxStartDate
        // 
        boxStartDate.BackColor = Color.Transparent;
        boxStartDate.BorderColor = Color.FromArgb(196, 199, 202);
        boxStartDate.CardBackColor = Color.White;
        boxStartDate.Controls.Add(dtpStartDate);
        boxStartDate.CornerRadius = 8;
        boxStartDate.Dock = DockStyle.Fill;
        boxStartDate.Location = new Point(6, 20);
        boxStartDate.Name = "boxStartDate";
        boxStartDate.Padding = new Padding(8, 4, 8, 4);
        boxStartDate.Size = new Size(178, 44);
        boxStartDate.TabIndex = 0;
        // 
        // dtpStartDate
        // 
        dtpStartDate.Dock = DockStyle.Fill;
        dtpStartDate.Format = DateTimePickerFormat.Short;
        dtpStartDate.Location = new Point(8, 4);
        dtpStartDate.Name = "dtpStartDate";
        dtpStartDate.Size = new Size(162, 23);
        dtpStartDate.TabIndex = 0;
        // 
        // lblStartDate
        // 
        lblStartDate.Dock = DockStyle.Top;
        lblStartDate.Location = new Point(6, 0);
        lblStartDate.Name = "lblStartDate";
        lblStartDate.Size = new Size(178, 20);
        lblStartDate.TabIndex = 1;
        lblStartDate.Text = "Start Date";
        // 
        // pEndDate
        // 
        pEndDate.Controls.Add(boxEndDate);
        pEndDate.Controls.Add(lblEndDate);
        pEndDate.Dock = DockStyle.Fill;
        pEndDate.Location = new Point(591, 15);
        pEndDate.Name = "pEndDate";
        pEndDate.Padding = new Padding(6, 0, 6, 0);
        pEndDate.Size = new Size(190, 64);
        pEndDate.TabIndex = 3;
        // 
        // boxEndDate
        // 
        boxEndDate.BackColor = Color.Transparent;
        boxEndDate.BorderColor = Color.FromArgb(217, 222, 229);
        boxEndDate.CardBackColor = Color.White;
        boxEndDate.Controls.Add(txtEndDate);
        boxEndDate.CornerRadius = 8;
        boxEndDate.Dock = DockStyle.Fill;
        boxEndDate.Location = new Point(6, 20);
        boxEndDate.Name = "boxEndDate";
        boxEndDate.Padding = new Padding(12, 4, 12, 4);
        boxEndDate.Size = new Size(178, 44);
        boxEndDate.TabIndex = 0;
        // 
        // txtEndDate
        // 
        txtEndDate.BackColor = Color.Transparent;
        txtEndDate.Dock = DockStyle.Fill;
        txtEndDate.Location = new Point(12, 4);
        txtEndDate.Name = "txtEndDate";
        txtEndDate.Size = new Size(154, 36);
        txtEndDate.TabIndex = 0;
        txtEndDate.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblEndDate
        // 
        lblEndDate.Dock = DockStyle.Top;
        lblEndDate.ForeColor = Color.FromArgb(91, 95, 98);
        lblEndDate.Location = new Point(6, 0);
        lblEndDate.Name = "lblEndDate";
        lblEndDate.Size = new Size(178, 20);
        lblEndDate.TabIndex = 1;
        lblEndDate.Text = "End Date";
        // 
        // pPrice
        // 
        pPrice.Controls.Add(boxPrice);
        pPrice.Controls.Add(lblPrice);
        pPrice.Dock = DockStyle.Fill;
        pPrice.Location = new Point(787, 15);
        pPrice.Name = "pPrice";
        pPrice.Padding = new Padding(6, 0, 0, 0);
        pPrice.Size = new Size(194, 64);
        pPrice.TabIndex = 4;
        // 
        // boxPrice
        // 
        boxPrice.BackColor = Color.Transparent;
        boxPrice.BorderColor = Color.FromArgb(217, 222, 229);
        boxPrice.CardBackColor = Color.White;
        boxPrice.Controls.Add(txtPrice);
        boxPrice.CornerRadius = 8;
        boxPrice.Dock = DockStyle.Fill;
        boxPrice.Location = new Point(6, 20);
        boxPrice.Name = "boxPrice";
        boxPrice.Padding = new Padding(12, 4, 12, 4);
        boxPrice.Size = new Size(188, 44);
        boxPrice.TabIndex = 0;
        // 
        // txtPrice
        // 
        txtPrice.BackColor = Color.Transparent;
        txtPrice.Dock = DockStyle.Fill;
        txtPrice.Location = new Point(12, 4);
        txtPrice.Name = "txtPrice";
        txtPrice.Size = new Size(164, 36);
        txtPrice.TabIndex = 0;
        txtPrice.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblPrice
        // 
        lblPrice.Dock = DockStyle.Top;
        lblPrice.ForeColor = Color.FromArgb(91, 95, 98);
        lblPrice.Location = new Point(6, 0);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(188, 20);
        lblPrice.TabIndex = 1;
        lblPrice.Text = "Price (EGP)";
        // 
        // formHeader
        // 
        formHeader.Controls.Add(lblFormTitle);
        formHeader.Controls.Add(formHeaderDivider);
        formHeader.Dock = DockStyle.Top;
        formHeader.Location = new Point(0, 0);
        formHeader.Name = "formHeader";
        formHeader.Size = new Size(984, 36);
        formHeader.TabIndex = 2;
        // 
        // lblFormTitle
        // 
        lblFormTitle.AutoSize = true;
        lblFormTitle.Location = new Point(0, 0);
        lblFormTitle.Name = "lblFormTitle";
        lblFormTitle.Size = new Size(170, 15);
        lblFormTitle.TabIndex = 0;
        lblFormTitle.Text = "Create or Manage Subscription";
        // 
        // formHeaderDivider
        // 
        formHeaderDivider.BackColor = Color.FromArgb(224, 227, 230);
        formHeaderDivider.Dock = DockStyle.Bottom;
        formHeaderDivider.Location = new Point(0, 35);
        formHeaderDivider.Name = "formHeaderDivider";
        formHeaderDivider.Size = new Size(984, 1);
        formHeaderDivider.TabIndex = 1;
        // 
        // spacer
        // 
        spacer.Dock = DockStyle.Top;
        spacer.Location = new Point(0, 204);
        spacer.Name = "spacer";
        spacer.Size = new Size(1016, 16);
        spacer.TabIndex = 1;
        // 
        // bottomCard
        // 
        bottomCard.BackColor = Color.Transparent;
        bottomCard.BorderColor = Color.FromArgb(224, 227, 230);
        bottomCard.CardBackColor = Color.FromArgb(255, 255, 255);
        bottomCard.Controls.Add(gridHost);
        bottomCard.Controls.Add(gridHeader);
        bottomCard.CornerRadius = 12;
        bottomCard.Dock = DockStyle.Fill;
        bottomCard.Location = new Point(0, 220);
        bottomCard.Name = "bottomCard";
        bottomCard.Padding = new Padding(16);
        bottomCard.Size = new Size(1016, 484);
        bottomCard.TabIndex = 0;
        // 
        // gridHost
        // 
        gridHost.BackColor = Color.Transparent;
        gridHost.BorderColor = Color.FromArgb(224, 227, 230);
        gridHost.CardBackColor = Color.FromArgb(255, 255, 255);
        gridHost.Controls.Add(dgvSubscriptions);
        gridHost.CornerRadius = 8;
        gridHost.Dock = DockStyle.Fill;
        gridHost.Location = new Point(16, 50);
        gridHost.Name = "gridHost";
        gridHost.Padding = new Padding(1);
        gridHost.Size = new Size(984, 418);
        gridHost.TabIndex = 0;
        // 
        // dgvSubscriptions
        // 
        dgvSubscriptions.Dock = DockStyle.Fill;
        dgvSubscriptions.Location = new Point(1, 1);
        dgvSubscriptions.Name = "dgvSubscriptions";
        dgvSubscriptions.Size = new Size(982, 416);
        dgvSubscriptions.TabIndex = 0;
        // 
        // gridHeader
        // 
        gridHeader.Controls.Add(lblGridTitle);
        gridHeader.Dock = DockStyle.Top;
        gridHeader.Location = new Point(16, 16);
        gridHeader.Name = "gridHeader";
        gridHeader.Size = new Size(984, 34);
        gridHeader.TabIndex = 1;
        // 
        // lblGridTitle
        // 
        lblGridTitle.AutoSize = true;
        lblGridTitle.Location = new Point(0, 0);
        lblGridTitle.Name = "lblGridTitle";
        lblGridTitle.Size = new Size(95, 15);
        lblGridTitle.TabIndex = 0;
        lblGridTitle.Text = "All Subscriptions";
        // 
        // ucSubscriptions
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(244, 246, 250);
        Controls.Add(bottomCard);
        Controls.Add(spacer);
        Controls.Add(topCard);
        Name = "ucSubscriptions";
        Size = new Size(1016, 704);
        topCard.ResumeLayout(false);
        grpSubscriptionForm.ResumeLayout(false);
        footerFlow.ResumeLayout(false);
        fieldsRow.ResumeLayout(false);
        pMember.ResumeLayout(false);
        boxMember.ResumeLayout(false);
        pPlan.ResumeLayout(false);
        boxPlan.ResumeLayout(false);
        pStartDate.ResumeLayout(false);
        boxStartDate.ResumeLayout(false);
        pEndDate.ResumeLayout(false);
        boxEndDate.ResumeLayout(false);
        pPrice.ResumeLayout(false);
        boxPrice.ResumeLayout(false);
        formHeader.ResumeLayout(false);
        formHeader.PerformLayout();
        bottomCard.ResumeLayout(false);
        gridHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvSubscriptions).EndInit();
        gridHeader.ResumeLayout(false);
        gridHeader.PerformLayout();
        ResumeLayout(false);
    }
}

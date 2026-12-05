#nullable enable
namespace GymManagement.Screens;

partial class ucPayments
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.TableLayoutPanel splitTable = null!;
    private GymManagement.Controls.RoundedCard leftCard = null!;
    private System.Windows.Forms.Panel formHeader = null!;
    private System.Windows.Forms.Label lblFormTitle = null!;
    private System.Windows.Forms.Panel formHeaderDivider = null!;
    private System.Windows.Forms.Panel fieldsPanel = null!;
    private System.Windows.Forms.Panel pSub = null!;
    private System.Windows.Forms.Label lblSub = null!;
    private GymManagement.Controls.RoundedCard boxSub = null!;
    private System.Windows.Forms.Panel pAmount = null!;
    private System.Windows.Forms.Label lblAmount = null!;
    private GymManagement.Controls.RoundedCard boxAmount = null!;
    private System.Windows.Forms.Panel pMethod = null!;
    private System.Windows.Forms.Label lblMethod = null!;
    private System.Windows.Forms.TableLayoutPanel methodRow = null!;
    private GymManagement.Controls.RoundedCard cardCash = null!;
    private GymManagement.Controls.RoundedCard cardCard = null!;
    private System.Windows.Forms.Panel footerPanel = null!;
    private System.Windows.Forms.Panel footerDivider = null!;
    private System.Windows.Forms.Panel btnGap = null!;
    private GymManagement.Controls.RoundedCard rightCard = null!;
    private System.Windows.Forms.Panel gridHeader = null!;
    private System.Windows.Forms.Label lblGridTitle = null!;
    private System.Windows.Forms.Label lblGridSub = null!;
    private GymManagement.Controls.RoundedCard gridHost = null!;

    public System.Windows.Forms.Panel grpPaymentForm = null!;
    public System.Windows.Forms.ComboBox cmbSubscription = null!;
    public System.Windows.Forms.NumericUpDown numAmount = null!;
    public System.Windows.Forms.RadioButton rdoCash = null!;
    public System.Windows.Forms.RadioButton rdoCard = null!;
    public GymManagement.Controls.PrimaryButton btnPay = null!;
    public GymManagement.Controls.SecondaryButton btnPrintReceipt = null!;
    public System.Windows.Forms.DataGridView dgvPayments = null!;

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
        splitTable = new TableLayoutPanel();
        leftCard = new GymManagement.Controls.RoundedCard();
        grpPaymentForm = new Panel();
        fieldsPanel = new Panel();
        pMethod = new Panel();
        methodRow = new TableLayoutPanel();
        cardCash = new GymManagement.Controls.RoundedCard();
        rdoCash = new RadioButton();
        cardCard = new GymManagement.Controls.RoundedCard();
        rdoCard = new RadioButton();
        lblMethod = new Label();
        pAmount = new Panel();
        boxAmount = new GymManagement.Controls.RoundedCard();
        numAmount = new NumericUpDown();
        lblAmount = new Label();
        pSub = new Panel();
        boxSub = new GymManagement.Controls.RoundedCard();
        cmbSubscription = new ComboBox();
        lblSub = new Label();
        footerPanel = new Panel();
        btnPrintReceipt = new GymManagement.Controls.SecondaryButton();
        btnGap = new Panel();
        btnPay = new GymManagement.Controls.PrimaryButton();
        footerDivider = new Panel();
        formHeader = new Panel();
        lblFormTitle = new Label();
        formHeaderDivider = new Panel();
        rightCard = new GymManagement.Controls.RoundedCard();
        gridHost = new GymManagement.Controls.RoundedCard();
        dgvPayments = new DataGridView();
        gridHeader = new Panel();
        lblGridSub = new Label();
        lblGridTitle = new Label();
        splitTable.SuspendLayout();
        leftCard.SuspendLayout();
        grpPaymentForm.SuspendLayout();
        fieldsPanel.SuspendLayout();
        pMethod.SuspendLayout();
        methodRow.SuspendLayout();
        cardCash.SuspendLayout();
        cardCard.SuspendLayout();
        pAmount.SuspendLayout();
        boxAmount.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
        pSub.SuspendLayout();
        boxSub.SuspendLayout();
        footerPanel.SuspendLayout();
        formHeader.SuspendLayout();
        rightCard.SuspendLayout();
        gridHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
        gridHeader.SuspendLayout();
        SuspendLayout();
        // 
        // splitTable
        // 
        splitTable.BackColor = Color.FromArgb(244, 246, 250);
        splitTable.ColumnCount = 2;
        splitTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        splitTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        splitTable.Controls.Add(leftCard, 0, 0);
        splitTable.Controls.Add(rightCard, 1, 0);
        splitTable.Dock = DockStyle.Fill;
        splitTable.Location = new Point(0, 0);
        splitTable.Name = "splitTable";
        splitTable.RowCount = 1;
        splitTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        splitTable.Size = new Size(1016, 704);
        splitTable.TabIndex = 0;
        // 
        // leftCard
        // 
        leftCard.BackColor = Color.Transparent;
        leftCard.BorderColor = Color.FromArgb(224, 227, 230);
        leftCard.CardBackColor = Color.FromArgb(255, 255, 255);
        leftCard.Controls.Add(grpPaymentForm);
        leftCard.CornerRadius = 12;
        leftCard.Dock = DockStyle.Fill;
        leftCard.Location = new Point(0, 0);
        leftCard.Margin = new Padding(0, 0, 8, 0);
        leftCard.Name = "leftCard";
        leftCard.Padding = new Padding(16);
        leftCard.Size = new Size(347, 704);
        leftCard.TabIndex = 0;
        // 
        // grpPaymentForm
        // 
        grpPaymentForm.BackColor = Color.White;
        grpPaymentForm.Controls.Add(fieldsPanel);
        grpPaymentForm.Controls.Add(footerPanel);
        grpPaymentForm.Controls.Add(formHeader);
        grpPaymentForm.Dock = DockStyle.Fill;
        grpPaymentForm.Location = new Point(16, 16);
        grpPaymentForm.Name = "grpPaymentForm";
        grpPaymentForm.Size = new Size(315, 672);
        grpPaymentForm.TabIndex = 0;
        // 
        // fieldsPanel
        // 
        fieldsPanel.Controls.Add(pMethod);
        fieldsPanel.Controls.Add(pAmount);
        fieldsPanel.Controls.Add(pSub);
        fieldsPanel.Dock = DockStyle.Fill;
        fieldsPanel.Location = new Point(0, 36);
        fieldsPanel.Name = "fieldsPanel";
        fieldsPanel.Padding = new Padding(0, 12, 0, 8);
        fieldsPanel.Size = new Size(315, 538);
        fieldsPanel.TabIndex = 0;
        // 
        // pMethod
        // 
        pMethod.Controls.Add(methodRow);
        pMethod.Controls.Add(lblMethod);
        pMethod.Dock = DockStyle.Top;
        pMethod.Location = new Point(0, 136);
        pMethod.Name = "pMethod";
        pMethod.Padding = new Padding(0, 4, 0, 0);
        pMethod.Size = new Size(315, 72);
        pMethod.TabIndex = 0;
        // 
        // methodRow
        // 
        methodRow.ColumnCount = 2;
        methodRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        methodRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        methodRow.Controls.Add(cardCash, 0, 0);
        methodRow.Controls.Add(cardCard, 1, 0);
        methodRow.Dock = DockStyle.Fill;
        methodRow.Location = new Point(0, 26);
        methodRow.Name = "methodRow";
        methodRow.RowCount = 1;
        methodRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        methodRow.Size = new Size(315, 46);
        methodRow.TabIndex = 0;
        // 
        // cardCash
        // 
        cardCash.BackColor = Color.Transparent;
        cardCash.BorderColor = Color.FromArgb(196, 199, 202);
        cardCash.CardBackColor = Color.White;
        cardCash.Controls.Add(rdoCash);
        cardCash.CornerRadius = 8;
        cardCash.Dock = DockStyle.Fill;
        cardCash.Location = new Point(0, 0);
        cardCash.Margin = new Padding(0, 0, 4, 0);
        cardCash.Name = "cardCash";
        cardCash.Padding = new Padding(12, 0, 12, 0);
        cardCash.Size = new Size(153, 46);
        cardCash.TabIndex = 0;
        // 
        // rdoCash
        // 
        rdoCash.Dock = DockStyle.Fill;
        rdoCash.Location = new Point(12, 0);
        rdoCash.Name = "rdoCash";
        rdoCash.Size = new Size(129, 46);
        rdoCash.TabIndex = 0;
        rdoCash.Text = "Cash";
        // 
        // cardCard
        // 
        cardCard.BackColor = Color.Transparent;
        cardCard.BorderColor = Color.FromArgb(255, 122, 26);
        cardCard.CardBackColor = Color.FromArgb(255, 237, 229);
        cardCard.Controls.Add(rdoCard);
        cardCard.CornerRadius = 8;
        cardCard.Dock = DockStyle.Fill;
        cardCard.Location = new Point(161, 0);
        cardCard.Margin = new Padding(4, 0, 0, 0);
        cardCard.Name = "cardCard";
        cardCard.Padding = new Padding(12, 0, 12, 0);
        cardCard.Size = new Size(154, 46);
        cardCard.TabIndex = 1;
        // 
        // rdoCard
        // 
        rdoCard.Checked = true;
        rdoCard.Dock = DockStyle.Fill;
        rdoCard.Location = new Point(12, 0);
        rdoCard.Name = "rdoCard";
        rdoCard.Size = new Size(130, 46);
        rdoCard.TabIndex = 0;
        rdoCard.TabStop = true;
        rdoCard.Text = "Card";
        // 
        // lblMethod
        // 
        lblMethod.Dock = DockStyle.Top;
        lblMethod.Location = new Point(0, 4);
        lblMethod.Name = "lblMethod";
        lblMethod.Size = new Size(315, 22);
        lblMethod.TabIndex = 1;
        lblMethod.Text = "Payment Method";
        // 
        // pAmount
        // 
        pAmount.Controls.Add(boxAmount);
        pAmount.Controls.Add(lblAmount);
        pAmount.Dock = DockStyle.Top;
        pAmount.Location = new Point(0, 74);
        pAmount.Name = "pAmount";
        pAmount.Padding = new Padding(0, 0, 0, 8);
        pAmount.Size = new Size(315, 62);
        pAmount.TabIndex = 1;
        // 
        // boxAmount
        // 
        boxAmount.BackColor = Color.Transparent;
        boxAmount.BorderColor = Color.FromArgb(196, 199, 202);
        boxAmount.CardBackColor = Color.White;
        boxAmount.Controls.Add(numAmount);
        boxAmount.CornerRadius = 8;
        boxAmount.Dock = DockStyle.Fill;
        boxAmount.Location = new Point(0, 20);
        boxAmount.Name = "boxAmount";
        boxAmount.Padding = new Padding(12, 6, 12, 6);
        boxAmount.Size = new Size(315, 34);
        boxAmount.TabIndex = 0;
        // 
        // numAmount
        // 
        numAmount.BackColor = Color.White;
        numAmount.BorderStyle = BorderStyle.None;
        numAmount.DecimalPlaces = 2;
        numAmount.Dock = DockStyle.Fill;
        numAmount.Location = new Point(12, 6);
        numAmount.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numAmount.Name = "numAmount";
        numAmount.Size = new Size(291, 19);
        numAmount.TabIndex = 0;
        numAmount.Value = new decimal(new int[] { 39, 0, 0, 0 });
        // 
        // lblAmount
        // 
        lblAmount.Dock = DockStyle.Top;
        lblAmount.Location = new Point(0, 0);
        lblAmount.Name = "lblAmount";
        lblAmount.Size = new Size(315, 20);
        lblAmount.TabIndex = 1;
        lblAmount.Text = "Amount ($)";
        // 
        // pSub
        // 
        pSub.Controls.Add(boxSub);
        pSub.Controls.Add(lblSub);
        pSub.Dock = DockStyle.Top;
        pSub.Location = new Point(0, 12);
        pSub.Name = "pSub";
        pSub.Padding = new Padding(0, 0, 0, 8);
        pSub.Size = new Size(315, 62);
        pSub.TabIndex = 2;
        // 
        // boxSub
        // 
        boxSub.BackColor = Color.Transparent;
        boxSub.BorderColor = Color.FromArgb(196, 199, 202);
        boxSub.CardBackColor = Color.White;
        boxSub.Controls.Add(cmbSubscription);
        boxSub.CornerRadius = 8;
        boxSub.Dock = DockStyle.Fill;
        boxSub.Location = new Point(0, 20);
        boxSub.Name = "boxSub";
        boxSub.Padding = new Padding(8, 4, 8, 4);
        boxSub.Size = new Size(315, 34);
        boxSub.TabIndex = 0;
        // 
        // cmbSubscription
        // 
        cmbSubscription.BackColor = Color.White;
        cmbSubscription.Dock = DockStyle.Fill;
        cmbSubscription.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSubscription.FlatStyle = FlatStyle.Flat;
        cmbSubscription.Items.AddRange(new object[] { "SUB-502 • Priya Nair (Monthly Basic)", "SUB-503 • Marcus Chen (Annual Pro)", "SUB-501 • Jordan Alvarez (Annual Pro)" });
        cmbSubscription.Location = new Point(8, 4);
        cmbSubscription.Name = "cmbSubscription";
        cmbSubscription.Size = new Size(299, 23);
        cmbSubscription.TabIndex = 0;
        // 
        // lblSub
        // 
        lblSub.Dock = DockStyle.Top;
        lblSub.Location = new Point(0, 0);
        lblSub.Name = "lblSub";
        lblSub.Size = new Size(315, 20);
        lblSub.TabIndex = 1;
        lblSub.Text = "Subscription";
        // 
        // footerPanel
        // 
        footerPanel.Controls.Add(btnPrintReceipt);
        footerPanel.Controls.Add(btnGap);
        footerPanel.Controls.Add(btnPay);
        footerPanel.Controls.Add(footerDivider);
        footerPanel.Dock = DockStyle.Bottom;
        footerPanel.Location = new Point(0, 574);
        footerPanel.Name = "footerPanel";
        footerPanel.Padding = new Padding(0, 8, 0, 0);
        footerPanel.Size = new Size(315, 98);
        footerPanel.TabIndex = 1;
        // 
        // btnPrintReceipt
        // 
        btnPrintReceipt.Dock = DockStyle.Top;
        btnPrintReceipt.FlatStyle = FlatStyle.Flat;
        btnPrintReceipt.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
        btnPrintReceipt.IconKind = null;
        btnPrintReceipt.Location = new Point(0, 57);
        btnPrintReceipt.Name = "btnPrintReceipt";
        btnPrintReceipt.Outlined = false;
        btnPrintReceipt.Size = new Size(315, 38);
        btnPrintReceipt.TabIndex = 0;
        btnPrintReceipt.Text = "Print Receipt";
        // 
        // btnGap
        // 
        btnGap.Dock = DockStyle.Top;
        btnGap.Location = new Point(0, 49);
        btnGap.Name = "btnGap";
        btnGap.Size = new Size(315, 8);
        btnGap.TabIndex = 1;
        // 
        // btnPay
        // 
        btnPay.Dock = DockStyle.Top;
        btnPay.FlatStyle = FlatStyle.Flat;
        btnPay.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
        btnPay.IconKind = null;
        btnPay.Location = new Point(0, 9);
        btnPay.Name = "btnPay";
        btnPay.Size = new Size(315, 40);
        btnPay.TabIndex = 2;
        btnPay.Text = "Pay $39.00";
        // 
        // footerDivider
        // 
        footerDivider.BackColor = Color.FromArgb(224, 227, 230);
        footerDivider.Dock = DockStyle.Top;
        footerDivider.Location = new Point(0, 8);
        footerDivider.Name = "footerDivider";
        footerDivider.Size = new Size(315, 1);
        footerDivider.TabIndex = 3;
        // 
        // formHeader
        // 
        formHeader.Controls.Add(lblFormTitle);
        formHeader.Controls.Add(formHeaderDivider);
        formHeader.Dock = DockStyle.Top;
        formHeader.Location = new Point(0, 0);
        formHeader.Name = "formHeader";
        formHeader.Size = new Size(315, 36);
        formHeader.TabIndex = 2;
        // 
        // lblFormTitle
        // 
        lblFormTitle.AutoSize = true;
        lblFormTitle.Location = new Point(0, 0);
        lblFormTitle.Name = "lblFormTitle";
        lblFormTitle.Size = new Size(94, 15);
        lblFormTitle.TabIndex = 0;
        lblFormTitle.Text = "Record Payment";
        // 
        // formHeaderDivider
        // 
        formHeaderDivider.BackColor = Color.FromArgb(224, 227, 230);
        formHeaderDivider.Dock = DockStyle.Bottom;
        formHeaderDivider.Location = new Point(0, 35);
        formHeaderDivider.Name = "formHeaderDivider";
        formHeaderDivider.Size = new Size(315, 1);
        formHeaderDivider.TabIndex = 1;
        // 
        // rightCard
        // 
        rightCard.BackColor = Color.Transparent;
        rightCard.BorderColor = Color.FromArgb(224, 227, 230);
        rightCard.CardBackColor = Color.FromArgb(255, 255, 255);
        rightCard.Controls.Add(gridHost);
        rightCard.Controls.Add(gridHeader);
        rightCard.CornerRadius = 12;
        rightCard.Dock = DockStyle.Fill;
        rightCard.Location = new Point(363, 0);
        rightCard.Margin = new Padding(8, 0, 0, 0);
        rightCard.Name = "rightCard";
        rightCard.Padding = new Padding(16);
        rightCard.Size = new Size(653, 704);
        rightCard.TabIndex = 1;
        // 
        // gridHost
        // 
        gridHost.BackColor = Color.Transparent;
        gridHost.BorderColor = Color.FromArgb(224, 227, 230);
        gridHost.CardBackColor = Color.FromArgb(255, 255, 255);
        gridHost.Controls.Add(dgvPayments);
        gridHost.CornerRadius = 8;
        gridHost.Dock = DockStyle.Fill;
        gridHost.Location = new Point(16, 62);
        gridHost.Name = "gridHost";
        gridHost.Padding = new Padding(1);
        gridHost.Size = new Size(621, 626);
        gridHost.TabIndex = 0;
        // 
        // dgvPayments
        // 
        dgvPayments.Dock = DockStyle.Fill;
        dgvPayments.Location = new Point(1, 1);
        dgvPayments.Name = "dgvPayments";
        dgvPayments.Size = new Size(619, 624);
        dgvPayments.TabIndex = 0;
        // 
        // gridHeader
        // 
        gridHeader.Controls.Add(lblGridSub);
        gridHeader.Controls.Add(lblGridTitle);
        gridHeader.Dock = DockStyle.Top;
        gridHeader.Location = new Point(16, 16);
        gridHeader.Name = "gridHeader";
        gridHeader.Size = new Size(621, 46);
        gridHeader.TabIndex = 1;
        // 
        // lblGridSub
        // 
        lblGridSub.AutoSize = true;
        lblGridSub.ForeColor = Color.FromArgb(91, 95, 98);
        lblGridSub.Location = new Point(0, 22);
        lblGridSub.Name = "lblGridSub";
        lblGridSub.Size = new Size(251, 15);
        lblGridSub.TabIndex = 0;
        lblGridSub.Text = "Select a transaction to print or reprint a receipt";
        // 
        // lblGridTitle
        // 
        lblGridTitle.AutoSize = true;
        lblGridTitle.Location = new Point(0, 0);
        lblGridTitle.Name = "lblGridTitle";
        lblGridTitle.Size = new Size(123, 15);
        lblGridTitle.TabIndex = 1;
        lblGridTitle.Text = "Payment Transactions";
        // 
        // ucPayments
        // 
        BackColor = Color.FromArgb(244, 246, 250);
        Controls.Add(splitTable);
        Name = "ucPayments";
        Size = new Size(1016, 704);
        splitTable.ResumeLayout(false);
        leftCard.ResumeLayout(false);
        grpPaymentForm.ResumeLayout(false);
        fieldsPanel.ResumeLayout(false);
        pMethod.ResumeLayout(false);
        methodRow.ResumeLayout(false);
        cardCash.ResumeLayout(false);
        cardCard.ResumeLayout(false);
        pAmount.ResumeLayout(false);
        boxAmount.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
        pSub.ResumeLayout(false);
        boxSub.ResumeLayout(false);
        footerPanel.ResumeLayout(false);
        formHeader.ResumeLayout(false);
        formHeader.PerformLayout();
        rightCard.ResumeLayout(false);
        gridHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
        gridHeader.ResumeLayout(false);
        gridHeader.PerformLayout();
        ResumeLayout(false);
    }
}

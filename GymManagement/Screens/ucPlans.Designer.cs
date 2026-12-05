#nullable enable
namespace GymManagement.Screens;

partial class ucPlans
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.TableLayoutPanel splitTable = null!;
    private GymManagement.Controls.RoundedCard leftCard = null!;
    private System.Windows.Forms.Panel searchHeader = null!;
    private System.Windows.Forms.Label lblSearch = null!;
    private GymManagement.Controls.RoundedCard searchBox = null!;
    private System.Windows.Forms.PictureBox picSearch = null!;
    private GymManagement.Controls.RoundedCard gridHost = null!;
    private GymManagement.Controls.RoundedCard rightCard = null!;
    private System.Windows.Forms.Panel formHeader = null!;
    private System.Windows.Forms.Label lblFormTitle = null!;
    private System.Windows.Forms.Label lblSelectedId = null!;
    private System.Windows.Forms.Panel formHeaderDivider = null!;
    private System.Windows.Forms.Panel fieldsPanel = null!;
    private System.Windows.Forms.Panel pPlanName = null!;
    private System.Windows.Forms.Label lblPlanName = null!;
    private GymManagement.Controls.RoundedCard boxPlanName = null!;
    private System.Windows.Forms.TableLayoutPanel rowDaysPrice = null!;
    private System.Windows.Forms.Panel pDays = null!;
    private System.Windows.Forms.Label lblDays = null!;
    private GymManagement.Controls.RoundedCard boxDays = null!;
    private System.Windows.Forms.Panel pPrice = null!;
    private System.Windows.Forms.Label lblPrice = null!;
    private GymManagement.Controls.RoundedCard boxPrice = null!;
    private System.Windows.Forms.Panel pDescription = null!;
    private System.Windows.Forms.Label lblDescription = null!;
    private GymManagement.Controls.RoundedCard boxDescription = null!;
    private System.Windows.Forms.TableLayoutPanel footerTable = null!;

    public System.Windows.Forms.TextBox txtSearch = null!;
    public System.Windows.Forms.DataGridView dgvPlans = null!;
    public System.Windows.Forms.Panel grpPlanForm = null!;
    public System.Windows.Forms.TextBox txtPlanName = null!;
    public System.Windows.Forms.NumericUpDown numDurationDays = null!;
    public System.Windows.Forms.NumericUpDown numPrice = null!;
    public System.Windows.Forms.TextBox txtDescription = null!;
    public System.Windows.Forms.CheckBox chkIsActive = null!;
    public GymManagement.Controls.PrimaryButton btnAdd = null!;
    public GymManagement.Controls.SecondaryButton btnUpdate = null!;
    public GymManagement.Controls.DangerButton btnDelete = null!;
    public GymManagement.Controls.SecondaryButton btnClear = null!;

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
        gridHost = new GymManagement.Controls.RoundedCard();
        dgvPlans = new DataGridView();
        searchHeader = new Panel();
        searchBox = new GymManagement.Controls.RoundedCard();
        txtSearch = new TextBox();
        picSearch = new PictureBox();
        lblSearch = new Label();
        rightCard = new GymManagement.Controls.RoundedCard();
        grpPlanForm = new Panel();
        fieldsPanel = new Panel();
        chkIsActive = new CheckBox();
        pDescription = new Panel();
        boxDescription = new GymManagement.Controls.RoundedCard();
        txtDescription = new TextBox();
        lblDescription = new Label();
        rowDaysPrice = new TableLayoutPanel();
        pDays = new Panel();
        boxDays = new GymManagement.Controls.RoundedCard();
        numDurationDays = new NumericUpDown();
        lblDays = new Label();
        pPrice = new Panel();
        boxPrice = new GymManagement.Controls.RoundedCard();
        numPrice = new NumericUpDown();
        lblPrice = new Label();
        pPlanName = new Panel();
        boxPlanName = new GymManagement.Controls.RoundedCard();
        txtPlanName = new TextBox();
        lblPlanName = new Label();
        footerTable = new TableLayoutPanel();
        btnAdd = new GymManagement.Controls.PrimaryButton();
        btnUpdate = new GymManagement.Controls.SecondaryButton();
        btnDelete = new GymManagement.Controls.DangerButton();
        btnClear = new GymManagement.Controls.SecondaryButton();
        formHeader = new Panel();
        lblSelectedId = new Label();
        lblFormTitle = new Label();
        formHeaderDivider = new Panel();
        splitTable.SuspendLayout();
        leftCard.SuspendLayout();
        gridHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPlans).BeginInit();
        searchHeader.SuspendLayout();
        searchBox.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picSearch).BeginInit();
        rightCard.SuspendLayout();
        grpPlanForm.SuspendLayout();
        fieldsPanel.SuspendLayout();
        pDescription.SuspendLayout();
        boxDescription.SuspendLayout();
        rowDaysPrice.SuspendLayout();
        pDays.SuspendLayout();
        boxDays.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numDurationDays).BeginInit();
        pPrice.SuspendLayout();
        boxPrice.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
        pPlanName.SuspendLayout();
        boxPlanName.SuspendLayout();
        footerTable.SuspendLayout();
        formHeader.SuspendLayout();
        SuspendLayout();
        // 
        // splitTable
        // 
        splitTable.BackColor = Color.FromArgb(244, 246, 250);
        splitTable.ColumnCount = 2;
        splitTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        splitTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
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
        leftCard.Controls.Add(gridHost);
        leftCard.Controls.Add(searchHeader);
        leftCard.CornerRadius = 12;
        leftCard.Dock = DockStyle.Fill;
        leftCard.Location = new Point(0, 0);
        leftCard.Margin = new Padding(0, 0, 8, 0);
        leftCard.Name = "leftCard";
        leftCard.Padding = new Padding(16);
        leftCard.Size = new Size(581, 704);
        leftCard.TabIndex = 0;
        // 
        // gridHost
        // 
        gridHost.BackColor = Color.Transparent;
        gridHost.BorderColor = Color.FromArgb(224, 227, 230);
        gridHost.CardBackColor = Color.FromArgb(255, 255, 255);
        gridHost.Controls.Add(dgvPlans);
        gridHost.CornerRadius = 8;
        gridHost.Dock = DockStyle.Fill;
        gridHost.Location = new Point(16, 84);
        gridHost.Name = "gridHost";
        gridHost.Padding = new Padding(1);
        gridHost.Size = new Size(549, 604);
        gridHost.TabIndex = 0;
        // 
        // dgvPlans
        // 
        dgvPlans.Dock = DockStyle.Fill;
        dgvPlans.Location = new Point(1, 1);
        dgvPlans.Name = "dgvPlans";
        dgvPlans.Size = new Size(547, 602);
        dgvPlans.TabIndex = 0;
        // 
        // searchHeader
        // 
        searchHeader.Controls.Add(searchBox);
        searchHeader.Controls.Add(lblSearch);
        searchHeader.Dock = DockStyle.Top;
        searchHeader.Location = new Point(16, 16);
        searchHeader.Name = "searchHeader";
        searchHeader.Padding = new Padding(0, 0, 0, 12);
        searchHeader.Size = new Size(549, 68);
        searchHeader.TabIndex = 1;
        // 
        // searchBox
        // 
        searchBox.BackColor = Color.Transparent;
        searchBox.BorderColor = Color.FromArgb(196, 199, 202);
        searchBox.CardBackColor = Color.White;
        searchBox.Controls.Add(txtSearch);
        searchBox.Controls.Add(picSearch);
        searchBox.CornerRadius = 8;
        searchBox.Dock = DockStyle.Fill;
        searchBox.Location = new Point(0, 20);
        searchBox.Name = "searchBox";
        searchBox.Padding = new Padding(8, 6, 12, 6);
        searchBox.Size = new Size(549, 36);
        searchBox.TabIndex = 0;
        // 
        // txtSearch
        // 
        txtSearch.BackColor = Color.White;
        txtSearch.BorderStyle = BorderStyle.None;
        txtSearch.Dock = DockStyle.Fill;
        txtSearch.Location = new Point(32, 6);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Filter membership plans...";
        txtSearch.Size = new Size(505, 16);
        txtSearch.TabIndex = 0;
        // 
        // picSearch
        // 
        picSearch.Dock = DockStyle.Left;
        picSearch.Location = new Point(8, 6);
        picSearch.Name = "picSearch";
        picSearch.Size = new Size(24, 24);
        picSearch.SizeMode = PictureBoxSizeMode.CenterImage;
        picSearch.TabIndex = 1;
        picSearch.TabStop = false;
        // 
        // lblSearch
        // 
        lblSearch.Dock = DockStyle.Top;
        lblSearch.Location = new Point(0, 0);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(549, 20);
        lblSearch.TabIndex = 1;
        lblSearch.Text = "Search Plans";
        // 
        // rightCard
        // 
        rightCard.BackColor = Color.Transparent;
        rightCard.BorderColor = Color.FromArgb(224, 227, 230);
        rightCard.CardBackColor = Color.FromArgb(255, 255, 255);
        rightCard.Controls.Add(grpPlanForm);
        rightCard.CornerRadius = 12;
        rightCard.Dock = DockStyle.Fill;
        rightCard.Location = new Point(597, 0);
        rightCard.Margin = new Padding(8, 0, 0, 0);
        rightCard.Name = "rightCard";
        rightCard.Padding = new Padding(16);
        rightCard.Size = new Size(419, 704);
        rightCard.TabIndex = 1;
        // 
        // grpPlanForm
        // 
        grpPlanForm.BackColor = Color.White;
        grpPlanForm.Controls.Add(fieldsPanel);
        grpPlanForm.Controls.Add(footerTable);
        grpPlanForm.Controls.Add(formHeader);
        grpPlanForm.Dock = DockStyle.Fill;
        grpPlanForm.Location = new Point(16, 16);
        grpPlanForm.Name = "grpPlanForm";
        grpPlanForm.Size = new Size(387, 672);
        grpPlanForm.TabIndex = 0;
        // 
        // fieldsPanel
        // 
        fieldsPanel.AutoScroll = true;
        fieldsPanel.Controls.Add(chkIsActive);
        fieldsPanel.Controls.Add(pDescription);
        fieldsPanel.Controls.Add(rowDaysPrice);
        fieldsPanel.Controls.Add(pPlanName);
        fieldsPanel.Dock = DockStyle.Fill;
        fieldsPanel.Location = new Point(0, 50);
        fieldsPanel.Name = "fieldsPanel";
        fieldsPanel.Padding = new Padding(0, 12, 0, 8);
        fieldsPanel.Size = new Size(387, 530);
        fieldsPanel.TabIndex = 0;
        // 
        // chkIsActive
        // 
        chkIsActive.Checked = true;
        chkIsActive.CheckState = CheckState.Checked;
        chkIsActive.Dock = DockStyle.Top;
        chkIsActive.Location = new Point(0, 240);
        chkIsActive.Name = "chkIsActive";
        chkIsActive.Size = new Size(387, 32);
        chkIsActive.TabIndex = 0;
        chkIsActive.Text = "Plan is active and available for new subscriptions";
        // 
        // pDescription
        // 
        pDescription.Controls.Add(boxDescription);
        pDescription.Controls.Add(lblDescription);
        pDescription.Dock = DockStyle.Top;
        pDescription.Location = new Point(0, 138);
        pDescription.Name = "pDescription";
        pDescription.Padding = new Padding(0, 0, 0, 8);
        pDescription.Size = new Size(387, 102);
        pDescription.TabIndex = 1;
        // 
        // boxDescription
        // 
        boxDescription.BackColor = Color.Transparent;
        boxDescription.BorderColor = Color.FromArgb(196, 199, 202);
        boxDescription.CardBackColor = Color.White;
        boxDescription.Controls.Add(txtDescription);
        boxDescription.CornerRadius = 8;
        boxDescription.Dock = DockStyle.Fill;
        boxDescription.Location = new Point(0, 20);
        boxDescription.Name = "boxDescription";
        boxDescription.Padding = new Padding(12, 6, 12, 6);
        boxDescription.Size = new Size(387, 74);
        boxDescription.TabIndex = 0;
        // 
        // txtDescription
        // 
        txtDescription.BackColor = Color.White;
        txtDescription.BorderStyle = BorderStyle.None;
        txtDescription.Dock = DockStyle.Fill;
        txtDescription.Location = new Point(12, 6);
        txtDescription.Multiline = true;
        txtDescription.Name = "txtDescription";
        txtDescription.Size = new Size(363, 62);
        txtDescription.TabIndex = 0;
        // 
        // lblDescription
        // 
        lblDescription.Dock = DockStyle.Top;
        lblDescription.Location = new Point(0, 0);
        lblDescription.Name = "lblDescription";
        lblDescription.Size = new Size(387, 20);
        lblDescription.TabIndex = 1;
        lblDescription.Text = "Description";
        // 
        // rowDaysPrice
        // 
        rowDaysPrice.ColumnCount = 2;
        rowDaysPrice.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        rowDaysPrice.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        rowDaysPrice.Controls.Add(pDays, 0, 0);
        rowDaysPrice.Controls.Add(pPrice, 1, 0);
        rowDaysPrice.Dock = DockStyle.Top;
        rowDaysPrice.Location = new Point(0, 74);
        rowDaysPrice.Name = "rowDaysPrice";
        rowDaysPrice.RowCount = 1;
        rowDaysPrice.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rowDaysPrice.Size = new Size(387, 64);
        rowDaysPrice.TabIndex = 2;
        // 
        // pDays
        // 
        pDays.Controls.Add(boxDays);
        pDays.Controls.Add(lblDays);
        pDays.Dock = DockStyle.Fill;
        pDays.Location = new Point(3, 3);
        pDays.Name = "pDays";
        pDays.Padding = new Padding(0, 0, 8, 8);
        pDays.Size = new Size(187, 58);
        pDays.TabIndex = 0;
        // 
        // boxDays
        // 
        boxDays.BackColor = Color.Transparent;
        boxDays.BorderColor = Color.FromArgb(196, 199, 202);
        boxDays.CardBackColor = Color.White;
        boxDays.Controls.Add(numDurationDays);
        boxDays.CornerRadius = 8;
        boxDays.Dock = DockStyle.Fill;
        boxDays.Location = new Point(0, 20);
        boxDays.Name = "boxDays";
        boxDays.Padding = new Padding(12, 6, 12, 6);
        boxDays.Size = new Size(179, 30);
        boxDays.TabIndex = 0;
        // 
        // numDurationDays
        // 
        numDurationDays.BackColor = Color.White;
        numDurationDays.BorderStyle = BorderStyle.None;
        numDurationDays.Dock = DockStyle.Fill;
        numDurationDays.Location = new Point(12, 6);
        numDurationDays.Maximum = new decimal(new int[] { 3650, 0, 0, 0 });
        numDurationDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numDurationDays.Name = "numDurationDays";
        numDurationDays.Size = new Size(155, 19);
        numDurationDays.TabIndex = 0;
        numDurationDays.Value = new decimal(new int[] { 365, 0, 0, 0 });
        // 
        // lblDays
        // 
        lblDays.Dock = DockStyle.Top;
        lblDays.Location = new Point(0, 0);
        lblDays.Name = "lblDays";
        lblDays.Size = new Size(179, 20);
        lblDays.TabIndex = 1;
        lblDays.Text = "Days";
        // 
        // pPrice
        // 
        pPrice.Controls.Add(boxPrice);
        pPrice.Controls.Add(lblPrice);
        pPrice.Dock = DockStyle.Fill;
        pPrice.Location = new Point(196, 3);
        pPrice.Name = "pPrice";
        pPrice.Padding = new Padding(8, 0, 0, 8);
        pPrice.Size = new Size(188, 58);
        pPrice.TabIndex = 1;
        // 
        // boxPrice
        // 
        boxPrice.BackColor = Color.Transparent;
        boxPrice.BorderColor = Color.FromArgb(196, 199, 202);
        boxPrice.CardBackColor = Color.White;
        boxPrice.Controls.Add(numPrice);
        boxPrice.CornerRadius = 8;
        boxPrice.Dock = DockStyle.Fill;
        boxPrice.Location = new Point(8, 20);
        boxPrice.Name = "boxPrice";
        boxPrice.Padding = new Padding(12, 6, 12, 6);
        boxPrice.Size = new Size(180, 30);
        boxPrice.TabIndex = 0;
        // 
        // numPrice
        // 
        numPrice.BackColor = Color.White;
        numPrice.BorderStyle = BorderStyle.None;
        numPrice.DecimalPlaces = 2;
        numPrice.Dock = DockStyle.Fill;
        numPrice.Location = new Point(12, 6);
        numPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numPrice.Name = "numPrice";
        numPrice.Size = new Size(156, 19);
        numPrice.TabIndex = 0;
        numPrice.Value = new decimal(new int[] { 380, 0, 0, 0 });
        // 
        // lblPrice
        // 
        lblPrice.Dock = DockStyle.Top;
        lblPrice.Location = new Point(8, 0);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(180, 20);
        lblPrice.TabIndex = 1;
        lblPrice.Text = "Price ($)";
        // 
        // pPlanName
        // 
        pPlanName.Controls.Add(boxPlanName);
        pPlanName.Controls.Add(lblPlanName);
        pPlanName.Dock = DockStyle.Top;
        pPlanName.Location = new Point(0, 12);
        pPlanName.Name = "pPlanName";
        pPlanName.Padding = new Padding(0, 0, 0, 8);
        pPlanName.Size = new Size(387, 62);
        pPlanName.TabIndex = 3;
        // 
        // boxPlanName
        // 
        boxPlanName.BackColor = Color.Transparent;
        boxPlanName.BorderColor = Color.FromArgb(196, 199, 202);
        boxPlanName.CardBackColor = Color.White;
        boxPlanName.Controls.Add(txtPlanName);
        boxPlanName.CornerRadius = 8;
        boxPlanName.Dock = DockStyle.Fill;
        boxPlanName.Location = new Point(0, 20);
        boxPlanName.Name = "boxPlanName";
        boxPlanName.Padding = new Padding(12, 6, 12, 6);
        boxPlanName.Size = new Size(387, 34);
        boxPlanName.TabIndex = 0;
        // 
        // txtPlanName
        // 
        txtPlanName.BackColor = Color.White;
        txtPlanName.BorderStyle = BorderStyle.None;
        txtPlanName.Dock = DockStyle.Fill;
        txtPlanName.Location = new Point(12, 6);
        txtPlanName.Name = "txtPlanName";
        txtPlanName.Size = new Size(363, 16);
        txtPlanName.TabIndex = 0;
        // 
        // lblPlanName
        // 
        lblPlanName.Dock = DockStyle.Top;
        lblPlanName.Location = new Point(0, 0);
        lblPlanName.Name = "lblPlanName";
        lblPlanName.Size = new Size(387, 20);
        lblPlanName.TabIndex = 1;
        lblPlanName.Text = "Plan Name";
        // 
        // footerTable
        // 
        footerTable.ColumnCount = 2;
        footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        footerTable.Controls.Add(btnAdd, 0, 0);
        footerTable.Controls.Add(btnUpdate, 1, 0);
        footerTable.Controls.Add(btnDelete, 0, 1);
        footerTable.Controls.Add(btnClear, 1, 1);
        footerTable.Dock = DockStyle.Bottom;
        footerTable.Location = new Point(0, 580);
        footerTable.Name = "footerTable";
        footerTable.Padding = new Padding(0, 8, 0, 0);
        footerTable.RowCount = 2;
        footerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        footerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        footerTable.Size = new Size(387, 92);
        footerTable.TabIndex = 1;
        // 
        // btnAdd
        // 
        btnAdd.Dock = DockStyle.Fill;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
        btnAdd.IconKind = null;
        btnAdd.Location = new Point(0, 8);
        btnAdd.Margin = new Padding(0, 0, 4, 4);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(189, 38);
        btnAdd.TabIndex = 0;
        btnAdd.Text = "Add";
        // 
        // btnUpdate
        // 
        btnUpdate.Dock = DockStyle.Fill;
        btnUpdate.FlatStyle = FlatStyle.Flat;
        btnUpdate.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
        btnUpdate.IconKind = null;
        btnUpdate.Location = new Point(197, 8);
        btnUpdate.Margin = new Padding(4, 0, 0, 4);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Outlined = false;
        btnUpdate.Size = new Size(190, 38);
        btnUpdate.TabIndex = 1;
        btnUpdate.Text = "Update";
        // 
        // btnDelete
        // 
        btnDelete.Dock = DockStyle.Fill;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
        btnDelete.IconKind = null;
        btnDelete.Location = new Point(0, 54);
        btnDelete.Margin = new Padding(0, 4, 4, 0);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(189, 38);
        btnDelete.TabIndex = 2;
        btnDelete.Text = "Delete";
        // 
        // btnClear
        // 
        btnClear.Dock = DockStyle.Fill;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
        btnClear.IconKind = null;
        btnClear.Location = new Point(197, 54);
        btnClear.Margin = new Padding(4, 4, 0, 0);
        btnClear.Name = "btnClear";
        btnClear.Outlined = true;
        btnClear.Size = new Size(190, 38);
        btnClear.TabIndex = 3;
        btnClear.Text = "Clear";
        // 
        // formHeader
        // 
        formHeader.Controls.Add(lblSelectedId);
        formHeader.Controls.Add(lblFormTitle);
        formHeader.Controls.Add(formHeaderDivider);
        formHeader.Dock = DockStyle.Top;
        formHeader.Location = new Point(0, 0);
        formHeader.Name = "formHeader";
        formHeader.Size = new Size(387, 50);
        formHeader.TabIndex = 2;
        // 
        // lblSelectedId
        // 
        lblSelectedId.AutoSize = true;
        lblSelectedId.ForeColor = Color.FromArgb(91, 95, 98);
        lblSelectedId.Location = new Point(0, 22);
        lblSelectedId.Name = "lblSelectedId";
        lblSelectedId.Size = new Size(96, 15);
        lblSelectedId.TabIndex = 0;
        lblSelectedId.Text = "Selected: PLN-01";
        // 
        // lblFormTitle
        // 
        lblFormTitle.AutoSize = true;
        lblFormTitle.Location = new Point(0, 0);
        lblFormTitle.Name = "lblFormTitle";
        lblFormTitle.Size = new Size(68, 15);
        lblFormTitle.TabIndex = 1;
        lblFormTitle.Text = "Plan Details";
        // 
        // formHeaderDivider
        // 
        formHeaderDivider.BackColor = Color.FromArgb(224, 227, 230);
        formHeaderDivider.Dock = DockStyle.Bottom;
        formHeaderDivider.Location = new Point(0, 49);
        formHeaderDivider.Name = "formHeaderDivider";
        formHeaderDivider.Size = new Size(387, 1);
        formHeaderDivider.TabIndex = 2;
        // 
        // ucPlans
        // 
        BackColor = Color.FromArgb(244, 246, 250);
        Controls.Add(splitTable);
        Name = "ucPlans";
        Size = new Size(1016, 704);
        splitTable.ResumeLayout(false);
        leftCard.ResumeLayout(false);
        gridHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvPlans).EndInit();
        searchHeader.ResumeLayout(false);
        searchBox.ResumeLayout(false);
        searchBox.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picSearch).EndInit();
        rightCard.ResumeLayout(false);
        grpPlanForm.ResumeLayout(false);
        fieldsPanel.ResumeLayout(false);
        pDescription.ResumeLayout(false);
        boxDescription.ResumeLayout(false);
        boxDescription.PerformLayout();
        rowDaysPrice.ResumeLayout(false);
        pDays.ResumeLayout(false);
        boxDays.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numDurationDays).EndInit();
        pPrice.ResumeLayout(false);
        boxPrice.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
        pPlanName.ResumeLayout(false);
        boxPlanName.ResumeLayout(false);
        boxPlanName.PerformLayout();
        footerTable.ResumeLayout(false);
        formHeader.ResumeLayout(false);
        formHeader.PerformLayout();
        ResumeLayout(false);
    }
}

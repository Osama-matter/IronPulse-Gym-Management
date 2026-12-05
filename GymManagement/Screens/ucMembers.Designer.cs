#nullable enable
namespace GymManagement.Screens;

partial class ucMembers
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.TableLayoutPanel splitTable = null!;
    private GymManagement.Controls.RoundedCard leftCard = null!;
    private System.Windows.Forms.Panel searchHeader = null!;
    private System.Windows.Forms.Label lblSearch = null!;
    private GymManagement.Controls.RoundedCard searchBox = null!;
    private System.Windows.Forms.PictureBox picSearch = null!;
    private GymManagement.Controls.RoundedCard gridHost = null!;
    private System.Windows.Forms.Label lblCount = null!;
    private GymManagement.Controls.RoundedCard rightCard = null!;
    private System.Windows.Forms.Panel formHeader = null!;
    private System.Windows.Forms.Label lblFormTitle = null!;
    private System.Windows.Forms.Label lblSelectedId = null!;
    private System.Windows.Forms.Panel formHeaderDivider = null!;
    private System.Windows.Forms.Panel fieldsPanel = null!;
    private System.Windows.Forms.Panel pFullName = null!;
    private System.Windows.Forms.Label lblFullName = null!;
    private GymManagement.Controls.RoundedCard boxFullName = null!;
    private System.Windows.Forms.TableLayoutPanel rowPhoneGender = null!;
    private System.Windows.Forms.Panel pPhone = null!;
    private System.Windows.Forms.Label lblPhone = null!;
    private GymManagement.Controls.RoundedCard boxPhone = null!;
    private System.Windows.Forms.Panel pGender = null!;
    private System.Windows.Forms.Label lblGender = null!;
    private GymManagement.Controls.RoundedCard boxGender = null!;
    private System.Windows.Forms.TableLayoutPanel rowEmailBirth = null!;
    private System.Windows.Forms.Panel pEmail = null!;
    private System.Windows.Forms.Label lblEmail = null!;
    private GymManagement.Controls.RoundedCard boxEmail = null!;
    private System.Windows.Forms.Panel pBirth = null!;
    private System.Windows.Forms.Label lblBirth = null!;
    private GymManagement.Controls.RoundedCard boxBirth = null!;
    private System.Windows.Forms.Panel pAddress = null!;
    private System.Windows.Forms.Label lblAddress = null!;
    private GymManagement.Controls.RoundedCard boxAddress = null!;
    private System.Windows.Forms.TableLayoutPanel footerTable = null!;

    public System.Windows.Forms.TextBox txtSearch = null!;
    public System.Windows.Forms.DataGridView dgvMembers = null!;
    public System.Windows.Forms.Panel grpMemberForm = null!;
    public System.Windows.Forms.TextBox txtFullName = null!;
    public System.Windows.Forms.TextBox txtPhone = null!;
    public System.Windows.Forms.ComboBox cmbGender = null!;
    public System.Windows.Forms.TextBox txtEmail = null!;
    public System.Windows.Forms.DateTimePicker dtpBirthDate = null!;
    public System.Windows.Forms.TextBox txtAddress = null!;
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
        dgvMembers = new DataGridView();
        lblCount = new Label();
        searchHeader = new Panel();
        searchBox = new GymManagement.Controls.RoundedCard();
        txtSearch = new TextBox();
        picSearch = new PictureBox();
        lblSearch = new Label();
        rightCard = new GymManagement.Controls.RoundedCard();
        grpMemberForm = new Panel();
        fieldsPanel = new Panel();
        pAddress = new Panel();
        boxAddress = new GymManagement.Controls.RoundedCard();
        txtAddress = new TextBox();
        lblAddress = new Label();
        rowEmailBirth = new TableLayoutPanel();
        pEmail = new Panel();
        boxEmail = new GymManagement.Controls.RoundedCard();
        txtEmail = new TextBox();
        lblEmail = new Label();
        pBirth = new Panel();
        boxBirth = new GymManagement.Controls.RoundedCard();
        dtpBirthDate = new DateTimePicker();
        lblBirth = new Label();
        rowPhoneGender = new TableLayoutPanel();
        pPhone = new Panel();
        boxPhone = new GymManagement.Controls.RoundedCard();
        txtPhone = new TextBox();
        lblPhone = new Label();
        pGender = new Panel();
        boxGender = new GymManagement.Controls.RoundedCard();
        cmbGender = new ComboBox();
        lblGender = new Label();
        pFullName = new Panel();
        boxFullName = new GymManagement.Controls.RoundedCard();
        txtFullName = new TextBox();
        lblFullName = new Label();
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
        ((System.ComponentModel.ISupportInitialize)dgvMembers).BeginInit();
        searchHeader.SuspendLayout();
        searchBox.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picSearch).BeginInit();
        rightCard.SuspendLayout();
        grpMemberForm.SuspendLayout();
        fieldsPanel.SuspendLayout();
        pAddress.SuspendLayout();
        boxAddress.SuspendLayout();
        rowEmailBirth.SuspendLayout();
        pEmail.SuspendLayout();
        boxEmail.SuspendLayout();
        pBirth.SuspendLayout();
        boxBirth.SuspendLayout();
        rowPhoneGender.SuspendLayout();
        pPhone.SuspendLayout();
        boxPhone.SuspendLayout();
        pGender.SuspendLayout();
        boxGender.SuspendLayout();
        pFullName.SuspendLayout();
        boxFullName.SuspendLayout();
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
        leftCard.Controls.Add(lblCount);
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
        gridHost.Controls.Add(dgvMembers);
        gridHost.CornerRadius = 8;
        gridHost.Dock = DockStyle.Fill;
        gridHost.Location = new Point(16, 84);
        gridHost.Name = "gridHost";
        gridHost.Padding = new Padding(1);
        gridHost.Size = new Size(549, 580);
        gridHost.TabIndex = 0;
        // 
        // dgvMembers
        // 
        dgvMembers.Dock = DockStyle.Fill;
        dgvMembers.Location = new Point(1, 1);
        dgvMembers.Name = "dgvMembers";
        dgvMembers.Size = new Size(547, 578);
        dgvMembers.TabIndex = 0;
        // 
        // lblCount
        // 
        lblCount.Dock = DockStyle.Bottom;
        lblCount.ForeColor = Color.FromArgb(91, 95, 98);
        lblCount.Location = new Point(16, 664);
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(549, 24);
        lblCount.TabIndex = 1;
        lblCount.Text = "Showing 6 of 482 members • Click a row to populate the editor";
        lblCount.TextAlign = ContentAlignment.BottomLeft;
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
        searchHeader.TabIndex = 2;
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
        txtSearch.PlaceholderText = "Search by name, phone, email, or ID...";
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
        lblSearch.Text = "Search Members";
        // 
        // rightCard
        // 
        rightCard.BackColor = Color.Transparent;
        rightCard.BorderColor = Color.FromArgb(224, 227, 230);
        rightCard.CardBackColor = Color.FromArgb(255, 255, 255);
        rightCard.Controls.Add(grpMemberForm);
        rightCard.CornerRadius = 12;
        rightCard.Dock = DockStyle.Fill;
        rightCard.Location = new Point(597, 0);
        rightCard.Margin = new Padding(8, 0, 0, 0);
        rightCard.Name = "rightCard";
        rightCard.Padding = new Padding(16);
        rightCard.Size = new Size(419, 704);
        rightCard.TabIndex = 1;
        // 
        // grpMemberForm
        // 
        grpMemberForm.BackColor = Color.White;
        grpMemberForm.Controls.Add(fieldsPanel);
        grpMemberForm.Controls.Add(footerTable);
        grpMemberForm.Controls.Add(formHeader);
        grpMemberForm.Dock = DockStyle.Fill;
        grpMemberForm.Location = new Point(16, 16);
        grpMemberForm.Name = "grpMemberForm";
        grpMemberForm.Size = new Size(387, 672);
        grpMemberForm.TabIndex = 0;
        // 
        // fieldsPanel
        // 
        fieldsPanel.AutoScroll = true;
        fieldsPanel.Controls.Add(pAddress);
        fieldsPanel.Controls.Add(rowEmailBirth);
        fieldsPanel.Controls.Add(rowPhoneGender);
        fieldsPanel.Controls.Add(pFullName);
        fieldsPanel.Dock = DockStyle.Fill;
        fieldsPanel.Location = new Point(0, 50);
        fieldsPanel.Name = "fieldsPanel";
        fieldsPanel.Padding = new Padding(0, 12, 0, 8);
        fieldsPanel.Size = new Size(387, 530);
        fieldsPanel.TabIndex = 0;
        // 
        // pAddress
        // 
        pAddress.Controls.Add(boxAddress);
        pAddress.Controls.Add(lblAddress);
        pAddress.Dock = DockStyle.Top;
        pAddress.Location = new Point(0, 202);
        pAddress.Name = "pAddress";
        pAddress.Padding = new Padding(0, 0, 0, 8);
        pAddress.Size = new Size(387, 88);
        pAddress.TabIndex = 0;
        // 
        // boxAddress
        // 
        boxAddress.BackColor = Color.Transparent;
        boxAddress.BorderColor = Color.FromArgb(196, 199, 202);
        boxAddress.CardBackColor = Color.White;
        boxAddress.Controls.Add(txtAddress);
        boxAddress.CornerRadius = 8;
        boxAddress.Dock = DockStyle.Fill;
        boxAddress.Location = new Point(0, 20);
        boxAddress.Name = "boxAddress";
        boxAddress.Padding = new Padding(12, 6, 12, 6);
        boxAddress.Size = new Size(387, 60);
        boxAddress.TabIndex = 0;
        // 
        // txtAddress
        // 
        txtAddress.BackColor = Color.White;
        txtAddress.BorderStyle = BorderStyle.None;
        txtAddress.Dock = DockStyle.Fill;
        txtAddress.Location = new Point(12, 6);
        txtAddress.Multiline = true;
        txtAddress.Name = "txtAddress";
        txtAddress.Size = new Size(363, 48);
        txtAddress.TabIndex = 0;
        // 
        // lblAddress
        // 
        lblAddress.Dock = DockStyle.Top;
        lblAddress.Location = new Point(0, 0);
        lblAddress.Name = "lblAddress";
        lblAddress.Size = new Size(387, 20);
        lblAddress.TabIndex = 1;
        lblAddress.Text = "Address";
        // 
        // rowEmailBirth
        // 
        rowEmailBirth.ColumnCount = 2;
        rowEmailBirth.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        rowEmailBirth.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        rowEmailBirth.Controls.Add(pEmail, 0, 0);
        rowEmailBirth.Controls.Add(pBirth, 1, 0);
        rowEmailBirth.Dock = DockStyle.Top;
        rowEmailBirth.Location = new Point(0, 138);
        rowEmailBirth.Name = "rowEmailBirth";
        rowEmailBirth.RowCount = 1;
        rowEmailBirth.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rowEmailBirth.Size = new Size(387, 64);
        rowEmailBirth.TabIndex = 1;
        // 
        // pEmail
        // 
        pEmail.Controls.Add(boxEmail);
        pEmail.Controls.Add(lblEmail);
        pEmail.Dock = DockStyle.Fill;
        pEmail.Location = new Point(3, 3);
        pEmail.Name = "pEmail";
        pEmail.Padding = new Padding(0, 0, 8, 8);
        pEmail.Size = new Size(187, 58);
        pEmail.TabIndex = 0;
        // 
        // boxEmail
        // 
        boxEmail.BackColor = Color.Transparent;
        boxEmail.BorderColor = Color.FromArgb(196, 199, 202);
        boxEmail.CardBackColor = Color.White;
        boxEmail.Controls.Add(txtEmail);
        boxEmail.CornerRadius = 8;
        boxEmail.Dock = DockStyle.Fill;
        boxEmail.Location = new Point(0, 20);
        boxEmail.Name = "boxEmail";
        boxEmail.Padding = new Padding(12, 6, 12, 6);
        boxEmail.Size = new Size(179, 30);
        boxEmail.TabIndex = 0;
        // 
        // txtEmail
        // 
        txtEmail.BackColor = Color.White;
        txtEmail.BorderStyle = BorderStyle.None;
        txtEmail.Dock = DockStyle.Fill;
        txtEmail.Location = new Point(12, 6);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(155, 16);
        txtEmail.TabIndex = 0;
        // 
        // lblEmail
        // 
        lblEmail.Dock = DockStyle.Top;
        lblEmail.Location = new Point(0, 0);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(179, 20);
        lblEmail.TabIndex = 1;
        lblEmail.Text = "Email";
        // 
        // pBirth
        // 
        pBirth.Controls.Add(boxBirth);
        pBirth.Controls.Add(lblBirth);
        pBirth.Dock = DockStyle.Fill;
        pBirth.Location = new Point(196, 3);
        pBirth.Name = "pBirth";
        pBirth.Padding = new Padding(8, 0, 0, 8);
        pBirth.Size = new Size(188, 58);
        pBirth.TabIndex = 1;
        // 
        // boxBirth
        // 
        boxBirth.BackColor = Color.Transparent;
        boxBirth.BorderColor = Color.FromArgb(196, 199, 202);
        boxBirth.CardBackColor = Color.White;
        boxBirth.Controls.Add(dtpBirthDate);
        boxBirth.CornerRadius = 8;
        boxBirth.Dock = DockStyle.Fill;
        boxBirth.Location = new Point(8, 20);
        boxBirth.Name = "boxBirth";
        boxBirth.Padding = new Padding(8, 4, 8, 4);
        boxBirth.Size = new Size(180, 30);
        boxBirth.TabIndex = 0;
        // 
        // dtpBirthDate
        // 
        dtpBirthDate.Dock = DockStyle.Fill;
        dtpBirthDate.Format = DateTimePickerFormat.Short;
        dtpBirthDate.Location = new Point(8, 4);
        dtpBirthDate.Name = "dtpBirthDate";
        dtpBirthDate.Size = new Size(164, 23);
        dtpBirthDate.TabIndex = 0;
        // 
        // lblBirth
        // 
        lblBirth.Dock = DockStyle.Top;
        lblBirth.Location = new Point(8, 0);
        lblBirth.Name = "lblBirth";
        lblBirth.Size = new Size(180, 20);
        lblBirth.TabIndex = 1;
        lblBirth.Text = "Birth Date";
        // 
        // rowPhoneGender
        // 
        rowPhoneGender.ColumnCount = 2;
        rowPhoneGender.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        rowPhoneGender.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        rowPhoneGender.Controls.Add(pPhone, 0, 0);
        rowPhoneGender.Controls.Add(pGender, 1, 0);
        rowPhoneGender.Dock = DockStyle.Top;
        rowPhoneGender.Location = new Point(0, 74);
        rowPhoneGender.Name = "rowPhoneGender";
        rowPhoneGender.RowCount = 1;
        rowPhoneGender.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rowPhoneGender.Size = new Size(387, 64);
        rowPhoneGender.TabIndex = 2;
        // 
        // pPhone
        // 
        pPhone.Controls.Add(boxPhone);
        pPhone.Controls.Add(lblPhone);
        pPhone.Dock = DockStyle.Fill;
        pPhone.Location = new Point(3, 3);
        pPhone.Name = "pPhone";
        pPhone.Padding = new Padding(0, 0, 8, 8);
        pPhone.Size = new Size(187, 58);
        pPhone.TabIndex = 0;
        // 
        // boxPhone
        // 
        boxPhone.BackColor = Color.Transparent;
        boxPhone.BorderColor = Color.FromArgb(196, 199, 202);
        boxPhone.CardBackColor = Color.White;
        boxPhone.Controls.Add(txtPhone);
        boxPhone.CornerRadius = 8;
        boxPhone.Dock = DockStyle.Fill;
        boxPhone.Location = new Point(0, 20);
        boxPhone.Name = "boxPhone";
        boxPhone.Padding = new Padding(12, 6, 12, 6);
        boxPhone.Size = new Size(179, 30);
        boxPhone.TabIndex = 0;
        // 
        // txtPhone
        // 
        txtPhone.BackColor = Color.White;
        txtPhone.BorderStyle = BorderStyle.None;
        txtPhone.Dock = DockStyle.Fill;
        txtPhone.Location = new Point(12, 6);
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(155, 16);
        txtPhone.TabIndex = 0;
        // 
        // lblPhone
        // 
        lblPhone.Dock = DockStyle.Top;
        lblPhone.Location = new Point(0, 0);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(179, 20);
        lblPhone.TabIndex = 1;
        lblPhone.Text = "Phone";
        // 
        // pGender
        // 
        pGender.Controls.Add(boxGender);
        pGender.Controls.Add(lblGender);
        pGender.Dock = DockStyle.Fill;
        pGender.Location = new Point(196, 3);
        pGender.Name = "pGender";
        pGender.Padding = new Padding(8, 0, 0, 8);
        pGender.Size = new Size(188, 58);
        pGender.TabIndex = 1;
        // 
        // boxGender
        // 
        boxGender.BackColor = Color.Transparent;
        boxGender.BorderColor = Color.FromArgb(196, 199, 202);
        boxGender.CardBackColor = Color.White;
        boxGender.Controls.Add(cmbGender);
        boxGender.CornerRadius = 8;
        boxGender.Dock = DockStyle.Fill;
        boxGender.Location = new Point(8, 20);
        boxGender.Name = "boxGender";
        boxGender.Padding = new Padding(8, 4, 8, 4);
        boxGender.Size = new Size(180, 30);
        boxGender.TabIndex = 0;
        // 
        // cmbGender
        // 
        cmbGender.BackColor = Color.White;
        cmbGender.Dock = DockStyle.Fill;
        cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbGender.FlatStyle = FlatStyle.Flat;
        cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
        cmbGender.Location = new Point(8, 4);
        cmbGender.Name = "cmbGender";
        cmbGender.Size = new Size(164, 23);
        cmbGender.TabIndex = 0;
        // 
        // lblGender
        // 
        lblGender.Dock = DockStyle.Top;
        lblGender.Location = new Point(8, 0);
        lblGender.Name = "lblGender";
        lblGender.Size = new Size(180, 20);
        lblGender.TabIndex = 1;
        lblGender.Text = "Gender";
        // 
        // pFullName
        // 
        pFullName.Controls.Add(boxFullName);
        pFullName.Controls.Add(lblFullName);
        pFullName.Dock = DockStyle.Top;
        pFullName.Location = new Point(0, 12);
        pFullName.Name = "pFullName";
        pFullName.Padding = new Padding(0, 0, 0, 8);
        pFullName.Size = new Size(387, 62);
        pFullName.TabIndex = 3;
        // 
        // boxFullName
        // 
        boxFullName.BackColor = Color.Transparent;
        boxFullName.BorderColor = Color.FromArgb(196, 199, 202);
        boxFullName.CardBackColor = Color.White;
        boxFullName.Controls.Add(txtFullName);
        boxFullName.CornerRadius = 8;
        boxFullName.Dock = DockStyle.Fill;
        boxFullName.Location = new Point(0, 20);
        boxFullName.Name = "boxFullName";
        boxFullName.Padding = new Padding(12, 6, 12, 6);
        boxFullName.Size = new Size(387, 34);
        boxFullName.TabIndex = 0;
        // 
        // txtFullName
        // 
        txtFullName.BackColor = Color.White;
        txtFullName.BorderStyle = BorderStyle.None;
        txtFullName.Dock = DockStyle.Fill;
        txtFullName.Location = new Point(12, 6);
        txtFullName.Name = "txtFullName";
        txtFullName.Size = new Size(363, 16);
        txtFullName.TabIndex = 0;
        // 
        // lblFullName
        // 
        lblFullName.Dock = DockStyle.Top;
        lblFullName.Location = new Point(0, 0);
        lblFullName.Name = "lblFullName";
        lblFullName.Size = new Size(387, 20);
        lblFullName.TabIndex = 1;
        lblFullName.Text = "Full Name";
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
        lblSelectedId.Size = new Size(114, 15);
        lblSelectedId.TabIndex = 0;
        lblSelectedId.Text = "Selected: MEM-1042";
        // 
        // lblFormTitle
        // 
        lblFormTitle.AutoSize = true;
        lblFormTitle.Location = new Point(0, 0);
        lblFormTitle.Name = "lblFormTitle";
        lblFormTitle.Size = new Size(90, 15);
        lblFormTitle.TabIndex = 1;
        lblFormTitle.Text = "Member Details";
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
        // ucMembers
        // 
        BackColor = Color.FromArgb(244, 246, 250);
        Controls.Add(splitTable);
        Name = "ucMembers";
        Size = new Size(1016, 704);
        splitTable.ResumeLayout(false);
        leftCard.ResumeLayout(false);
        gridHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvMembers).EndInit();
        searchHeader.ResumeLayout(false);
        searchBox.ResumeLayout(false);
        searchBox.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picSearch).EndInit();
        rightCard.ResumeLayout(false);
        grpMemberForm.ResumeLayout(false);
        fieldsPanel.ResumeLayout(false);
        pAddress.ResumeLayout(false);
        boxAddress.ResumeLayout(false);
        boxAddress.PerformLayout();
        rowEmailBirth.ResumeLayout(false);
        pEmail.ResumeLayout(false);
        boxEmail.ResumeLayout(false);
        boxEmail.PerformLayout();
        pBirth.ResumeLayout(false);
        boxBirth.ResumeLayout(false);
        rowPhoneGender.ResumeLayout(false);
        pPhone.ResumeLayout(false);
        boxPhone.ResumeLayout(false);
        boxPhone.PerformLayout();
        pGender.ResumeLayout(false);
        boxGender.ResumeLayout(false);
        pFullName.ResumeLayout(false);
        boxFullName.ResumeLayout(false);
        boxFullName.PerformLayout();
        footerTable.ResumeLayout(false);
        formHeader.ResumeLayout(false);
        formHeader.PerformLayout();
        ResumeLayout(false);
    }
}

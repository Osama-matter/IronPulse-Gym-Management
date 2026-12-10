using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using GymManagement.Controls;
using GymManagement.Helpers;
using GymManagement.Models;
using GymManagement.Models.Dtos;
using GymManagement.Models.Enum;
using GymManagement.Repositories;
using GymManagement.Services;
using GymManagement.Styling;

namespace GymManagement.Screens;

public partial class ucPayments : UserControl
{
    private const int SeededAdminUserId = 1;
    private IPaymentService _paymentService;
    private readonly ISubscriptionService _subscriptionService;
    private int _currentUserId = SeededAdminUserId;
    private bool _loadingSubscriptions;

    public ucPayments()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ApplyTheme();
        _paymentService = new PaymentService(new PaymentRepository());
        _subscriptionService = new SubscriptionService(new SubscriptionRepository());
        numAmount.ValueChanged += (_, _) => btnPay.Text = numAmount.Value > 0 ? $"Pay {numAmount.Value:N2} EGP" : "Pay";
        cmbSubscription.SelectedIndexChanged += CmbSubscription_SelectedIndexChanged;
        btnPay.Click += btnPay_Click;
        btnPrintReceipt.Click += btnPrintReceipt_Click;
        Load += ucPayments_Load;
    }

    public void Init(IPaymentService paymentService, int currentUserId)
    {
        _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
        if (currentUserId <= 0) throw new ArgumentOutOfRangeException(nameof(currentUserId));
        _currentUserId = currentUserId;
    }

    private void ApplyTheme()
    {
        lblFormTitle.Font = AppTheme.Fonts.TitleMd;
        lblSub.Font = AppTheme.Fonts.LabelMd;
        lblAmount.Font = AppTheme.Fonts.LabelMd;
        lblMethod.Font = AppTheme.Fonts.LabelMd;
        lblGridTitle.Font = AppTheme.Fonts.TitleMd;
        lblGridSub.Font = AppTheme.Fonts.BodySm;
        cmbSubscription.Font = AppTheme.Fonts.BodyMd;
        cmbPaymentMethod.Font = AppTheme.Fonts.BodyMd;
        numAmount.Font = AppTheme.Fonts.MonoMd;
        btnPay.IconKind = AppIconKind.CheckCircle;
        btnPrintReceipt.IconKind = AppIconKind.Print;
        cmbSubscription.Enter += (_, _) => boxSub.BorderColor = AppTheme.Colors.AccentOrange;
        cmbSubscription.Leave += (_, _) => boxSub.BorderColor = AppTheme.Colors.BorderStrong;
        cmbPaymentMethod.Enter += (_, _) => boxMethod.BorderColor = AppTheme.Colors.AccentOrange;
        cmbPaymentMethod.Leave += (_, _) => boxMethod.BorderColor = AppTheme.Colors.BorderStrong;
        numAmount.Enter += (_, _) => boxAmount.BorderColor = AppTheme.Colors.AccentOrange;
        numAmount.Leave += (_, _) => boxAmount.BorderColor = AppTheme.Colors.BorderStrong;
        cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPaymentMethod.DataSource = Enum.GetValues<PaymentMethod>();
        cmbPaymentMethod.SelectedItem = PaymentMethod.Cash;
        AppTheme.StyleInput(cmbSubscription);
        AppTheme.StyleInput(cmbPaymentMethod);
        AppTheme.StyleInput(numAmount);
        AppTheme.StylePrimaryButton(btnPay, preserveSize: true);
        AppTheme.StyleSecondaryButton(btnPrintReceipt, preserveSize: true);
        GridHelper.Style(dgvPayments, "Method");
        dgvPayments.AutoGenerateColumns = false;
    }

    private void ucPayments_Load(object? s, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        try
        {
            _loadingSubscriptions = true;
            cmbSubscription.DisplayMember = nameof(SubscriptionListItem.PlanName);
            cmbSubscription.ValueMember = nameof(SubscriptionListItem.SubscriptionID);
            cmbSubscription.DataSource = _subscriptionService.GetAll();
            cmbSubscription.SelectedIndex = -1;
            _loadingSubscriptions = false;
            LoadGrid();
        }
        catch (InvalidOperationException ex) { _loadingSubscriptions = false; ShowWarning(ex.Message); }
        catch { _loadingSubscriptions = false; ShowUnexpectedError(); }
    }

    private void CmbSubscription_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_loadingSubscriptions || DesignMode) return;
        try { LoadGrid(); }
        catch (InvalidOperationException ex) { ShowWarning(ex.Message); }
        catch { ShowUnexpectedError(); }
    }

    private void LoadGrid()
    {
        if (TryGetSubscriptionId(out int id))
        {
            SetPaymentColumns(false);
            dgvPayments.DataSource = _paymentService.GetBySubscriptionId(id);
        }
        else
        {
            SetPaymentColumns(true);
            dgvPayments.DataSource = _paymentService.GetAll();
        }
        dgvPayments.ClearSelection();
    }

    private void SetPaymentColumns(bool withNames)
    {
        dgvPayments.Columns.Clear();
        if (withNames) dgvPayments.Columns.Add(Column("Member", nameof(PaymentListItem.MemberName)));
        dgvPayments.Columns.Add(Column("Amount", nameof(Payment.Amount), "N2 'EGP'"));
        dgvPayments.Columns.Add(Column("Date", nameof(Payment.PaymentDate), "yyyy-MM-dd"));
        dgvPayments.Columns.Add(Column("Method", nameof(Payment.PaymentMethod)));
        if (withNames) dgvPayments.Columns.Add(Column("Recorded By", nameof(PaymentListItem.UserName)));
    }

    private static DataGridViewTextBoxColumn Column(string header, string property, string? format = null) => new()
    {
        HeaderText = header, Name = header, DataPropertyName = property,
        DefaultCellStyle = new DataGridViewCellStyle { Format = format ?? string.Empty }
    };

    private void btnPay_Click(object? s, EventArgs e)
    {
        if (!ReadInputs(out int subscriptionId, out decimal amount, out PaymentMethod method)) return;
        if (subscriptionId <= 0 || amount <= 0) { ShowWarning("Choose a subscription and enter an amount greater than zero."); return; }
        try
        {
            _paymentService.Add(subscriptionId, amount, DateTime.Today, method, _currentUserId);
            MessageBox.Show("Payment recorded successfully.", "Payments", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearInputs();
            LoadGrid();
        }
        catch (InvalidOperationException ex) { ShowWarning(ex.Message); }
        catch { ShowUnexpectedError(); }
    }

    private bool ReadInputs(out int subscriptionId, out decimal amount, out PaymentMethod method)
    {
        subscriptionId = 0;
        amount = numAmount.Value;
        method = PaymentMethod.Cash;
        if (!TryGetSubscriptionId(out subscriptionId)) { ShowWarning("Please select a subscription."); return false; }
        if (cmbPaymentMethod.SelectedItem is not PaymentMethod selected) { ShowWarning("Please select a payment method."); return false; }
        method = selected;
        return true;
    }

    private bool TryGetSubscriptionId(out int id)
    {
        id = 0;
        return cmbSubscription.SelectedValue is not null
            && int.TryParse(cmbSubscription.SelectedValue.ToString(), out id) && id > 0;
    }

    private void ClearInputs()
    {
        _loadingSubscriptions = true;
        cmbSubscription.SelectedIndex = -1;
        _loadingSubscriptions = false;
        numAmount.Value = 0;
        cmbPaymentMethod.SelectedItem = PaymentMethod.Cash;
        dgvPayments.ClearSelection();
    }

    private void btnPrintReceipt_Click(object? s, EventArgs e)
    {
        object? item = dgvPayments.CurrentRow?.DataBoundItem;
        if (item is not Payment && item is not PaymentListItem) { ShowWarning("Select a payment to print its receipt."); return; }
        string text = item is PaymentListItem p
            ? $"GYM PAYMENT RECEIPT\n\nMember: {p.MemberName}\nAmount: {p.Amount:N2} EGP\nDate: {p.PaymentDate:yyyy-MM-dd}\nMethod: {p.PaymentMethod}\nRecorded by: {p.UserName}"
            : $"GYM PAYMENT RECEIPT\n\nSubscription: {((Payment)item!).SubscriptionID}\nAmount: {((Payment)item!).Amount:N2} EGP\nDate: {((Payment)item!).PaymentDate:yyyy-MM-dd}\nMethod: {((Payment)item!).PaymentMethod}";
        try
        {
            using var document = new PrintDocument();
            document.PrintPage += (_, args) => { using var font = new Font("Segoe UI", 12); args.Graphics?.DrawString(text, font, Brushes.Black, 60, 60); };
            using var dialog = new PrintDialog { Document = document, UseEXDialog = true };
            if (dialog.ShowDialog() == DialogResult.OK) document.Print();
        }
        catch { ShowUnexpectedError(); }
    }

    private static void ShowWarning(string message) =>
        MessageBox.Show(message, "Payments", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private static void ShowUnexpectedError() =>
        MessageBox.Show("Something went wrong.", "Payments", MessageBoxButtons.OK, MessageBoxIcon.Error);
}

using System;
using System.ComponentModel;
using System.Windows.Forms;
using GymManagement.Controls;
using GymManagement.Data;
using GymManagement.Helpers;
using GymManagement.Styling;

namespace GymManagement.Screens;

public partial class ucPayments : UserControl
{
    public ucPayments()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ApplyTheme();

        cmbSubscription.SelectedIndex = 0;

        numAmount.ValueChanged += (_, _) => btnPay.Text = $"Pay ${numAmount.Value:0.00}";
        rdoCash.CheckedChanged += (_, _) => UpdatePaymentMethodCards();
        rdoCard.CheckedChanged += (_, _) => UpdatePaymentMethodCards();
        cardCash.Click += (_, _) => rdoCash.Checked = true;
        cardCard.Click += (_, _) => rdoCard.Checked = true;
        UpdatePaymentMethodCards();

        btnPay.Click += btnPay_Click;
        btnPrintReceipt.Click += btnPrintReceipt_Click;
        Load += ucPayments_Load;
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
        numAmount.Font = AppTheme.Fonts.MonoMd;

        btnPay.IconKind = AppIconKind.CheckCircle;
        btnPrintReceipt.IconKind = AppIconKind.Print;

        cmbSubscription.Enter += (_, _) => boxSub.BorderColor = AppTheme.Colors.AccentOrange;
        cmbSubscription.Leave += (_, _) => boxSub.BorderColor = AppTheme.Colors.BorderStrong;
        numAmount.Enter += (_, _) => boxAmount.BorderColor = AppTheme.Colors.AccentOrange;
        numAmount.Leave += (_, _) => boxAmount.BorderColor = AppTheme.Colors.BorderStrong;

        GridHelper.Style(dgvPayments, "Method");
    }

    private void UpdatePaymentMethodCards()
    {
        ApplyMethodCardStyle(cardCash, rdoCash, rdoCash.Checked);
        ApplyMethodCardStyle(cardCard, rdoCard, rdoCard.Checked);
    }

    private static void ApplyMethodCardStyle(RoundedCard card, RadioButton rdo, bool selected)
    {
        card.BorderColor = selected ? AppTheme.Colors.AccentOrange : AppTheme.Colors.BorderStrong;
        card.CardBackColor = selected ? AppTheme.Colors.AccentOrangeTint : AppTheme.Colors.Surface;
        rdo.BackColor = card.CardBackColor;
        rdo.Font = selected ? AppTheme.Fonts.LabelMd : AppTheme.Fonts.BodyMd;
    }

    private void ucPayments_Load(object? s, EventArgs e)
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        /* TODO [Owner: أسامة ممدوح] [Task: T13] - Load payment history with sp_GetPayments. */
        dgvPayments.DataSource = SampleData.GetPayments();
    }

    private void btnPay_Click(object? s, EventArgs e) { /* TODO [Owner: أسامة ممدوح] [Task: T13] - Record payment via sp_RecordPayment. */ }
    private void btnPrintReceipt_Click(object? s, EventArgs e) { /* TODO [Owner: أسامة ممدوح] [Task: T13] - Print receipt for selected payment. */ }
}

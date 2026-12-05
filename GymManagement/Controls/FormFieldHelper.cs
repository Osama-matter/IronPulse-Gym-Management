using System.Drawing;
using System.Windows.Forms;
using GymManagement.Helpers;
using GymManagement.Styling;

namespace GymManagement.Controls;

/// <summary>
/// Shared UI builders for labeled form inputs, search boxes, and CRUD action footers.
/// </summary>
public static class FormFieldHelper
{
    public static Panel CreateFieldGroup(string labelText, Control input, int height = 62)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Top,
            Height = height,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 0, 0, AppTheme.Spacing.Sm)
        };

        var lbl = new Label
        {
            Text = labelText,
            Font = AppTheme.Fonts.LabelMd,
            ForeColor = AppTheme.Colors.Text,
            Dock = DockStyle.Top,
            Height = 20
        };

        var host = WrapInput(input);
        host.Dock = DockStyle.Fill;

        panel.Controls.Add(host);
        panel.Controls.Add(lbl);
        return panel;
    }

    public static Panel CreateTwoColumnRow(string leftLabel, Control leftInput, string rightLabel, Control rightInput, int height = 64)
    {
        var row = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = height,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        row.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var leftPanel = CreateFieldGroup(leftLabel, leftInput, height);
        leftPanel.Dock = DockStyle.Fill;
        leftPanel.Padding = new Padding(0, 0, AppTheme.Spacing.Sm, AppTheme.Spacing.Sm);

        var rightPanel = CreateFieldGroup(rightLabel, rightInput, height);
        rightPanel.Dock = DockStyle.Fill;
        rightPanel.Padding = new Padding(AppTheme.Spacing.Sm, 0, 0, AppTheme.Spacing.Sm);

        row.Controls.Add(leftPanel, 0, 0);
        row.Controls.Add(rightPanel, 1, 0);
        return row;
    }

    public static RoundedCard WrapInput(Control input)
    {
        var box = new RoundedCard
        {
            CornerRadius = AppTheme.Radius.Default,
            CardBackColor = AppTheme.Colors.Surface,
            BorderColor = AppTheme.Colors.BorderStrong,
            Padding = new Padding(AppTheme.Spacing.Md, 6, AppTheme.Spacing.Md, 6)
        };

        if (input is TextBox tb)
        {
            tb.BorderStyle = BorderStyle.None;
            tb.Font = AppTheme.Fonts.BodyMd;
            tb.ForeColor = AppTheme.Colors.Text;
            tb.BackColor = AppTheme.Colors.Surface;
        }
        else if (input is ComboBox cb)
        {
            cb.FlatStyle = FlatStyle.Flat;
            cb.Font = AppTheme.Fonts.BodyMd;
            cb.ForeColor = AppTheme.Colors.Text;
            cb.BackColor = AppTheme.Colors.Surface;
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            box.Padding = new Padding(AppTheme.Spacing.Sm, 4, AppTheme.Spacing.Sm, 4);
        }
        else if (input is DateTimePicker dtp)
        {
            dtp.Format = DateTimePickerFormat.Short;
            dtp.Font = AppTheme.Fonts.MonoMd;
            box.Padding = new Padding(AppTheme.Spacing.Sm, 4, AppTheme.Spacing.Sm, 4);
        }
        else if (input is NumericUpDown num)
        {
            num.BorderStyle = BorderStyle.None;
            num.Font = AppTheme.Fonts.MonoMd;
            num.ForeColor = AppTheme.Colors.Text;
            num.BackColor = AppTheme.Colors.Surface;
        }

        input.Dock = DockStyle.Fill;
        input.Enter += (_, _) => box.BorderColor = AppTheme.Colors.AccentOrange;
        input.Leave += (_, _) => box.BorderColor = AppTheme.Colors.BorderStrong;

        box.Controls.Add(input);
        return box;
    }

    public static Panel CreateSearchHeader(string labelText, TextBox txtSearch, string placeholder)
    {
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 68,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 0, 0, AppTheme.Spacing.Md)
        };

        var lbl = new Label
        {
            Text = labelText,
            Font = AppTheme.Fonts.LabelMd,
            ForeColor = AppTheme.Colors.Text,
            Dock = DockStyle.Top,
            Height = 20
        };

        var searchBox = new RoundedCard
        {
            Dock = DockStyle.Fill,
            CornerRadius = AppTheme.Radius.Default,
            CardBackColor = AppTheme.Colors.Surface,
            BorderColor = AppTheme.Colors.BorderStrong,
            Padding = new Padding(AppTheme.Spacing.Sm, 6, AppTheme.Spacing.Md, 6)
        };

        var icon = new PictureBox
        {
            Dock = DockStyle.Left,
            Width = 24,
            Image = AppIcons.Get(AppIconKind.Search, AppTheme.Colors.MutedText, 16),
            SizeMode = PictureBoxSizeMode.CenterImage,
            BackColor = Color.Transparent
        };

        txtSearch.BorderStyle = BorderStyle.None;
        txtSearch.Font = AppTheme.Fonts.BodyMd;
        txtSearch.ForeColor = AppTheme.Colors.Text;
        txtSearch.BackColor = AppTheme.Colors.Surface;
        txtSearch.PlaceholderText = placeholder;
        txtSearch.Dock = DockStyle.Fill;
        txtSearch.Enter += (_, _) => searchBox.BorderColor = AppTheme.Colors.AccentOrange;
        txtSearch.Leave += (_, _) => searchBox.BorderColor = AppTheme.Colors.BorderStrong;

        searchBox.Controls.Add(txtSearch);
        searchBox.Controls.Add(icon);

        header.Controls.Add(searchBox);
        header.Controls.Add(lbl);
        return header;
    }

    public static TableLayoutPanel CreateCrudFooter(Button btnAdd, Button btnUpdate, Button btnDelete, Button btnClear)
    {
        var footer = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 92,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = Color.Transparent,
            Padding = new Padding(0, AppTheme.Spacing.Sm, 0, 0)
        };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        footer.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
        footer.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

        btnAdd.Dock = DockStyle.Fill; btnAdd.Margin = new Padding(0, 0, 4, 4);
        btnUpdate.Dock = DockStyle.Fill; btnUpdate.Margin = new Padding(4, 0, 0, 4);
        btnDelete.Dock = DockStyle.Fill; btnDelete.Margin = new Padding(0, 4, 4, 0);
        btnClear.Dock = DockStyle.Fill; btnClear.Margin = new Padding(4, 4, 0, 0);

        footer.Controls.Add(btnAdd, 0, 0);
        footer.Controls.Add(btnUpdate, 1, 0);
        footer.Controls.Add(btnDelete, 0, 1);
        footer.Controls.Add(btnClear, 1, 1);
        return footer;
    }
}

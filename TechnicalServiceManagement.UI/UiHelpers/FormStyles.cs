namespace TechnicalServiceManagement.UI.UiHelpers;

internal static class FormStyles
{
    public static Color PageBackground => Language.Light ? Color.FromArgb(250,250,252) : Color.FromArgb(8,8,9);
    public static Color CardBackground => Language.Light ? Color.White : Color.FromArgb(27,26,32);
    public static Color Ink => Language.Light ? Color.FromArgb(24,22,30) : Color.WhiteSmoke;
    public static Color Accent => Color.FromArgb(109,40,217);
    public static Color AccentSoft => Language.Light ? Color.FromArgb(234,228,255) : Color.FromArgb(65,42,105);

    private static void StyleControls(Control parent)
    {
        foreach(Control child in parent.Controls)
        {
            if (child is Label) child.ForeColor=Ink;
            if (child is TextBoxBase or ComboBox or ListBox or NumericUpDown)
            {
                child.BackColor=PageBackground;
                child.ForeColor=Ink;
            }
            if (child is not DataGridView) StyleControls(child);
        }
    }
    public static void ApplyBaseForm(Form form, string title)
    {
        form.Text = title;
        form.ForeColor = Ink;
        form.Load += (_,_) => StyleControls(form);
        form.BackColor = PageBackground;
        form.StartPosition = FormStartPosition.CenterScreen;
        form.MinimumSize = new Size(980, 620);
        form.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
    }

    public static Button CreatePrimaryButton(string text, EventHandler onClick)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Accent,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Padding = new Padding(12, 8, 12, 8),
            Margin = new Padding(0, 0, 12, 0)
        };

        button.FlatAppearance.BorderSize = 0;
        button.Click += onClick;
        return button;
    }

    public static Button CreateSecondaryButton(string text, EventHandler onClick)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = AccentSoft,
            ForeColor = Ink,
            FlatStyle = FlatStyle.Flat,
            Padding = new Padding(12, 8, 12, 8),
            Margin = new Padding(0, 0, 12, 0)
        };

        button.FlatAppearance.BorderColor = Accent;
        button.Click += onClick;
        return button;
    }

    public static DataGridView CreateReadOnlyGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = CardBackground,
            BorderStyle = BorderStyle.None,
            RowHeadersVisible = false
        };

        grid.DefaultCellStyle.SelectionBackColor = AccentSoft;
        grid.DefaultCellStyle.SelectionForeColor = Ink;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = AccentSoft;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
        grid.DefaultCellStyle.BackColor = CardBackground;
        grid.DefaultCellStyle.ForeColor = Ink;
        grid.GridColor = AccentSoft;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = AccentSoft;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Ink;
        grid.DataBindingComplete += (_, _) =>
        {
            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.HeaderText = Language.L(column.DataPropertyName);
                if (column.DataPropertyName=="IntakeDate") column.DefaultCellStyle.Format="dd.MM.yy HH:mm";
                column.FillWeight = column.DataPropertyName switch {
                    "Id" => 35, "Details" => 260, "IntakeDate" => 132, "Timestamp" => 140,
                    "DeviceName" => 160, "TotalCost" => 62, "CustomerName" => 86, _ => 100
                };
            }
        };
        grid.CellFormatting += (_, e) =>
        {
            if (e.ColumnIndex >= 0 && e.RowIndex >= 0 && grid.Columns[e.ColumnIndex].DataPropertyName=="DeviceName"
                && grid.Rows[e.RowIndex].DataBoundItem is Business.Models.ServiceRequestListItem request)
            {
                e.Value = Language.Device(request.Id,request.DeviceName);
                e.FormattingApplied = true;
            }
            if (e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].DataPropertyName == "Status"
                && e.Value is string status)
            {
                e.Value = Language.L(status);
                e.FormattingApplied = true;
            }
        };
        return grid;
    }

    public static Panel CreateSection(string title, Control content)
    {
        var autoSizeContent = content.AutoSize;
        var panel = new Panel
        {
            BackColor = CardBackground,
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            Margin = new Padding(0, 0, 0, 16),
            AutoSize = autoSizeContent,
            AutoSizeMode = AutoSizeMode.GrowAndShrink
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            AutoSize = autoSizeContent,
            AutoSizeMode = AutoSizeMode.GrowAndShrink
        };

        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(autoSizeContent
            ? new RowStyle(SizeType.AutoSize)
            : new RowStyle(SizeType.Percent, 100));

        var header = new Label
        {
            Text = title,
            Dock = DockStyle.Fill,
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Margin = new Padding(0, 0, 0, 12)
        };

        content.Dock = autoSizeContent ? DockStyle.Top : DockStyle.Fill;
        content.Margin = Padding.Empty;

        layout.Controls.Add(header, 0, 0);
        layout.Controls.Add(content, 0, 1);
        panel.Controls.Add(layout);
        return panel;
    }
}

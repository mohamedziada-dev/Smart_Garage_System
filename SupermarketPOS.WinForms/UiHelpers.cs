using System.Drawing;

namespace SupermarketPOS.WinForms;

internal static class UiHelpers
{
    public static void ConfigureForm(Form form, string title, int width = 1100, int height = 700)
    {
        form.Text = title;
        form.StartPosition = FormStartPosition.CenterScreen;
        form.ClientSize = new Size(width, height);
        form.MinimumSize = new Size(900, 600);
        form.RightToLeft = RightToLeft.Yes;
        form.RightToLeftLayout = true;
        form.Font = new Font("Segoe UI", 10F);
        form.KeyPreview = true;
    }

    public static Label Label(string text, int size = 10, FontStyle style = FontStyle.Regular)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            Font = new Font("Segoe UI", size, style),
            Margin = new Padding(6),
            TextAlign = ContentAlignment.MiddleCenter
        };
    }

    public static Button Button(string text, EventHandler handler, Color? color = null)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            MinimumSize = new Size(120, 42),
            FlatStyle = FlatStyle.Flat,
            BackColor = color ?? Color.FromArgb(0, 94, 148),
            ForeColor = Color.White,
            Margin = new Padding(5),
            Padding = new Padding(10, 4, 10, 4)
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += handler;
        return button;
    }

    public static TextBox TextBox(bool password = false)
    {
        return new TextBox
        {
            Width = 260,
            Height = 34,
            RightToLeft = RightToLeft.Yes,
            UseSystemPasswordChar = password,
            Margin = new Padding(6)
        };
    }

    public static TableLayoutPanel FormGrid()
    {
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 0,
            Padding = new Padding(20),
            RightToLeft = RightToLeft.Yes
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        return grid;
    }

    public static void AddRow(TableLayoutPanel grid, string caption, Control control)
    {
        var row = grid.RowCount++;
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.Controls.Add(Label(caption, 11, FontStyle.Bold), 0, row);
        grid.Controls.Add(control, 1, row);
    }

    public static void ShowError(Exception ex) => MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
    public static void ShowInfo(string message) => MessageBox.Show(message, "رسالة", MessageBoxButtons.OK, MessageBoxIcon.Information);
}

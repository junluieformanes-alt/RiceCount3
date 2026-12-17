using System.Data;
namespace RiceCount;

static class Theme
{
    public static readonly Color Dark = ColorTranslator.FromHtml("#2F5D3A");
    public static readonly Color Mid = ColorTranslator.FromHtml("#4A8A5C");
    public static readonly Color Back = ColorTranslator.FromHtml("#DCEBDD");
    public static readonly Color Pale = ColorTranslator.FromHtml("#F1F7F2");
    public static readonly Color Gold = ColorTranslator.FromHtml("#E0A526");
    public static readonly Font Body = new("Segoe UI", 9.5f);
    public static readonly Font Bold = new("Segoe UI", 9.5f, FontStyle.Bold);

    public static string Hash(string text) =>
        Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(text))).ToLower();

    public static void Info(string message) => MessageBox.Show(message, "RiceCount", MessageBoxButtons.OK, MessageBoxIcon.Information);
    public static void Warn(string message) => MessageBox.Show(message, "RiceCount", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    static T Add<T>(Control parent, T control) where T : Control { parent.Controls.Add(control); return control; }

    public static Panel Setup(Form form, string title, int width, int height)
    {
        form.Text = "RiceCount – " + title; form.ClientSize = new Size(width, height); form.BackColor = Back; form.Font = Body;
        form.StartPosition = FormStartPosition.CenterScreen; form.FormBorderStyle = FormBorderStyle.FixedSingle; form.MaximizeBox = false;
        var headerPanel = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Dark };
        headerPanel.Controls.Add(new Label { Text = title.ToUpper(), ForeColor = Color.White, Font = new Font("Segoe UI", 15f, FontStyle.Bold), AutoSize = true, Location = new Point(16, 6) });
        headerPanel.Controls.Add(new Label { Text = "Rice Inventory Management System", ForeColor = Color.FromArgb(200, 225, 205), Font = new Font("Segoe UI", 8.5f), AutoSize = true, Location = new Point(18, 34) });
        form.Controls.Add(headerPanel); return headerPanel;
    }

    public static Label Lbl(Control parent, string text, int x, int y, bool bold = false) =>
        Add(parent, new Label { Text = text, AutoSize = true, Location = new Point(x, y), Font = bold ? Bold : Body, ForeColor = Dark });
    public static TextBox Txt(Control parent, int x, int y, int width) =>
        Add(parent, new TextBox { Location = new Point(x, y), Width = width, Font = Body });
    public static ComboBox Cbo(Control parent, int x, int y, int width, params string[] items)
    {
        var combo = new ComboBox { Location = new Point(x, y), Width = width, DropDownStyle = ComboBoxStyle.DropDownList, Font = Body };
        combo.Items.AddRange(items); return Add(parent, combo);
    }
    public static DateTimePicker Dtp(Control parent, int x, int y, int width) =>
        Add(parent, new DateTimePicker { Location = new Point(x, y), Width = width, Format = DateTimePickerFormat.Short, Font = Body });
    public static Button Btn(Control parent, string text, int x, int y, int width, bool primary = true, int height = 32)
    {
        var button = new Button { Text = text, Location = new Point(x, y), Size = new Size(width, height), FlatStyle = FlatStyle.Flat,
            BackColor = primary ? Dark : Color.White, ForeColor = primary ? Color.White : Dark, Cursor = Cursors.Hand, Font = Body };
        button.FlatAppearance.BorderColor = Dark; return Add(parent, button);
    }
    public static GroupBox Grp(Control parent, string text, int x, int y, int width, int height) =>
        Add(parent, new GroupBox { Text = text, Location = new Point(x, y), Size = new Size(width, height), ForeColor = Dark, Font = Bold, BackColor = Pale });

    public static DataGridView Grid(Control parent, int x, int y, int width, int height)
    {
        var grid = new DataGridView
        {
            Location = new Point(x, y), Size = new Size(width, height), ReadOnly = true, AllowUserToAddRows = false,
            AllowUserToDeleteRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
            RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle, EnableHeadersVisualStyles = false, Font = Body
        };
        grid.ColumnHeadersDefaultCellStyle.BackColor = Mid;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Mid;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = Bold;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Pale;
        grid.DefaultCellStyle.SelectionBackColor = Gold;
        grid.DefaultCellStyle.SelectionForeColor = Color.Black;
        return Add(parent, grid);
    }

    public static void MarkLow(DataGridView grid, string columnName)
    {
        int min = Db.MinStock();
        foreach (DataGridViewRow row in grid.Rows)
            if (row.Cells[columnName].Value != null && int.TryParse(row.Cells[columnName].Value.ToString(), out var quantity) && quantity <= min)
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 226, 190);
    }
}

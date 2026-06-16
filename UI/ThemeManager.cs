using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1.UI
{
    public enum AppTheme
    {
        Dark,
        Light
    }

    public static class ThemeManager
    {
        public static AppTheme CurrentTheme { get; private set; } = AppTheme.Dark;

        public static Color Background => CurrentTheme == AppTheme.Dark
            ? Color.FromArgb(24, 24, 28)
            : Color.FromArgb(245, 245, 248);

        public static Color PanelBackground => CurrentTheme == AppTheme.Dark
            ? Color.FromArgb(32, 32, 38)
            : Color.FromArgb(255, 255, 255);

        public static Color GridBackground => CurrentTheme == AppTheme.Dark
            ? Color.FromArgb(38, 38, 46)
            : Color.FromArgb(252, 252, 254);

        public static Color GridHeader => CurrentTheme == AppTheme.Dark
            ? Color.FromArgb(48, 48, 58)
            : Color.FromArgb(230, 232, 240);

        public static Color GridLine => CurrentTheme == AppTheme.Dark
            ? Color.FromArgb(58, 58, 70)
            : Color.FromArgb(210, 212, 220);

        public static Color Foreground => CurrentTheme == AppTheme.Dark
            ? Color.FromArgb(240, 240, 245)
            : Color.FromArgb(30, 30, 40);

        public static Color MutedForeground => CurrentTheme == AppTheme.Dark
            ? Color.FromArgb(160, 160, 175)
            : Color.FromArgb(100, 100, 115);

        public static Color ButtonNormal => CurrentTheme == AppTheme.Dark
            ? Color.FromArgb(55, 55, 68)
            : Color.FromArgb(220, 222, 232);

        public static Color ButtonHover => CurrentTheme == AppTheme.Dark
            ? Color.FromArgb(72, 72, 88)
            : Color.FromArgb(200, 202, 215);

        public static Color ButtonDanger => Color.FromArgb(140, 45, 55);
        public static Color ButtonDangerHover => Color.FromArgb(170, 55, 68);

        public static Color InputBackground => CurrentTheme == AppTheme.Dark
            ? Color.FromArgb(42, 42, 52)
            : Color.White;

        public static Color Selection => CurrentTheme == AppTheme.Dark
            ? Color.FromArgb(65, 90, 140)
            : Color.FromArgb(180, 200, 240);

        public static void ToggleTheme()
        {
            CurrentTheme = CurrentTheme == AppTheme.Dark ? AppTheme.Light : AppTheme.Dark;
        }

        public static string ThemeButtonText =>
            CurrentTheme == AppTheme.Dark ? "🌙  Тёмная тема" : "☀  Светлая тема";

        public static void StyleTextBox(TextBox textBox)
        {
            textBox.BackColor = InputBackground;
            textBox.ForeColor = Foreground;
            textBox.BorderStyle = BorderStyle.FixedSingle;
        }

        public static void StyleComboBox(ComboBox comboBox)
        {
            comboBox.BackColor = InputBackground;
            comboBox.ForeColor = Foreground;
            comboBox.FlatStyle = FlatStyle.Flat;
        }

        public static void StyleLabel(Label label, bool isTitle = false)
        {
            label.ForeColor = isTitle ? Foreground : MutedForeground;
            label.BackColor = Color.Transparent;
        }

        public static void StyleDataGridView(DataGridView grid)
        {
            grid.BackgroundColor = GridBackground;
            grid.GridColor = GridLine;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 36;

            var headerStyle = new DataGridViewCellStyle
            {
                BackColor = GridHeader,
                ForeColor = Foreground,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };
            grid.ColumnHeadersDefaultCellStyle = headerStyle;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            var cellStyle = new DataGridViewCellStyle
            {
                BackColor = GridBackground,
                ForeColor = Foreground,
                SelectionBackColor = Selection,
                SelectionForeColor = Foreground,
                Font = new Font("Segoe UI", 9.5F),
                Padding = new Padding(8, 0, 0, 0)
            };
            grid.DefaultCellStyle = cellStyle;
            grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = CurrentTheme == AppTheme.Dark
                    ? Color.FromArgb(42, 42, 50)
                    : Color.FromArgb(248, 248, 252),
                ForeColor = Foreground,
                SelectionBackColor = Selection,
                SelectionForeColor = Foreground,
                Font = new Font("Segoe UI", 9.5F),
                Padding = new Padding(8, 0, 0, 0)
            };
        }
    }
}

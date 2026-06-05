using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace ClassroomBuzzerClient;

internal static class ClientUi
{
    public static readonly Color Canvas = Color.FromArgb(244, 247, 250);
    public static readonly Color Card = Color.White;
    public static readonly Color Text = Color.FromArgb(23, 32, 51);
    public static readonly Color Muted = Color.FromArgb(102, 112, 133);
    public static readonly Color Border = Color.FromArgb(217, 226, 236);
    public static readonly Color DisabledBack = Color.FromArgb(226, 232, 240);
    public static readonly Color DisabledText = Color.FromArgb(93, 111, 132);
    public static readonly Color Success = Color.FromArgb(22, 163, 74);
    public static readonly Color Danger = Color.FromArgb(220, 38, 38);
    public static readonly Color Warning = Color.FromArgb(245, 158, 11);
    public static readonly Color Gold = Color.FromArgb(180, 116, 18);

    public static readonly Color TeacherCanvas = Color.FromArgb(234, 247, 243);
    public static readonly Color TeacherAccent = Color.FromArgb(15, 118, 110);
    public static readonly Color TeacherAccentDark = Color.FromArgb(11, 93, 77);
    public static readonly Color TeacherSoft = Color.FromArgb(234, 247, 243);
    public static readonly Color TeacherPanel = Color.FromArgb(247, 252, 250);
    public static readonly Color TeacherScreen = Color.FromArgb(240, 250, 247);

    public static readonly Color StudentCanvas = Color.FromArgb(239, 246, 255);
    public static readonly Color StudentAccent = Color.FromArgb(37, 99, 235);
    public static readonly Color StudentAccentDark = Color.FromArgb(20, 89, 199);
    public static readonly Color StudentSoft = Color.FromArgb(239, 246, 255);
    public static readonly Color StudentPanel = Color.FromArgb(248, 251, 255);
    public static readonly Color StudentScreen = Color.FromArgb(239, 246, 255);

    public static Font Font(float size, FontStyle style = FontStyle.Regular)
    {
        return new Font("Microsoft YaHei UI", size, style);
    }

    public static Label Label(string text, float size = 9.5F, FontStyle style = FontStyle.Regular, Color? color = null)
    {
        return new Label
        {
            AutoSize = false,
            Text = text,
            Font = Font(size, style),
            ForeColor = color ?? Text,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            Margin = Padding.Empty
        };
    }

    public static TextBox TextBox(string text = "", bool multiLine = false)
    {
        return new TextBox
        {
            Text = text,
            Multiline = multiLine,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(252, 254, 255),
            Font = Font(9.5F),
            Margin = Padding.Empty,
            ScrollBars = multiLine ? ScrollBars.Vertical : ScrollBars.None
        };
    }

    public static TextBox ReadOnlyTextBox(string text = "", float size = 10F, FontStyle style = FontStyle.Regular)
    {
        return new TextBox
        {
            Text = text,
            ReadOnly = true,
            Multiline = true,
            BorderStyle = BorderStyle.None,
            BackColor = Card,
            ForeColor = Text,
            Font = Font(size, style),
            Margin = Padding.Empty,
            ScrollBars = ScrollBars.Vertical
        };
    }

    public static ListBox ListBox()
    {
        return new ListBox
        {
            BorderStyle = BorderStyle.None,
            BackColor = Color.FromArgb(247, 250, 252),
            Font = Font(9.2F),
            IntegralHeight = false,
            Margin = Padding.Empty
        };
    }

    public static Button Button(string text, Color backColor, Color foreColor)
    {
        Button button = new()
        {
            Text = text,
            BackColor = backColor,
            ForeColor = foreColor,
            FlatStyle = FlatStyle.Flat,
            Font = Font(9.8F, FontStyle.Bold),
            Margin = Padding.Empty,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Mix(backColor, Color.White, 0.16);
        button.FlatAppearance.MouseDownBackColor = Mix(backColor, Color.Black, 0.08);
        return button;
    }

    public static Panel CardPanel(string title, Color accent, out TableLayoutPanel body)
    {
        ThemedPanel panel = new()
        {
            BackColor = Card,
            BorderStyle = BorderStyle.None,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            BorderColor = Border,
            AccentColor = accent,
            AccentWidth = 4
        };

        TableLayoutPanel shell = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        shell.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        Label titleLabel = Label(title, 10.5F, FontStyle.Bold, accent);
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.BackColor = Mix(accent, Color.White, 0.08);
        titleLabel.Padding = new Padding(16, 0, 14, 0);

        body = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14, 8, 14, 14),
            Margin = Padding.Empty
        };

        shell.Controls.Add(titleLabel, 0, 0);
        shell.Controls.Add(body, 0, 1);
        panel.Controls.Add(shell);
        return panel;
    }

    public static Panel Surface(Color backColor, Color borderColor, Color accent, int accentWidth = 0)
    {
        return new ThemedPanel
        {
            Dock = DockStyle.Fill,
            BackColor = backColor,
            BorderColor = borderColor,
            AccentColor = accent,
            AccentWidth = accentWidth,
            BorderStyle = BorderStyle.None,
            Margin = Padding.Empty
        };
    }

    public static Panel MetricTile(string caption, string value, Color accent, out Label valueLabel)
    {
        ThemedPanel tile = new()
        {
            BackColor = Mix(accent, Color.White, 0.08),
            BorderColor = Mix(accent, Border, 0.25),
            AccentColor = accent,
            AccentWidth = 3,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 10, 0)
        };

        TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(14, 8, 12, 8),
            Margin = Padding.Empty
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 58));

        Label captionLabel = Label(caption, 8.8F, FontStyle.Regular, Muted);
        captionLabel.Dock = DockStyle.Fill;
        valueLabel = Label(value, 11.2F, FontStyle.Bold, accent);
        valueLabel.Dock = DockStyle.Fill;

        layout.Controls.Add(captionLabel, 0, 0);
        layout.Controls.Add(valueLabel, 0, 1);
        tile.Controls.Add(layout);
        return tile;
    }

    public static Label Badge(string text, Color accent)
    {
        return new Label
        {
            AutoSize = false,
            Text = text,
            BackColor = Mix(accent, Color.White, 0.12),
            ForeColor = accent,
            BorderStyle = BorderStyle.FixedSingle,
            Font = Font(9F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = Padding.Empty
        };
    }

    public static void SetPrimaryButton(Button button, bool enabled, Color accent)
    {
        button.Enabled = enabled;
        button.BackColor = enabled ? accent : DisabledBack;
        button.ForeColor = enabled ? Color.White : DisabledText;
        button.FlatAppearance.MouseOverBackColor = enabled ? Mix(accent, Color.White, 0.16) : DisabledBack;
        button.FlatAppearance.MouseDownBackColor = enabled ? Mix(accent, Color.Black, 0.08) : DisabledBack;
    }

    public static Color Mix(Color color, Color baseColor, double amount)
    {
        amount = Math.Clamp(amount, 0, 1);
        int r = (int)(baseColor.R + (color.R - baseColor.R) * amount);
        int g = (int)(baseColor.G + (color.G - baseColor.G) * amount);
        int b = (int)(baseColor.B + (color.B - baseColor.B) * amount);
        return Color.FromArgb(r, g, b);
    }
}

internal sealed class ThemedPanel : Panel
{
    public ThemedPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor { get; set; } = ClientUi.Border;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color AccentColor { get; set; } = ClientUi.TeacherAccent;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int AccentWidth { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Rectangle rect = ClientRectangle;
        if (rect.Width <= 1 || rect.Height <= 1)
        {
            return;
        }

        e.Graphics.SmoothingMode = SmoothingMode.None;
        using Pen borderPen = new(BorderColor);
        e.Graphics.DrawRectangle(borderPen, 0, 0, rect.Width - 1, rect.Height - 1);

        if (AccentWidth > 0)
        {
            using SolidBrush brush = new(AccentColor);
            e.Graphics.FillRectangle(brush, 0, 0, AccentWidth, rect.Height);
        }
    }
}

internal static class ProtocolText
{
    public static string[] SplitMessage(string message)
    {
        return message.TrimStart('\uFEFF').Split('|');
    }

    public static bool ContainsSeparator(string value)
    {
        return value.Contains('|') || value.Contains('\r') || value.Contains('\n');
    }

    public static string FormatRole(string role)
    {
        return role == "Teacher" ? "教师" : role == "Student" ? "学生" : role;
    }

    public static string FormatOnlineItem(string item)
    {
        string[] parts = item.Split(':');
        return parts.Length >= 3 ? $"{FormatRole(parts[0])}  {parts[1]}  {parts[2]}" : item;
    }

    public static string FormatRankItem(string item)
    {
        string[] parts = item.Split(':');
        return parts.Length >= 4 ? $"第{parts[0]}名  {parts[2]}({parts[1]})  {parts[3]}分" : item;
    }

    public static string FormatBuzzRecordItem(string item)
    {
        string[] parts = item.Split(':');
        if (parts.Length < 5)
        {
            return item;
        }

        string result = parts[3] == "Correct" ? "正确" : "错误";
        return $"第{parts[0]}轮  {parts[2]}  回答{result}  {parts[4]}分";
    }
}

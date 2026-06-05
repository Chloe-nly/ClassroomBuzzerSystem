#nullable enable

namespace ClassroomBuzzerClient;

public partial class LoginForm
{
    private System.ComponentModel.IContainer? components;

    private TableLayoutPanel rootLayout = null!;
    private TableLayoutPanel brandShell = null!;
    private Panel brandPanel = null!;
    private TableLayoutPanel brandLayout = null!;
    private Label lblBrand = null!;
    private Label lblSystem = null!;
    private Label lblSlogan = null!;
    private FlowLayoutPanel featureList = null!;
    private Label lblFeatureQa = null!;
    private Label lblFeatureChoice = null!;
    private Label lblFeatureData = null!;
    private Label lblTech = null!;
    private TableLayoutPanel loginHost = null!;
    private Panel loginCard = null!;
    private TableLayoutPanel loginLayout = null!;
    private Label lblLoginTitle = null!;
    private Label lblLoginHint = null!;
    private Label lblIp = null!;
    private Label lblPort = null!;
    private Label lblRole = null!;
    private Label lblUserNo = null!;
    private Label lblName = null!;
    private Label lblPassword = null!;
    private TextBox txtServerIp = null!;
    private TextBox txtPort = null!;
    private ComboBox cboRole = null!;
    private TextBox txtUserNo = null!;
    private TextBox txtUserName = null!;
    private TextBox txtPassword = null!;
    private Button btnLogin = null!;
    private Label lblStatus = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        rootLayout = new TableLayoutPanel();
        brandShell = new TableLayoutPanel();
        brandPanel = new Panel();
        brandLayout = new TableLayoutPanel();
        lblBrand = new Label();
        lblSystem = new Label();
        lblSlogan = new Label();
        featureList = new FlowLayoutPanel();
        lblFeatureQa = new Label();
        lblFeatureChoice = new Label();
        lblFeatureData = new Label();
        lblTech = new Label();
        loginHost = new TableLayoutPanel();
        loginCard = new Panel();
        loginLayout = new TableLayoutPanel();
        lblLoginTitle = new Label();
        lblLoginHint = new Label();
        lblIp = new Label();
        lblPort = new Label();
        lblRole = new Label();
        lblUserNo = new Label();
        lblName = new Label();
        lblPassword = new Label();
        txtServerIp = new TextBox();
        txtPort = new TextBox();
        cboRole = new ComboBox();
        txtUserNo = new TextBox();
        txtUserName = new TextBox();
        txtPassword = new TextBox();
        btnLogin = new Button();
        lblStatus = new Label();
        rootLayout.SuspendLayout();
        brandShell.SuspendLayout();
        brandPanel.SuspendLayout();
        brandLayout.SuspendLayout();
        featureList.SuspendLayout();
        loginHost.SuspendLayout();
        loginCard.SuspendLayout();
        loginLayout.SuspendLayout();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.BackColor = ClientUi.Canvas;
        rootLayout.ColumnCount = 2;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
        rootLayout.Controls.Add(brandShell, 0, 0);
        rootLayout.Controls.Add(loginHost, 1, 0);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Margin = Padding.Empty;
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(32);
        rootLayout.RowCount = 1;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.Size = new Size(1120, 700);
        rootLayout.TabIndex = 0;
        // 
        // brandShell
        // 
        brandShell.ColumnCount = 1;
        brandShell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        brandShell.Controls.Add(brandPanel, 0, 0);
        brandShell.Dock = DockStyle.Fill;
        brandShell.Location = new Point(32, 32);
        brandShell.Margin = new Padding(0, 0, 22, 0);
        brandShell.Name = "brandShell";
        brandShell.RowCount = 1;
        brandShell.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        brandShell.Size = new Size(484, 636);
        brandShell.TabIndex = 0;
        // 
        // brandPanel
        // 
        brandPanel.BackColor = Color.FromArgb(229, 231, 235);
        brandPanel.BorderStyle = BorderStyle.FixedSingle;
        brandPanel.Controls.Add(brandLayout);
        brandPanel.Dock = DockStyle.Fill;
        brandPanel.Location = new Point(0, 0);
        brandPanel.Margin = Padding.Empty;
        brandPanel.Name = "brandPanel";
        brandPanel.Size = new Size(484, 636);
        brandPanel.TabIndex = 0;
        // 
        // brandLayout
        // 
        brandLayout.ColumnCount = 1;
        brandLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        brandLayout.Controls.Add(lblBrand, 0, 1);
        brandLayout.Controls.Add(lblSystem, 0, 2);
        brandLayout.Controls.Add(lblSlogan, 0, 4);
        brandLayout.Controls.Add(featureList, 0, 6);
        brandLayout.Controls.Add(lblTech, 0, 8);
        brandLayout.Dock = DockStyle.Fill;
        brandLayout.Location = new Point(0, 0);
        brandLayout.Margin = Padding.Empty;
        brandLayout.Name = "brandLayout";
        brandLayout.Padding = new Padding(42, 40, 42, 34);
        brandLayout.RowCount = 9;
        brandLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 16F));
        brandLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        brandLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        brandLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 8F));
        brandLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F));
        brandLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
        brandLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 126F));
        brandLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 66F));
        brandLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        brandLayout.Size = new Size(482, 634);
        brandLayout.TabIndex = 0;
        // 
        // lblBrand
        // 
        lblBrand.Dock = DockStyle.Fill;
        lblBrand.Font = ClientUi.Font(30F, FontStyle.Bold);
        lblBrand.ForeColor = Color.FromArgb(31, 41, 55);
        lblBrand.Location = new Point(45, 78);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new Size(392, 72);
        lblBrand.TabIndex = 0;
        lblBrand.Text = "课答通";
        lblBrand.TextAlign = ContentAlignment.BottomLeft;
        // 
        // lblSystem
        // 
        lblSystem.Dock = DockStyle.Fill;
        lblSystem.Font = ClientUi.Font(13F, FontStyle.Bold);
        lblSystem.ForeColor = Color.FromArgb(75, 85, 99);
        lblSystem.Location = new Point(45, 150);
        lblSystem.Name = "lblSystem";
        lblSystem.Size = new Size(392, 38);
        lblSystem.TabIndex = 1;
        lblSystem.Text = "课堂抢答与答题互动系统";
        lblSystem.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblSlogan
        // 
        lblSlogan.Dock = DockStyle.Fill;
        lblSlogan.Font = ClientUi.Font(16F, FontStyle.Bold);
        lblSlogan.ForeColor = Color.FromArgb(31, 41, 55);
        lblSlogan.Location = new Point(45, 207);
        lblSlogan.Name = "lblSlogan";
        lblSlogan.Size = new Size(392, 118);
        lblSlogan.TabIndex = 2;
        lblSlogan.Text = "让每一次提问都有回应，\r\n让每一次作答都实时可见。";
        lblSlogan.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // featureList
        // 
        featureList.Controls.Add(lblFeatureQa);
        featureList.Controls.Add(lblFeatureChoice);
        featureList.Controls.Add(lblFeatureData);
        featureList.Dock = DockStyle.Fill;
        featureList.FlowDirection = FlowDirection.TopDown;
        featureList.Location = new Point(42, 346);
        featureList.Margin = Padding.Empty;
        featureList.Name = "featureList";
        featureList.Size = new Size(398, 126);
        featureList.TabIndex = 3;
        featureList.WrapContents = false;
        // 
        // lblFeatureQa
        // 
        ConfigureFeatureLabel(lblFeatureQa, "●  问答题实时抢答");
        // 
        // lblFeatureChoice
        // 
        ConfigureFeatureLabel(lblFeatureChoice, "●  选择题全员作答");
        // 
        // lblFeatureData
        // 
        ConfigureFeatureLabel(lblFeatureData, "●  课堂数据即时同步");
        lblFeatureData.Margin = Padding.Empty;
        // 
        // lblTech
        // 
        lblTech.Dock = DockStyle.Fill;
        lblTech.Font = ClientUi.Font(10F);
        lblTech.ForeColor = Color.FromArgb(107, 114, 128);
        lblTech.Location = new Point(45, 566);
        lblTech.Name = "lblTech";
        lblTech.Size = new Size(392, 34);
        lblTech.TabIndex = 4;
        lblTech.Text = "基于 TCP 通信 · WinForms 客户端";
        lblTech.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // loginHost
        // 
        loginHost.ColumnCount = 3;
        loginHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        loginHost.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 486F));
        loginHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        loginHost.Controls.Add(loginCard, 1, 1);
        loginHost.Dock = DockStyle.Fill;
        loginHost.Location = new Point(538, 32);
        loginHost.Margin = Padding.Empty;
        loginHost.Name = "loginHost";
        loginHost.RowCount = 3;
        loginHost.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        loginHost.RowStyles.Add(new RowStyle(SizeType.Absolute, 590F));
        loginHost.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        loginHost.Size = new Size(550, 636);
        loginHost.TabIndex = 1;
        // 
        // loginCard
        // 
        loginCard.BackColor = Color.White;
        loginCard.BorderStyle = BorderStyle.FixedSingle;
        loginCard.Controls.Add(loginLayout);
        loginCard.Dock = DockStyle.Fill;
        loginCard.Location = new Point(32, 34);
        loginCard.Margin = Padding.Empty;
        loginCard.Name = "loginCard";
        loginCard.Size = new Size(486, 590);
        loginCard.TabIndex = 0;
        // 
        // loginLayout
        // 
        loginLayout.ColumnCount = 2;
        loginLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
        loginLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        loginLayout.Controls.Add(lblLoginTitle, 0, 0);
        loginLayout.Controls.Add(lblLoginHint, 0, 1);
        loginLayout.Controls.Add(lblIp, 0, 3);
        loginLayout.Controls.Add(txtServerIp, 1, 3);
        loginLayout.Controls.Add(lblPort, 0, 4);
        loginLayout.Controls.Add(txtPort, 1, 4);
        loginLayout.Controls.Add(lblRole, 0, 5);
        loginLayout.Controls.Add(cboRole, 1, 5);
        loginLayout.Controls.Add(lblUserNo, 0, 6);
        loginLayout.Controls.Add(txtUserNo, 1, 6);
        loginLayout.Controls.Add(lblName, 0, 7);
        loginLayout.Controls.Add(txtUserName, 1, 7);
        loginLayout.Controls.Add(lblPassword, 0, 8);
        loginLayout.Controls.Add(txtPassword, 1, 8);
        loginLayout.Controls.Add(btnLogin, 0, 10);
        loginLayout.Controls.Add(lblStatus, 0, 11);
        loginLayout.Dock = DockStyle.Fill;
        loginLayout.Location = new Point(0, 0);
        loginLayout.Margin = Padding.Empty;
        loginLayout.Name = "loginLayout";
        loginLayout.Padding = new Padding(30, 28, 30, 24);
        loginLayout.RowCount = 12;
        loginLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
        loginLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        loginLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
        loginLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        loginLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        loginLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        loginLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        loginLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        loginLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        loginLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        loginLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        loginLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        loginLayout.Size = new Size(484, 588);
        loginLayout.TabIndex = 0;
        // 
        // labels
        // 
        loginLayout.SetColumnSpan(lblLoginTitle, 2);
        loginLayout.SetColumnSpan(lblLoginHint, 2);
        ConfigureLoginHeader(lblLoginTitle, "进入课堂", 20F, FontStyle.Bold, ClientUi.Text, ContentAlignment.BottomLeft);
        ConfigureLoginHeader(lblLoginHint, "请选择身份并连接服务器", 10.5F, FontStyle.Regular, ClientUi.Muted, ContentAlignment.TopLeft);
        ConfigureLoginLabel(lblIp, "服务器 IP");
        ConfigureLoginLabel(lblPort, "端口");
        ConfigureLoginLabel(lblRole, "登录身份");
        ConfigureLoginLabel(lblUserNo, "账号 / 学号");
        ConfigureLoginLabel(lblName, "姓名");
        ConfigureLoginLabel(lblPassword, "密码");
        // 
        // inputs
        // 
        ConfigureInput(txtServerIp, "txtServerIp", "127.0.0.1");
        ConfigureInput(txtPort, "txtPort", "5000");
        ConfigureInput(txtUserNo, "txtUserNo", "teacher001");
        ConfigureInput(txtUserName, "txtUserName", "牛蕾媛");
        ConfigureInput(txtPassword, "txtPassword", "123456");
        txtPassword.PasswordChar = '*';
        // 
        // cboRole
        // 
        cboRole.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cboRole.Font = ClientUi.Font(10.5F);
        cboRole.FormattingEnabled = true;
        cboRole.Items.AddRange(new object[] { "教师端", "学生端" });
        cboRole.Location = new Point(151, 237);
        cboRole.Margin = new Padding(3, 8, 0, 8);
        cboRole.Name = "cboRole";
        cboRole.Size = new Size(303, 28);
        cboRole.TabIndex = 7;
        cboRole.SelectedIndex = 0;
        cboRole.SelectedIndexChanged += CboRole_SelectedIndexChanged;
        // 
        // btnLogin
        // 
        loginLayout.SetColumnSpan(btnLogin, 2);
        btnLogin.BackColor = ClientUi.TeacherAccent;
        btnLogin.Dock = DockStyle.Fill;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = ClientUi.Font(12F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(30, 456);
        btnLogin.Margin = Padding.Empty;
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(424, 50);
        btnLogin.TabIndex = 14;
        btnLogin.Text = "连接并登录";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += BtnLogin_Click;
        // 
        // lblStatus
        // 
        loginLayout.SetColumnSpan(lblStatus, 2);
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.Font = ClientUi.Font(10F);
        lblStatus.ForeColor = ClientUi.Muted;
        lblStatus.Location = new Point(33, 506);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(418, 36);
        lblStatus.TabIndex = 15;
        lblStatus.Text = "未连接";
        lblStatus.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // LoginForm
        // 
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = ClientUi.Canvas;
        ClientSize = new Size(1120, 700);
        Controls.Add(rootLayout);
        Font = ClientUi.Font(10F);
        MinimumSize = new Size(1000, 650);
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "课堂抢答与答题互动系统";
        rootLayout.ResumeLayout(false);
        brandShell.ResumeLayout(false);
        brandPanel.ResumeLayout(false);
        brandLayout.ResumeLayout(false);
        featureList.ResumeLayout(false);
        loginHost.ResumeLayout(false);
        loginCard.ResumeLayout(false);
        loginLayout.ResumeLayout(false);
        loginLayout.PerformLayout();
        ResumeLayout(false);
    }

    private static void ConfigureFeatureLabel(Label label, string text)
    {
        label.Font = ClientUi.Font(10.5F, FontStyle.Bold);
        label.ForeColor = Color.FromArgb(55, 65, 81);
        label.Location = new Point(0, 0);
        label.Margin = new Padding(0, 0, 0, 10);
        label.Size = new Size(360, 32);
        label.Text = text;
        label.TextAlign = ContentAlignment.MiddleLeft;
    }

    private static void ConfigureLoginHeader(
        Label label,
        string text,
        float size,
        FontStyle style,
        Color color,
        ContentAlignment align)
    {
        label.AutoEllipsis = false;
        label.Dock = DockStyle.Fill;
        label.Font = ClientUi.Font(size, style);
        label.ForeColor = color;
        label.Margin = Padding.Empty;
        label.Text = text;
        label.TextAlign = align;
    }

    private static void ConfigureLoginLabel(Label label, string text)
    {
        label.Dock = DockStyle.Fill;
        label.Font = ClientUi.Font(10F, FontStyle.Bold);
        label.ForeColor = ClientUi.Muted;
        label.Margin = new Padding(0, 0, 10, 0);
        label.Text = text;
        label.TextAlign = ContentAlignment.MiddleLeft;
    }

    private static void ConfigureInput(TextBox textBox, string name, string text)
    {
        textBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        textBox.BackColor = Color.FromArgb(248, 251, 253);
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.Font = ClientUi.Font(10.5F);
        textBox.Location = new Point(151, 0);
        textBox.Margin = new Padding(3, 7, 0, 7);
        textBox.MinimumSize = new Size(0, 30);
        textBox.Name = name;
        textBox.Size = new Size(303, 31);
        textBox.Text = text;
    }
}

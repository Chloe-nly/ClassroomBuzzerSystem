namespace ClassroomBuzzerClient;

public partial class LoginForm : Form
{
    private Form? roleForm;
    private ClientService? activeService;
    private bool isClosing;

    public LoginForm()
    {
        InitializeComponent();
    }

    private void CboRole_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ApplyRoleDefaults();
    }

    private void ApplyRoleDefaults()
    {
        bool teacher = cboRole.SelectedIndex == 0;
        btnLogin.BackColor = teacher ? ClientUi.TeacherAccent : ClientUi.StudentAccent;

        if (teacher)
        {
            txtUserNo.Text = "teacher001";
            txtUserName.Text = "牛蕾媛";
            txtPassword.Text = "123456";
            return;
        }

        txtUserNo.Text = "student001";
        txtUserName.Text = "学生一";
        txtPassword.Text = "123456";
    }

    private async void BtnLogin_Click(object? sender, EventArgs e)
    {
        string serverIp = txtServerIp.Text.Trim();
        string userNo = txtUserNo.Text.Trim();
        string userName = txtUserName.Text.Trim();
        string password = txtPassword.Text.Trim();
        string role = cboRole.SelectedIndex == 0 ? "Teacher" : "Student";

        if (!int.TryParse(txtPort.Text.Trim(), out int port))
        {
            MessageBox.Show("端口必须是数字。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (new[] { serverIp, userNo, userName, password }.Any(string.IsNullOrWhiteSpace))
        {
            MessageBox.Show("课堂服务地址、账号、姓名、密码都不能为空。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (new[] { userNo, userName, password }.Any(ProtocolText.ContainsSeparator))
        {
            MessageBox.Show("账号、姓名、密码不能包含 | 或换行符。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        ClientService service = new();
        try
        {
            SetLoginEnabled(false);
            lblStatus.Text = "正在连接课堂服务...";
            await service.ConnectAsync(serverIp, port);
            lblStatus.Text = "正在验证账号...";
            LoginResult result = await service.LoginAsync(role, userNo, userName, password);

            if (!result.Success)
            {
                service.Dispose();
                lblStatus.Text = $"登录失败：{result.ErrorMessage}";
                SetLoginEnabled(true);
                return;
            }

            activeService = service;
            OpenRoleForm(result.Role, service);
        }
        catch
        {
            service.Dispose();
            lblStatus.Text = "进入课堂失败，请检查服务端是否已启动。";
            SetLoginEnabled(true);
        }
    }

    private void OpenRoleForm(string role, ClientService service)
    {
        Hide();
        lblStatus.Text = "已进入课堂";

        roleForm = role == "Teacher" ? new TeacherForm(service) : new StudentForm(service);
        roleForm.FormClosed += (_, _) =>
        {
            activeService?.Dispose();
            activeService = null;
            roleForm = null;

            if (!isClosing && !IsDisposed)
            {
                SetLoginEnabled(true);
                lblStatus.Text = "未连接";
                Show();
            }
        };

        service.StartReceiving();
        roleForm.Show();
    }

    private void SetLoginEnabled(bool enabled)
    {
        txtServerIp.Enabled = enabled;
        txtPort.Enabled = enabled;
        cboRole.Enabled = enabled;
        txtUserNo.Enabled = enabled;
        txtUserName.Enabled = enabled;
        txtPassword.Enabled = enabled;
        btnLogin.Enabled = enabled;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        isClosing = true;
        roleForm?.Close();
        activeService?.Dispose();
        base.OnFormClosing(e);
    }

}

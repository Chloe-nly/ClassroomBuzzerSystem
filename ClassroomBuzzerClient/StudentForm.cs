namespace ClassroomBuzzerClient;

public partial class StudentForm : Form
{
    private readonly ClientService service;
    private int currentRoundId;
    private string currentQuestionType = "QA";
    private int secondsRemaining;
    private bool isClosing;

    public StudentForm()
        : this(new ClientService(), subscribeToService: false)
    {
    }

    internal StudentForm(ClientService service)
        : this(service, subscribeToService: true)
    {
    }

    private StudentForm(ClientService service, bool subscribeToService)
    {
        this.service = service;
        InitializeComponent();
        lblStudentName.Text = $"学生：{service.UserName}";
        lblStudentNo.Text = $"学号：{service.UserNo}";
        lblStudentScore.Text = $"当前积分：{service.InitialScore} 分";
        lblTotalScore.Text = $"累计积分：{service.InitialScore} 分";
        lblConnectionState.Text = "已连接服务器";
        SetQuestionMode(isChoice: false);
        SetBuzzEnabled(false);
        SetChoiceEnabled(false);
        SetCountdown(0);
        if (subscribeToService)
        {
            SubscribeService();
        }
    }

    private void BtnDisconnect_Click(object? sender, EventArgs e)
    {
        isClosing = true;
        service.Disconnect();
        Close();
    }

    private void CountdownTimer_Tick(object? sender, EventArgs e)
    {
        if (secondsRemaining <= 0)
        {
            countdownTimer.Stop();
            lblCountdown.Text = "--";
            return;
        }

        secondsRemaining--;
        lblCountdown.Text = secondsRemaining.ToString();
    }

    private async void BtnBuzz_Click(object? sender, EventArgs e)
    {
        if (currentRoundId <= 0 || currentQuestionType != "QA")
        {
            MessageBox.Show("当前没有可抢答的问答题。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            SetBuzzEnabled(false);
            lblMyStatus.Text = "已发送抢答请求，请等待结果。";
            await service.SendAsync($"BUZZ|{currentRoundId}");
        }
        catch
        {
            MessageBox.Show("抢答失败，请检查课堂连接。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private async void BtnSubmitAnswer_Click(object? sender, EventArgs e)
    {
        if (currentRoundId <= 0 || currentQuestionType != "CHOICE")
        {
            MessageBox.Show("当前没有可提交的选择题。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string? answer = GetSelectedAnswer();
        if (answer == null)
        {
            MessageBox.Show("请选择 A、B、C、D 中的一个选项。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            SetChoiceEnabled(false);
            lblMyStatus.Text = "答案已提交，等待系统判定。";
            await service.SendAsync($"SUBMIT_ANSWER|{currentRoundId}|{answer}");
        }
        catch
        {
            MessageBox.Show("提交失败，请检查课堂连接。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void SubscribeService()
    {
        service.MessageReceived += Service_MessageReceived;
        service.ConnectionClosed += Service_ConnectionClosed;
    }

    private void Service_MessageReceived(object? sender, ServerMessageEventArgs e)
    {
        SafeInvoke(() => HandleServerMessage(e.Message));
    }

    private void Service_ConnectionClosed(object? sender, EventArgs e)
    {
        if (isClosing)
        {
            return;
        }

        SafeInvoke(() =>
        {
            lblConnectionState.Text = "课堂连接已断开";
            lblMyStatus.Text = "课堂连接已断开";
            AddMessage("课堂连接已断开。");
            SetBuzzEnabled(false);
            SetChoiceEnabled(false);
            countdownTimer.Stop();
        });
    }

    private void HandleServerMessage(string message)
    {
        string[] parts = ProtocolText.SplitMessage(message);
        if (parts.Length == 0 || string.IsNullOrWhiteSpace(parts[0]))
        {
            return;
        }

        switch (parts[0])
        {
            case "QUESTION":
                HandleQuestion(parts);
                break;
            case "BUZZ_OK":
                HandleBuzzOk(parts);
                break;
            case "BUZZ_FAIL":
                HandleBuzzFail(parts);
                break;
            case "BUZZ_RESULT":
                HandleBuzzResult(parts);
                break;
            case "ANSWER_RESULT":
                HandleAnswerResult(parts);
                break;
            case "CHOICE_RESULT":
                HandleChoiceResult(parts);
                break;
            case "ANSWER_FINISHED":
                HandleAnswerFinished(parts);
                break;
            case "SCORE_RANK":
                HandleRank(parts);
                break;
            case "ERROR":
                HandleError(parts);
                break;
        }
    }

    private void HandleQuestion(string[] parts)
    {
        if (parts.Length < 6 || !int.TryParse(parts[1], out int roundId))
        {
            return;
        }

        currentRoundId = roundId;
        currentQuestionType = parts[3];
        lblRound.Text = $"Round #{roundId}";
        ClearChoiceSelection();
        SetCountdown(90);

        if (currentQuestionType == "QA")
        {
            string content = parts[4];
            string score = parts[5];
            lblQuestionType.Text = "问答题";
            lblScore.Text = $"{score} 分";
            txtQuestion.Text = content;
            lblMyStatus.Text = "问答题已开始，请点击立即抢答。";
            lblResult.Text = "本轮结果：未开始";
            lblRoundScore.Text = "本轮得分：--";
            SetQuestionMode(isChoice: false);
            SetBuzzEnabled(true);
            SetChoiceEnabled(false);
            AddMessage($"收到第{roundId}轮问答题，请准备抢答。");
            return;
        }

        if (currentQuestionType == "CHOICE" && parts.Length >= 10)
        {
            string content = parts[4];
            string score = parts[9];
            lblQuestionType.Text = "选择题";
            lblScore.Text = $"{score} 分";
            txtQuestion.Text = content;
            rdoOptionA.Text = $"A. {parts[5]}";
            rdoOptionB.Text = $"B. {parts[6]}";
            rdoOptionC.Text = $"C. {parts[7]}";
            rdoOptionD.Text = $"D. {parts[8]}";
            lblMyStatus.Text = "请选择 A/B/C/D 中的一个选项并提交。";
            lblResult.Text = "本轮结果：等待提交";
            lblRoundScore.Text = "本轮得分：--";
            SetQuestionMode(isChoice: true);
            SetBuzzEnabled(false);
            SetChoiceEnabled(true);
            AddMessage($"收到第{roundId}轮选择题，请选择 A/B/C/D 后提交。");
        }
    }

    private void HandleBuzzOk(string[] parts)
    {
        lblMyStatus.Text = parts.Length >= 3 ? parts[2] : "抢答成功，请起立回答。";
        lblResult.Text = "本轮结果：抢答成功";
        SetBuzzEnabled(false);
        AddMessage("抢答成功，请起立回答。");
    }

    private void HandleBuzzFail(string[] parts)
    {
        lblMyStatus.Text = parts.Length >= 3 ? parts[2] : "抢答失败。";
        lblResult.Text = "本轮结果：抢答失败";
        SetBuzzEnabled(false);
        AddMessage(lblMyStatus.Text);
    }

    private void HandleBuzzResult(string[] parts)
    {
        if (parts.Length < 3)
        {
            return;
        }

        lblMyStatus.Text = $"本轮抢答者：{parts[2]}";
        SetBuzzEnabled(false);
        AddMessage($"第{parts[1]}轮抢答者：{parts[2]}。");
    }

    private void HandleAnswerResult(string[] parts)
    {
        if (parts.Length < 5)
        {
            return;
        }

        string result = parts[3] == "Correct" ? "正确" : "错误";
        string text = $"第{parts[1]}轮：{parts[2]} 回答{result}，积分变化 {parts[4]}";
        lblMyStatus.Text = text;
        lblResult.Text = $"本轮结果：{result}";
        lblRoundScore.Text = $"本轮得分：{parts[4]} 分";
        SetBuzzEnabled(false);
        AddMessage(text);
    }

    private void HandleChoiceResult(string[] parts)
    {
        if (parts.Length < 5)
        {
            return;
        }

        string result = parts[2] switch
        {
            "Correct" => "回答正确",
            "Wrong" => "回答错误",
            "Repeated" => "重复提交",
            _ => parts[2]
        };
        string text = $"第{parts[1]}轮：{result}，积分变化 {parts[3]}。{parts[4]}";
        lblMyStatus.Text = text;
        lblResult.Text = $"本轮结果：{result}";
        lblRoundScore.Text = $"本轮得分：{parts[3]} 分";
        SetChoiceEnabled(false);
        countdownTimer.Stop();
        lblCountdown.Text = "--";
        AddMessage(text);
    }

    private void HandleAnswerFinished(string[] parts)
    {
        if (parts.Length < 3)
        {
            return;
        }

        lblMyStatus.Text = parts[2];
        lblResult.Text = "本轮结果：作答结束";
        SetChoiceEnabled(false);
        countdownTimer.Stop();
        lblCountdown.Text = "--";
        AddMessage(parts[2]);
    }

    private void HandleRank(string[] parts)
    {
        string rankData = parts.Length >= 2 ? parts[1] : string.Empty;
        lstRank.Items.Clear();
        lblMyRank.Text = "我的排名：--";
        if (string.IsNullOrWhiteSpace(rankData))
        {
            lstRank.Items.Add("暂无排行");
            return;
        }

        foreach (string item in rankData.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            lstRank.Items.Add(ProtocolText.FormatRankItem(item));
            UpdateMyScoreAndRank(item);
        }
    }

    private void HandleError(string[] parts)
    {
        string text = parts.Length >= 2 ? parts[1] : "课堂操作未完成";
        lblMyStatus.Text = $"提示：{text}";
        AddMessage($"提示：{text}");
    }

    private void UpdateMyScoreAndRank(string rankItem)
    {
        string[] parts = rankItem.Split(':');
        if (parts.Length >= 4 && parts[1] == service.UserNo)
        {
            lblStudentScore.Text = $"当前积分：{parts[3]} 分";
            lblTotalScore.Text = $"累计积分：{parts[3]} 分";
            lblMyRank.Text = $"我的排名：第 {parts[0]} 名";
        }
    }

    private void SetQuestionMode(bool isChoice)
    {
        pnlBuzz.Visible = !isChoice;
        pnlChoice.Visible = isChoice;
        lblModeHint.Text = isChoice
            ? "请选择 A/B/C/D 中的一个选项并提交，系统将自动判定。"
            : "请点击“立即抢答”，抢答成功后起立或口头回答。";
    }

    private void SetBuzzEnabled(bool enabled)
    {
        SetPrimaryButton(btnBuzz, enabled, ClientUi.StudentAccent);
    }

    private void SetChoiceEnabled(bool enabled)
    {
        rdoOptionA.Enabled = enabled;
        rdoOptionB.Enabled = enabled;
        rdoOptionC.Enabled = enabled;
        rdoOptionD.Enabled = enabled;
        SetPrimaryButton(btnSubmitAnswer, enabled, ClientUi.StudentAccent);
    }

    private static void SetPrimaryButton(Button button, bool enabled, Color accent)
    {
        button.Enabled = enabled;
        button.BackColor = enabled ? accent : ClientUi.DisabledBack;
        button.ForeColor = enabled ? Color.White : ClientUi.DisabledText;
    }

    private void SetCountdown(int seconds)
    {
        secondsRemaining = seconds;
        lblCountdown.Text = seconds <= 0 ? "--" : seconds.ToString();
        if (seconds > 0)
        {
            countdownTimer.Start();
        }
        else
        {
            countdownTimer.Stop();
        }
    }

    private void ClearChoiceSelection()
    {
        rdoOptionA.Checked = false;
        rdoOptionB.Checked = false;
        rdoOptionC.Checked = false;
        rdoOptionD.Checked = false;
    }

    private string? GetSelectedAnswer()
    {
        if (rdoOptionA.Checked)
        {
            return "A";
        }

        if (rdoOptionB.Checked)
        {
            return "B";
        }

        if (rdoOptionC.Checked)
        {
            return "C";
        }

        return rdoOptionD.Checked ? "D" : null;
    }

    private void AddMessage(string text)
    {
        txtMessages.AppendText($"{DateTime.Now:HH:mm:ss} {text}{Environment.NewLine}");
    }

    private void SafeInvoke(Action action)
    {
        if (IsDisposed)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(action);
            return;
        }

        action();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        isClosing = true;
        countdownTimer.Stop();
        service.MessageReceived -= Service_MessageReceived;
        service.ConnectionClosed -= Service_ConnectionClosed;
        service.Disconnect();
        base.OnFormClosing(e);
    }

}

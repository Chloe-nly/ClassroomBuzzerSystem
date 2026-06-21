namespace ClassroomBuzzerClient;

public partial class TeacherForm : Form
{
    private readonly ClientService service;
    private int currentRoundId;
    private string currentQuestionType = "QA";
    private bool choiceRoundOpen;
    private bool isClosing;
    private int onlineCount;
    private int studentCount;
    private int submittedCount;
    private int correctCount;
    private readonly Dictionary<string, int> optionCounts = new()
    {
        ["A"] = 0,
        ["B"] = 0,
        ["C"] = 0,
        ["D"] = 0
    };

    public TeacherForm()
        : this(new ClientService(), subscribeToService: false)
    {
    }

    internal TeacherForm(ClientService service)
        : this(service, subscribeToService: true)
    {
    }

    private TeacherForm(ClientService service, bool subscribeToService)
    {
        this.service = service;
        InitializeComponent();
        lblTeacherName.Text = $"教师：{service.UserName}";
        lblTeacherAccount.Text = $"账号：{service.UserNo}";
        lblConnectionState.Text = "已连接服务器";
        ApplyQuestionTypeUi();
        ResetClassroomScreen();
        SetJudgeButtons(false);
        SetFinishAnswer(false);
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

    private void CboQuestionType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ApplyQuestionTypeUi();
    }

    private async void BtnPublish_Click(object? sender, EventArgs e)
    {
        string type = cboQuestionType.SelectedIndex == 1 ? "CHOICE" : "QA";
        string content = txtQuestion.Text.Trim();

        if (string.IsNullOrWhiteSpace(content) ||
            !int.TryParse(txtScore.Text.Trim(), out int score) ||
            score <= 0)
        {
            MessageBox.Show("请输入题目内容和正整数分值。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (ProtocolText.ContainsSeparator(content))
        {
            MessageBox.Show("题目不能包含 | 或换行符。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            if (type == "QA")
            {
                await service.SendAsync($"PUBLISH_QUESTION|QA|{content}|{score}");
                return;
            }

            string optionA = txtOptionA.Text.Trim();
            string optionB = txtOptionB.Text.Trim();
            string optionC = txtOptionC.Text.Trim();
            string optionD = txtOptionD.Text.Trim();
            string correctAnswer = cboCorrectAnswer.SelectedItem?.ToString() ?? "A";

            if (new[] { optionA, optionB, optionC, optionD }.Any(string.IsNullOrWhiteSpace))
            {
                MessageBox.Show("选择题必须填写 A、B、C、D 四个选项。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (new[] { optionA, optionB, optionC, optionD }.Any(ProtocolText.ContainsSeparator))
            {
                MessageBox.Show("选项不能包含 | 或换行符。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await service.SendAsync($"PUBLISH_QUESTION|CHOICE|{content}|{optionA}|{optionB}|{optionC}|{optionD}|{correctAnswer}|{score}");
        }
        catch
        {
            MessageBox.Show("发布失败，请检查课堂连接。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private async void BtnJudgeCorrect_Click(object? sender, EventArgs e)
    {
        await SendJudgeAsync("Correct");
    }

    private async void BtnJudgeWrong_Click(object? sender, EventArgs e)
    {
        await SendJudgeAsync("Wrong");
    }

    private async Task SendJudgeAsync(string result)
    {
        if (currentRoundId <= 0 || currentQuestionType != "QA")
        {
            MessageBox.Show("当前没有可判定的问答题轮次。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            await service.SendAsync($"JUDGE|{currentRoundId}|{result}");
        }
        catch
        {
            MessageBox.Show("判题失败，请检查课堂连接。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private async void BtnFinishAnswer_Click(object? sender, EventArgs e)
    {
        if (currentRoundId <= 0 || currentQuestionType != "CHOICE")
        {
            MessageBox.Show("当前没有正在作答的选择题。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            await service.SendAsync($"FINISH_ANSWER|{currentRoundId}");
        }
        catch
        {
            MessageBox.Show("结束作答失败，请检查课堂连接。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private async void BtnClearRecords_Click(object? sender, EventArgs e)
    {
        try
        {
            await service.SendAsync("CLEAR_RECORDS");
            lstRecords.Items.Clear();
            AddDynamics("已清空答题记录。");
        }
        catch
        {
            MessageBox.Show("清空记录失败，请检查课堂连接。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void BtnClearQuestion_Click(object? sender, EventArgs e)
    {
        txtQuestion.Clear();
        txtScore.Text = "10";
        txtOptionA.Clear();
        txtOptionB.Clear();
        txtOptionC.Clear();
        txtOptionD.Clear();
        if (cboCorrectAnswer.Items.Count > 0)
        {
            cboCorrectAnswer.SelectedIndex = 0;
        }

        AddDynamics("已清空题目编辑区。");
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
            lblClassState.Text = "连接断开";
            AddDynamics("课堂连接已断开。");
            SetJudgeButtons(false);
            SetFinishAnswer(false);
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
            case "ONLINE":
                HandleOnline(parts);
                break;
            case "QUESTION_PUBLISHED":
                HandleQuestionPublished(parts);
                break;
            case "BUZZ_RESULT":
                HandleBuzzResult(parts);
                break;
            case "ANSWER_RESULT":
                HandleAnswerResult(parts);
                break;
            case "ANSWER_DETAIL":
                HandleAnswerDetail(parts);
                break;
            case "ANSWER_STAT":
                HandleAnswerStat(parts);
                break;
            case "SCORE_RANK":
                UpdateList(lstRank, parts.Length >= 2 ? parts[1] : string.Empty, ProtocolText.FormatRankItem);
                break;
            case "BUZZ_RECORDS":
                UpdateList(lstRecords, parts.Length >= 2 ? parts[1] : string.Empty, ProtocolText.FormatBuzzRecordItem);
                break;
            case "ERROR":
                HandleError(parts);
                break;
        }
    }

    private void HandleOnline(string[] parts)
    {
        string data = parts.Length >= 2 ? parts[1] : string.Empty;
        UpdateList(lstOnline, data, ProtocolText.FormatOnlineItem);
        onlineCount = string.IsNullOrWhiteSpace(data)
            ? 0
            : data.Split(';', StringSplitOptions.RemoveEmptyEntries).Length;
        studentCount = string.IsNullOrWhiteSpace(data)
            ? 0
            : data.Split(';', StringSplitOptions.RemoveEmptyEntries)
                .Count(item => item.Split(':', 3).Length >= 3 && item.StartsWith("Student:", StringComparison.Ordinal));
        lblOnlineCount.Text = $"{onlineCount} 人";
        UpdateSubmitProgress();
    }

    private void HandleQuestionPublished(string[] parts)
    {
        if (parts.Length < 6 || !int.TryParse(parts[1], out int roundId))
        {
            return;
        }

        currentRoundId = roundId;
        currentQuestionType = parts[3];
        submittedCount = 0;
        correctCount = 0;
        ResetOptionCounts();
        ApplyScreenModeUi(currentQuestionType == "CHOICE");

        lblRound.Text = $"Round #{roundId}";
        lblQuestionType.Text = currentQuestionType == "CHOICE" ? "选择题" : "问答题";
        lblSubmittedCount.Text = "0";
        txtCurrentQuestion.Text = parts[4];
        lblCurrentBuzzer.Text = currentQuestionType == "CHOICE" ? string.Empty : "等待抢答";
        lblOverviewBuzzer.Text = lblCurrentBuzzer.Text;
        lblAccuracy.Text = "--";
        UpdateOptionBars();
        UpdateSubmitProgress();
        SetJudgeButtons(false);

        if (currentQuestionType == "QA")
        {
            string score = parts[5];
            choiceRoundOpen = false;
            lblClassState.Text = "等待抢答";
            lblScoreInfo.Text = $"{score} 分";
            lblOverviewScore.Text = lblScoreInfo.Text;
            lblScreenMode.Text = "问答题抢答模式";
            lblScreenTip.Text = "等待学生点击抢答；抢答成功后由教师手动判定。";
            SetFinishAnswer(false);
            AddDynamics($"已发布第{roundId}轮问答题，等待学生抢答。");
            return;
        }

        if (currentQuestionType == "CHOICE" && parts.Length >= 11)
        {
            string score = parts[10];
            choiceRoundOpen = true;
            lblClassState.Text = "作答进行中";
            lblScoreInfo.Text = $"{score} 分";
            lblOverviewScore.Text = lblScoreInfo.Text;
            lblScreenMode.Text = "选择题全员作答模式";
            lblScreenTip.Text = "系统自动判定学生提交答案；教师可结束作答并公布统计。";
            SetFinishAnswer(true);
            AddDynamics($"已发布第{roundId}轮选择题，等待全员作答。");
        }
    }

    private void HandleBuzzResult(string[] parts)
    {
        if (parts.Length < 3)
        {
            return;
        }

        lblCurrentBuzzer.Text = parts[2];
        lblOverviewBuzzer.Text = parts[2];
        lblClassState.Text = "等待教师判定";
        if (currentQuestionType == "QA")
        {
            SetJudgeButtons(true);
        }

        AddDynamics($"第{parts[1]}轮抢答者：{parts[2]}。");
    }

    private void HandleAnswerResult(string[] parts)
    {
        if (parts.Length < 5)
        {
            return;
        }

        string result = parts[3] == "Correct" ? "正确" : "错误";
        string text = $"第{parts[1]}轮：{parts[2]} 回答{result}，积分变化 {parts[4]}";
        lblCurrentBuzzer.Text = text;
        lblOverviewBuzzer.Text = parts[2];
        lblClassState.Text = "已判定";
        SetJudgeButtons(false);
        AddDynamics(text);
    }

    private void HandleAnswerDetail(string[] parts)
    {
        if (parts.Length < 7)
        {
            return;
        }

        string answer = parts[4];
        string result = parts[5] == "Correct" ? "正确" : "错误";
        if (optionCounts.ContainsKey(answer))
        {
            optionCounts[answer]++;
        }

        submittedCount++;
        if (parts[5] == "Correct")
        {
            correctCount++;
        }

        string item = $"第{parts[1]}轮  {parts[3]}({parts[2]})  选{answer}  {result}  {parts[6]}分";
        lstRecords.Items.Insert(0, item);
        lblSubmittedCount.Text = $"{submittedCount}";
        UpdateSubmitProgress();
        UpdateOptionBars();
        AddDynamics($"收到选择题作答：{parts[3]} 选择 {answer}，{result}。");
    }

    private void HandleAnswerStat(string[] parts)
    {
        if (parts.Length < 5)
        {
            return;
        }

        choiceRoundOpen = false;
        SetFinishAnswer(false);
        lblClassState.Text = "统计已公布";
        lblSubmittedCount.Text = parts[2];
        lblAccuracy.Text = parts[4];
        AddDynamics($"第{parts[1]}轮统计：提交 {parts[2]} 人，正确 {parts[3]} 人，正确率 {parts[4]}。");
    }

    private void HandleError(string[] parts)
    {
        string text = parts.Length >= 2 ? parts[1] : "课堂操作未完成";
        lblConnectionState.Text = $"提示：{text}";
        AddDynamics($"提示：{text}");
    }

    private void ApplyQuestionTypeUi()
    {
        bool isChoice = cboQuestionType.SelectedIndex == 1;
        pnlChoiceOptions.Visible = isChoice;
        cboCorrectAnswer.Enabled = isChoice;
        txtOptionA.Enabled = isChoice;
        txtOptionB.Enabled = isChoice;
        txtOptionC.Enabled = isChoice;
        txtOptionD.Enabled = isChoice;
        if (publishLayout.RowStyles.Count > 5)
        {
            publishLayout.RowStyles[3].SizeType = SizeType.Absolute;
            publishLayout.RowStyles[3].Height = isChoice ? 84F : 216F;
            publishLayout.RowStyles[5].SizeType = SizeType.Absolute;
            publishLayout.RowStyles[5].Height = isChoice ? 260F : 0F;
        }

        actionLayout.Visible = !isChoice;
        btnJudgeCorrect.Visible = !isChoice;
        btnJudgeWrong.Visible = !isChoice;
        btnFinishAnswer.Visible = isChoice;
        ApplyScreenModeUi(isChoice);
        lblPublishHint.Text = isChoice
            ? string.Empty
            : "问答题：学生抢答成功后起立或口头回答，教师手动判定。";

        if (!choiceRoundOpen)
        {
            SetFinishAnswer(false);
        }
    }

    private void ApplyScreenModeUi(bool isChoice)
    {
        lblSubmitCaption.Visible = isChoice;
        submitLayout.Visible = isChoice;
        lblDistributionCaption.Visible = isChoice;
        optionLayout.Visible = isChoice;
        lblAccuracy.Visible = isChoice;
        buzzerLayout.Visible = !isChoice;

        if (statLayout.RowStyles.Count < 5)
        {
            return;
        }

        statLayout.RowStyles[0].SizeType = SizeType.Absolute;
        statLayout.RowStyles[0].Height = isChoice ? 32F : 0F;
        statLayout.RowStyles[1].SizeType = SizeType.Absolute;
        statLayout.RowStyles[1].Height = isChoice ? 46F : 0F;
        statLayout.RowStyles[2].SizeType = SizeType.Absolute;
        statLayout.RowStyles[2].Height = isChoice ? 32F : 0F;
        statLayout.RowStyles[3].SizeType = isChoice ? SizeType.Percent : SizeType.Absolute;
        statLayout.RowStyles[3].Height = isChoice ? 100F : 0F;
        statLayout.RowStyles[4].SizeType = isChoice ? SizeType.Absolute : SizeType.Percent;
        statLayout.RowStyles[4].Height = isChoice ? 0F : 100F;
    }

    private void ResetClassroomScreen()
    {
        onlineCount = 0;
        studentCount = 0;
        submittedCount = 0;
        correctCount = 0;
        lblRound.Text = "Round --";
        lblQuestionType.Text = "未开始";
        lblOnlineCount.Text = "0 人";
        lblSubmittedCount.Text = "0";
        lblClassState.Text = "等待题目";
        lblScreenMode.Text = "实时课堂互动大屏";
        lblScoreInfo.Text = "--";
        lblOverviewScore.Text = "--";
        lblCurrentBuzzer.Text = "无";
        lblOverviewBuzzer.Text = "无";
        lblAccuracy.Text = "--";
        txtCurrentQuestion.Text = "当前暂无题目。";
        lblScreenTip.Text = "发布问答题后显示抢答状态；发布选择题后显示提交进度、选项分布和正确率。";
        UpdateSubmitProgress();
        UpdateOptionBars();
    }

    private void ResetOptionCounts()
    {
        optionCounts["A"] = 0;
        optionCounts["B"] = 0;
        optionCounts["C"] = 0;
        optionCounts["D"] = 0;
    }

    private void UpdateSubmitProgress()
    {
        int denominator = studentCount;
        int percent = denominator == 0 ? 0 : Math.Clamp(submittedCount * 100 / denominator, 0, 100);
        progressSubmit.Value = percent;
        lblSubmitProgress.Text = denominator == 0 ? "0 / 0" : $"{submittedCount} / {denominator}";
    }

    private void UpdateOptionBars()
    {
        int max = Math.Max(1, optionCounts.Values.Max());
        SetOptionBar(progressA, lblOptionACount, optionCounts["A"], max);
        SetOptionBar(progressB, lblOptionBCount, optionCounts["B"], max);
        SetOptionBar(progressC, lblOptionCCount, optionCounts["C"], max);
        SetOptionBar(progressD, lblOptionDCount, optionCounts["D"], max);
    }

    private static void SetOptionBar(ProgressBar bar, Label label, int count, int max)
    {
        bar.Value = Math.Clamp(count * 100 / max, 0, 100);
        label.Text = $"{count} 人";
    }

    private void SetJudgeButtons(bool enabled)
    {
        SetPrimaryButton(btnJudgeCorrect, enabled, ClientUi.TeacherAccent);
        SetPrimaryButton(btnJudgeWrong, enabled, ClientUi.Danger);
    }

    private void SetFinishAnswer(bool enabled)
    {
        SetPrimaryButton(btnFinishAnswer, enabled, ClientUi.TeacherAccentDark);
    }

    private static void SetPrimaryButton(Button button, bool enabled, Color accent)
    {
        button.Enabled = enabled;
        button.BackColor = enabled ? accent : ClientUi.DisabledBack;
        button.ForeColor = enabled ? Color.White : ClientUi.DisabledText;
    }

    private static void UpdateList(ListBox listBox, string data, Func<string, string> formatter)
    {
        listBox.Items.Clear();
        if (string.IsNullOrWhiteSpace(data))
        {
            listBox.Items.Add(GetEmptyText(listBox.Name));
            return;
        }

        foreach (string item in data.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            listBox.Items.Add(formatter(item));
        }
    }

    private static string GetEmptyText(string listName)
    {
        return listName switch
        {
            "lstRank" => "暂无排行",
            "lstOnline" => "暂无在线用户",
            "lstRecords" => "暂无答题明细",
            _ => "暂无数据"
        };
    }

    private void AddDynamics(string text)
    {
        txtDynamics.AppendText($"{DateTime.Now:HH:mm:ss} {text}{Environment.NewLine}");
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
        service.MessageReceived -= Service_MessageReceived;
        service.ConnectionClosed -= Service_ConnectionClosed;
        service.Disconnect();
        base.OnFormClosing(e);
    }
}

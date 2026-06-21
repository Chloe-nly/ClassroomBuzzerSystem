#nullable enable

namespace ClassroomBuzzerClient;

public partial class TeacherForm
{
    private System.ComponentModel.IContainer? components;

    private TableLayoutPanel rootLayout = null!;
    private TableLayoutPanel headerLayout = null!;
    private TableLayoutPanel titleLayout = null!;
    private Label lblBrand = null!;
    private Label lblSubtitle = null!;
    private Panel userCard = null!;
    private TableLayoutPanel userLayout = null!;
    private Label lblAvatar = null!;
    private Label lblTeacherName = null!;
    private Label lblTeacherAccount = null!;
    private Label lblConnectionState = null!;
    private Button btnDisconnect = null!;

    private TableLayoutPanel overviewLayout = null!;
    private Label lblRound = null!;
    private Label lblQuestionType = null!;
    private Label lblClassState = null!;
    private Label lblOverviewBuzzer = null!;
    private Label lblOverviewScore = null!;
    private Label lblOnlineCount = null!;
    private Label lblSubmittedCount = null!;

    private TableLayoutPanel bodyLayout = null!;
    private Panel publishCard = null!;
    private TableLayoutPanel publishLayout = null!;
    private Label lblPublishTitle = null!;
    private TableLayoutPanel publishTopLayout = null!;
    private Label lblTypeCaption = null!;
    private ComboBox cboQuestionType = null!;
    private Label lblScoreCaption = null!;
    private TextBox txtScore = null!;
    private Label lblQuestionCaption = null!;
    private TextBox txtQuestion = null!;
    private Label lblPublishHint = null!;
    private Panel pnlChoiceOptions = null!;
    private TableLayoutPanel choiceLayout = null!;
    private TextBox txtOptionA = null!;
    private TextBox txtOptionB = null!;
    private TextBox txtOptionC = null!;
    private TextBox txtOptionD = null!;
    private Label correctCaption = null!;
    private ComboBox cboCorrectAnswer = null!;
    private FlowLayoutPanel publishButtonBar = null!;
    private Button btnPublish = null!;
    private Button btnClearQuestion = null!;

    private Panel screenCard = null!;
    private TableLayoutPanel screenLayout = null!;
    private TableLayoutPanel screenHeadLayout = null!;
    private Label lblScreenMode = null!;
    private Label lblScoreInfo = null!;
    private TextBox txtCurrentQuestion = null!;
    private Panel statPanel = null!;
    private TableLayoutPanel statLayout = null!;
    private Label lblSubmitCaption = null!;
    private TableLayoutPanel submitLayout = null!;
    private ProgressBar progressSubmit = null!;
    private Label lblSubmitProgress = null!;
    private Label lblDistributionCaption = null!;
    private TableLayoutPanel optionLayout = null!;
    private ProgressBar progressA = null!;
    private ProgressBar progressB = null!;
    private ProgressBar progressC = null!;
    private ProgressBar progressD = null!;
    private Label lblOptionACount = null!;
    private Label lblOptionBCount = null!;
    private Label lblOptionCCount = null!;
    private Label lblOptionDCount = null!;
    private TableLayoutPanel buzzerLayout = null!;
    private Label lblCurrentBuzzer = null!;
    private Label lblAccuracy = null!;
    private Label lblScreenTip = null!;
    private Panel actionPanel = null!;
    private TableLayoutPanel actionLayout = null!;
    private Button btnJudgeCorrect = null!;
    private Button btnJudgeWrong = null!;
    private Button btnFinishAnswer = null!;

    private TableLayoutPanel sideLayout = null!;
    private Panel rankCard = null!;
    private Panel onlineCard = null!;
    private Panel recordsCard = null!;
    private ListBox lstRank = null!;
    private ListBox lstOnline = null!;
    private ListBox lstRecords = null!;
    private Button btnClearRecords = null!;

    private Panel dynamicsCard = null!;
    private TableLayoutPanel dynamicsLayout = null!;
    private Label lblDynamicsTitle = null!;
    private TextBox txtDynamics = null!;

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
        headerLayout = new TableLayoutPanel();
        titleLayout = new TableLayoutPanel();
        lblBrand = new Label();
        lblSubtitle = new Label();
        userCard = new ThemedPanel();
        userLayout = new TableLayoutPanel();
        lblAvatar = new Label();
        lblTeacherName = new Label();
        lblTeacherAccount = new Label();
        lblConnectionState = new Label();
        btnDisconnect = new Button();
        overviewLayout = new TableLayoutPanel();
        lblRound = new Label();
        lblQuestionType = new Label();
        lblClassState = new Label();
        lblOverviewBuzzer = new Label();
        lblOverviewScore = new Label();
        lblOnlineCount = new Label();
        lblSubmittedCount = new Label();
        bodyLayout = new TableLayoutPanel();
        publishCard = new ThemedPanel();
        publishLayout = new TableLayoutPanel();
        lblPublishTitle = new Label();
        publishTopLayout = new TableLayoutPanel();
        lblTypeCaption = new Label();
        cboQuestionType = new ComboBox();
        lblScoreCaption = new Label();
        txtScore = new TextBox();
        lblQuestionCaption = new Label();
        txtQuestion = new TextBox();
        lblPublishHint = new Label();
        pnlChoiceOptions = new Panel();
        choiceLayout = new TableLayoutPanel();
        txtOptionA = new TextBox();
        txtOptionB = new TextBox();
        txtOptionC = new TextBox();
        txtOptionD = new TextBox();
        correctCaption = new Label();
        cboCorrectAnswer = new ComboBox();
        publishButtonBar = new FlowLayoutPanel();
        btnPublish = new Button();
        btnClearQuestion = new Button();
        screenCard = new ThemedPanel();
        screenLayout = new TableLayoutPanel();
        screenHeadLayout = new TableLayoutPanel();
        lblScreenMode = new Label();
        lblScoreInfo = new Label();
        txtCurrentQuestion = new TextBox();
        statPanel = new ThemedPanel();
        statLayout = new TableLayoutPanel();
        lblSubmitCaption = new Label();
        submitLayout = new TableLayoutPanel();
        progressSubmit = new ProgressBar();
        lblSubmitProgress = new Label();
        lblDistributionCaption = new Label();
        optionLayout = new TableLayoutPanel();
        progressA = new ProgressBar();
        progressB = new ProgressBar();
        progressC = new ProgressBar();
        progressD = new ProgressBar();
        lblOptionACount = new Label();
        lblOptionBCount = new Label();
        lblOptionCCount = new Label();
        lblOptionDCount = new Label();
        buzzerLayout = new TableLayoutPanel();
        lblCurrentBuzzer = new Label();
        lblAccuracy = new Label();
        lblScreenTip = new Label();
        actionPanel = new Panel();
        actionLayout = new TableLayoutPanel();
        btnJudgeCorrect = new Button();
        btnJudgeWrong = new Button();
        btnFinishAnswer = new Button();
        sideLayout = new TableLayoutPanel();
        rankCard = new ThemedPanel();
        onlineCard = new ThemedPanel();
        recordsCard = new ThemedPanel();
        lstRank = new ListBox();
        lstOnline = new ListBox();
        lstRecords = new ListBox();
        btnClearRecords = new Button();
        dynamicsCard = new ThemedPanel();
        dynamicsLayout = new TableLayoutPanel();
        lblDynamicsTitle = new Label();
        txtDynamics = new TextBox();
        rootLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        titleLayout.SuspendLayout();
        userCard.SuspendLayout();
        userLayout.SuspendLayout();
        overviewLayout.SuspendLayout();
        bodyLayout.SuspendLayout();
        publishCard.SuspendLayout();
        publishLayout.SuspendLayout();
        publishTopLayout.SuspendLayout();
        pnlChoiceOptions.SuspendLayout();
        choiceLayout.SuspendLayout();
        publishButtonBar.SuspendLayout();
        screenCard.SuspendLayout();
        screenLayout.SuspendLayout();
        screenHeadLayout.SuspendLayout();
        statPanel.SuspendLayout();
        statLayout.SuspendLayout();
        submitLayout.SuspendLayout();
        optionLayout.SuspendLayout();
        buzzerLayout.SuspendLayout();
        actionPanel.SuspendLayout();
        actionLayout.SuspendLayout();
        sideLayout.SuspendLayout();
        rankCard.SuspendLayout();
        onlineCard.SuspendLayout();
        recordsCard.SuspendLayout();
        dynamicsCard.SuspendLayout();
        dynamicsLayout.SuspendLayout();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.BackColor = ClientUi.TeacherCanvas;
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerLayout, 0, 0);
        rootLayout.Controls.Add(overviewLayout, 0, 1);
        rootLayout.Controls.Add(bodyLayout, 0, 2);
        rootLayout.Controls.Add(dynamicsCard, 0, 3);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Margin = Padding.Empty;
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(24, 20, 24, 22);
        rootLayout.RowCount = 4;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 136F));
        rootLayout.Size = new Size(1480, 860);
        rootLayout.TabIndex = 0;
        // 
        // headerLayout
        // 
        headerLayout.ColumnCount = 2;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 500F));
        headerLayout.Controls.Add(titleLayout, 0, 0);
        headerLayout.Controls.Add(userCard, 1, 0);
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Location = new Point(27, 23);
        headerLayout.Name = "headerLayout";
        headerLayout.RowCount = 1;
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.Size = new Size(1426, 80);
        headerLayout.TabIndex = 0;
        // 
        // titleLayout
        // 
        titleLayout.ColumnCount = 1;
        titleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        titleLayout.Controls.Add(lblBrand, 0, 0);
        titleLayout.Controls.Add(lblSubtitle, 0, 1);
        titleLayout.Dock = DockStyle.Fill;
        titleLayout.Location = new Point(0, 0);
        titleLayout.Margin = Padding.Empty;
        titleLayout.Name = "titleLayout";
        titleLayout.RowCount = 2;
        titleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        titleLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        titleLayout.Size = new Size(926, 80);
        titleLayout.TabIndex = 0;
        ConfigurePageTitle(lblBrand, "课答通", 28F, ClientUi.TeacherAccentDark, ContentAlignment.BottomLeft);
        ConfigurePageTitle(lblSubtitle, "教师控制台 · 题目发布、抢答判定、选择题统计", 11.5F, ClientUi.Muted, ContentAlignment.MiddleLeft);
        // 
        // userCard
        // 
        ConfigureCard(userCard, ClientUi.TeacherAccentDark, 3);
        userCard.Controls.Add(userLayout);
        userCard.Location = new Point(944, 6);
        userCard.Margin = new Padding(18, 6, 0, 8);
        userCard.Size = new Size(482, 66);
        // 
        // userLayout
        // 
        userLayout.ColumnCount = 4;
        userLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
        userLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        userLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 154F));
        userLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
        userLayout.Controls.Add(lblAvatar, 0, 0);
        userLayout.Controls.Add(lblTeacherName, 1, 0);
        userLayout.Controls.Add(lblTeacherAccount, 1, 1);
        userLayout.Controls.Add(lblConnectionState, 2, 0);
        userLayout.Controls.Add(btnDisconnect, 3, 0);
        userLayout.Dock = DockStyle.Fill;
        userLayout.Margin = Padding.Empty;
        userLayout.Name = "userLayout";
        userLayout.Padding = new Padding(12, 10, 12, 10);
        userLayout.RowCount = 2;
        userLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        userLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        ConfigureAvatar(lblAvatar, "师", ClientUi.TeacherAccent);
        ConfigureInfoLabel(lblTeacherName, "lblTeacherName", "教师：--", FontStyle.Bold, ClientUi.Text);
        ConfigureInfoLabel(lblTeacherAccount, "lblTeacherAccount", "账号：--", FontStyle.Regular, ClientUi.Muted);
        ConfigureInfoLabel(lblConnectionState, "lblConnectionState", "已连接服务器", FontStyle.Bold, ClientUi.Success);
        userLayout.SetRowSpan(lblAvatar, 2);
        userLayout.SetRowSpan(lblConnectionState, 2);
        ConfigureButton(btnDisconnect, "btnDisconnect", "退出课堂", ClientUi.TeacherSoft, ClientUi.TeacherAccentDark, 10F);
        btnDisconnect.Dock = DockStyle.Fill;
        btnDisconnect.Margin = new Padding(8, 2, 0, 2);
        userLayout.SetRowSpan(btnDisconnect, 2);
        btnDisconnect.Click += BtnDisconnect_Click;
        // 
        // overviewLayout
        // 
        overviewLayout.ColumnCount = 6;
        for (int i = 0; i < 6; i++)
        {
            overviewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6667F));
        }

        overviewLayout.Controls.Add(CreateMetricCard("当前轮次", lblRound, "lblRound", ClientUi.TeacherAccentDark), 0, 0);
        overviewLayout.Controls.Add(CreateMetricCard("当前题型", lblQuestionType, "lblQuestionType", ClientUi.TeacherAccent), 1, 0);
        overviewLayout.Controls.Add(CreateMetricCard("当前状态", lblClassState, "lblClassState", ClientUi.Warning), 2, 0);
        overviewLayout.Controls.Add(CreateMetricCard("当前抢答者", lblOverviewBuzzer, "lblOverviewBuzzer", ClientUi.TeacherAccentDark), 3, 0);
        overviewLayout.Controls.Add(CreateMetricCard("本题分值", lblOverviewScore, "lblOverviewScore", ClientUi.Gold), 4, 0);
        overviewLayout.Controls.Add(CreateMetricCard("在线人数", lblOnlineCount, "lblOnlineCount", ClientUi.Success), 5, 0);
        overviewLayout.Dock = DockStyle.Fill;
        overviewLayout.Location = new Point(27, 109);
        overviewLayout.Name = "overviewLayout";
        overviewLayout.RowCount = 1;
        overviewLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        overviewLayout.Size = new Size(1426, 90);
        overviewLayout.TabIndex = 1;
        // 
        // bodyLayout
        // 
        bodyLayout.ColumnCount = 3;
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31F));
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
        bodyLayout.Controls.Add(publishCard, 0, 0);
        bodyLayout.Controls.Add(screenCard, 1, 0);
        bodyLayout.Controls.Add(sideLayout, 2, 0);
        bodyLayout.Dock = DockStyle.Fill;
        bodyLayout.Location = new Point(27, 205);
        bodyLayout.Name = "bodyLayout";
        bodyLayout.RowCount = 1;
        bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        bodyLayout.Size = new Size(1426, 491);
        bodyLayout.TabIndex = 2;
        // 
        // publishCard
        // 
        ConfigureCard(publishCard, ClientUi.TeacherAccent, 4);
        publishCard.AutoScroll = true;
        publishCard.Controls.Add(publishLayout);
        publishCard.Margin = new Padding(0, 0, 16, 16);
        // 
        // publishLayout
        // 
        publishLayout.ColumnCount = 1;
        publishLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        publishLayout.Controls.Add(lblPublishTitle, 0, 0);
        publishLayout.Controls.Add(publishTopLayout, 0, 1);
        publishLayout.Controls.Add(lblQuestionCaption, 0, 2);
        publishLayout.Controls.Add(txtQuestion, 0, 3);
        publishLayout.Controls.Add(lblPublishHint, 0, 4);
        publishLayout.Controls.Add(pnlChoiceOptions, 0, 5);
        publishLayout.Controls.Add(publishButtonBar, 0, 6);
        publishLayout.AutoSize = true;
        publishLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        publishLayout.Dock = DockStyle.Top;
        publishLayout.Location = new Point(0, 0);
        publishLayout.Margin = Padding.Empty;
        publishLayout.Name = "publishLayout";
        publishLayout.Padding = new Padding(18, 16, 18, 16);
        publishLayout.RowCount = 7;
        publishLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        publishLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        publishLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        publishLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 216F));
        publishLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        publishLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 260F));
        publishLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        publishLayout.Size = new Size(420, 588);
        ConfigureTitle(lblPublishTitle, "题目发布", ClientUi.TeacherAccentDark);
        // 
        // publishTopLayout
        // 
        publishTopLayout.ColumnCount = 2;
        publishTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        publishTopLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        publishTopLayout.Controls.Add(lblTypeCaption, 0, 0);
        publishTopLayout.Controls.Add(lblScoreCaption, 1, 0);
        publishTopLayout.Controls.Add(cboQuestionType, 0, 1);
        publishTopLayout.Controls.Add(txtScore, 1, 1);
        publishTopLayout.Dock = DockStyle.Fill;
        publishTopLayout.Margin = Padding.Empty;
        publishTopLayout.Name = "publishTopLayout";
        publishTopLayout.RowCount = 2;
        publishTopLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        publishTopLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        ConfigureCaption(lblTypeCaption, "题型");
        ConfigureCaption(lblScoreCaption, "分值");
        cboQuestionType.Dock = DockStyle.Fill;
        cboQuestionType.DropDownStyle = ComboBoxStyle.DropDownList;
        cboQuestionType.Font = ClientUi.Font(10.5F);
        cboQuestionType.Items.AddRange(new object[] { "问答题", "选择题" });
        cboQuestionType.Margin = new Padding(0, 4, 12, 8);
        cboQuestionType.Name = "cboQuestionType";
        cboQuestionType.SelectedIndex = 0;
        cboQuestionType.SelectedIndexChanged += CboQuestionType_SelectedIndexChanged;
        ConfigureTextBox(txtScore, "txtScore", "10", false);
        txtScore.Margin = new Padding(0, 4, 0, 8);
        // 
        // question editor
        // 
        ConfigureCaption(lblQuestionCaption, "题目内容");
        ConfigureTextBox(txtQuestion, "txtQuestion", "TCP 通信中客户端使用哪个类连接服务器？", true);
        txtQuestion.Font = ClientUi.Font(10.5F);
        lblPublishHint.Dock = DockStyle.Fill;
        lblPublishHint.Font = ClientUi.Font(9.5F);
        lblPublishHint.ForeColor = ClientUi.Muted;
        lblPublishHint.Margin = new Padding(0, 4, 0, 8);
        lblPublishHint.Name = "lblPublishHint";
        lblPublishHint.Padding = new Padding(10, 0, 10, 0);
        lblPublishHint.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // choice options
        // 
        pnlChoiceOptions.Controls.Add(choiceLayout);
        pnlChoiceOptions.Dock = DockStyle.Fill;
        pnlChoiceOptions.Margin = new Padding(0, 0, 0, 8);
        pnlChoiceOptions.Name = "pnlChoiceOptions";
        choiceLayout.ColumnCount = 2;
        choiceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        choiceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        choiceLayout.Dock = DockStyle.Top;
        choiceLayout.Margin = Padding.Empty;
        choiceLayout.Name = "choiceLayout";
        choiceLayout.RowCount = 6;
        choiceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
        choiceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        choiceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
        choiceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        choiceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
        choiceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        choiceLayout.Size = new Size(384, 140);
        AddOptionEditor(choiceLayout, "A 选项", txtOptionA, "txtOptionA", 0, 0);
        AddOptionEditor(choiceLayout, "B 选项", txtOptionB, "txtOptionB", 1, 0);
        AddOptionEditor(choiceLayout, "C 选项", txtOptionC, "txtOptionC", 0, 2);
        AddOptionEditor(choiceLayout, "D 选项", txtOptionD, "txtOptionD", 1, 2);
        ConfigureCaption(correctCaption, "正确答案");
        choiceLayout.SetColumnSpan(correctCaption, 2);
        choiceLayout.Controls.Add(correctCaption, 0, 4);
        cboCorrectAnswer.Dock = DockStyle.Fill;
        cboCorrectAnswer.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCorrectAnswer.Font = ClientUi.Font(10.5F);
        cboCorrectAnswer.Items.AddRange(new object[] { "A", "B", "C", "D" });
        cboCorrectAnswer.Margin = new Padding(0, 4, 0, 8);
        cboCorrectAnswer.Name = "cboCorrectAnswer";
        cboCorrectAnswer.SelectedIndex = 0;
        choiceLayout.SetColumnSpan(cboCorrectAnswer, 2);
        choiceLayout.Controls.Add(cboCorrectAnswer, 0, 5);
        // 
        // publish buttons
        // 
        publishButtonBar.Controls.Add(btnPublish);
        publishButtonBar.Controls.Add(btnClearQuestion);
        publishButtonBar.Dock = DockStyle.Fill;
        publishButtonBar.Margin = Padding.Empty;
        publishButtonBar.Name = "publishButtonBar";
        publishButtonBar.Padding = new Padding(0, 6, 0, 0);
        publishButtonBar.WrapContents = false;
        ConfigureButton(btnPublish, "btnPublish", "发布题目", ClientUi.TeacherAccent, Color.White, 11F);
        btnPublish.Size = new Size(190, 44);
        btnPublish.Click += BtnPublish_Click;
        ConfigureButton(btnClearQuestion, "btnClearQuestion", "清空", ClientUi.TeacherSoft, ClientUi.TeacherAccentDark, 11F);
        btnClearQuestion.Size = new Size(112, 44);
        btnClearQuestion.Click += BtnClearQuestion_Click;
        // 
        // screenCard
        // 
        ConfigureCard(screenCard, ClientUi.TeacherAccentDark, 4);
        screenCard.Controls.Add(screenLayout);
        screenCard.Margin = new Padding(0, 0, 16, 16);
        // 
        // screenLayout
        // 
        screenLayout.ColumnCount = 1;
        screenLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        screenLayout.Controls.Add(screenHeadLayout, 0, 0);
        screenLayout.Controls.Add(txtCurrentQuestion, 0, 1);
        screenLayout.Controls.Add(statPanel, 0, 2);
        screenLayout.Controls.Add(lblScreenTip, 0, 3);
        screenLayout.Controls.Add(actionPanel, 0, 4);
        screenLayout.Dock = DockStyle.Fill;
        screenLayout.Margin = Padding.Empty;
        screenLayout.Name = "screenLayout";
        screenLayout.Padding = new Padding(20, 18, 20, 18);
        screenLayout.RowCount = 5;
        screenLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        screenLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
        screenLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 230F));
        screenLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        screenLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        // 
        // screen header
        // 
        screenHeadLayout.ColumnCount = 2;
        screenHeadLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
        screenHeadLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
        screenHeadLayout.Controls.Add(lblScreenMode, 0, 0);
        screenHeadLayout.Controls.Add(lblScoreInfo, 1, 0);
        screenHeadLayout.Dock = DockStyle.Fill;
        screenHeadLayout.Margin = Padding.Empty;
        screenHeadLayout.Name = "screenHeadLayout";
        screenHeadLayout.RowCount = 1;
        screenHeadLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        ConfigureTitle(lblScreenMode, "实时课堂互动大屏", ClientUi.TeacherAccentDark);
        lblScoreInfo.Dock = DockStyle.Fill;
        lblScoreInfo.Font = ClientUi.Font(16F, FontStyle.Bold);
        lblScoreInfo.ForeColor = ClientUi.Gold;
        lblScoreInfo.Margin = Padding.Empty;
        lblScoreInfo.Name = "lblScoreInfo";
        lblScoreInfo.Text = "--";
        lblScoreInfo.TextAlign = ContentAlignment.MiddleRight;
        // 
        // current question
        // 
        txtCurrentQuestion.BackColor = ClientUi.TeacherScreen;
        txtCurrentQuestion.BorderStyle = BorderStyle.FixedSingle;
        txtCurrentQuestion.Dock = DockStyle.Fill;
        txtCurrentQuestion.Font = ClientUi.Font(14F, FontStyle.Bold);
        txtCurrentQuestion.ForeColor = ClientUi.Text;
        txtCurrentQuestion.Margin = new Padding(0, 8, 0, 12);
        txtCurrentQuestion.Multiline = true;
        txtCurrentQuestion.Name = "txtCurrentQuestion";
        txtCurrentQuestion.ReadOnly = true;
        txtCurrentQuestion.ScrollBars = ScrollBars.Vertical;
        txtCurrentQuestion.Text = "当前暂无题目。";
        // 
        // statPanel
        // 
        ConfigureCard(statPanel, ClientUi.TeacherAccent, 0);
        statPanel.BackColor = ClientUi.TeacherPanel;
        statPanel.Controls.Add(statLayout);
        statPanel.Margin = Padding.Empty;
        // 
        // statLayout
        // 
        statLayout.ColumnCount = 1;
        statLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        statLayout.Controls.Add(lblSubmitCaption, 0, 0);
        statLayout.Controls.Add(submitLayout, 0, 1);
        statLayout.Controls.Add(lblDistributionCaption, 0, 2);
        statLayout.Controls.Add(optionLayout, 0, 3);
        statLayout.Controls.Add(buzzerLayout, 0, 4);
        statLayout.Dock = DockStyle.Fill;
        statLayout.Margin = Padding.Empty;
        statLayout.Name = "statLayout";
        statLayout.Padding = new Padding(14, 10, 14, 10);
        statLayout.RowCount = 5;
        statLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        statLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        statLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        statLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        statLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        ConfigureCaption(lblSubmitCaption, "学生提交进度");
        submitLayout.ColumnCount = 2;
        submitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        submitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        submitLayout.Controls.Add(progressSubmit, 0, 0);
        submitLayout.Controls.Add(lblSubmitProgress, 1, 0);
        submitLayout.Dock = DockStyle.Fill;
        submitLayout.Margin = Padding.Empty;
        submitLayout.Name = "submitLayout";
        submitLayout.RowCount = 1;
        submitLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        progressSubmit.Dock = DockStyle.Fill;
        progressSubmit.Margin = new Padding(0, 4, 10, 4);
        progressSubmit.Name = "progressSubmit";
        lblSubmitProgress.Dock = DockStyle.Fill;
        lblSubmitProgress.Font = ClientUi.Font(10F, FontStyle.Bold);
        lblSubmitProgress.ForeColor = ClientUi.Muted;
        lblSubmitProgress.Margin = Padding.Empty;
        lblSubmitProgress.Name = "lblSubmitProgress";
        lblSubmitProgress.Text = "0 / 0";
        lblSubmitProgress.TextAlign = ContentAlignment.MiddleRight;
        ConfigureCaption(lblDistributionCaption, "选项分布");
        optionLayout.ColumnCount = 3;
        optionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
        optionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        optionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
        optionLayout.Dock = DockStyle.Fill;
        optionLayout.Margin = Padding.Empty;
        optionLayout.Name = "optionLayout";
        optionLayout.RowCount = 4;
        for (int i = 0; i < 4; i++)
        {
            optionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        }

        AddOptionBar(optionLayout, "A", progressA, lblOptionACount, "progressA", "lblOptionACount", 0);
        AddOptionBar(optionLayout, "B", progressB, lblOptionBCount, "progressB", "lblOptionBCount", 1);
        AddOptionBar(optionLayout, "C", progressC, lblOptionCCount, "progressC", "lblOptionCCount", 2);
        AddOptionBar(optionLayout, "D", progressD, lblOptionDCount, "progressD", "lblOptionDCount", 3);
        buzzerLayout.ColumnCount = 2;
        buzzerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        buzzerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        buzzerLayout.Controls.Add(lblCurrentBuzzer, 0, 0);
        buzzerLayout.Controls.Add(lblAccuracy, 1, 0);
        buzzerLayout.Dock = DockStyle.Fill;
        buzzerLayout.Margin = Padding.Empty;
        buzzerLayout.Name = "buzzerLayout";
        buzzerLayout.RowCount = 1;
        buzzerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        ConfigureValueLabel(lblCurrentBuzzer, "lblCurrentBuzzer", "无", ClientUi.TeacherAccentDark, 13F, ContentAlignment.MiddleLeft);
        ConfigureValueLabel(lblAccuracy, "lblAccuracy", "--", ClientUi.Success, 14F, ContentAlignment.MiddleRight);
        // 
        // screen tip and actions
        // 
        lblScreenTip.Dock = DockStyle.Fill;
        lblScreenTip.Font = ClientUi.Font(9.5F);
        lblScreenTip.ForeColor = ClientUi.Muted;
        lblScreenTip.Margin = Padding.Empty;
        lblScreenTip.Name = "lblScreenTip";
        lblScreenTip.Text = "发布问答题后显示抢答状态；发布选择题后显示提交进度、选项分布和正确率。";
        lblScreenTip.TextAlign = ContentAlignment.MiddleCenter;
        actionPanel.Controls.Add(actionLayout);
        actionPanel.Controls.Add(btnFinishAnswer);
        actionPanel.Dock = DockStyle.Fill;
        actionPanel.Margin = new Padding(0, 6, 0, 0);
        actionPanel.Name = "actionPanel";
        actionPanel.Padding = Padding.Empty;
        actionLayout.ColumnCount = 2;
        actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        actionLayout.Controls.Add(btnJudgeCorrect, 0, 0);
        actionLayout.Controls.Add(btnJudgeWrong, 1, 0);
        actionLayout.Dock = DockStyle.Fill;
        actionLayout.Margin = Padding.Empty;
        actionLayout.Name = "actionLayout";
        actionLayout.RowCount = 1;
        actionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        ConfigureButton(btnJudgeCorrect, "btnJudgeCorrect", "回答正确", ClientUi.TeacherAccent, Color.White, 13F);
        btnJudgeCorrect.Dock = DockStyle.Fill;
        btnJudgeCorrect.Margin = new Padding(0, 0, 8, 0);
        btnJudgeCorrect.Click += BtnJudgeCorrect_Click;
        ConfigureButton(btnJudgeWrong, "btnJudgeWrong", "回答错误", ClientUi.Danger, Color.White, 13F);
        btnJudgeWrong.Dock = DockStyle.Fill;
        btnJudgeWrong.Margin = new Padding(8, 0, 0, 0);
        btnJudgeWrong.Click += BtnJudgeWrong_Click;
        ConfigureButton(btnFinishAnswer, "btnFinishAnswer", "结束答题", ClientUi.TeacherAccentDark, Color.White, 12F);
        btnFinishAnswer.Dock = DockStyle.Fill;
        btnFinishAnswer.Margin = Padding.Empty;
        btnFinishAnswer.Visible = false;
        btnFinishAnswer.Click += BtnFinishAnswer_Click;
        // 
        // sideLayout
        // 
        sideLayout.ColumnCount = 1;
        sideLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        sideLayout.Controls.Add(rankCard, 0, 0);
        sideLayout.Controls.Add(onlineCard, 0, 1);
        sideLayout.Controls.Add(recordsCard, 0, 2);
        sideLayout.Dock = DockStyle.Fill;
        sideLayout.Location = new Point(1058, 3);
        sideLayout.Name = "sideLayout";
        sideLayout.RowCount = 3;
        sideLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
        sideLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        sideLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        ConfigureListBox(lstRank, "lstRank", "暂无排行");
        ConfigureListBox(lstOnline, "lstOnline", "暂无在线用户");
        ConfigureListBox(lstRecords, "lstRecords", "暂无答题明细");
        BuildSideCard(rankCard, "排行榜 TOP 3", lstRank, new Padding(0, 0, 0, 12));
        BuildSideCard(onlineCard, "在线用户", lstOnline, new Padding(0, 0, 0, 12));
        BuildRecordsCard();
        // 
        // dynamicsCard
        // 
        ConfigureCard(dynamicsCard, ClientUi.TeacherAccent, 4);
        dynamicsCard.Controls.Add(dynamicsLayout);
        dynamicsCard.Margin = Padding.Empty;
        // 
        // dynamicsLayout
        // 
        dynamicsLayout.ColumnCount = 1;
        dynamicsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        dynamicsLayout.Controls.Add(lblDynamicsTitle, 0, 0);
        dynamicsLayout.Controls.Add(txtDynamics, 0, 1);
        dynamicsLayout.Dock = DockStyle.Fill;
        dynamicsLayout.Margin = Padding.Empty;
        dynamicsLayout.Name = "dynamicsLayout";
        dynamicsLayout.Padding = new Padding(18, 12, 18, 14);
        dynamicsLayout.RowCount = 2;
        dynamicsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        dynamicsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        ConfigureTitle(lblDynamicsTitle, "课堂动态", ClientUi.TeacherAccentDark);
        txtDynamics.BackColor = Color.White;
        txtDynamics.BorderStyle = BorderStyle.None;
        txtDynamics.Dock = DockStyle.Fill;
        txtDynamics.Font = ClientUi.Font(10F);
        txtDynamics.Margin = new Padding(0, 4, 0, 0);
        txtDynamics.Multiline = true;
        txtDynamics.Name = "txtDynamics";
        txtDynamics.ReadOnly = true;
        txtDynamics.ScrollBars = ScrollBars.Vertical;
        txtDynamics.Text = "等待课堂操作..." + Environment.NewLine;
        // 
        // TeacherForm
        // 
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        AutoScroll = true;
        BackColor = ClientUi.TeacherCanvas;
        ClientSize = new Size(1480, 860);
        Controls.Add(rootLayout);
        Font = ClientUi.Font(10F);
        MinimumSize = new Size(1450, 850);
        Name = "TeacherForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "课堂抢答与答题互动系统 - 教师端";
        rootLayout.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        titleLayout.ResumeLayout(false);
        userCard.ResumeLayout(false);
        userLayout.ResumeLayout(false);
        overviewLayout.ResumeLayout(false);
        bodyLayout.ResumeLayout(false);
        publishCard.ResumeLayout(false);
        publishLayout.ResumeLayout(false);
        publishTopLayout.ResumeLayout(false);
        publishTopLayout.PerformLayout();
        pnlChoiceOptions.ResumeLayout(false);
        choiceLayout.ResumeLayout(false);
        choiceLayout.PerformLayout();
        publishButtonBar.ResumeLayout(false);
        screenCard.ResumeLayout(false);
        screenLayout.ResumeLayout(false);
        screenHeadLayout.ResumeLayout(false);
        statPanel.ResumeLayout(false);
        statLayout.ResumeLayout(false);
        submitLayout.ResumeLayout(false);
        optionLayout.ResumeLayout(false);
        buzzerLayout.ResumeLayout(false);
        actionPanel.ResumeLayout(false);
        actionLayout.ResumeLayout(false);
        sideLayout.ResumeLayout(false);
        rankCard.ResumeLayout(false);
        onlineCard.ResumeLayout(false);
        recordsCard.ResumeLayout(false);
        dynamicsCard.ResumeLayout(false);
        dynamicsLayout.ResumeLayout(false);
        dynamicsLayout.PerformLayout();
        ResumeLayout(false);
    }

    private static void ConfigureCard(Panel card, Color accent, int accentWidth)
    {
        card.BackColor = ClientUi.Card;
        card.BorderStyle = BorderStyle.None;
        card.Dock = DockStyle.Fill;
        card.Margin = Padding.Empty;
        if (card is ThemedPanel themed)
        {
            themed.BorderColor = ClientUi.Border;
            themed.AccentColor = accent;
            themed.AccentWidth = accentWidth;
        }
    }

    private static void ConfigurePageTitle(Label label, string text, float size, Color color, ContentAlignment align)
    {
        label.Dock = DockStyle.Fill;
        label.Font = ClientUi.Font(size, FontStyle.Bold);
        label.ForeColor = color;
        label.Margin = Padding.Empty;
        label.Text = text;
        label.TextAlign = align;
    }

    private static void ConfigureAvatar(Label label, string text, Color accent)
    {
        label.BackColor = accent;
        label.Dock = DockStyle.Fill;
        label.Font = ClientUi.Font(13F, FontStyle.Bold);
        label.ForeColor = Color.White;
        label.Margin = new Padding(0, 0, 12, 0);
        label.Name = "lblAvatar";
        label.Text = text;
        label.TextAlign = ContentAlignment.MiddleCenter;
    }

    private static void ConfigureInfoLabel(Label label, string name, string text, FontStyle style, Color color)
    {
        label.AutoEllipsis = true;
        label.Dock = DockStyle.Fill;
        label.Font = ClientUi.Font(style == FontStyle.Bold ? 10F : 9.5F, style);
        label.ForeColor = color;
        label.Margin = Padding.Empty;
        label.Name = name;
        label.Text = text;
        label.TextAlign = name == "lblConnectionState" ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
    }

    private static Panel CreateMetricCard(string caption, Label valueLabel, string valueName, Color accent)
    {
        Panel card = new ThemedPanel();
        ConfigureCard(card, accent, 3);
        card.BackColor = Color.FromArgb(250, 253, 252);
        card.Margin = new Padding(0, 0, 10, 10);

        TableLayoutPanel layout = new()
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            Padding = new Padding(14, 9, 12, 9),
            RowCount = 2
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        Label captionLabel = new()
        {
            Dock = DockStyle.Fill,
            Font = ClientUi.Font(9F, FontStyle.Bold),
            ForeColor = ClientUi.Muted,
            Text = caption,
            TextAlign = ContentAlignment.MiddleLeft
        };

        ConfigureValueLabel(valueLabel, valueName, "--", accent, 13F, ContentAlignment.MiddleLeft);
        layout.Controls.Add(captionLabel, 0, 0);
        layout.Controls.Add(valueLabel, 0, 1);
        card.Controls.Add(layout);
        return card;
    }

    private static void ConfigureTitle(Label label, string text, Color color)
    {
        label.AutoEllipsis = true;
        label.Dock = DockStyle.Fill;
        label.Font = ClientUi.Font(14F, FontStyle.Bold);
        label.ForeColor = color;
        label.Margin = Padding.Empty;
        label.Name = label.Name;
        label.Text = text;
        label.TextAlign = ContentAlignment.MiddleLeft;
    }

    private static void ConfigureCaption(Label label, string text)
    {
        label.AutoEllipsis = true;
        label.Dock = DockStyle.Fill;
        label.Font = ClientUi.Font(9.8F, FontStyle.Bold);
        label.ForeColor = ClientUi.Muted;
        label.Margin = Padding.Empty;
        label.Text = text;
        label.TextAlign = ContentAlignment.MiddleLeft;
    }

    private static void ConfigureValueLabel(Label label, string name, string text, Color color, float size, ContentAlignment align)
    {
        label.AutoEllipsis = true;
        label.Dock = DockStyle.Fill;
        label.Font = ClientUi.Font(size, FontStyle.Bold);
        label.ForeColor = color;
        label.Margin = Padding.Empty;
        label.Name = name;
        label.Text = text;
        label.TextAlign = align;
    }

    private static void ConfigureTextBox(TextBox textBox, string name, string text, bool multiline)
    {
        textBox.BackColor = Color.FromArgb(248, 251, 253);
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.Dock = DockStyle.Fill;
        textBox.Font = ClientUi.Font(10.5F);
        textBox.Margin = Padding.Empty;
        textBox.MinimumSize = new Size(0, multiline ? 60 : 32);
        textBox.Multiline = multiline;
        textBox.Name = name;
        textBox.ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None;
        textBox.Text = text;
    }

    private static void AddOptionEditor(TableLayoutPanel layout, string caption, TextBox textBox, string name, int column, int row)
    {
        Label label = new();
        ConfigureCaption(label, caption);
        ConfigureTextBox(textBox, name, string.Empty, false);
        label.Margin = new Padding(0, 0, column == 0 ? 12 : 0, 0);
        textBox.Margin = new Padding(0, 1, column == 0 ? 12 : 0, 4);
        layout.Controls.Add(label, column, row);
        layout.Controls.Add(textBox, column, row + 1);
    }

    private static void AddOptionBar(TableLayoutPanel layout, string caption, ProgressBar bar, Label countLabel, string barName, string countName, int row)
    {
        Label letter = new()
        {
            Dock = DockStyle.Fill,
            Font = ClientUi.Font(10.5F, FontStyle.Bold),
            ForeColor = ClientUi.Text,
            Margin = Padding.Empty,
            Text = caption,
            TextAlign = ContentAlignment.MiddleCenter
        };
        bar.Dock = DockStyle.Fill;
        bar.Margin = new Padding(0, 5, 46, 5);
        bar.Maximum = 100;
        bar.Name = barName;
        countLabel.Dock = DockStyle.Fill;
        countLabel.Font = ClientUi.Font(9.5F);
        countLabel.ForeColor = ClientUi.Muted;
        countLabel.Margin = Padding.Empty;
        countLabel.Name = countName;
        countLabel.Text = "0 人";
        countLabel.TextAlign = ContentAlignment.MiddleRight;
        layout.Controls.Add(letter, 0, row);
        layout.Controls.Add(bar, 1, row);
        layout.Controls.Add(countLabel, 2, row);
    }

    private static void ConfigureButton(Button button, string name, string text, Color backColor, Color foreColor, float size)
    {
        button.BackColor = backColor;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseDownBackColor = ClientUi.Mix(backColor, Color.Black, 0.08);
        button.FlatAppearance.MouseOverBackColor = ClientUi.Mix(backColor, Color.White, 0.14);
        button.FlatStyle = FlatStyle.Flat;
        button.Font = ClientUi.Font(size, FontStyle.Bold);
        button.ForeColor = foreColor;
        button.Margin = new Padding(0, 0, 8, 0);
        button.Name = name;
        button.Text = text;
        button.UseVisualStyleBackColor = false;
    }

    private static void ConfigureListBox(ListBox listBox, string name, string emptyText)
    {
        listBox.BackColor = Color.White;
        listBox.BorderStyle = BorderStyle.None;
        listBox.Dock = DockStyle.Fill;
        listBox.Font = ClientUi.Font(9.5F);
        listBox.IntegralHeight = false;
        listBox.Items.AddRange(new object[] { emptyText });
        listBox.Margin = Padding.Empty;
        listBox.Name = name;
    }

    private static void BuildSideCard(Panel card, string title, Control content, Padding margin)
    {
        ConfigureCard(card, ClientUi.TeacherAccent, 3);
        card.Margin = margin;
        TableLayoutPanel layout = new()
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            Padding = new Padding(14, 10, 14, 12),
            RowCount = 2
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Label label = new();
        ConfigureTitle(label, title, ClientUi.TeacherAccentDark);
        layout.Controls.Add(label, 0, 0);
        layout.Controls.Add(content, 0, 1);
        card.Controls.Add(layout);
    }

    private void BuildRecordsCard()
    {
        ConfigureCard(recordsCard, ClientUi.TeacherAccent, 3);
        recordsCard.Margin = Padding.Empty;

        TableLayoutPanel layout = new()
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            Padding = new Padding(14, 10, 14, 12),
            RowCount = 3
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        Label label = new();
        ConfigureTitle(label, "答题明细", ClientUi.TeacherAccentDark);
        ConfigureButton(btnClearRecords, "btnClearRecords", "清空记录", ClientUi.TeacherSoft, ClientUi.TeacherAccentDark, 10F);
        btnClearRecords.Dock = DockStyle.Fill;
        btnClearRecords.Margin = new Padding(0, 8, 0, 0);
        btnClearRecords.Click += BtnClearRecords_Click;
        layout.Controls.Add(label, 0, 0);
        layout.Controls.Add(lstRecords, 0, 1);
        layout.Controls.Add(btnClearRecords, 0, 2);
        recordsCard.Controls.Add(layout);
    }
}

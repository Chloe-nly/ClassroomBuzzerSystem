#nullable enable

namespace ClassroomBuzzerClient;

public partial class StudentForm
{
    private System.ComponentModel.IContainer? components;

    private System.Windows.Forms.Timer countdownTimer = null!;
    private TableLayoutPanel rootLayout = null!;
    private TableLayoutPanel headerLayout = null!;
    private TableLayoutPanel titleLayout = null!;
    private Label lblBrand = null!;
    private Label lblSubtitle = null!;
    private Panel userCard = null!;
    private TableLayoutPanel userLayout = null!;
    private Label lblAvatar = null!;
    private Label lblStudentName = null!;
    private Label lblStudentNo = null!;
    private Label lblStudentScore = null!;
    private Label lblConnectionState = null!;
    private Button btnDisconnect = null!;

    private TableLayoutPanel bodyLayout = null!;
    private Panel questionCard = null!;
    private TableLayoutPanel questionLayout = null!;
    private Label lblQuestionTitle = null!;
    private TableLayoutPanel chipsLayout = null!;
    private Label lblRound = null!;
    private Label lblQuestionType = null!;
    private Label lblScore = null!;
    private Label lblCountdown = null!;
    private TextBox txtQuestion = null!;
    private Label lblModeHint = null!;
    private Panel actionHost = null!;
    private Panel pnlBuzz = null!;
    private TableLayoutPanel buzzLayout = null!;
    private Label lblBuzzHint = null!;
    private Button btnBuzz = null!;
    private Panel pnlChoice = null!;
    private TableLayoutPanel choiceLayout = null!;
    private TableLayoutPanel optionGrid = null!;
    private RadioButton rdoOptionA = null!;
    private RadioButton rdoOptionB = null!;
    private RadioButton rdoOptionC = null!;
    private RadioButton rdoOptionD = null!;
    private Button btnSubmitAnswer = null!;

    private TableLayoutPanel rightLayout = null!;
    private Panel statusCard = null!;
    private TableLayoutPanel statusLayout = null!;
    private Label lblStatusTitle = null!;
    private Label lblMyStatus = null!;
    private Label lblResult = null!;
    private Label lblRoundScore = null!;
    private Label lblTotalScore = null!;
    private Label lblMyRank = null!;
    private Panel rankCard = null!;
    private TableLayoutPanel rankLayout = null!;
    private Label lblRankTitle = null!;
    private ListBox lstRank = null!;

    private Panel messageCard = null!;
    private TableLayoutPanel messageLayout = null!;
    private Label lblMessageTitle = null!;
    private TextBox txtMessages = null!;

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
        countdownTimer = new System.Windows.Forms.Timer(components);
        rootLayout = new TableLayoutPanel();
        headerLayout = new TableLayoutPanel();
        titleLayout = new TableLayoutPanel();
        lblBrand = new Label();
        lblSubtitle = new Label();
        userCard = new ThemedPanel();
        userLayout = new TableLayoutPanel();
        lblAvatar = new Label();
        lblStudentName = new Label();
        lblStudentNo = new Label();
        lblStudentScore = new Label();
        lblConnectionState = new Label();
        btnDisconnect = new Button();
        bodyLayout = new TableLayoutPanel();
        questionCard = new ThemedPanel();
        questionLayout = new TableLayoutPanel();
        lblQuestionTitle = new Label();
        chipsLayout = new TableLayoutPanel();
        lblRound = new Label();
        lblQuestionType = new Label();
        lblScore = new Label();
        lblCountdown = new Label();
        txtQuestion = new TextBox();
        lblModeHint = new Label();
        actionHost = new Panel();
        pnlBuzz = new Panel();
        buzzLayout = new TableLayoutPanel();
        lblBuzzHint = new Label();
        btnBuzz = new Button();
        pnlChoice = new Panel();
        choiceLayout = new TableLayoutPanel();
        optionGrid = new TableLayoutPanel();
        rdoOptionA = new RadioButton();
        rdoOptionB = new RadioButton();
        rdoOptionC = new RadioButton();
        rdoOptionD = new RadioButton();
        btnSubmitAnswer = new Button();
        rightLayout = new TableLayoutPanel();
        statusCard = new ThemedPanel();
        statusLayout = new TableLayoutPanel();
        lblStatusTitle = new Label();
        lblMyStatus = new Label();
        lblResult = new Label();
        lblRoundScore = new Label();
        lblTotalScore = new Label();
        lblMyRank = new Label();
        rankCard = new ThemedPanel();
        rankLayout = new TableLayoutPanel();
        lblRankTitle = new Label();
        lstRank = new ListBox();
        messageCard = new ThemedPanel();
        messageLayout = new TableLayoutPanel();
        lblMessageTitle = new Label();
        txtMessages = new TextBox();
        rootLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        titleLayout.SuspendLayout();
        userCard.SuspendLayout();
        userLayout.SuspendLayout();
        bodyLayout.SuspendLayout();
        questionCard.SuspendLayout();
        questionLayout.SuspendLayout();
        chipsLayout.SuspendLayout();
        actionHost.SuspendLayout();
        pnlBuzz.SuspendLayout();
        buzzLayout.SuspendLayout();
        pnlChoice.SuspendLayout();
        choiceLayout.SuspendLayout();
        optionGrid.SuspendLayout();
        rightLayout.SuspendLayout();
        statusCard.SuspendLayout();
        statusLayout.SuspendLayout();
        rankCard.SuspendLayout();
        rankLayout.SuspendLayout();
        messageCard.SuspendLayout();
        messageLayout.SuspendLayout();
        SuspendLayout();
        // 
        // countdownTimer
        // 
        countdownTimer.Interval = 1000;
        countdownTimer.Tick += CountdownTimer_Tick;
        // 
        // rootLayout
        // 
        rootLayout.BackColor = ClientUi.StudentCanvas;
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerLayout, 0, 0);
        rootLayout.Controls.Add(bodyLayout, 0, 1);
        rootLayout.Controls.Add(messageCard, 0, 2);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Margin = Padding.Empty;
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(24, 20, 24, 22);
        rootLayout.RowCount = 3;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 146F));
        rootLayout.Size = new Size(1300, 820);
        rootLayout.TabIndex = 0;
        // 
        // headerLayout
        // 
        headerLayout.ColumnCount = 2;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 520F));
        headerLayout.Controls.Add(titleLayout, 0, 0);
        headerLayout.Controls.Add(userCard, 1, 0);
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Location = new Point(27, 23);
        headerLayout.Name = "headerLayout";
        headerLayout.RowCount = 1;
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.Size = new Size(1246, 84);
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
        titleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        titleLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        titleLayout.Size = new Size(726, 84);
        ConfigurePageTitle(lblBrand, "课答通", 28F, ClientUi.StudentAccentDark, ContentAlignment.BottomLeft);
        ConfigurePageTitle(lblSubtitle, "学生互动答题舞台 · 看题、抢答、选择、查看结果", 11.5F, ClientUi.Muted, ContentAlignment.MiddleLeft);
        // 
        // userCard
        // 
        ConfigureCard(userCard, ClientUi.StudentAccent, 3);
        userCard.Controls.Add(userLayout);
        userCard.Location = new Point(744, 6);
        userCard.Margin = new Padding(18, 6, 0, 8);
        userCard.Size = new Size(502, 70);
        // 
        // userLayout
        // 
        userLayout.ColumnCount = 4;
        userLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
        userLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        userLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 158F));
        userLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
        userLayout.Controls.Add(lblAvatar, 0, 0);
        userLayout.Controls.Add(lblStudentName, 1, 0);
        userLayout.Controls.Add(lblStudentNo, 1, 1);
        userLayout.Controls.Add(lblStudentScore, 2, 0);
        userLayout.Controls.Add(lblConnectionState, 2, 1);
        userLayout.Controls.Add(btnDisconnect, 3, 0);
        userLayout.Dock = DockStyle.Fill;
        userLayout.Margin = Padding.Empty;
        userLayout.Name = "userLayout";
        userLayout.Padding = new Padding(12, 10, 12, 10);
        userLayout.RowCount = 2;
        userLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        userLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        ConfigureAvatar(lblAvatar, "生", ClientUi.StudentAccent);
        userLayout.SetRowSpan(lblAvatar, 2);
        ConfigureInfoLabel(lblStudentName, "lblStudentName", "学生：--", FontStyle.Bold, ClientUi.Text, ContentAlignment.MiddleLeft);
        ConfigureInfoLabel(lblStudentNo, "lblStudentNo", "学号：--", FontStyle.Regular, ClientUi.Muted, ContentAlignment.MiddleLeft);
        ConfigureInfoLabel(lblStudentScore, "lblStudentScore", "当前积分：0 分", FontStyle.Bold, ClientUi.StudentAccentDark, ContentAlignment.MiddleRight);
        ConfigureInfoLabel(lblConnectionState, "lblConnectionState", "已连接服务器", FontStyle.Regular, ClientUi.Success, ContentAlignment.MiddleRight);
        ConfigureButton(btnDisconnect, "btnDisconnect", "退出课堂", ClientUi.StudentSoft, ClientUi.StudentAccentDark, 10F);
        btnDisconnect.Dock = DockStyle.Fill;
        btnDisconnect.Margin = new Padding(8, 2, 0, 2);
        userLayout.SetRowSpan(btnDisconnect, 2);
        btnDisconnect.Click += BtnDisconnect_Click;
        // 
        // bodyLayout
        // 
        bodyLayout.ColumnCount = 2;
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
        bodyLayout.Controls.Add(questionCard, 0, 0);
        bodyLayout.Controls.Add(rightLayout, 1, 0);
        bodyLayout.Dock = DockStyle.Fill;
        bodyLayout.Location = new Point(27, 113);
        bodyLayout.Name = "bodyLayout";
        bodyLayout.RowCount = 1;
        bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        bodyLayout.Size = new Size(1246, 533);
        bodyLayout.TabIndex = 1;
        // 
        // questionCard
        // 
        ConfigureCard(questionCard, ClientUi.StudentAccent, 4);
        questionCard.Controls.Add(questionLayout);
        questionCard.Margin = new Padding(0, 0, 18, 16);
        // 
        // questionLayout
        // 
        questionLayout.ColumnCount = 1;
        questionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        questionLayout.Controls.Add(lblQuestionTitle, 0, 0);
        questionLayout.Controls.Add(chipsLayout, 0, 1);
        questionLayout.Controls.Add(txtQuestion, 0, 2);
        questionLayout.Controls.Add(lblModeHint, 0, 3);
        questionLayout.Controls.Add(actionHost, 0, 4);
        questionLayout.Dock = DockStyle.Fill;
        questionLayout.Margin = Padding.Empty;
        questionLayout.Name = "questionLayout";
        questionLayout.Padding = new Padding(24, 22, 24, 22);
        questionLayout.RowCount = 5;
        questionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        questionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        questionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        questionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        questionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        ConfigureTitle(lblQuestionTitle, "当前题目", ClientUi.StudentAccentDark);
        // 
        // chipsLayout
        // 
        chipsLayout.ColumnCount = 4;
        chipsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
        chipsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
        chipsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        chipsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        chipsLayout.Controls.Add(CreateChip("轮次", lblRound, "lblRound", ClientUi.StudentAccentDark), 0, 0);
        chipsLayout.Controls.Add(CreateChip("题型", lblQuestionType, "lblQuestionType", ClientUi.StudentAccent), 1, 0);
        chipsLayout.Controls.Add(CreateChip("分值", lblScore, "lblScore", ClientUi.Gold), 2, 0);
        chipsLayout.Controls.Add(CreateChip("倒计时", lblCountdown, "lblCountdown", ClientUi.Warning), 3, 0);
        chipsLayout.Dock = DockStyle.Fill;
        chipsLayout.Margin = new Padding(0, 0, 0, 10);
        chipsLayout.Name = "chipsLayout";
        chipsLayout.RowCount = 1;
        chipsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        // 
        // txtQuestion
        // 
        txtQuestion.BackColor = ClientUi.StudentScreen;
        txtQuestion.BorderStyle = BorderStyle.FixedSingle;
        txtQuestion.Dock = DockStyle.Fill;
        txtQuestion.Font = ClientUi.Font(17F, FontStyle.Bold);
        txtQuestion.ForeColor = ClientUi.Text;
        txtQuestion.Margin = new Padding(0, 4, 0, 12);
        txtQuestion.Multiline = true;
        txtQuestion.Name = "txtQuestion";
        txtQuestion.ReadOnly = true;
        txtQuestion.ScrollBars = ScrollBars.Vertical;
        txtQuestion.Text = "等待教师发布题目";
        // 
        // lblModeHint
        // 
        lblModeHint.Dock = DockStyle.Fill;
        lblModeHint.Font = ClientUi.Font(11F, FontStyle.Bold);
        lblModeHint.ForeColor = ClientUi.Muted;
        lblModeHint.Margin = Padding.Empty;
        lblModeHint.Name = "lblModeHint";
        lblModeHint.Text = "请点击“立即抢答”，抢答成功后起立或口头回答。";
        lblModeHint.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // actionHost
        // 
        actionHost.Controls.Add(pnlBuzz);
        actionHost.Controls.Add(pnlChoice);
        actionHost.Dock = DockStyle.Fill;
        actionHost.Margin = new Padding(0, 8, 0, 0);
        actionHost.Name = "actionHost";
        // 
        // pnlBuzz
        // 
        pnlBuzz.Controls.Add(buzzLayout);
        pnlBuzz.Dock = DockStyle.Fill;
        pnlBuzz.Name = "pnlBuzz";
        // 
        // buzzLayout
        // 
        buzzLayout.ColumnCount = 3;
        buzzLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        buzzLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
        buzzLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        buzzLayout.Controls.Add(lblBuzzHint, 1, 0);
        buzzLayout.Controls.Add(btnBuzz, 1, 1);
        buzzLayout.Dock = DockStyle.Fill;
        buzzLayout.Margin = Padding.Empty;
        buzzLayout.Name = "buzzLayout";
        buzzLayout.RowCount = 3;
        buzzLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
        buzzLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
        buzzLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
        lblBuzzHint.Dock = DockStyle.Fill;
        lblBuzzHint.Font = ClientUi.Font(10.5F);
        lblBuzzHint.ForeColor = ClientUi.Muted;
        lblBuzzHint.Margin = Padding.Empty;
        lblBuzzHint.Name = "lblBuzzHint";
        lblBuzzHint.Text = "抢答成功后请起立或口头回答，由教师判定对错";
        lblBuzzHint.TextAlign = ContentAlignment.MiddleCenter;
        ConfigureButton(btnBuzz, "btnBuzz", "立即抢答", ClientUi.StudentAccent, Color.White, 22F);
        btnBuzz.Dock = DockStyle.Fill;
        btnBuzz.Margin = Padding.Empty;
        btnBuzz.Click += BtnBuzz_Click;
        // 
        // pnlChoice
        // 
        pnlChoice.Controls.Add(choiceLayout);
        pnlChoice.Dock = DockStyle.Fill;
        pnlChoice.Name = "pnlChoice";
        pnlChoice.Visible = false;
        // 
        // choiceLayout
        // 
        choiceLayout.ColumnCount = 1;
        choiceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        choiceLayout.Controls.Add(optionGrid, 0, 0);
        choiceLayout.Controls.Add(btnSubmitAnswer, 0, 1);
        choiceLayout.Dock = DockStyle.Fill;
        choiceLayout.Margin = Padding.Empty;
        choiceLayout.Name = "choiceLayout";
        choiceLayout.RowCount = 2;
        choiceLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        choiceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        // 
        // optionGrid
        // 
        optionGrid.ColumnCount = 2;
        optionGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        optionGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        optionGrid.Controls.Add(rdoOptionA, 0, 0);
        optionGrid.Controls.Add(rdoOptionB, 1, 0);
        optionGrid.Controls.Add(rdoOptionC, 0, 1);
        optionGrid.Controls.Add(rdoOptionD, 1, 1);
        optionGrid.Dock = DockStyle.Fill;
        optionGrid.Margin = Padding.Empty;
        optionGrid.Name = "optionGrid";
        optionGrid.RowCount = 2;
        optionGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        optionGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        ConfigureOption(rdoOptionA, "rdoOptionA", "A. 等待选项");
        ConfigureOption(rdoOptionB, "rdoOptionB", "B. 等待选项");
        ConfigureOption(rdoOptionC, "rdoOptionC", "C. 等待选项");
        ConfigureOption(rdoOptionD, "rdoOptionD", "D. 等待选项");
        ConfigureButton(btnSubmitAnswer, "btnSubmitAnswer", "提交答案", ClientUi.StudentAccent, Color.White, 12.5F);
        btnSubmitAnswer.Dock = DockStyle.Fill;
        btnSubmitAnswer.Margin = new Padding(0, 10, 0, 0);
        btnSubmitAnswer.Click += BtnSubmitAnswer_Click;
        // 
        // rightLayout
        // 
        rightLayout.ColumnCount = 1;
        rightLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rightLayout.Controls.Add(statusCard, 0, 0);
        rightLayout.Controls.Add(rankCard, 0, 1);
        rightLayout.Dock = DockStyle.Fill;
        rightLayout.Location = new Point(899, 3);
        rightLayout.Name = "rightLayout";
        rightLayout.RowCount = 2;
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
        // 
        // statusCard
        // 
        ConfigureCard(statusCard, ClientUi.StudentAccent, 4);
        statusCard.Controls.Add(statusLayout);
        statusCard.Margin = new Padding(0, 0, 0, 14);
        // 
        // statusLayout
        // 
        statusLayout.ColumnCount = 1;
        statusLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        statusLayout.Controls.Add(lblStatusTitle, 0, 0);
        statusLayout.Controls.Add(lblMyStatus, 0, 1);
        statusLayout.Controls.Add(lblResult, 0, 2);
        statusLayout.Controls.Add(lblRoundScore, 0, 3);
        statusLayout.Controls.Add(lblTotalScore, 0, 4);
        statusLayout.Controls.Add(lblMyRank, 0, 5);
        statusLayout.Dock = DockStyle.Fill;
        statusLayout.Margin = Padding.Empty;
        statusLayout.Name = "statusLayout";
        statusLayout.Padding = new Padding(18, 14, 18, 14);
        statusLayout.RowCount = 6;
        statusLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        statusLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
        statusLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        statusLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        statusLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        statusLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        ConfigureTitle(lblStatusTitle, "我的状态", ClientUi.StudentAccentDark);
        lblMyStatus.BackColor = Color.FromArgb(232, 243, 255);
        lblMyStatus.BorderStyle = BorderStyle.FixedSingle;
        lblMyStatus.Dock = DockStyle.Fill;
        lblMyStatus.Font = ClientUi.Font(11.5F, FontStyle.Bold);
        lblMyStatus.ForeColor = ClientUi.StudentAccentDark;
        lblMyStatus.Margin = new Padding(0, 4, 0, 10);
        lblMyStatus.Name = "lblMyStatus";
        lblMyStatus.Padding = new Padding(12, 0, 12, 0);
        lblMyStatus.Text = "等待教师发布题目";
        lblMyStatus.TextAlign = ContentAlignment.MiddleLeft;
        ConfigureStatusLine(lblResult, "lblResult", "本轮结果：--");
        ConfigureStatusLine(lblRoundScore, "lblRoundScore", "本轮得分：--");
        ConfigureStatusLine(lblTotalScore, "lblTotalScore", "累计积分：0 分");
        lblMyRank.BackColor = ClientUi.StudentSoft;
        lblMyRank.Dock = DockStyle.Fill;
        lblMyRank.Font = ClientUi.Font(10.5F, FontStyle.Bold);
        lblMyRank.ForeColor = ClientUi.StudentAccentDark;
        lblMyRank.Margin = new Padding(0, 8, 0, 0);
        lblMyRank.Name = "lblMyRank";
        lblMyRank.Text = "我的排名：--";
        lblMyRank.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // rankCard
        // 
        ConfigureCard(rankCard, ClientUi.StudentAccent, 4);
        rankCard.Controls.Add(rankLayout);
        rankCard.Margin = Padding.Empty;
        // 
        // rankLayout
        // 
        rankLayout.ColumnCount = 1;
        rankLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rankLayout.Controls.Add(lblRankTitle, 0, 0);
        rankLayout.Controls.Add(lstRank, 0, 1);
        rankLayout.Dock = DockStyle.Fill;
        rankLayout.Margin = Padding.Empty;
        rankLayout.Name = "rankLayout";
        rankLayout.Padding = new Padding(18, 14, 18, 14);
        rankLayout.RowCount = 2;
        rankLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        rankLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        ConfigureTitle(lblRankTitle, "实时排行榜", ClientUi.StudentAccentDark);
        lstRank.BackColor = Color.White;
        lstRank.BorderStyle = BorderStyle.None;
        lstRank.Dock = DockStyle.Fill;
        lstRank.Font = ClientUi.Font(10F);
        lstRank.IntegralHeight = false;
        lstRank.Items.AddRange(new object[] { "暂无排行" });
        lstRank.Margin = Padding.Empty;
        lstRank.Name = "lstRank";
        // 
        // messageCard
        // 
        ConfigureCard(messageCard, ClientUi.StudentAccent, 4);
        messageCard.Controls.Add(messageLayout);
        messageCard.Margin = Padding.Empty;
        // 
        // messageLayout
        // 
        messageLayout.ColumnCount = 1;
        messageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        messageLayout.Controls.Add(lblMessageTitle, 0, 0);
        messageLayout.Controls.Add(txtMessages, 0, 1);
        messageLayout.Dock = DockStyle.Fill;
        messageLayout.Margin = Padding.Empty;
        messageLayout.Name = "messageLayout";
        messageLayout.Padding = new Padding(18, 12, 18, 14);
        messageLayout.RowCount = 2;
        messageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        messageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        ConfigureTitle(lblMessageTitle, "课堂消息", ClientUi.StudentAccentDark);
        txtMessages.BackColor = Color.White;
        txtMessages.BorderStyle = BorderStyle.None;
        txtMessages.Dock = DockStyle.Fill;
        txtMessages.Font = ClientUi.Font(10F);
        txtMessages.Margin = new Padding(0, 4, 0, 0);
        txtMessages.Multiline = true;
        txtMessages.Name = "txtMessages";
        txtMessages.ReadOnly = true;
        txtMessages.ScrollBars = ScrollBars.Vertical;
        txtMessages.Text = "等待课堂消息..." + Environment.NewLine;
        // 
        // StudentForm
        // 
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        AutoScroll = true;
        BackColor = ClientUi.StudentCanvas;
        ClientSize = new Size(1300, 820);
        Controls.Add(rootLayout);
        Font = ClientUi.Font(10F);
        MinimumSize = new Size(1250, 780);
        Name = "StudentForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "课堂抢答与答题互动系统 - 学生端";
        rootLayout.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        titleLayout.ResumeLayout(false);
        userCard.ResumeLayout(false);
        userLayout.ResumeLayout(false);
        bodyLayout.ResumeLayout(false);
        questionCard.ResumeLayout(false);
        questionLayout.ResumeLayout(false);
        questionLayout.PerformLayout();
        chipsLayout.ResumeLayout(false);
        actionHost.ResumeLayout(false);
        pnlBuzz.ResumeLayout(false);
        buzzLayout.ResumeLayout(false);
        pnlChoice.ResumeLayout(false);
        choiceLayout.ResumeLayout(false);
        optionGrid.ResumeLayout(false);
        rightLayout.ResumeLayout(false);
        statusCard.ResumeLayout(false);
        statusLayout.ResumeLayout(false);
        rankCard.ResumeLayout(false);
        rankLayout.ResumeLayout(false);
        messageCard.ResumeLayout(false);
        messageLayout.ResumeLayout(false);
        messageLayout.PerformLayout();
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
        label.AutoEllipsis = true;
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

    private static void ConfigureInfoLabel(Label label, string name, string text, FontStyle style, Color color, ContentAlignment align)
    {
        label.AutoEllipsis = true;
        label.Dock = DockStyle.Fill;
        label.Font = ClientUi.Font(style == FontStyle.Bold ? 10F : 9.5F, style);
        label.ForeColor = color;
        label.Margin = Padding.Empty;
        label.Name = name;
        label.Text = text;
        label.TextAlign = align;
    }

    private static void ConfigureTitle(Label label, string text, Color color)
    {
        label.AutoEllipsis = true;
        label.Dock = DockStyle.Fill;
        label.Font = ClientUi.Font(14F, FontStyle.Bold);
        label.ForeColor = color;
        label.Margin = Padding.Empty;
        label.Text = text;
        label.TextAlign = ContentAlignment.MiddleLeft;
    }

    private static Panel CreateChip(string caption, Label value, string name, Color accent)
    {
        Panel panel = new ThemedPanel();
        ConfigureCard(panel, accent, 3);
        panel.BackColor = ClientUi.StudentPanel;
        panel.Margin = new Padding(0, 0, 8, 0);

        TableLayoutPanel layout = new()
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            Padding = new Padding(12, 6, 10, 6),
            RowCount = 2
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));

        Label captionLabel = new()
        {
            Dock = DockStyle.Fill,
            Font = ClientUi.Font(8.8F, FontStyle.Bold),
            ForeColor = ClientUi.Muted,
            Text = caption,
            TextAlign = ContentAlignment.MiddleLeft
        };

        value.AutoEllipsis = true;
        value.Dock = DockStyle.Fill;
        value.Font = ClientUi.Font(11F, FontStyle.Bold);
        value.ForeColor = accent;
        value.Margin = Padding.Empty;
        value.Name = name;
        value.Text = "--";
        value.TextAlign = ContentAlignment.MiddleLeft;
        layout.Controls.Add(captionLabel, 0, 0);
        layout.Controls.Add(value, 0, 1);
        panel.Controls.Add(layout);
        return panel;
    }

    private static void ConfigureOption(RadioButton radio, string name, string text)
    {
        radio.Appearance = Appearance.Button;
        radio.AutoEllipsis = true;
        radio.BackColor = ClientUi.StudentPanel;
        radio.Dock = DockStyle.Fill;
        radio.FlatAppearance.BorderColor = ClientUi.Border;
        radio.FlatAppearance.CheckedBackColor = Color.FromArgb(219, 234, 254);
        radio.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
        radio.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 243, 255);
        radio.FlatStyle = FlatStyle.Flat;
        radio.Font = ClientUi.Font(11F, FontStyle.Bold);
        radio.ForeColor = ClientUi.Text;
        radio.Margin = new Padding(0, 0, 8, 8);
        radio.Name = name;
        radio.Padding = new Padding(12, 0, 12, 0);
        radio.Text = text;
        radio.TextAlign = ContentAlignment.MiddleLeft;
        radio.UseVisualStyleBackColor = false;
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
        button.Name = name;
        button.Text = text;
        button.UseVisualStyleBackColor = false;
    }

    private static void ConfigureStatusLine(Label label, string name, string text)
    {
        label.AutoEllipsis = true;
        label.Dock = DockStyle.Fill;
        label.Font = ClientUi.Font(10.5F);
        label.ForeColor = ClientUi.Muted;
        label.Margin = Padding.Empty;
        label.Name = name;
        label.Text = text;
        label.TextAlign = ContentAlignment.MiddleLeft;
    }
}

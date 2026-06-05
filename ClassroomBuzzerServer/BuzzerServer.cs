using System.Net;
using System.Net.Sockets;
using ClassroomBuzzerServer.Data;
using ClassroomBuzzerServer.Models;
using Microsoft.EntityFrameworkCore;

namespace ClassroomBuzzerServer;

internal sealed class BuzzerServer
{
    private readonly TcpListener _listener;
    private readonly List<ClientConnection> _clients = new();
    private readonly object _clientsLock = new();
    private readonly object _roundLock = new();

    private int _currentRoundId;
    private int _currentQuestionId;
    private ClientConnection? _firstBuzzer;
    private DateTime _firstBuzzTime;
    private RoundState _currentState = RoundState.WaitingQuestion;
    private readonly HashSet<string> _submittedStudents = new(StringComparer.OrdinalIgnoreCase);

    public BuzzerServer(IPAddress address, int port)
    {
        _listener = new TcpListener(address, port);
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _listener.Start();
        using CancellationTokenRegistration registration = cancellationToken.Register(StopListener);

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                TcpClient tcpClient = await _listener.AcceptTcpClientAsync(cancellationToken);
                ClientConnection client = new(tcpClient);
                lock (_clientsLock)
                {
                    _clients.Add(client);
                }

                Console.WriteLine($"[Connect] {tcpClient.Client.RemoteEndPoint}");
                _ = Task.Run(() => HandleClientAsync(client, cancellationToken), cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            // Normal shutdown.
        }
        catch (SocketException ex) when (cancellationToken.IsCancellationRequested)
        {
            Console.WriteLine($"[Server] Listener stopped: {ex.Message}");
        }
        catch (ObjectDisposedException)
        {
            // Listener was stopped.
        }
    }

    public void Stop()
    {
        StopListener();

        List<ClientConnection> snapshot;
        lock (_clientsLock)
        {
            snapshot = _clients.ToList();
            _clients.Clear();
        }

        foreach (ClientConnection client in snapshot)
        {
            client.Dispose();
        }
    }

    private void StopListener()
    {
        try
        {
            _listener.Stop();
        }
        catch
        {
            // Ignore shutdown races.
        }
    }

    private async Task HandleClientAsync(ClientConnection client, CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                string? message = await client.Reader.ReadLineAsync(cancellationToken);
                if (message == null)
                {
                    break;
                }

                await ProcessMessageAsync(client, message);
            }
        }
        catch (OperationCanceledException)
        {
            // Normal shutdown.
        }
        catch (IOException)
        {
            Console.WriteLine($"[Disconnect] {Describe(client)} connection lost.");
        }
        catch (ObjectDisposedException)
        {
            // Connection was closed.
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Error] {Describe(client)} {ex.Message}");
        }
        finally
        {
            await RemoveClientAsync(client);
        }
    }

    private async Task ProcessMessageAsync(ClientConnection client, string message)
    {
        Console.WriteLine($"[Recv] {message}");
        string[] parts = message.Split('|');
        string command = parts[0].TrimStart('\uFEFF').Trim();

        switch (command)
        {
            case "LOGIN":
                await HandleLoginAsync(client, parts);
                break;
            case "PUBLISH_QUESTION":
                await HandlePublishQuestionAsync(client, parts);
                break;
            case "BUZZ":
                await HandleBuzzAsync(client, parts);
                break;
            case "JUDGE":
                await HandleJudgeAsync(client, parts);
                break;
            case "SUBMIT_ANSWER":
                await HandleSubmitAnswerAsync(client, parts);
                break;
            case "FINISH_ANSWER":
                await HandleFinishAnswerAsync(client, parts);
                break;
            case "CLEAR_RECORDS":
                await HandleClearRecordsAsync(client);
                break;
            default:
                await client.SendAsync($"ERROR|Unknown command: {command}");
                break;
        }
    }

    private async Task HandleLoginAsync(ClientConnection client, string[] parts)
    {
        if (parts.Length < 5)
        {
            await client.SendAsync("LOGIN_FAIL|登录命令格式错误");
            return;
        }

        string role = parts[1].Trim();
        string userNo = parts[2].Trim();
        string name = parts[3].Trim();
        string password = parts[4].Trim();

        if (role is not ("Teacher" or "Student"))
        {
            await client.SendAsync("LOGIN_FAIL|角色必须是Teacher或Student");
            return;
        }

        if (HasEmpty(userNo, name, password))
        {
            await client.SendAsync("LOGIN_FAIL|账号、姓名、密码不能为空");
            return;
        }

        using BuzzerDbContext db = new();
        UserAccount? account = await db.UserAccounts
            .FirstOrDefaultAsync(u => u.Role == role && u.UserNo == userNo);

        if (account == null && role == "Student")
        {
            account = new UserAccount
            {
                Role = role,
                UserNo = userNo,
                UserName = name,
                Password = password,
                TotalScore = 0
            };
            db.UserAccounts.Add(account);
            await db.SaveChangesAsync();
        }
        else if (account == null)
        {
            await client.SendAsync("LOGIN_FAIL|教师账号不存在");
            return;
        }
        else if (account.Password != password)
        {
            await client.SendAsync("LOGIN_FAIL|密码错误");
            return;
        }

        account.UserName = name;
        db.LoginLogs.Add(new LoginLog
        {
            Role = role,
            UserNo = userNo,
            UserName = name,
            LoginTime = DateTime.Now,
            IpAddress = client.TcpClient.Client.RemoteEndPoint?.ToString() ?? string.Empty
        });
        await db.SaveChangesAsync();

        client.Role = role;
        client.UserNo = userNo;
        client.UserName = name;

        Console.WriteLine($"[Login] {role}: {userNo} {name}");
        if (role == "Teacher")
        {
            await client.SendAsync($"LOGIN_OK|Teacher|{name}");
            await SendRecordsAsync(client);
        }
        else
        {
            await client.SendAsync($"LOGIN_OK|Student|{name}|{account.TotalScore}");
        }

        await BroadcastOnlineListAsync();
        await BroadcastScoreRankAsync();
    }

    private async Task HandlePublishQuestionAsync(ClientConnection client, string[] parts)
    {
        if (client.Role != "Teacher")
        {
            await client.SendAsync("ERROR|无发布题目权限");
            return;
        }

        if (parts.Length < 4 || HasEmpty(parts[1], parts[2]))
        {
            await client.SendAsync("ERROR|发布题目命令格式错误");
            return;
        }

        string type = parts[1].Trim();
        string content = parts[2].Trim();
        if (ContainsProtocolSeparator(content))
        {
            await client.SendAsync("ERROR|题目不能包含|或换行符");
            return;
        }

        int score;
        Question question = new()
        {
            QuestionType = type,
            Content = content,
            CreatedTime = DateTime.Now
        };

        if (type == "QA")
        {
            if (!int.TryParse(parts[3].Trim(), out score) || score <= 0)
            {
                await client.SendAsync("ERROR|分值必须是正整数");
                return;
            }
        }
        else if (type == "CHOICE")
        {
            if (parts.Length < 9)
            {
                await client.SendAsync("ERROR|选择题命令格式错误");
                return;
            }

            string optionA = parts[3].Trim();
            string optionB = parts[4].Trim();
            string optionC = parts[5].Trim();
            string optionD = parts[6].Trim();
            string correctAnswer = parts[7].Trim().ToUpperInvariant();
            string[] options = { optionA, optionB, optionC, optionD };

            if (options.Any(HasProtocolSeparatorOrEmpty))
            {
                await client.SendAsync("ERROR|选项不能为空且不能包含|或换行符");
                return;
            }

            if (correctAnswer is not ("A" or "B" or "C" or "D"))
            {
                await client.SendAsync("ERROR|正确答案必须是A/B/C/D");
                return;
            }

            if (!int.TryParse(parts[8].Trim(), out score) || score <= 0)
            {
                await client.SendAsync("ERROR|分值必须是正整数");
                return;
            }

            question.OptionA = optionA;
            question.OptionB = optionB;
            question.OptionC = optionC;
            question.OptionD = optionD;
            question.CorrectAnswer = correctAnswer;
        }
        else
        {
            await client.SendAsync("ERROR|未知题型");
            return;
        }

        question.Score = score;
        using BuzzerDbContext db = new();
        db.Questions.Add(question);
        await db.SaveChangesAsync();

        int roundId;
        lock (_roundLock)
        {
            _currentRoundId++;
            roundId = _currentRoundId;
            _currentQuestionId = question.Id;
            _firstBuzzer = null;
            _firstBuzzTime = default;
            _submittedStudents.Clear();
            _currentState = type == "QA" ? RoundState.Buzzing : RoundState.Answering;
        }

        Console.WriteLine($"[Round] #{roundId} {type} {content} ({score})");
        await BroadcastToStudentsAsync(BuildQuestionMessage(roundId, question));
        await BroadcastToTeachersAsync(BuildQuestionPublishedMessage(roundId, question));
        await BroadcastToTeachersAsync($"BUZZ_RECORDS|{await GetRecordsTextAsync()}");
    }

    private async Task HandleBuzzAsync(ClientConnection client, string[] parts)
    {
        if (client.Role != "Student")
        {
            await client.SendAsync("ERROR|只有学生可以抢答");
            return;
        }

        if (parts.Length < 2 || !int.TryParse(parts[1], out int roundId))
        {
            await client.SendAsync("BUZZ_FAIL|0|抢答命令格式错误");
            return;
        }

        bool success = false;
        ClientConnection? winner;
        lock (_roundLock)
        {
            if (roundId == _currentRoundId &&
                _currentState == RoundState.Buzzing &&
                _firstBuzzer == null)
            {
                _firstBuzzer = client;
                _firstBuzzTime = DateTime.Now;
                _currentState = RoundState.Buzzed;
                success = true;
            }

            winner = _firstBuzzer;
        }

        if (success)
        {
            Console.WriteLine($"[Buzz] Round #{roundId}: {client.UserNo} {client.UserName}");
            await client.SendAsync($"BUZZ_OK|{roundId}|你抢答成功，请起立回答");
            await BroadcastAsync($"BUZZ_RESULT|{roundId}|{client.UserName}");
        }
        else
        {
            string reason = winner == null ? "抢答失败或本轮已结束" : $"抢答失败，{winner.UserName}已抢先";
            await client.SendAsync($"BUZZ_FAIL|{roundId}|{reason}");
        }
    }

    private async Task HandleJudgeAsync(ClientConnection client, string[] parts)
    {
        if (client.Role != "Teacher")
        {
            await client.SendAsync("ERROR|无判定权限");
            return;
        }

        if (parts.Length < 3 || !int.TryParse(parts[1], out int roundId))
        {
            await client.SendAsync("ERROR|判定命令格式错误");
            return;
        }

        string result = parts[2].Trim();
        if (result is not ("Correct" or "Wrong"))
        {
            await client.SendAsync("ERROR|判定结果必须是Correct或Wrong");
            return;
        }

        ClientConnection? winner;
        int questionId;
        DateTime buzzTime;
        lock (_roundLock)
        {
            if (roundId != _currentRoundId || _currentState != RoundState.Buzzed)
            {
                return;
            }

            winner = _firstBuzzer;
            questionId = _currentQuestionId;
            buzzTime = _firstBuzzTime;
            _currentState = RoundState.Judged;
        }

        if (winner == null)
        {
            return;
        }

        bool isCorrect = result == "Correct";
        using BuzzerDbContext db = new();
        UserAccount? student = await db.UserAccounts
            .FirstOrDefaultAsync(u => u.Role == "Student" && u.UserNo == winner.UserNo);
        Question? question = await db.Questions.FirstOrDefaultAsync(q => q.Id == questionId);
        int scoreChange = isCorrect && question != null ? question.Score : 0;

        if (student != null)
        {
            student.TotalScore += scoreChange;
        }

        db.BuzzRecords.Add(new BuzzRecord
        {
            RoundId = roundId,
            QuestionId = questionId,
            StudentNo = winner.UserNo,
            StudentName = winner.UserName,
            BuzzTime = buzzTime,
            IsCorrect = isCorrect,
            ScoreChange = scoreChange
        });
        await db.SaveChangesAsync();

        Console.WriteLine($"[Judge] Round #{roundId}: {winner.UserName} {result} {scoreChange:+#;-#;0}");
        await BroadcastAsync($"ANSWER_RESULT|{roundId}|{winner.UserName}|{result}|{scoreChange}");
        await BroadcastScoreRankAsync();
        await BroadcastRecordsAsync();
    }

    private async Task HandleSubmitAnswerAsync(ClientConnection client, string[] parts)
    {
        if (client.Role != "Student")
        {
            await client.SendAsync("ERROR|只有学生可以提交答案");
            return;
        }

        if (parts.Length < 3 || !int.TryParse(parts[1], out int roundId))
        {
            await client.SendAsync("CHOICE_RESULT|0|Wrong|0|提交答案命令格式错误");
            return;
        }

        string submitAnswer = parts[2].Trim().ToUpperInvariant();
        if (submitAnswer is not ("A" or "B" or "C" or "D"))
        {
            await client.SendAsync($"CHOICE_RESULT|{roundId}|Wrong|0|答案必须是A/B/C/D");
            return;
        }

        bool invalidRound = false;
        bool alreadySubmitted = false;
        int questionId;
        lock (_roundLock)
        {
            questionId = _currentQuestionId;
            if (roundId != _currentRoundId || _currentState != RoundState.Answering)
            {
                invalidRound = true;
            }
            else if (_submittedStudents.Contains(client.UserNo))
            {
                alreadySubmitted = true;
            }
            else
            {
                _submittedStudents.Add(client.UserNo);
            }
        }

        if (invalidRound)
        {
            await client.SendAsync($"CHOICE_RESULT|{roundId}|Wrong|0|当前不能提交答案");
            return;
        }

        if (alreadySubmitted)
        {
            await client.SendAsync($"CHOICE_RESULT|{roundId}|Repeated|0|你已经提交过答案");
            return;
        }

        using BuzzerDbContext db = new();
        Question? question = await db.Questions.FirstOrDefaultAsync(q => q.Id == questionId);
        if (question == null || question.QuestionType != "CHOICE")
        {
            await client.SendAsync($"CHOICE_RESULT|{roundId}|Wrong|0|当前题目不是选择题");
            return;
        }

        bool isCorrect = submitAnswer.Equals(question.CorrectAnswer, StringComparison.OrdinalIgnoreCase);
        int scoreChange = isCorrect ? question.Score : 0;
        UserAccount? student = await db.UserAccounts
            .FirstOrDefaultAsync(u => u.Role == "Student" && u.UserNo == client.UserNo);
        if (student != null && isCorrect)
        {
            student.TotalScore += scoreChange;
        }

        db.AnswerRecords.Add(new AnswerRecord
        {
            RoundId = roundId,
            QuestionId = questionId,
            StudentNo = client.UserNo,
            StudentName = client.UserName,
            SubmitAnswer = submitAnswer,
            IsCorrect = isCorrect,
            ScoreChange = scoreChange,
            SubmitTime = DateTime.Now
        });
        await db.SaveChangesAsync();

        string result = isCorrect ? "Correct" : "Wrong";
        Console.WriteLine($"[Choice] Round #{roundId}: {client.UserNo} {client.UserName} {submitAnswer} {result} {scoreChange:+#;-#;0}");
        await client.SendAsync($"CHOICE_RESULT|{roundId}|{result}|{scoreChange}|提交成功");
        await BroadcastToTeachersAsync($"ANSWER_DETAIL|{roundId}|{client.UserNo}|{client.UserName}|{submitAnswer}|{result}|{scoreChange}");
        await BroadcastScoreRankAsync();
    }

    private async Task HandleFinishAnswerAsync(ClientConnection client, string[] parts)
    {
        if (client.Role != "Teacher")
        {
            await client.SendAsync("ERROR|无结束作答权限");
            return;
        }

        if (parts.Length < 2 || !int.TryParse(parts[1], out int roundId))
        {
            await client.SendAsync("ERROR|结束作答命令格式错误");
            return;
        }

        bool canFinish;
        lock (_roundLock)
        {
            canFinish = roundId == _currentRoundId && _currentState == RoundState.Answering;
            if (canFinish)
            {
                _currentState = RoundState.Finished;
            }
        }

        if (!canFinish)
        {
            await client.SendAsync("ERROR|当前没有正在作答的选择题");
            return;
        }

        using BuzzerDbContext db = new();
        List<AnswerRecord> records = await db.AnswerRecords.Where(r => r.RoundId == roundId).ToListAsync();
        int submittedCount = records.Count;
        int correctCount = records.Count(r => r.IsCorrect);
        double accuracy = submittedCount == 0 ? 0 : correctCount * 100.0 / submittedCount;

        Console.WriteLine($"[Choice] Round #{roundId} finished. submitted={submittedCount}, correct={correctCount}, accuracy={accuracy:F1}%");
        await BroadcastToTeachersAsync($"ANSWER_STAT|{roundId}|{submittedCount}|{correctCount}|{accuracy:F1}%");
        await BroadcastToStudentsAsync($"ANSWER_FINISHED|{roundId}|本题作答已结束，等待下一题");
        await BroadcastScoreRankAsync();
    }

    private async Task HandleClearRecordsAsync(ClientConnection client)
    {
        if (client.Role != "Teacher")
        {
            await client.SendAsync("ERROR|无清空记录权限");
            return;
        }

        using BuzzerDbContext db = new();
        db.BuzzRecords.RemoveRange(db.BuzzRecords);
        db.AnswerRecords.RemoveRange(db.AnswerRecords);
        await db.SaveChangesAsync();
        Console.WriteLine("[Records] Records cleared.");
        await BroadcastToTeachersAsync("BUZZ_RECORDS|");
        await BroadcastScoreRankAsync();
    }

    private static string BuildQuestionMessage(int roundId, Question question)
    {
        if (question.QuestionType == "QA")
        {
            return $"QUESTION|{roundId}|{question.Id}|QA|{question.Content}|{question.Score}";
        }

        return $"QUESTION|{roundId}|{question.Id}|CHOICE|{question.Content}|{question.OptionA}|{question.OptionB}|{question.OptionC}|{question.OptionD}|{question.Score}";
    }

    private static string BuildQuestionPublishedMessage(int roundId, Question question)
    {
        if (question.QuestionType == "QA")
        {
            return $"QUESTION_PUBLISHED|{roundId}|{question.Id}|QA|{question.Content}|{question.Score}";
        }

        return $"QUESTION_PUBLISHED|{roundId}|{question.Id}|CHOICE|{question.Content}|{question.OptionA}|{question.OptionB}|{question.OptionC}|{question.OptionD}|{question.CorrectAnswer}|{question.Score}";
    }

    private async Task BroadcastOnlineListAsync()
    {
        string text;
        lock (_clientsLock)
        {
            text = string.Join(";", _clients
                .Where(c => c.IsLoggedIn)
                .Select(c => $"{c.Role}:{c.UserNo}:{c.UserName}"));
        }

        await BroadcastAsync($"ONLINE|{text}");
    }

    private async Task BroadcastScoreRankAsync()
    {
        using BuzzerDbContext db = new();
        List<UserAccount> ranks = await db.UserAccounts
            .Where(u => u.Role == "Student")
            .OrderByDescending(u => u.TotalScore)
            .ThenBy(u => u.UserNo)
            .ToListAsync();

        string text = string.Join(";", ranks.Select((u, i) => $"{i + 1}:{u.UserNo}:{u.UserName}:{u.TotalScore}"));
        await BroadcastAsync($"SCORE_RANK|{text}");
    }

    private async Task BroadcastRecordsAsync()
    {
        await BroadcastToTeachersAsync($"BUZZ_RECORDS|{await GetRecordsTextAsync()}");
    }

    private async Task SendRecordsAsync(ClientConnection client)
    {
        await client.SendAsync($"BUZZ_RECORDS|{await GetRecordsTextAsync()}");
    }

    private static async Task<string> GetRecordsTextAsync()
    {
        using BuzzerDbContext db = new();
        List<BuzzRecord> records = await db.BuzzRecords
            .OrderByDescending(r => r.Id)
            .Take(20)
            .ToListAsync();

        return string.Join(";", records.Select(r =>
            $"{r.RoundId}:{r.StudentNo}:{r.StudentName}:{(r.IsCorrect ? "Correct" : "Wrong")}:{r.ScoreChange}"));
    }

    private async Task BroadcastAsync(string message)
    {
        List<ClientConnection> snapshot;
        lock (_clientsLock)
        {
            snapshot = _clients.Where(c => c.IsLoggedIn).ToList();
        }

        await SendToManyAsync(snapshot, message);
    }

    private async Task BroadcastToStudentsAsync(string message)
    {
        List<ClientConnection> snapshot;
        lock (_clientsLock)
        {
            snapshot = _clients.Where(c => c.Role == "Student").ToList();
        }

        await SendToManyAsync(snapshot, message);
    }

    private async Task BroadcastToTeachersAsync(string message)
    {
        List<ClientConnection> snapshot;
        lock (_clientsLock)
        {
            snapshot = _clients.Where(c => c.Role == "Teacher").ToList();
        }

        await SendToManyAsync(snapshot, message);
    }

    private static async Task SendToManyAsync(IEnumerable<ClientConnection> clients, string message)
    {
        foreach (ClientConnection client in clients)
        {
            try
            {
                await client.SendAsync(message);
            }
            catch
            {
                // Stale clients are cleaned up by their receive loop.
            }
        }
    }

    private async Task RemoveClientAsync(ClientConnection client)
    {
        lock (_clientsLock)
        {
            _clients.Remove(client);
        }

        Console.WriteLine($"[Disconnect] {Describe(client)}");
        client.Dispose();
        await BroadcastOnlineListAsync();
    }

    private static string Describe(ClientConnection client)
    {
        if (client.IsLoggedIn)
        {
            return $"{client.Role}:{client.UserNo}/{client.UserName}";
        }

        return client.TcpClient.Client.RemoteEndPoint?.ToString() ?? "unknown";
    }

    private static bool HasEmpty(params string[] values)
    {
        return values.Any(string.IsNullOrWhiteSpace);
    }

    private static bool HasProtocolSeparatorOrEmpty(string value)
    {
        return string.IsNullOrWhiteSpace(value) || ContainsProtocolSeparator(value);
    }

    private static bool ContainsProtocolSeparator(string value)
    {
        return value.Contains('|') || value.Contains('\r') || value.Contains('\n');
    }

    private enum RoundState
    {
        WaitingQuestion,
        Buzzing,
        Buzzed,
        Answering,
        Judged,
        Finished
    }
}

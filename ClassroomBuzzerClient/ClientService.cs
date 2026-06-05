using System.Net.Sockets;
using System.Text;

namespace ClassroomBuzzerClient;

internal sealed class ClientService : IDisposable
{
    private static readonly Encoding NoBomUtf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    private readonly SemaphoreSlim sendLock = new(1, 1);
    private TcpClient? client;
    private StreamReader? reader;
    private StreamWriter? writer;
    private CancellationTokenSource? receiveCts;
    private Task? receiveTask;
    private bool isDisconnecting;
    private bool receiveStarted;

    public event EventHandler<ServerMessageEventArgs>? MessageReceived;
    public event EventHandler? ConnectionClosed;

    public string Role { get; private set; } = string.Empty;
    public string UserNo { get; private set; } = string.Empty;
    public string UserName { get; private set; } = string.Empty;
    public int InitialScore { get; private set; }

    public bool IsConnected => client?.Connected == true && writer != null;

    public async Task ConnectAsync(string serverIp, int port, CancellationToken cancellationToken = default)
    {
        Disconnect();

        client = new TcpClient();
        await client.ConnectAsync(serverIp, port, cancellationToken);
        NetworkStream stream = client.GetStream();
        reader = new StreamReader(stream, NoBomUtf8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
        writer = new StreamWriter(stream, NoBomUtf8, leaveOpen: true)
        {
            AutoFlush = true
        };

        isDisconnecting = false;
        receiveStarted = false;
    }

    public async Task<LoginResult> LoginAsync(
        string role,
        string userNo,
        string userName,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (reader == null || writer == null)
        {
            return LoginResult.Fail("尚未连接课堂服务");
        }

        await SendRawAsync($"LOGIN|{role}|{userNo}|{userName}|{password}", cancellationToken);

        while (!cancellationToken.IsCancellationRequested)
        {
            string? message = await reader.ReadLineAsync(cancellationToken);
            if (message == null)
            {
                return LoginResult.Fail("课堂服务已断开");
            }

            string[] parts = ProtocolText.SplitMessage(message);
            if (parts.Length == 0)
            {
                continue;
            }

            if (parts[0] == "LOGIN_OK")
            {
                Role = parts.Length >= 2 ? parts[1] : role;
                UserNo = userNo;
                UserName = parts.Length >= 3 ? parts[2] : userName;
                InitialScore = parts.Length >= 4 && int.TryParse(parts[3], out int score) ? score : 0;
                return LoginResult.Ok(Role, UserNo, UserName, InitialScore);
            }

            if (parts[0] == "LOGIN_FAIL")
            {
                string reason = parts.Length >= 2 ? parts[1] : "登录失败";
                return LoginResult.Fail(reason);
            }
        }

        return LoginResult.Fail("登录已取消");
    }

    public void StartReceiving()
    {
        if (receiveStarted || reader == null)
        {
            return;
        }

        receiveStarted = true;
        receiveCts = new CancellationTokenSource();
        receiveTask = Task.Run(() => ReceiveLoopAsync(receiveCts.Token));
    }

    public Task SendAsync(string message, CancellationToken cancellationToken = default)
    {
        return SendRawAsync(message, cancellationToken);
    }

    public void Disconnect()
    {
        isDisconnecting = true;

        try
        {
            receiveCts?.Cancel();
        }
        catch
        {
            // Ignore cancellation races during form closing.
        }

        receiveCts?.Dispose();
        receiveCts = null;
        receiveTask = null;
        receiveStarted = false;

        try
        {
            writer?.Dispose();
            reader?.Dispose();
            client?.Dispose();
        }
        catch
        {
            // Ignore dispose failures while shutting down.
        }

        writer = null;
        reader = null;
        client = null;
    }

    public void Dispose()
    {
        Disconnect();
        sendLock.Dispose();
    }

    private async Task SendRawAsync(string message, CancellationToken cancellationToken)
    {
        if (writer == null)
        {
            throw new InvalidOperationException("尚未连接课堂服务");
        }

        await sendLock.WaitAsync(cancellationToken);
        try
        {
            await writer.WriteLineAsync(message.AsMemory(), cancellationToken);
        }
        finally
        {
            sendLock.Release();
        }
    }

    private async Task ReceiveLoopAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested && reader != null)
            {
                string? message = await reader.ReadLineAsync(cancellationToken);
                if (message == null)
                {
                    break;
                }

                MessageReceived?.Invoke(this, new ServerMessageEventArgs(message));
            }
        }
        catch (OperationCanceledException)
        {
            // Normal disconnect.
        }
        catch (IOException)
        {
            // The closed event below will update the UI if this was unexpected.
        }
        catch (ObjectDisposedException)
        {
            // Normal during shutdown.
        }
        catch
        {
            // Keep the UI path simple for a course demo: report as a closed connection.
        }
        finally
        {
            if (!isDisconnecting)
            {
                ConnectionClosed?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}

internal sealed class ServerMessageEventArgs : EventArgs
{
    public ServerMessageEventArgs(string message)
    {
        Message = message;
    }

    public string Message { get; }
}

internal sealed class LoginResult
{
    private LoginResult(bool success, string role, string userNo, string userName, int score, string errorMessage)
    {
        Success = success;
        Role = role;
        UserNo = userNo;
        UserName = userName;
        InitialScore = score;
        ErrorMessage = errorMessage;
    }

    public bool Success { get; }
    public string Role { get; }
    public string UserNo { get; }
    public string UserName { get; }
    public int InitialScore { get; }
    public string ErrorMessage { get; }

    public static LoginResult Ok(string role, string userNo, string userName, int score)
    {
        return new LoginResult(true, role, userNo, userName, score, string.Empty);
    }

    public static LoginResult Fail(string reason)
    {
        return new LoginResult(false, string.Empty, string.Empty, string.Empty, 0, reason);
    }
}

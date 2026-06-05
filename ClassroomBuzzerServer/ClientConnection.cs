using System.Net.Sockets;
using System.Text;

namespace ClassroomBuzzerServer;

internal sealed class ClientConnection : IDisposable
{
    private static readonly Encoding NoBomUtf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    public ClientConnection(TcpClient tcpClient)
    {
        TcpClient = tcpClient;
        NetworkStream stream = tcpClient.GetStream();
        Reader = new StreamReader(stream, NoBomUtf8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
        Writer = new StreamWriter(stream, NoBomUtf8, leaveOpen: true)
        {
            AutoFlush = true
        };
    }

    public TcpClient TcpClient { get; }

    public StreamReader Reader { get; }

    public StreamWriter Writer { get; }

    public string Role { get; set; } = string.Empty;

    public string UserNo { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public bool IsLoggedIn => !string.IsNullOrWhiteSpace(Role) && !string.IsNullOrWhiteSpace(UserNo);

    public async Task SendAsync(string message)
    {
        await Writer.WriteLineAsync(message);
    }

    public void Dispose()
    {
        Writer.Dispose();
        Reader.Dispose();
        TcpClient.Dispose();
    }
}

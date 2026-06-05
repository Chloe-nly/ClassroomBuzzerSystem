using System.Net;
using ClassroomBuzzerServer.Data;

namespace ClassroomBuzzerServer;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        const int port = 5000;

        using CancellationTokenSource cts = new();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };

        BuzzerServer server = new(IPAddress.Any, port);
        Console.WriteLine("ClassroomBuzzerServer");
        DatabaseInitializer.Initialize();
        Console.WriteLine("[Database] ClassroomBuzzerDb is ready.");
        Console.WriteLine($"[Server] Listening on 0.0.0.0:{port}");
        Console.WriteLine("[Server] Press Ctrl+C to stop.");

        try
        {
            await server.StartAsync(cts.Token);
        }
        finally
        {
            server.Stop();
        }
    }
}

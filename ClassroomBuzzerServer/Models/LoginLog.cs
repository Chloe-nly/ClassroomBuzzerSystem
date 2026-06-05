namespace ClassroomBuzzerServer.Models;

internal sealed class LoginLog
{
    public int Id { get; set; }

    public string Role { get; set; } = string.Empty;

    public string UserNo { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public DateTime LoginTime { get; set; }

    public string IpAddress { get; set; } = string.Empty;
}

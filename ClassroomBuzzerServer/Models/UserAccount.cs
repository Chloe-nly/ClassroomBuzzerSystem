namespace ClassroomBuzzerServer.Models;

internal sealed class UserAccount
{
    public int Id { get; set; }

    public string Role { get; set; } = string.Empty;

    public string UserNo { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public int TotalScore { get; set; }
}

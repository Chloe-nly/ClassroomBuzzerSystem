namespace ClassroomBuzzerServer.Models;

internal sealed class BuzzRecord
{
    public int Id { get; set; }

    public int RoundId { get; set; }

    public int QuestionId { get; set; }

    public string StudentNo { get; set; } = string.Empty;

    public string StudentName { get; set; } = string.Empty;

    public DateTime BuzzTime { get; set; }

    public bool IsCorrect { get; set; }

    public int ScoreChange { get; set; }
}

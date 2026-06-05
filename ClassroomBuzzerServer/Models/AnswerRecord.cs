namespace ClassroomBuzzerServer.Models;

internal sealed class AnswerRecord
{
    public int Id { get; set; }

    public int RoundId { get; set; }

    public int QuestionId { get; set; }

    public string StudentNo { get; set; } = string.Empty;

    public string StudentName { get; set; } = string.Empty;

    public string SubmitAnswer { get; set; } = string.Empty;

    public bool IsCorrect { get; set; }

    public int ScoreChange { get; set; }

    public DateTime SubmitTime { get; set; }
}

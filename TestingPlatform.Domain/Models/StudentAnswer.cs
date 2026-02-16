namespace TestingPlatform.Domain.Models;

public class StudentAnswer
{
    public int Id { get; set; }
    public string? TextAnswer { get; set; }
    public bool? IsCorrect { get; set; }
    public int PointsEarned { get; set; }
    public int AttemptId { get; set; }
    public Attempt Attempt { get; set; } = null!;
    public int QuestionId { get; set; }
    public Question Question { get; set; } = null!;
    public int? AnswerId { get; set; }
    public Answer? Answer { get; set; }
}
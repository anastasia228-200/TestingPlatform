namespace TestingPlatform.Domain.Models;

public class UserAttemptAnswer
{
    public int Id { get; set; }
    public int AttemptId { get; set; }
    public Attempt Attempt { get; set; } = null!;
    public int QuestionId { get; set; }
    public Question Question { get; set; } = null!;
    public bool IsCorrect { get; set; }
    public int ScoreAwarded { get; set; }
    public List<UserSelectedOption> UserSelectedOptions { get; set; } = new();
    public UserTextAnswer? UserTextAnswer { get; set; }
}
namespace TestingPlatform.Domain.Models;

public class Answer
{
    public int Id { get; set; }
    public string Text { get; set; } = null!;
    public bool IsCorrect { get; set; }
    public int Order { get; set; }
    public int QuestionId { get; set; }
    public Question Question { get; set; } = null!;
    public List<StudentAnswer> StudentAnswers { get; set; } = new();
    public List<UserSelectedOption> UserSelectedOptions { get; set; } = new();
}
using TestingPlatform.Domain.Enums;

namespace TestingPlatform.Domain.Models;

public class Question
{
    public int Id { get; set; }
    public string Text { get; set; } = null!;
    public int Number { get; set; }
    public string Description { get; set; } = null!;
    public AnswerType AnswerType { get; set; }
    public bool IsScoring { get; set; }
    public int? MaxScore { get; set; }
    public int TestId { get; set; }
    public Test Test { get; set; } = null!;
    public List<Answer> Answers { get; set; } = new();
    public List<StudentAnswer> StudentAnswers { get; set; } = new();
}
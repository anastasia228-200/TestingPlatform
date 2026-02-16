using TestingPlatform.Domain.Enums;

namespace TestingPlatform.Requests.Question;

public class UpdateQuestionRequest
{
    public int Id { get; set; }
    public string Text { get; set; } = null!;
    public int Number { get; set; }
    public string Description { get; set; } = null!;
    public AnswerType AnswerType { get; set; }
    public bool IsScoring { get; set; }
    public int? MaxScore { get; set; }
    public int TestId { get; set; }
}
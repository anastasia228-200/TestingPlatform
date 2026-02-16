namespace TestingPlatform.Requests.Answer;

public class CreateAnswerRequest
{
    public string Text { get; set; } = null!;
    public bool IsCorrect { get; set; }
    public int Order { get; set; }
    public int QuestionId { get; set; }
}
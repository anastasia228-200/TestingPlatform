namespace TestingPlatform.Requests.Answer;

public class UpdateAnswerRequest
{
    public int Id { get; set; }
    public string Text { get; set; } = null!;
    public bool IsCorrect { get; set; }
    public int Order { get; set; }
}
namespace TestingPlatform.Application.Dtos;

public class AttemptDto
{
    public int Id { get; set; }
    public int AttemptNumber { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public bool IsCompleted { get; set; }
    public int StudentId { get; set; }
    public int TestId { get; set; }
}
namespace TestingPlatform.Domain.Models;

public class Attempt
{
    public int Id { get; set; }
    public int AttemptNumber { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? FinishedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public bool IsCompleted { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int TestId { get; set; }
    public Test Test { get; set; } = null!;
    public List<StudentAnswer> StudentAnswers { get; set; } = new();
    public List<UserAttemptAnswer> UserAttemptAnswers { get; set; } = new();
    public TestResult? TestResult { get; set; }
}
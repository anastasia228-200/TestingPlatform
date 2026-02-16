namespace TestingPlatform.Domain.Models;

public class TestResult
{
    public int Id { get; set; }
    public int TotalScore { get; set; }
    public int MaxScore { get; set; }
    public decimal Percentage { get; set; }
    public bool IsPassed { get; set; }
    public string? Comment { get; set; }
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int TestId { get; set; }
    public Test Test { get; set; } = null!;
    public int AttemptId { get; set; }
    public Attempt Attempt { get; set; } = null!;
}
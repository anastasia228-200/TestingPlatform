using TestingPlatform.Domain.Enums;

namespace TestingPlatform.Responses.Test;

public class TestForStudentResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public TestType Type { get; set; }
    public DateTime PublishedAt { get; set; }
    public DateTime Deadline { get; set; }
    public int? DurationMinutes { get; set; }
    public int? MaxAttempts { get; set; }
}
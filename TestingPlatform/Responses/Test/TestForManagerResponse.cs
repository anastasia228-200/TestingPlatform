using TestingPlatform.Domain.Enums;
using TestingPlatform.Responses.Student;

namespace TestingPlatform.Responses.Test;

public class TestForManagerResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public bool IsRepeatable { get; set; }
    public TestType Type { get; set; }
    public DateTime PublishedAt { get; set; }
    public DateTime Deadline { get; set; }
    public int? DurationMinutes { get; set; }
    public int? PassingScore { get; set; }
    public int? MaxAttempts { get; set; }
    public List<StudentForTestResponse>? Students { get; set; }
}
namespace TestingPlatform.Requests.Student;

public class UpdateStudentRequest
{
    public int Id { get; set; }
    public string Email { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string? MiddleName { get; set; }
    public string LastName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string VkProfileLink { get; set; } = null!;
}
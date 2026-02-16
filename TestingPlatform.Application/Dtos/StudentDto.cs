namespace TestingPlatform.Application.Dtos;

public class StudentDto
{
    public int Id { get; set; }
    public string Phone { get; set; } = null!;
    public string VkProfileLink { get; set; } = null!;
    public int UserId { get; set; }
    public UserDto? User { get; set; }
    public List<GroupDto>? Groups { get; set; }
}
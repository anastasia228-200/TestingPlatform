namespace TestingPlatform.Application.Dtos;

public class RefreshTokenDto
{
    public UserDto User { get; set; } = null!;
    public DateTime Expires { get; set; }
}
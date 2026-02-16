using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.Requests.Auth;

public class AuthRequest
{
    [Required]
    public string Login { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}
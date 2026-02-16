using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.Requests.Auth;

public class RefreshRequest
{
    [Required]
    public string RefreshToken { get; set; } = null!;
}
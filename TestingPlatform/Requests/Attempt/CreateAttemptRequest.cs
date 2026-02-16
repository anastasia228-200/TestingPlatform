using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.Requests.Attempt;

public class CreateAttemptRequest
{
    [Required]
    public int TestId { get; set; }
}
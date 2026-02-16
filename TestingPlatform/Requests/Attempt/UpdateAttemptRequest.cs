using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.Requests.Attempt;

public class UpdateAttemptRequest
{
    [Required]
    public int Id { get; set; }
    
    public DateTime? SubmittedAt { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.Requests.Attempt;

public class CreateStudentAnswerRequest
{
    [Required]
    public int AttemptId { get; set; }
    
    [Required]
    public int QuestionId { get; set; }
    
    public List<int>? UserSelectedOptions { get; set; }
    
    public string? UserTextAnswer { get; set; }
}
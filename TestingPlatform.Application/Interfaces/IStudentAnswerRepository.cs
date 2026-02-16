using TestingPlatform.Application.Dtos;

namespace TestingPlatform.Application.Interfaces;

public interface IStudentAnswerRepository
{
    Task CreateAsync(UserAttemptAnswerDto userAttemptAnswerDto);
}
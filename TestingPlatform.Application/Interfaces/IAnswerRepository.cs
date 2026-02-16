using TestingPlatform.Application.Dtos;

namespace TestingPlatform.Application.Interfaces;

public interface IAnswerRepository
{
    Task<IEnumerable<AnswerDto>> GetAllByQuestionIdAsync(int questionId);
    Task<AnswerDto> GetByIdAsync(int id);
    Task<int> CreateAsync(AnswerDto answerDto);
    Task UpdateAsync(AnswerDto answerDto);
    Task DeleteAsync(int id);
}
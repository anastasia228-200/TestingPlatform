using TestingPlatform.Application.Dtos;

namespace TestingPlatform.Application.Interfaces;

public interface IAttemptRepository
{
    Task<IEnumerable<AttemptDto>> GetAllAsync();
    Task<AttemptDto> GetByIdAsync(int id);
    Task<int> CreateAsync(AttemptDto attemptDto);
    Task UpdateAsync(AttemptDto attemptDto);
    Task DeleteAsync(int id);
}
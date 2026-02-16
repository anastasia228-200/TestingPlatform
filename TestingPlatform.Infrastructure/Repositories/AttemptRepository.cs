using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Data;

namespace TestingPlatform.Infrastructure.Repositories;

public class AttemptRepository : IAttemptRepository
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public AttemptRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AttemptDto>> GetAllAsync()
    {
        var attempts = await _context.Attempts
            .AsNoTracking()
            .ToListAsync();

        return _mapper.Map<IEnumerable<AttemptDto>>(attempts);
    }

    public async Task<AttemptDto> GetByIdAsync(int id)
    {
        var attempt = await _context.Attempts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        if (attempt == null)
            throw new EntityNotFoundException("Попытка не найдена.");

        return _mapper.Map<AttemptDto>(attempt);
    }

    public async Task<int> CreateAsync(AttemptDto attemptDto)
    {
        // Проверяем, сколько попыток уже было у студента для этого теста
        var existingAttempts = await _context.Attempts
            .Where(a => a.StudentId == attemptDto.StudentId && a.TestId == attemptDto.TestId)
            .CountAsync();

        var attempt = _mapper.Map<Attempt>(attemptDto);
        attempt.AttemptNumber = existingAttempts + 1;
        attempt.StartedAt = DateTime.UtcNow;

        await _context.AddAsync(attempt);
        await _context.SaveChangesAsync();

        return attempt.Id;
    }

    public async Task UpdateAsync(AttemptDto attemptDto)
    {
        var attempt = await _context.Attempts.FirstOrDefaultAsync(a => a.Id == attemptDto.Id);

        if (attempt == null)
            throw new EntityNotFoundException("Попытка не найдена.");

        attempt.FinishedAt = attemptDto.FinishedAt;
        attempt.SubmittedAt = attemptDto.SubmittedAt;
        attempt.IsCompleted = attemptDto.IsCompleted;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var attempt = await _context.Attempts.FirstOrDefaultAsync(a => a.Id == id);

        if (attempt == null)
            throw new EntityNotFoundException("Попытка не найдена.");

        _context.Attempts.Remove(attempt);
        await _context.SaveChangesAsync();
    }
}

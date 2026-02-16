using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Data;

namespace TestingPlatform.Infrastructure.Repositories;

public class AnswerRepository : IAnswerRepository
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public AnswerRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AnswerDto>> GetAllByQuestionIdAsync(int questionId)
    {
        var answers = await _context.Answers
            .Where(a => a.QuestionId == questionId)
            .OrderBy(a => a.Order)
            .AsNoTracking()
            .ToListAsync();

        return _mapper.Map<IEnumerable<AnswerDto>>(answers);
    }

    public async Task<AnswerDto> GetByIdAsync(int id)
    {
        var answer = await _context.Answers
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        if (answer == null)
            throw new EntityNotFoundException("Ответ не найден.");

        return _mapper.Map<AnswerDto>(answer);
    }

    public async Task<int> CreateAsync(AnswerDto answerDto)
    {
        var answer = _mapper.Map<Answer>(answerDto);
        await _context.AddAsync(answer);
        await _context.SaveChangesAsync();
        return answer.Id;
    }

    public async Task UpdateAsync(AnswerDto answerDto)
    {
        var answer = await _context.Answers.FirstOrDefaultAsync(a => a.Id == answerDto.Id);

        if (answer == null)
            throw new EntityNotFoundException("Ответ не найден.");

        answer.Text = answerDto.Text;
        answer.IsCorrect = answerDto.IsCorrect;
        answer.Order = answerDto.Order;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var answer = await _context.Answers.FirstOrDefaultAsync(a => a.Id == id);

        if (answer == null)
            throw new EntityNotFoundException("Ответ не найден.");

        _context.Answers.Remove(answer);
        await _context.SaveChangesAsync();
    }
}
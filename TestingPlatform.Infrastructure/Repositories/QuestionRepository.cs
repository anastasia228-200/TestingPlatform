using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Data;

namespace TestingPlatform.Infrastructure.Repositories;

public class QuestionRepository : IQuestionRepository
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<QuestionRepository> _logger;

    public QuestionRepository(AppDbContext context, IMapper mapper, ILogger<QuestionRepository> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<QuestionDto>> GetAllAsync()
    {
        _logger.LogInformation("Получен запрос на получение всех вопросов");
        var questions = await _context.Questions.AsNoTracking().ToListAsync();
        _logger.LogInformation("Из базы получено {Count} вопросов", questions.Count);
        return _mapper.Map<IEnumerable<QuestionDto>>(questions);
    }

    public async Task<QuestionDto> GetByIdAsync(int id)
    {
        _logger.LogInformation("Запрос на получение вопроса Id={QuestionId}", id);
        
        var question = await _context.Questions
            .AsNoTracking()
            .FirstOrDefaultAsync(q => q.Id == id);

        if (question == null)
            throw new EntityNotFoundException("Вопрос не найден.");

        _logger.LogInformation("Вопрос Id={QuestionId} успешно найден", id);
        return _mapper.Map<QuestionDto>(question);
    }

    public async Task<int> CreateAsync(QuestionDto questionDto)
    {
        _logger.LogInformation("Создание нового вопроса для теста TestId={TestId}", questionDto.TestId);
        var question = _mapper.Map<Question>(questionDto);

        await _context.AddAsync(question);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Вопрос успешно создан с Id={QuestionId}", question.Id);
        return question.Id;
    }

    public async Task UpdateAsync(QuestionDto questionDto)
    {
        _logger.LogInformation("Обновление вопроса Id={QuestionId}", questionDto.Id);
        
        var question = await _context.Questions.FirstOrDefaultAsync(q => q.Id == questionDto.Id);

        if (question == null)
            throw new EntityNotFoundException("Вопрос не найден.");

        question.AnswerType = questionDto.AnswerType;
        question.Text = questionDto.Text;
        question.MaxScore = questionDto.MaxScore;
        question.Description = questionDto.Description;
        question.IsScoring = questionDto.IsScoring;
        question.Number = questionDto.Number;
        question.TestId = questionDto.TestId;

        await _context.SaveChangesAsync();
        
        _logger.LogInformation("Вопрос Id={QuestionId} успешно обновлён", questionDto.Id);
    }

    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation("Удаление вопроса Id={QuestionId}", id);
        
        var question = await _context.Questions.FirstOrDefaultAsync(q => q.Id == id);

        if (question == null)
            throw new EntityNotFoundException("Вопрос не найден.");

        _context.Questions.Remove(question);
        await _context.SaveChangesAsync();
        
        _logger.LogInformation("Вопрос Id={QuestionId} успешно удалён", id);
    }
}
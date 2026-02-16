using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Enums;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Data;

namespace TestingPlatform.Infrastructure.Repositories;

public class StudentAnswerRepository : IStudentAnswerRepository
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public StudentAnswerRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task CreateAsync(UserAttemptAnswerDto userAttemptAnswerDto)
    {
        // Загружаем попытку
        var attempt = await _context.Attempts
            .Include(a => a.UserAttemptAnswers)
            .FirstOrDefaultAsync(a => a.Id == userAttemptAnswerDto.AttemptId);

        if (attempt == null)
            throw new EntityNotFoundException("Попытка не найдена.");

        // Нельзя добавлять ответы в уже сданную попытку
        if (attempt.SubmittedAt != null)
            throw new InvalidOperationException("Нельзя добавлять ответ в уже сданную попытку.");

        // Загружаем вопрос
        var question = await _context.Questions
            .Include(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == userAttemptAnswerDto.QuestionId);

        if (question == null)
            throw new EntityNotFoundException("Вопрос не найден.");

        // Создаём новую сущность UserAttemptAnswer
        var userAttemptAnswer = new UserAttemptAnswer
        {
            AttemptId = attempt.Id,
            QuestionId = question.Id,
            UserSelectedOptions = new List<UserSelectedOption>(),
            UserTextAnswer = null,
            IsCorrect = false,
            ScoreAwarded = 0
        };

        // Логика расчёта по типу ответа
        switch (question.AnswerType)
        {
            // Ответ с одним правильным вариантом
            case AnswerType.Single:
            {
                var selected = userAttemptAnswerDto.UserSelectedOptions?.FirstOrDefault();

                if (selected == 0 || selected is null)
                    throw new InvalidOperationException("Ожидается выбранный вариант ответа.");

                var selectedAnswerEntity = question.Answers.FirstOrDefault(a => a.Id == selected);
                if (selectedAnswerEntity == null)
                    throw new EntityNotFoundException("Выбранный вариант ответа не найден.");

                userAttemptAnswer.IsCorrect = selectedAnswerEntity.IsCorrect;

                if (question.IsScoring)
                {
                    var max = question.MaxScore ?? 1;
                    userAttemptAnswer.ScoreAwarded = selectedAnswerEntity.IsCorrect ? max : 0;
                }
                else
                {
                    userAttemptAnswer.ScoreAwarded = 0;
                }

                userAttemptAnswer.UserSelectedOptions.Add(new UserSelectedOption
                {
                    AnswerId = (int)selected
                });

                break;
            }

            // Ответ с несколькими правильными вариантами
            case AnswerType.Multiple:
            {
                var selectedIds = userAttemptAnswerDto.UserSelectedOptions ?? new List<int>();
                if (selectedIds.Count == 0)
                    throw new InvalidOperationException("Ожидается как минимум один выбранный вариант для множественного выбора.");

                // Набор правильных вариантов
                var correctAnswerIds = question.Answers
                    .Where(a => a.IsCorrect)
                    .Select(a => a.Id)
                    .ToHashSet();

                // Проверим, что все выбранные ответы существуют
                var allAnswerIds = question.Answers.Select(a => a.Id).ToHashSet();
                if (selectedIds.Any(id => !allAnswerIds.Contains(id)))
                    throw new EntityNotFoundException("Один или несколько выбранных вариантов не существуют в вопросе.");

                // Exact Match
                var selectedSet = selectedIds.ToHashSet();
                var isExactMatch = selectedSet.SetEquals(correctAnswerIds);

                userAttemptAnswer.IsCorrect = isExactMatch;

                if (question.IsScoring)
                {
                    var max = question.MaxScore ?? 1;
                    userAttemptAnswer.ScoreAwarded = isExactMatch ? max : 0;
                }
                else
                {
                    userAttemptAnswer.ScoreAwarded = 0;
                }

                // Создаём UserSelectedOption для каждого выбранного варианта
                foreach (var aid in selectedIds)
                {
                    userAttemptAnswer.UserSelectedOptions.Add(new UserSelectedOption
                    {
                        AnswerId = aid
                    });
                }

                break;
            }

            // Текстовый ответ
            case AnswerType.Text:
            {
                var text = userAttemptAnswerDto.UserTextAnswers?.Trim();

                userAttemptAnswer.UserTextAnswer = new UserTextAnswer
                {
                    TextAnswer = text ?? string.Empty
                };

                if (!string.IsNullOrEmpty(text))
                {
                    userAttemptAnswer.IsCorrect = true;
                    userAttemptAnswer.ScoreAwarded = question.MaxScore ?? 0;
                }
                else
                {
                    userAttemptAnswer.IsCorrect = false;
                    userAttemptAnswer.ScoreAwarded = 0;
                }

                break;
            }

            default:
                throw new NotSupportedException($"Тип ответа {question.AnswerType} не поддерживается.");
        }

        await _context.AddAsync(userAttemptAnswer);
        await _context.SaveChangesAsync();
    }
}

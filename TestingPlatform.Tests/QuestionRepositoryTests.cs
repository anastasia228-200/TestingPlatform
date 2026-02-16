using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Domain.Enums;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Data;
using TestingPlatform.Infrastructure.Repositories;
using Xunit;

namespace TestingPlatform.Tests;

public class QuestionRepositoryTests
{
    private readonly IMapper _mapper;
    private readonly ILogger<QuestionRepository> _logger;

    public QuestionRepositoryTests()
    {
        var mapperMock = new Mock<IMapper>();

        // Setup Question -> QuestionDto
        mapperMock.Setup(m => m.Map<QuestionDto>(It.IsAny<Question>()))
            .Returns<Question>(q => new QuestionDto
            {
                Id = q.Id,
                Text = q.Text,
                Number = q.Number,
                Description = q.Description,
                AnswerType = q.AnswerType,
                IsScoring = q.IsScoring,
                MaxScore = q.MaxScore,
                TestId = q.TestId
            });

        // Setup QuestionDto -> Question
        mapperMock.Setup(m => m.Map<Question>(It.IsAny<QuestionDto>()))
            .Returns<QuestionDto>(dto => new Question
            {
                Id = dto.Id,
                Text = dto.Text,
                Number = dto.Number,
                Description = dto.Description,
                AnswerType = dto.AnswerType,
                IsScoring = dto.IsScoring,
                MaxScore = dto.MaxScore,
                TestId = dto.TestId
            });

        // Setup IEnumerable<Question> -> IEnumerable<QuestionDto>
        mapperMock.Setup(m => m.Map<IEnumerable<QuestionDto>>(It.IsAny<IEnumerable<Question>>()))
            .Returns<IEnumerable<Question>>(list => list.Select(q => mapperMock.Object.Map<QuestionDto>(q)));

        _mapper = mapperMock.Object;

        var loggerMock = new Mock<ILogger<QuestionRepository>>();
        _logger = loggerMock.Object;
    }

    private AppDbContext CreateInMemoryDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllQuestions()
    {
        // Arrange
        await using var context = CreateInMemoryDb("GetAllAsync_ReturnsAllQuestions");

        var test = new Test
        {
            Id = 1,
            Title = "Test 1",
            Description = "Description",
            Type = TestType.Education,
            PublishedAt = DateTime.UtcNow,
            Deadline = DateTime.UtcNow.AddDays(7)
        };

        var questions = new List<Question>
        {
            new Question { Id = 1, TestId = 1, Test = test, Text = "Q1", Number = 1, Description = "D1", AnswerType = AnswerType.Single, IsScoring = true, MaxScore = 10 },
            new Question { Id = 2, TestId = 1, Test = test, Text = "Q2", Number = 2, Description = "D2", AnswerType = AnswerType.Multiple, IsScoring = true, MaxScore = 5 }
        };

        context.Tests.Add(test);
        context.Questions.AddRange(questions);
        await context.SaveChangesAsync();

        var repository = new QuestionRepository(context, _mapper, _logger);

        // Act
        var result = await repository.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetByIdAsync_QuestionExists_ReturnsQuestionDto()
    {
        // Arrange
        await using var context = CreateInMemoryDb("GetByIdAsync_QuestionExists");

        var test = new Test
        {
            Id = 1,
            Title = "Test 1",
            Description = "Description",
            Type = TestType.Education,
            PublishedAt = DateTime.UtcNow,
            Deadline = DateTime.UtcNow.AddDays(7)
        };

        var question = new Question
        {
            Id = 1,
            TestId = 1,
            Test = test,
            Text = "What is C#?",
            Number = 1,
            Description = "Programming language question",
            AnswerType = AnswerType.Text,
            IsScoring = true,
            MaxScore = 10
        };

        context.Tests.Add(test);
        context.Questions.Add(question);
        await context.SaveChangesAsync();

        var repository = new QuestionRepository(context, _mapper, _logger);

        // Act
        var result = await repository.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("What is C#?", result.Text);
        Assert.Equal(AnswerType.Text, result.AnswerType);
    }

    [Fact]
    public async Task GetByIdAsync_QuestionNotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        await using var context = CreateInMemoryDb("GetByIdAsync_QuestionNotFound");
        var repository = new QuestionRepository(context, _mapper, _logger);

        // Act & Assert
        await Assert.ThrowsAsync<EntityNotFoundException>(() => repository.GetByIdAsync(999));
    }

    [Fact]
    public async Task CreateAsync_AddsQuestionAndReturnsId()
    {
        // Arrange
        await using var context = CreateInMemoryDb("CreateAsync_AddsQuestion");

        var test = new Test
        {
            Id = 1,
            Title = "Test 1",
            Description = "Description",
            Type = TestType.Education,
            PublishedAt = DateTime.UtcNow,
            Deadline = DateTime.UtcNow.AddDays(7)
        };

        context.Tests.Add(test);
        await context.SaveChangesAsync();

        var repository = new QuestionRepository(context, _mapper, _logger);

        var questionDto = new QuestionDto
        {
            TestId = 1,
            Text = "New Question",
            Number = 1,
            Description = "New Description",
            AnswerType = AnswerType.Single,
            IsScoring = true,
            MaxScore = 5
        };

        // Act
        var id = await repository.CreateAsync(questionDto);

        // Assert
        Assert.True(id > 0);
        var question = await context.Questions.FirstOrDefaultAsync(q => q.Id == id);
        Assert.NotNull(question);
        Assert.Equal("New Question", question.Text);
    }

    [Fact]
    public async Task UpdateAsync_QuestionExists_UpdatesFields()
    {
        // Arrange
        await using var context = CreateInMemoryDb("UpdateAsync_QuestionExists");

        var test = new Test
        {
            Id = 1,
            Title = "Test 1",
            Description = "Description",
            Type = TestType.Education,
            PublishedAt = DateTime.UtcNow,
            Deadline = DateTime.UtcNow.AddDays(7)
        };

        var question = new Question
        {
            Id = 1,
            TestId = 1,
            Test = test,
            Text = "Old Text",
            Number = 1,
            Description = "Old Description",
            AnswerType = AnswerType.Single,
            IsScoring = false,
            MaxScore = null
        };

        context.Tests.Add(test);
        context.Questions.Add(question);
        await context.SaveChangesAsync();

        var repository = new QuestionRepository(context, _mapper, _logger);

        var updateDto = new QuestionDto
        {
            Id = 1,
            TestId = 1,
            Text = "Updated Text",
            Number = 2,
            Description = "Updated Description",
            AnswerType = AnswerType.Multiple,
            IsScoring = true,
            MaxScore = 10
        };

        // Act
        await repository.UpdateAsync(updateDto);

        // Assert
        var updated = await context.Questions.FirstAsync(q => q.Id == 1);
        Assert.Equal("Updated Text", updated.Text);
        Assert.Equal(2, updated.Number);
        Assert.Equal(AnswerType.Multiple, updated.AnswerType);
        Assert.True(updated.IsScoring);
        Assert.Equal(10, updated.MaxScore);
    }

    [Fact]
    public async Task UpdateAsync_QuestionNotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        await using var context = CreateInMemoryDb("UpdateAsync_QuestionNotFound");
        var repository = new QuestionRepository(context, _mapper, _logger);

        var updateDto = new QuestionDto
        {
            Id = 999,
            TestId = 1,
            Text = "Updated",
            Number = 1,
            Description = "Updated",
            AnswerType = AnswerType.Single
        };

        // Act & Assert
        await Assert.ThrowsAsync<EntityNotFoundException>(() => repository.UpdateAsync(updateDto));
    }

    [Fact]
    public async Task DeleteAsync_QuestionExists_DeletesQuestion()
    {
        // Arrange
        await using var context = CreateInMemoryDb("DeleteAsync_QuestionExists");

        var test = new Test
        {
            Id = 1,
            Title = "Test 1",
            Description = "Description",
            Type = TestType.Education,
            PublishedAt = DateTime.UtcNow,
            Deadline = DateTime.UtcNow.AddDays(7)
        };

        var question = new Question
        {
            Id = 1,
            TestId = 1,
            Test = test,
            Text = "Delete me",
            Number = 1,
            Description = "To be deleted",
            AnswerType = AnswerType.Single
        };

        context.Tests.Add(test);
        context.Questions.Add(question);
        await context.SaveChangesAsync();

        var repository = new QuestionRepository(context, _mapper, _logger);

        // Act
        await repository.DeleteAsync(1);

        // Assert
        var deleted = await context.Questions.FirstOrDefaultAsync(q => q.Id == 1);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task DeleteAsync_QuestionNotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        await using var context = CreateInMemoryDb("DeleteAsync_QuestionNotFound");
        var repository = new QuestionRepository(context, _mapper, _logger);

        // Act & Assert
        await Assert.ThrowsAsync<EntityNotFoundException>(() => repository.DeleteAsync(999));
    }
}

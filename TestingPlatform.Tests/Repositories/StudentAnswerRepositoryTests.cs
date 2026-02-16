using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Domain.Enums;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Data;
using TestingPlatform.Infrastructure.Repositories;
using Xunit;

namespace TestingPlatform.Tests.Repositories;

public class StudentAnswerRepositoryTests
{
    private AppDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_SingleChoice_CorrectAnswer_SetsCorrectAndAwarded()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        var test = new Test { Id = 1, Title = "Test", Description = "Test", Type = TestType.Education, PublishedAt = DateTime.UtcNow, Deadline = DateTime.UtcNow.AddDays(1) };
        var question = new Question
        {
            Id = 1,
            Text = "Question 1",
            Number = 1,
            Description = "Description",
            AnswerType = AnswerType.Single,
            IsScoring = true,
            MaxScore = 10,
            TestId = 1
        };
        var correctAnswer = new Answer { Id = 1, Text = "Correct", IsCorrect = true, Order = 1, QuestionId = 1 };
        var wrongAnswer = new Answer { Id = 2, Text = "Wrong", IsCorrect = false, Order = 2, QuestionId = 1 };
        
        var user = new User { Id = 1, Login = "test", PasswordHash = "hash", Email = "test@test.com", FirstName = "Test", LastName = "Test", Role = UserRole.Student };
        var student = new Student { Id = 1, UserId = 1, Phone = "123", VkProfileLink = "vk" };
        var attempt = new Attempt { Id = 1, AttemptNumber = 1, StudentId = 1, TestId = 1 };

        context.Tests.Add(test);
        context.Questions.Add(question);
        context.Answers.AddRange(correctAnswer, wrongAnswer);
        context.Users.Add(user);
        context.Students.Add(student);
        context.Attempts.Add(attempt);
        await context.SaveChangesAsync();

        var repository = new StudentAnswerRepository(context, null!);

        var answerDto = new UserAttemptAnswerDto
        {
            AttemptId = 1,
            QuestionId = 1,
            UserSelectedOptions = new List<int> { 1 } // Correct answer
        };

        // Act
        await repository.CreateAsync(answerDto);

        // Assert
        var savedAnswer = await context.UserAttemptAnswers.FirstOrDefaultAsync();
        Assert.NotNull(savedAnswer);
        Assert.True(savedAnswer.IsCorrect);
        Assert.Equal(10, savedAnswer.ScoreAwarded);
    }

    [Fact]
    public async Task CreateAsync_SingleChoice_WrongAnswer_SetsIncorrectAndZeroScore()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        var test = new Test { Id = 1, Title = "Test", Description = "Test", Type = TestType.Education, PublishedAt = DateTime.UtcNow, Deadline = DateTime.UtcNow.AddDays(1) };
        var question = new Question
        {
            Id = 1,
            Text = "Question 1",
            Number = 1,
            Description = "Description",
            AnswerType = AnswerType.Single,
            IsScoring = true,
            MaxScore = 10,
            TestId = 1
        };
        var correctAnswer = new Answer { Id = 1, Text = "Correct", IsCorrect = true, Order = 1, QuestionId = 1 };
        var wrongAnswer = new Answer { Id = 2, Text = "Wrong", IsCorrect = false, Order = 2, QuestionId = 1 };
        
        var user = new User { Id = 1, Login = "test", PasswordHash = "hash", Email = "test@test.com", FirstName = "Test", LastName = "Test", Role = UserRole.Student };
        var student = new Student { Id = 1, UserId = 1, Phone = "123", VkProfileLink = "vk" };
        var attempt = new Attempt { Id = 1, AttemptNumber = 1, StudentId = 1, TestId = 1 };

        context.Tests.Add(test);
        context.Questions.Add(question);
        context.Answers.AddRange(correctAnswer, wrongAnswer);
        context.Users.Add(user);
        context.Students.Add(student);
        context.Attempts.Add(attempt);
        await context.SaveChangesAsync();

        var repository = new StudentAnswerRepository(context, null!);

        var answerDto = new UserAttemptAnswerDto
        {
            AttemptId = 1,
            QuestionId = 1,
            UserSelectedOptions = new List<int> { 2 } // Wrong answer
        };

        // Act
        await repository.CreateAsync(answerDto);

        // Assert
        var savedAnswer = await context.UserAttemptAnswers.FirstOrDefaultAsync();
        Assert.NotNull(savedAnswer);
        Assert.False(savedAnswer.IsCorrect);
        Assert.Equal(0, savedAnswer.ScoreAwarded);
    }

    [Fact]
    public async Task CreateAsync_MultipleChoice_ExactMatch_SetsCorrectAndAwarded()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        var test = new Test { Id = 1, Title = "Test", Description = "Test", Type = TestType.Education, PublishedAt = DateTime.UtcNow, Deadline = DateTime.UtcNow.AddDays(1) };
        var question = new Question
        {
            Id = 1,
            Text = "Question 1",
            Number = 1,
            Description = "Description",
            AnswerType = AnswerType.Multiple,
            IsScoring = true,
            MaxScore = 15,
            TestId = 1
        };
        var answer1 = new Answer { Id = 1, Text = "Correct 1", IsCorrect = true, Order = 1, QuestionId = 1 };
        var answer2 = new Answer { Id = 2, Text = "Correct 2", IsCorrect = true, Order = 2, QuestionId = 1 };
        var answer3 = new Answer { Id = 3, Text = "Wrong", IsCorrect = false, Order = 3, QuestionId = 1 };
        
        var user = new User { Id = 1, Login = "test", PasswordHash = "hash", Email = "test@test.com", FirstName = "Test", LastName = "Test", Role = UserRole.Student };
        var student = new Student { Id = 1, UserId = 1, Phone = "123", VkProfileLink = "vk" };
        var attempt = new Attempt { Id = 1, AttemptNumber = 1, StudentId = 1, TestId = 1 };

        context.Tests.Add(test);
        context.Questions.Add(question);
        context.Answers.AddRange(answer1, answer2, answer3);
        context.Users.Add(user);
        context.Students.Add(student);
        context.Attempts.Add(attempt);
        await context.SaveChangesAsync();

        var repository = new StudentAnswerRepository(context, null!);

        var answerDto = new UserAttemptAnswerDto
        {
            AttemptId = 1,
            QuestionId = 1,
            UserSelectedOptions = new List<int> { 1, 2 } // Exact match - both correct
        };

        // Act
        await repository.CreateAsync(answerDto);

        // Assert
        var savedAnswer = await context.UserAttemptAnswers
            .Include(a => a.UserSelectedOptions)
            .FirstOrDefaultAsync();
        Assert.NotNull(savedAnswer);
        Assert.True(savedAnswer.IsCorrect);
        Assert.Equal(15, savedAnswer.ScoreAwarded);
        Assert.Equal(2, savedAnswer.UserSelectedOptions.Count);
    }

    [Fact]
    public async Task CreateAsync_MultipleChoice_PartialMatch_SetsIncorrectAndZeroScore()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        var test = new Test { Id = 1, Title = "Test", Description = "Test", Type = TestType.Education, PublishedAt = DateTime.UtcNow, Deadline = DateTime.UtcNow.AddDays(1) };
        var question = new Question
        {
            Id = 1,
            Text = "Question 1",
            Number = 1,
            Description = "Description",
            AnswerType = AnswerType.Multiple,
            IsScoring = true,
            MaxScore = 15,
            TestId = 1
        };
        var answer1 = new Answer { Id = 1, Text = "Correct 1", IsCorrect = true, Order = 1, QuestionId = 1 };
        var answer2 = new Answer { Id = 2, Text = "Correct 2", IsCorrect = true, Order = 2, QuestionId = 1 };
        var answer3 = new Answer { Id = 3, Text = "Wrong", IsCorrect = false, Order = 3, QuestionId = 1 };
        
        var user = new User { Id = 1, Login = "test", PasswordHash = "hash", Email = "test@test.com", FirstName = "Test", LastName = "Test", Role = UserRole.Student };
        var student = new Student { Id = 1, UserId = 1, Phone = "123", VkProfileLink = "vk" };
        var attempt = new Attempt { Id = 1, AttemptNumber = 1, StudentId = 1, TestId = 1 };

        context.Tests.Add(test);
        context.Questions.Add(question);
        context.Answers.AddRange(answer1, answer2, answer3);
        context.Users.Add(user);
        context.Students.Add(student);
        context.Attempts.Add(attempt);
        await context.SaveChangesAsync();

        var repository = new StudentAnswerRepository(context, null!);

        var answerDto = new UserAttemptAnswerDto
        {
            AttemptId = 1,
            QuestionId = 1,
            UserSelectedOptions = new List<int> { 1 } // Only one correct - not exact match
        };

        // Act
        await repository.CreateAsync(answerDto);

        // Assert
        var savedAnswer = await context.UserAttemptAnswers.FirstOrDefaultAsync();
        Assert.NotNull(savedAnswer);
        Assert.False(savedAnswer.IsCorrect);
        Assert.Equal(0, savedAnswer.ScoreAwarded);
    }

    [Fact]
    public async Task CreateAsync_TextAnswer_NonEmpty_SetsCorrectAndAwarded()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        var test = new Test { Id = 1, Title = "Test", Description = "Test", Type = TestType.Education, PublishedAt = DateTime.UtcNow, Deadline = DateTime.UtcNow.AddDays(1) };
        var question = new Question
        {
            Id = 1,
            Text = "Question 1",
            Number = 1,
            Description = "Description",
            AnswerType = AnswerType.Text,
            IsScoring = true,
            MaxScore = 20,
            TestId = 1
        };
        
        var user = new User { Id = 1, Login = "test", PasswordHash = "hash", Email = "test@test.com", FirstName = "Test", LastName = "Test", Role = UserRole.Student };
        var student = new Student { Id = 1, UserId = 1, Phone = "123", VkProfileLink = "vk" };
        var attempt = new Attempt { Id = 1, AttemptNumber = 1, StudentId = 1, TestId = 1 };

        context.Tests.Add(test);
        context.Questions.Add(question);
        context.Users.Add(user);
        context.Students.Add(student);
        context.Attempts.Add(attempt);
        await context.SaveChangesAsync();

        var repository = new StudentAnswerRepository(context, null!);

        var answerDto = new UserAttemptAnswerDto
        {
            AttemptId = 1,
            QuestionId = 1,
            UserTextAnswers = "This is my answer"
        };

        // Act
        await repository.CreateAsync(answerDto);

        // Assert
        var savedAnswer = await context.UserAttemptAnswers
            .Include(a => a.UserTextAnswer)
            .FirstOrDefaultAsync();
        Assert.NotNull(savedAnswer);
        Assert.True(savedAnswer.IsCorrect);
        Assert.Equal(20, savedAnswer.ScoreAwarded);
        Assert.NotNull(savedAnswer.UserTextAnswer);
        Assert.Equal("This is my answer", savedAnswer.UserTextAnswer.TextAnswer);
    }

    [Fact]
    public async Task CreateAsync_SubmittedAttempt_ThrowsInvalidOperationException()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        var test = new Test { Id = 1, Title = "Test", Description = "Test", Type = TestType.Education, PublishedAt = DateTime.UtcNow, Deadline = DateTime.UtcNow.AddDays(1) };
        var question = new Question
        {
            Id = 1,
            Text = "Question 1",
            Number = 1,
            Description = "Description",
            AnswerType = AnswerType.Single,
            IsScoring = true,
            MaxScore = 10,
            TestId = 1
        };
        var answer = new Answer { Id = 1, Text = "Answer", IsCorrect = true, Order = 1, QuestionId = 1 };
        
        var user = new User { Id = 1, Login = "test", PasswordHash = "hash", Email = "test@test.com", FirstName = "Test", LastName = "Test", Role = UserRole.Student };
        var student = new Student { Id = 1, UserId = 1, Phone = "123", VkProfileLink = "vk" };
        var attempt = new Attempt 
        { 
            Id = 1, 
            AttemptNumber = 1, 
            StudentId = 1, 
            TestId = 1,
            SubmittedAt = DateTime.UtcNow // Already submitted!
        };

        context.Tests.Add(test);
        context.Questions.Add(question);
        context.Answers.Add(answer);
        context.Users.Add(user);
        context.Students.Add(student);
        context.Attempts.Add(attempt);
        await context.SaveChangesAsync();

        var repository = new StudentAnswerRepository(context, null!);

        var answerDto = new UserAttemptAnswerDto
        {
            AttemptId = 1,
            QuestionId = 1,
            UserSelectedOptions = new List<int> { 1 }
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => repository.CreateAsync(answerDto)
        );
    }

    [Fact]
    public async Task CreateAsync_NonExistingAttempt_ThrowsEntityNotFoundException()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        var repository = new StudentAnswerRepository(context, null!);

        var answerDto = new UserAttemptAnswerDto
        {
            AttemptId = 999, // Non-existing
            QuestionId = 1,
            UserSelectedOptions = new List<int> { 1 }
        };

        // Act & Assert
        await Assert.ThrowsAsync<EntityNotFoundException>(
            () => repository.CreateAsync(answerDto)
        );
    }
}

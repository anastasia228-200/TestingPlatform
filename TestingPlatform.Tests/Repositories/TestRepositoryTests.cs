using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Domain.Enums;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Data;
using TestingPlatform.Infrastructure.Mappings;
using TestingPlatform.Infrastructure.Repositories;
using Xunit;

namespace TestingPlatform.Tests.Repositories;

public class TestRepositoryTests
{
    private readonly IMapper _mapper;

    public TestRepositoryTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<TestProfile>();
            cfg.AddProfile<StudentProfile>();
            cfg.AddProfile<UserProfile>();
            cfg.AddProfile<GroupProfile>();
            cfg.AddProfile<DirectionProfile>();
            cfg.AddProfile<CourseProfile>();
            cfg.AddProfile<ProjectProfile>();
        });
        _mapper = config.CreateMapper();
    }

    private AppDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);

        // Seed данные
        context.Projects.AddRange(
            new Project { Id = 1, Name = "КОД" },
            new Project { Id = 2, Name = "ПАЗЛ" }
        );
        context.Directions.AddRange(
            new Direction { Id = 1, Name = "Фронтенд" },
            new Direction { Id = 2, Name = "Бэкенд" }
        );
        context.Courses.AddRange(
            new Course { Id = 1, Name = "1 курс" },
            new Course { Id = 2, Name = "2 курс" }
        );
        context.SaveChanges();

        return context;
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllTests()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        context.Tests.AddRange(
            new Test
            {
                Id = 1,
                Title = "Test 1",
                Description = "Description 1",
                Type = TestType.Education,
                PublishedAt = DateTime.UtcNow,
                Deadline = DateTime.UtcNow.AddDays(7)
            },
            new Test
            {
                Id = 2,
                Title = "Test 2",
                Description = "Description 2",
                Type = TestType.Activity,
                PublishedAt = DateTime.UtcNow,
                Deadline = DateTime.UtcNow.AddDays(14)
            }
        );
        await context.SaveChangesAsync();

        var repository = new TestRepository(context, _mapper);

        // Act
        var result = await repository.GetAllAsync(null, new List<int>(), new List<int>());

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetAllAsync_FilterByPublic_ReturnsOnlyPublicTests()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        context.Tests.AddRange(
            new Test
            {
                Id = 1,
                Title = "Public Test",
                Description = "Description",
                Type = TestType.Education,
                IsPublic = true,
                PublishedAt = DateTime.UtcNow,
                Deadline = DateTime.UtcNow.AddDays(7)
            },
            new Test
            {
                Id = 2,
                Title = "Private Test",
                Description = "Description",
                Type = TestType.Education,
                IsPublic = false,
                PublishedAt = DateTime.UtcNow,
                Deadline = DateTime.UtcNow.AddDays(7)
            }
        );
        await context.SaveChangesAsync();

        var repository = new TestRepository(context, _mapper);

        // Act
        var result = await repository.GetAllAsync(true, new List<int>(), new List<int>());

        // Assert
        Assert.Single(result);
        Assert.Equal("Public Test", result.First().Title);
    }

    [Fact]
    public async Task CreateAsync_ValidTest_ReturnsTestId()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        var repository = new TestRepository(context, _mapper);

        var testDto = new TestDto
        {
            Title = "New Test",
            Description = "Test Description",
            Type = TestType.Education,
            IsRepeatable = true,
            PublishedAt = DateTime.UtcNow,
            Deadline = DateTime.UtcNow.AddDays(30),
            DurationMinutes = 60,
            PassingScore = 70,
            MaxAttempts = 3
        };

        // Act
        var id = await repository.CreateAsync(testDto);

        // Assert
        Assert.True(id > 0);
        var savedTest = await context.Tests.FindAsync(id);
        Assert.NotNull(savedTest);
        Assert.Equal("New Test", savedTest.Title);
    }

    [Fact]
    public async Task UpdateAsync_ExistingTest_UpdatesSuccessfully()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        var test = new Test
        {
            Id = 1,
            Title = "Original Title",
            Description = "Original Description",
            Type = TestType.Education,
            PublishedAt = DateTime.UtcNow,
            Deadline = DateTime.UtcNow.AddDays(7)
        };
        context.Tests.Add(test);
        await context.SaveChangesAsync();

        var repository = new TestRepository(context, _mapper);

        var testDto = new TestDto
        {
            Id = 1,
            Title = "Updated Title",
            Description = "Updated Description",
            Type = TestType.Activity,
            IsRepeatable = false,
            PublishedAt = DateTime.UtcNow,
            Deadline = DateTime.UtcNow.AddDays(14),
            DurationMinutes = 90,
            PassingScore = 80,
            MaxAttempts = 5
        };

        // Act
        await repository.UpdateAsync(testDto);

        // Assert
        var updated = await context.Tests.FindAsync(1);
        Assert.NotNull(updated);
        Assert.Equal("Updated Title", updated.Title);
        Assert.Equal(TestType.Activity, updated.Type);
        Assert.Equal(90, updated.DurationMinutes);
    }

    [Fact]
    public async Task UpdateAsync_WithStudents_AssignsStudentsToTest()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        var user = new User
        {
            Id = 1,
            Login = "student1",
            PasswordHash = "hash",
            Email = "student1@test.com",
            FirstName = "Student",
            LastName = "One",
            Role = UserRole.Student
        };
        var student = new Student
        {
            Id = 1,
            UserId = 1,
            Phone = "123",
            VkProfileLink = "vk.com/student1"
        };
        var test = new Test
        {
            Id = 1,
            Title = "Test",
            Description = "Description",
            Type = TestType.Education,
            PublishedAt = DateTime.UtcNow,
            Deadline = DateTime.UtcNow.AddDays(7)
        };

        context.Users.Add(user);
        context.Students.Add(student);
        context.Tests.Add(test);
        await context.SaveChangesAsync();

        var repository = new TestRepository(context, _mapper);

        var testDto = new TestDto
        {
            Id = 1,
            Title = "Test",
            Description = "Description",
            Type = TestType.Education,
            PublishedAt = DateTime.UtcNow,
            Deadline = DateTime.UtcNow.AddDays(7),
            Students = new List<StudentDto>
            {
                new StudentDto { Id = 1 }
            }
        };

        // Act
        await repository.UpdateAsync(testDto);

        // Assert
        var updated = await context.Tests
            .Include(t => t.Students)
            .FirstOrDefaultAsync(t => t.Id == 1);
        
        Assert.NotNull(updated);
        Assert.Single(updated.Students);
        Assert.Equal(1, updated.Students.First().Id);
    }

    [Fact]
    public async Task DeleteAsync_ExistingTest_DeletesSuccessfully()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        var test = new Test
        {
            Id = 1,
            Title = "Test to Delete",
            Description = "Description",
            Type = TestType.Education,
            PublishedAt = DateTime.UtcNow,
            Deadline = DateTime.UtcNow.AddDays(7)
        };
        context.Tests.Add(test);
        await context.SaveChangesAsync();

        var repository = new TestRepository(context, _mapper);

        // Act
        await repository.DeleteAsync(1);

        // Assert
        var deleted = await context.Tests.FindAsync(1);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingTest_ThrowsEntityNotFoundException()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        var repository = new TestRepository(context, _mapper);

        // Act & Assert
        await Assert.ThrowsAsync<EntityNotFoundException>(
            () => repository.DeleteAsync(999)
        );
    }

    [Fact]
    public async Task GetTopRecentAsync_ReturnsRecentTests()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        var now = DateTime.UtcNow;
        context.Tests.AddRange(
            new Test
            {
                Id = 1,
                Title = "Test 1",
                Description = "Description",
                Type = TestType.Education,
                PublishedAt = now.AddDays(-10),
                Deadline = now.AddDays(7)
            },
            new Test
            {
                Id = 2,
                Title = "Test 2",
                Description = "Description",
                Type = TestType.Education,
                PublishedAt = now.AddDays(-5),
                Deadline = now.AddDays(7)
            },
            new Test
            {
                Id = 3,
                Title = "Test 3",
                Description = "Description",
                Type = TestType.Education,
                PublishedAt = now.AddDays(-1),
                Deadline = now.AddDays(7)
            }
        );
        await context.SaveChangesAsync();

        var repository = new TestRepository(context, _mapper);

        // Act
        var result = await repository.GetTopRecentAsync(2);

        // Assert
        Assert.Equal(2, result.Count());
        Assert.Equal("Test 3", result.First().Title); // Most recent first
    }

    [Theory]
    [InlineData(1, 2, 3)]
    [InlineData(5, 10, 15)]
    public async Task GetTopRecentAsync_WithDifferentCounts_ReturnsCorrectNumber(
        int count1, 
        int count2, 
        int count3)
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        for (int i = 1; i <= 10; i++)
        {
            context.Tests.Add(new Test
            {
                Id = i,
                Title = $"Test {i}",
                Description = "Description",
                Type = TestType.Education,
                PublishedAt = DateTime.UtcNow.AddDays(-i),
                Deadline = DateTime.UtcNow.AddDays(7)
            });
        }
        await context.SaveChangesAsync();

        var repository = new TestRepository(context, _mapper);

        // Act & Assert
        var result1 = await repository.GetTopRecentAsync(count1);
        Assert.Equal(count1, result1.Count());

        var result2 = await repository.GetTopRecentAsync(count2);
        Assert.Equal(Math.Min(count2, 10), result2.Count());

        var result3 = await repository.GetTopRecentAsync(count3);
        Assert.Equal(Math.Min(count3, 10), result3.Count());
    }
}

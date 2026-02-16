using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Moq;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Domain.Enums;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Data;
using TestingPlatform.Infrastructure.Repositories;
using Xunit;

namespace TestingPlatform.Tests;

public class StudentRepositoryTests
{
    private readonly IMapper _mapper;

    public StudentRepositoryTests()
    {
        var mapperMock = new Mock<IMapper>();
        
        // Setup Student -> StudentDto
        mapperMock.Setup(m => m.Map<StudentDto>(It.IsAny<Student>()))
            .Returns<Student>(s => new StudentDto
            {
                Id = s.Id,
                UserId = s.UserId,
                Phone = s.Phone,
                VkProfileLink = s.VkProfileLink,
                User = s.User != null
                    ? new UserDto
                    {
                        Id = s.User.Id,
                        FirstName = s.User.FirstName,
                        LastName = s.User.LastName,
                        MiddleName = s.User.MiddleName,
                        Email = s.User.Email,
                        Login = s.User.Login,
                        Role = s.User.Role
                    }
                    : null
            });

        // Setup StudentDto -> Student
        mapperMock.Setup(m => m.Map<Student>(It.IsAny<StudentDto>()))
            .Returns<StudentDto>(dto => new Student
            {
                Phone = dto.Phone ?? "123",
                VkProfileLink = dto.VkProfileLink ?? "vk.com/default",
                User = dto.User != null
                    ? new User
                    {
                        FirstName = dto.User.FirstName ?? "Alice",
                        LastName = dto.User.LastName ?? "User",
                        Email = "test@example.com",
                        Login = "login",
                        PasswordHash = "hash"
                    }
                    : null
            });

        // Setup IEnumerable<Student> -> IEnumerable<StudentDto>
        mapperMock.Setup(m => m.Map<IEnumerable<StudentDto>>(It.IsAny<IEnumerable<Student>>()))
            .Returns<IEnumerable<Student>>(list => list.Select(s => mapperMock.Object.Map<StudentDto>(s)));

        _mapper = mapperMock.Object;
    }

    private AppDbContext CreateInMemoryDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetByIdAsync_StudentExists_ReturnsStudentDto()
    {
        // Arrange
        await using var context = CreateInMemoryDb("GetByIdAsync_StudentExists");
        
        var user = new User
        {
            Id = 1,
            FirstName = "Ivan",
            LastName = "Ivanov",
            Email = "ivan@example.com",
            Login = "ivan",
            PasswordHash = "hash123",
            Role = UserRole.Student
        };
        
        var student = new Student
        {
            Id = 1,
            UserId = 1,
            User = user,
            Phone = "89991234567",
            VkProfileLink = "vk.com/ivan"
        };

        context.Users.Add(user);
        context.Students.Add(student);
        await context.SaveChangesAsync();

        var repository = new StudentRepository(context, _mapper);

        // Act
        var result = await repository.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Ivan", result.User!.FirstName);
        Assert.Equal("89991234567", result.Phone);
    }

    [Fact]
    public async Task GetByIdAsync_StudentNotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        await using var context = CreateInMemoryDb("GetByIdAsync_StudentNotFound");
        var repository = new StudentRepository(context, _mapper);

        // Act & Assert
        await Assert.ThrowsAsync<EntityNotFoundException>(() => repository.GetByIdAsync(999));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllStudents()
    {
        // Arrange
        await using var context = CreateInMemoryDb("GetAllAsync_ReturnsAllStudents");

        var users = new List<User>
        {
            new User { Id = 1, FirstName = "Alice", LastName = "Brown", Email = "alice@example.com", Login = "alice", PasswordHash = "hash", Role = UserRole.Student },
            new User { Id = 2, FirstName = "Bob", LastName = "Smith", Email = "bob@example.com", Login = "bob", PasswordHash = "hash", Role = UserRole.Student }
        };

        var students = new List<Student>
        {
            new Student { Id = 1, UserId = 1, User = users[0], Phone = "111", VkProfileLink = "vk.com/alice" },
            new Student { Id = 2, UserId = 2, User = users[1], Phone = "222", VkProfileLink = "vk.com/bob" }
        };

        context.Users.AddRange(users);
        context.Students.AddRange(students);
        await context.SaveChangesAsync();

        var repository = new StudentRepository(context, _mapper);

        // Act
        var result = await repository.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task CreateAsync_AddsStudentAndReturnsId()
    {
        // Arrange
        await using var context = CreateInMemoryDb("CreateAsync_AddsStudent");
        var repository = new StudentRepository(context, _mapper);

        var studentDto = new StudentDto
        {
            Phone = "89991234567",
            VkProfileLink = "vk.com/test",
            User = new UserDto
            {
                Login = "testuser",
                Email = "test@example.com",
                FirstName = "Test",
                LastName = "User",
                Role = UserRole.Student
            }
        };

        // Act
        var id = await repository.CreateAsync(studentDto, "password123");

        // Assert
        Assert.True(id > 0);
        var student = await context.Students.FirstOrDefaultAsync(s => s.Id == id);
        Assert.NotNull(student);
        Assert.Equal("89991234567", student.Phone);
    }

    [Fact]
    public async Task UpdateAsync_StudentExists_UpdatesFieldsAndSaves()
    {
        // Arrange
        await using var context = CreateInMemoryDb("UpdateAsync_StudentExists");

        var user = new User
        {
            Id = 1,
            FirstName = "Old",
            LastName = "Name",
            Email = "old@example.com",
            Login = "oldlogin",
            PasswordHash = "hash",
            Role = UserRole.Student
        };

        var student = new Student
        {
            Id = 1,
            UserId = 1,
            User = user,
            Phone = "111",
            VkProfileLink = "vk.com/old"
        };

        context.Users.Add(user);
        context.Students.Add(student);
        await context.SaveChangesAsync();

        var repository = new StudentRepository(context, _mapper);

        var updateDto = new StudentDto
        {
            Id = 1,
            Phone = "999",
            VkProfileLink = "vk.com/new",
            User = new UserDto
            {
                Email = "new@example.com",
                FirstName = "New",
                LastName = "Name"
            }
        };

        // Act
        await repository.UpdateAsync(updateDto);

        // Assert
        var updated = await context.Students.Include(s => s.User).FirstAsync(s => s.Id == 1);
        Assert.Equal("999", updated.Phone);
        Assert.Equal("vk.com/new", updated.VkProfileLink);
        Assert.Equal("new@example.com", updated.User.Email);
        Assert.Equal("New", updated.User.FirstName);
    }

    [Fact]
    public async Task UpdateAsync_StudentNotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        await using var context = CreateInMemoryDb("UpdateAsync_StudentNotFound");
        var repository = new StudentRepository(context, _mapper);

        var updateDto = new StudentDto
        {
            Id = 999,
            Phone = "999",
            VkProfileLink = "vk.com/test"
        };

        // Act & Assert
        await Assert.ThrowsAsync<EntityNotFoundException>(() => repository.UpdateAsync(updateDto));
    }

    [Fact]
    public async Task DeleteAsync_StudentExists_DeletesUserAndSaves()
    {
        // Arrange
        await using var context = CreateInMemoryDb("DeleteAsync_StudentExists");

        var user = new User
        {
            Id = 1,
            FirstName = "Delete",
            LastName = "Me",
            Email = "delete@example.com",
            Login = "deleteme",
            PasswordHash = "hash",
            Role = UserRole.Student
        };

        var student = new Student
        {
            Id = 1,
            UserId = 1,
            User = user,
            Phone = "111",
            VkProfileLink = "vk.com/delete"
        };

        context.Users.Add(user);
        context.Students.Add(student);
        await context.SaveChangesAsync();

        var repository = new StudentRepository(context, _mapper);

        // Act
        await repository.DeleteAsync(1);

        // Assert
        var deletedStudent = await context.Students.FirstOrDefaultAsync(s => s.Id == 1);
        var deletedUser = await context.Users.FirstOrDefaultAsync(u => u.Id == 1);
        Assert.Null(deletedStudent);
        Assert.Null(deletedUser);
    }

    [Fact]
    public async Task DeleteAsync_StudentNotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        await using var context = CreateInMemoryDb("DeleteAsync_StudentNotFound");
        var repository = new StudentRepository(context, _mapper);

        // Act & Assert
        await Assert.ThrowsAsync<EntityNotFoundException>(() => repository.DeleteAsync(999));
    }
}

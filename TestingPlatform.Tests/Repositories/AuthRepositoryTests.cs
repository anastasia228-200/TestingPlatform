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

public class AuthRepositoryTests
{
    private readonly IMapper _mapper;

    public AuthRepositoryTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<UserProfile>();
        });
        _mapper = config.CreateMapper();
    }

    private AppDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task AuthorizeUser_ValidCredentials_ReturnsUserDto()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("SecurePass123");
        var user = new User
        {
            Id = 1,
            Login = "testuser",
            PasswordHash = passwordHash,
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Student
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var repository = new AuthRepository(context, _mapper);

        var loginDto = new UserLoginDto
        {
            Login = "testuser",
            Password = "SecurePass123"
        };

        // Act
        var result = await repository.AuthorizeUser(loginDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("testuser", result.Login);
        Assert.Equal("test@example.com", result.Email);
        Assert.Equal(UserRole.Student, result.Role);
    }

    [Fact]
    public async Task AuthorizeUser_WrongPassword_ThrowsArgumentException()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("SecurePass123");
        var user = new User
        {
            Id = 1,
            Login = "testuser",
            PasswordHash = passwordHash,
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Student
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var repository = new AuthRepository(context, _mapper);

        var loginDto = new UserLoginDto
        {
            Login = "testuser",
            Password = "WrongPassword"
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => repository.AuthorizeUser(loginDto)
        );
    }

    [Fact]
    public async Task AuthorizeUser_NonExistingUser_ThrowsEntityNotFoundException()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        var repository = new AuthRepository(context, _mapper);

        var loginDto = new UserLoginDto
        {
            Login = "nonexisting",
            Password = "AnyPassword"
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(
            () => repository.AuthorizeUser(loginDto)
        );
        
        Assert.Contains("nonexisting", exception.Message);
    }

    [Theory]
    [InlineData("user1", "Pass123!", "user1@test.com")]
    [InlineData("admin", "AdminPass456", "admin@test.com")]
    [InlineData("student1", "StudentP@ss", "student@test.com")]
    public async Task AuthorizeUser_DifferentUsers_WorksCorrectly(
        string login, 
        string password, 
        string email)
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
        var user = new User
        {
            Id = 1,
            Login = login,
            PasswordHash = passwordHash,
            Email = email,
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Student
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var repository = new AuthRepository(context, _mapper);

        var loginDto = new UserLoginDto
        {
            Login = login,
            Password = password
        };

        // Act
        var result = await repository.AuthorizeUser(loginDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(login, result.Login);
        Assert.Equal(email, result.Email);
    }

    [Fact]
    public async Task AuthorizeUser_CaseSensitiveLogin_ThrowsEntityNotFoundException()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("Password123");
        var user = new User
        {
            Id = 1,
            Login = "TestUser",
            PasswordHash = passwordHash,
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Student
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var repository = new AuthRepository(context, _mapper);

        var loginDto = new UserLoginDto
        {
            Login = "testuser", // Different case
            Password = "Password123"
        };

        // Act & Assert
        await Assert.ThrowsAsync<EntityNotFoundException>(
            () => repository.AuthorizeUser(loginDto)
        );
    }

    [Fact]
    public async Task AuthorizeUser_EmptyPassword_ThrowsArgumentException()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("ValidPassword");
        var user = new User
        {
            Id = 1,
            Login = "testuser",
            PasswordHash = passwordHash,
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Student
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var repository = new AuthRepository(context, _mapper);

        var loginDto = new UserLoginDto
        {
            Login = "testuser",
            Password = ""
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => repository.AuthorizeUser(loginDto)
        );
    }
}

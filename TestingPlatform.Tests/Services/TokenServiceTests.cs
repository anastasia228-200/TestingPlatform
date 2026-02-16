using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using TestingPlatform.Domain.Enums;
using TestingPlatform.Responses.Auth;
using TestingPlatform.Services;
using TestingPlatform.Settings;
using Xunit;

namespace TestingPlatform.Tests.Services;

public class TokenServiceTests
{
    private readonly JwtSettings _jwtSettings;
    private readonly ITokenService _tokenService;

    public TokenServiceTests()
    {
        _jwtSettings = new JwtSettings
        {
            Key = "YourSuperSecretKeyThatIsAtLeast32CharactersLongForJWT!",
            Issuer = "TestingPlatform",
            Audience = "TestingPlatform",
            AccessTokenMinutes = 60,
            RefreshTokenDays = 7
        };

        var options = Options.Create(_jwtSettings);
        _tokenService = new TokenService(options);
    }

    [Fact]
    public void CreateAccessToken_ValidAuthResponse_ReturnsValidJwtToken()
    {
        // Arrange
        var authResponse = new AuthResponse
        {
            Id = 1,
            Login = "testuser",
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Student,
            StudentId = 1
        };

        // Act
        var token = _tokenService.CreateAccessToken(authResponse);

        // Assert
        Assert.NotNull(token);
        Assert.NotEmpty(token);

        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        Assert.Equal(_jwtSettings.Issuer, jwtToken.Issuer);
        Assert.Contains(jwtToken.Audiences, a => a == _jwtSettings.Audience);
        
        var nameClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name);
        Assert.NotNull(nameClaim);
        Assert.Equal("testuser", nameClaim.Value);

        var roleClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
        Assert.NotNull(roleClaim);
        Assert.Equal("Student", roleClaim.Value);
    }

    [Fact]
    public void CreateAccessToken_ManagerRole_SetsCorrectRoleClaim()
    {
        // Arrange
        var authResponse = new AuthResponse
        {
            Id = 1,
            Login = "manager",
            Email = "manager@example.com",
            FirstName = "Manager",
            LastName = "User",
            Role = UserRole.Manager,
            StudentId = null
        };

        // Act
        var token = _tokenService.CreateAccessToken(authResponse);

        // Assert
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        var roleClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
        Assert.NotNull(roleClaim);
        Assert.Equal("Manager", roleClaim.Value);
    }

    [Fact]
    public void CreateAccessToken_IncludesStudentIdClaim()
    {
        // Arrange
        var authResponse = new AuthResponse
        {
            Id = 1,
            Login = "student",
            Email = "student@example.com",
            FirstName = "Student",
            LastName = "User",
            Role = UserRole.Student,
            StudentId = 42
        };

        // Act
        var token = _tokenService.CreateAccessToken(authResponse);

        // Assert
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        var studentIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "StudentId");
        Assert.NotNull(studentIdClaim);
        Assert.Equal("42", studentIdClaim.Value);
    }

    [Fact]
    public void CreateRefreshToken_ReturnsBase64String()
    {
        // Act
        var token = _tokenService.CreateRefreshToken();

        // Assert
        Assert.NotNull(token);
        Assert.NotEmpty(token);

        // Verify it's valid base64
        var bytes = Convert.FromBase64String(token);
        Assert.Equal(32, bytes.Length);
    }

    [Fact]
    public void CreateRefreshToken_GeneratesUniqueTokens()
    {
        // Act
        var token1 = _tokenService.CreateRefreshToken();
        var token2 = _tokenService.CreateRefreshToken();

        // Assert
        Assert.NotEqual(token1, token2);
    }

    [Theory]
    [InlineData("testuser1", "test1@example.com")]
    [InlineData("testuser2", "test2@example.com")]
    [InlineData("admin", "admin@example.com")]
    public void CreateAccessToken_DifferentUsers_GeneratesDifferentTokens(string login, string email)
    {
        // Arrange
        var authResponse = new AuthResponse
        {
            Id = 1,
            Login = login,
            Email = email,
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Student,
            StudentId = 1
        };

        // Act
        var token = _tokenService.CreateAccessToken(authResponse);

        // Assert
        Assert.NotNull(token);
        
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);
        
        var nameClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name);
        Assert.Equal(login, nameClaim?.Value);
    }
}

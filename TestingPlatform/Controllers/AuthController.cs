using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Requests.Auth;
using TestingPlatform.Responses.Auth;
using TestingPlatform.Services;
using TestingPlatform.Settings;

namespace TestingPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthRepository _authRepository;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IMapper _mapper;
    private readonly JwtSettings _jwtSettings;

    public AuthController(
        IAuthRepository authRepository,
        ITokenService tokenService,
        IRefreshTokenRepository refreshTokenRepository,
        IMapper mapper,
        IOptions<JwtSettings> jwtSettings)
    {
        _authRepository = authRepository;
        _tokenService = tokenService;
        _refreshTokenRepository = refreshTokenRepository;
        _mapper = mapper;
        _jwtSettings = jwtSettings.Value;
    }

    /// <summary>
    /// Авторизация пользователя
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AuthRequest request)
    {
        try
        {
            var userLoginDto = _mapper.Map<Application.Dtos.UserLoginDto>(request);
            var user = await _authRepository.AuthorizeUser(userLoginDto);
            var response = _mapper.Map<AuthResponse>(user);

            // Создаем токены
            var accessToken = _tokenService.CreateAccessToken(response);
            var refreshToken = _tokenService.CreateRefreshToken();

            // Сохраняем refresh token в БД
            var expires = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenDays);
            await _refreshTokenRepository.SaveRefreshTokenAsync(user.Id, refreshToken, expires);

            // Устанавливаем refresh token в cookie
            Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = expires
            });

            return Ok(new TokenResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            });
        }
        catch (Application.Exceptions.EntityNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Обновление токена
    /// </summary>
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        try
        {
            var tokenDto = await _refreshTokenRepository.RevokeTokenAsync(request.RefreshToken);
            var response = _mapper.Map<AuthResponse>(tokenDto.User);

            // Создаем новые токены
            var accessToken = _tokenService.CreateAccessToken(response);
            var newRefreshToken = _tokenService.CreateRefreshToken();

            // Сохраняем новый refresh token
            var expires = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenDays);
            await _refreshTokenRepository.SaveRefreshTokenAsync(tokenDto.User.Id, newRefreshToken, expires);

            return Ok(new TokenResponse
            {
                AccessToken = accessToken,
                RefreshToken = newRefreshToken
            });
        }
        catch (Application.Exceptions.EntityNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Выход из системы
    /// </summary>
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        try
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if (!string.IsNullOrEmpty(refreshToken))
            {
                await _refreshTokenRepository.RevokeTokenAsync(refreshToken);
            }
            Response.Cookies.Delete("refreshToken");
            return NoContent();
        }
        catch (Exception)
        {
            // Даже если токен не найден, считаем выход успешным
            Response.Cookies.Delete("refreshToken");
            return NoContent();
        }
    }
}

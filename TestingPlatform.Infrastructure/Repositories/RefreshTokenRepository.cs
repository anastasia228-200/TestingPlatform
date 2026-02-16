using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Data;

namespace TestingPlatform.Infrastructure.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public RefreshTokenRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task SaveRefreshTokenAsync(int userId, string tokenRaw, DateTime expiresAt)
    {
        var hash = HashRefreshToken(tokenRaw);
        var entity = new RefreshToken
        {
            UserId = userId,
            TokenHash = hash,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = expiresAt,
        };

        _context.RefreshTokens.Add(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<RefreshTokenDto> RevokeTokenAsync(string tokenRaw)
    {
        var hash = HashRefreshToken(tokenRaw);

        var refreshToken = await _context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.TokenHash == hash);

        if (refreshToken == null)
            throw new EntityNotFoundException("Токен не найден.");

        refreshToken.RevokedAt = DateTime.UtcNow;
        _context.RefreshTokens.Update(refreshToken);
        await _context.SaveChangesAsync();

        return new RefreshTokenDto 
        { 
            User = _mapper.Map<UserDto>(refreshToken.User), 
            Expires = refreshToken.ExpiresAt 
        };
    }

    private static string HashRefreshToken(string token)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(token);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}

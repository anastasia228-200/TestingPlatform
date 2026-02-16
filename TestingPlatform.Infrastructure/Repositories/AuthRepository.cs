using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Infrastructure.Data;

namespace TestingPlatform.Infrastructure.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public AuthRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<UserDto> AuthorizeUser(UserLoginDto userLoginDto)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Login == userLoginDto.Login);

        if (user == null)
            throw new EntityNotFoundException($"Пользователь {userLoginDto.Login} не найден.");

        if (!BCrypt.Net.BCrypt.Verify(userLoginDto.Password, user.PasswordHash))
            throw new ArgumentException("Введен неверный пароль.");

        return _mapper.Map<UserDto>(user);
    }
}

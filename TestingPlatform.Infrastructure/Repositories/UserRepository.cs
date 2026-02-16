using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Data;

namespace TestingPlatform.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public UserRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public List<UserDto> GetAll()
    {
        var users = _context.Users.AsNoTracking().ToList();
        return _mapper.Map<List<UserDto>>(users);
    }

    public UserDto GetById(int id)
    {
        var user = _context.Users.AsNoTracking().FirstOrDefault(u => u.Id == id);

        if (user == null)
            throw new EntityNotFoundException("Пользователь не найден.");

        return _mapper.Map<UserDto>(user);
    }

    public int Create(UserDto userDto)
    {
        var user = _mapper.Map<User>(userDto);
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword("temp_password");
        
        _context.Add(user);
        _context.SaveChanges();

        return user.Id;
    }

    public void Update(UserDto userDto)
    {
        var user = _context.Users.FirstOrDefault(u => u.Id == userDto.Id);

        if (user == null)
            throw new EntityNotFoundException("Пользователь не найден.");

        user.Login = userDto.Login;
        user.Email = userDto.Email;
        user.FirstName = userDto.FirstName;
        user.MiddleName = userDto.MiddleName;
        user.LastName = userDto.LastName;
        user.Role = userDto.Role;

        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var user = _context.Users.FirstOrDefault(u => u.Id == id);

        if (user == null)
            throw new EntityNotFoundException("Пользователь не найден.");

        _context.Users.Remove(user);
        _context.SaveChanges();
    }
}
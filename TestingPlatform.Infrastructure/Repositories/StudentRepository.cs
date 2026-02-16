using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Enums;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Data;

namespace TestingPlatform.Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public StudentRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<StudentDto>> GetAllAsync()
    {
        var students = await _context.Students
            .Include(s => s.User)
            .Include(s => s.Groups)
                .ThenInclude(g => g.Direction)
            .Include(s => s.Groups)
                .ThenInclude(g => g.Course)
            .Include(s => s.Groups)
                .ThenInclude(g => g.Project)
            .AsNoTracking()
            .ToListAsync();

        return _mapper.Map<IEnumerable<StudentDto>>(students);
    }

    public async Task<StudentDto> GetByIdAsync(int id)
    {
        var student = await _context.Students
            .Include(s => s.User)
            .Include(s => s.Groups)
                .ThenInclude(g => g.Direction)
            .Include(s => s.Groups)
                .ThenInclude(g => g.Course)
            .Include(s => s.Groups)
                .ThenInclude(g => g.Project)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null)
            throw new EntityNotFoundException("Студент не найден.");

        return _mapper.Map<StudentDto>(student);
    }

    public async Task<int> CreateAsync(StudentDto studentDto, string password)
    {
        // Проверка на уникальность email
        var emailExists = await _context.Users.AnyAsync(u => u.Email == studentDto.User!.Email);
        if (emailExists)
            throw new ValidationException("Пользователь с таким email уже существует.");

        // Проверка на уникальность login
        var loginExists = await _context.Users.AnyAsync(u => u.Login == studentDto.User!.Login);
        if (loginExists)
            throw new ValidationException("Пользователь с таким логином уже существует.");

        // Создание пользователя
        var user = new User
        {
            Login = studentDto.User!.Login,
            Email = studentDto.User.Email,
            FirstName = studentDto.User.FirstName,
            MiddleName = studentDto.User.MiddleName,
            LastName = studentDto.User.LastName,
            Role = UserRole.Student,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            CreatedAt = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Создание студента
        var student = new Student
        {
            UserId = user.Id,
            Phone = studentDto.Phone,
            VkProfileLink = studentDto.VkProfileLink
        };

        await _context.Students.AddAsync(student);
        await _context.SaveChangesAsync();

        return student.Id;
    }

    public async Task UpdateAsync(StudentDto studentDto)
    {
        var student = await _context.Students
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == studentDto.Id);

        if (student == null)
            throw new EntityNotFoundException("Студент не найден.");

        // Проверка на уникальность email (кроме текущего)
        var emailInUse = await _context.Users
            .AnyAsync(u => u.Email == studentDto.User!.Email && u.Id != student.UserId);
        if (emailInUse)
            throw new ValidationException("Пользователь с таким email уже существует.");

        // Обновление данных пользователя
        student.User.Email = studentDto.User!.Email;
        student.User.FirstName = studentDto.User.FirstName;
        student.User.MiddleName = studentDto.User.MiddleName;
        student.User.LastName = studentDto.User.LastName;

        // Обновление данных студента
        student.Phone = studentDto.Phone;
        student.VkProfileLink = studentDto.VkProfileLink;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var student = await _context.Students
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null)
            throw new EntityNotFoundException("Студент не найден.");

        _context.Students.Remove(student);
        _context.Users.Remove(student.User);
        await _context.SaveChangesAsync();
    }
}
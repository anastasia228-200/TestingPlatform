using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Data;

namespace TestingPlatform.Infrastructure.Repositories;

public class TestRepository : ITestRepository
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public TestRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TestDto>> GetAllAsync(bool? isPublic, List<int> groupIds, List<int> studentIds)
    {
        var tests = _context.Tests
            .OrderByDescending(t => t.PublishedAt)
            .ThenBy(t => t.Title)
            .AsNoTracking()
            .AsQueryable();

        if (isPublic is not null)
            tests = tests.Where(t => t.IsPublic == isPublic);

        if (groupIds.Any())
            tests = tests.Where(t => t.Groups.Any(g => groupIds.Contains(g.Id)));

        if (studentIds.Any())
            tests = tests.Where(t => t.Students.Any(s => studentIds.Contains(s.Id)));

        return _mapper.Map<IEnumerable<TestDto>>(await tests.ToListAsync());
    }

    public async Task<IEnumerable<TestDto>> GetAllForStudent(int studentId)
    {
        var tests = await _context.Tests
            .Where(t => t.IsPublic)
            .Where(t =>
                t.Students.Any(s => s.Id == studentId)
                || t.Courses.Any(c => c.Groups.Any(g => g.Students.Any(s => s.Id == studentId)))
                || t.Projects.Any(p => p.Groups.Any(g => g.Students.Any(s => s.Id == studentId)))
                || t.Directions.Any(d => d.Groups.Any(g => g.Students.Any(s => s.Id == studentId)))
                || t.Groups.Any(g => g.Students.Any(s => s.Id == studentId))
            )
            .ToListAsync();

        return _mapper.Map<IEnumerable<TestDto>>(tests);
    }

    public async Task<TestDto> GetByIdAsync(int id)
    {
        var test = await _context.Tests
            .Include(t => t.Directions)
            .Include(t => t.Courses)
            .Include(t => t.Groups)
            .Include(t => t.Projects)
            .Include(t => t.Students)
                .ThenInclude(s => s.User)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (test == null)
            throw new EntityNotFoundException("Тест не найден.");

        return _mapper.Map<TestDto>(test);
    }

    public async Task<int> CreateAsync(TestDto testDto)
    {
        var test = _mapper.Map<Test>(testDto);
        await _context.AddAsync(test);
        await _context.SaveChangesAsync();

        await UpdateMembersTest(test, testDto);
        await _context.SaveChangesAsync();

        return test.Id;
    }

    public async Task UpdateAsync(TestDto testDto)
    {
        var test = await _context.Tests.FirstOrDefaultAsync(t => t.Id == testDto.Id);

        if (test == null)
            throw new EntityNotFoundException("Тест не найден.");

        test.Title = testDto.Title;
        test.Description = testDto.Description;
        test.IsRepeatable = testDto.IsRepeatable;
        test.Type = testDto.Type;
        test.PublishedAt = testDto.PublishedAt;
        test.Deadline = testDto.Deadline;
        test.DurationMinutes = testDto.DurationMinutes;
        test.IsPublic = testDto.IsPublic;
        test.PassingScore = testDto.PassingScore;
        test.MaxAttempts = testDto.MaxAttempts;

        await UpdateMembersTest(test, testDto);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var test = await _context.Tests.FirstOrDefaultAsync(t => t.Id == id);

        if (test == null)
            throw new EntityNotFoundException("Тест не найден.");

        _context.Tests.Remove(test);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<TestDto>> GetTopRecentAsync(int count = 5)
    {
        var tests = await _context.Tests.AsNoTracking()
            .OrderByDescending(t => t.PublishedAt)
            .ThenByDescending(t => t.Id)
            .Take(count)
            .ToListAsync();

        return _mapper.Map<IEnumerable<TestDto>>(tests);
    }

    private async Task UpdateMembersTest(Test test, TestDto testDto)
    {
        var studentIds = testDto.Students?.Select(x => x.Id).Where(id => id > 0).Distinct().ToArray() ?? Array.Empty<int>();
        var groupIds = testDto.Groups?.Select(x => x.Id).Where(id => id > 0).Distinct().ToArray() ?? Array.Empty<int>();
        var courseIds = testDto.Courses?.Select(x => x.Id).Where(id => id > 0).Distinct().ToArray() ?? Array.Empty<int>();
        var directionIds = testDto.Directions?.Select(x => x.Id).Where(id => id > 0).Distinct().ToArray() ?? Array.Empty<int>();
        var projectIds = testDto.Projects?.Select(x => x.Id).Where(id => id > 0).Distinct().ToArray() ?? Array.Empty<int>();

        if (_context.Entry(test).State == EntityState.Detached)
            _context.Attach(test);

        // Students
        await _context.Entry(test).Collection(t => t.Students).LoadAsync();
        test.Students.Clear();
        if (studentIds.Length > 0)
        {
            var students = await _context.Students.Where(s => studentIds.Contains(s.Id)).ToListAsync();
            foreach (var s in students)
                test.Students.Add(s);
        }

        // Groups
        await _context.Entry(test).Collection(t => t.Groups).LoadAsync();
        test.Groups.Clear();
        if (groupIds.Length > 0)
        {
            var groups = await _context.Groups.Where(g => groupIds.Contains(g.Id)).ToListAsync();
            foreach (var g in groups)
                test.Groups.Add(g);
        }

        // Courses
        await _context.Entry(test).Collection(t => t.Courses).LoadAsync();
        test.Courses.Clear();
        if (courseIds.Length > 0)
        {
            var courses = await _context.Courses.Where(c => courseIds.Contains(c.Id)).ToListAsync();
            foreach (var c in courses)
                test.Courses.Add(c);
        }

        // Directions
        await _context.Entry(test).Collection(t => t.Directions).LoadAsync();
        test.Directions.Clear();
        if (directionIds.Length > 0)
        {
            var directions = await _context.Directions.Where(d => directionIds.Contains(d.Id)).ToListAsync();
            foreach (var d in directions)
                test.Directions.Add(d);
        }

        // Projects
        await _context.Entry(test).Collection(t => t.Projects).LoadAsync();
        test.Projects.Clear();
        if (projectIds.Length > 0)
        {
            var projects = await _context.Projects.Where(p => projectIds.Contains(p.Id)).ToListAsync();
            foreach (var p in projects)
                test.Projects.Add(p);
        }
    }
}

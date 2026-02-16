using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Data;

namespace TestingPlatform.Infrastructure.Repositories;

public class GroupRepository : IGroupRepository
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GroupRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public List<GroupDto> GetAll()
    {
        var groups = _context.Groups
            .Include(g => g.Project)
            .Include(g => g.Direction)
            .Include(g => g.Course)
            .AsNoTracking()
            .ToList();

        return _mapper.Map<List<GroupDto>>(groups);
    }

    public GroupDto GetById(int id)
    {
        var group = _context.Groups
            .Include(g => g.Project)
            .Include(g => g.Course)
            .Include(g => g.Direction)
            .AsNoTracking()
            .FirstOrDefault(g => g.Id == id);

        if (group == null)
            throw new EntityNotFoundException("Группа не найдена.");

        return _mapper.Map<GroupDto>(group);
    }

    public int Create(GroupDto groupDto)
    {
        var group = _mapper.Map<Group>(groupDto);

        var direction = _context.Directions.FirstOrDefault(d => d.Id == groupDto.Direction.Id);
        if (direction is null)
            throw new EntityNotFoundException("Направление не найдено.");
        group.Direction = direction;

        var course = _context.Courses.FirstOrDefault(c => c.Id == groupDto.Course.Id);
        if (course is null)
            throw new EntityNotFoundException("Курс не найден.");
        group.Course = course;

        var project = _context.Projects.FirstOrDefault(p => p.Id == groupDto.Project.Id);
        if (project is null)
            throw new EntityNotFoundException("Проект не найден.");
        group.Project = project;

        var groupId = _context.Add(group);
        _context.SaveChanges();

        return groupId.Entity.Id;
    }

    public void Update(GroupDto groupDto)
    {
        var group = _context.Groups.FirstOrDefault(g => g.Id == groupDto.Id);

        if (group == null)
            throw new EntityNotFoundException("Группа не найдена.");

        group.Name = groupDto.Name;
        group.CourseId = groupDto.Course.Id;
        group.DirectionId = groupDto.Direction.Id;
        group.ProjectId = groupDto.Project.Id;

        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var group = _context.Groups.FirstOrDefault(g => g.Id == id);

        if (group == null)
            throw new EntityNotFoundException("Группа не найдена.");

        _context.Groups.Remove(group);
        _context.SaveChanges();
    }
}
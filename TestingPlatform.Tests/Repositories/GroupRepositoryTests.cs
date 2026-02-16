using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Exceptions;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Data;
using TestingPlatform.Infrastructure.Mappings;
using TestingPlatform.Infrastructure.Repositories;
using Xunit;

namespace TestingPlatform.Tests.Repositories;

public class GroupRepositoryTests
{
    private readonly IMapper _mapper;

    public GroupRepositoryTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<GroupProfile>();
            cfg.AddProfile<DirectionProfile>();
            cfg.AddProfile<CourseProfile>();
            cfg.AddProfile<ProjectProfile>();
        });
        _mapper = config.CreateMapper();
    }

    private AppDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);

        // Seed данные
        context.Projects.AddRange(
            new Project { Id = 1, Name = "КОД" },
            new Project { Id = 2, Name = "ПАЗЛ" }
        );
        context.Directions.AddRange(
            new Direction { Id = 1, Name = "Фронтенд" },
            new Direction { Id = 2, Name = "Бэкенд" }
        );
        context.Courses.AddRange(
            new Course { Id = 1, Name = "1 курс" },
            new Course { Id = 2, Name = "2 курс" }
        );
        context.SaveChanges();

        return context;
    }

    [Fact]
    public void GetAll_ReturnsAllGroups()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        context.Groups.Add(new Group
        {
            Id = 1,
            Name = "КП10",
            DirectionId = 2,
            CourseId = 1,
            ProjectId = 1
        });
        context.SaveChanges();

        var repository = new GroupRepository(context, _mapper);

        // Act
        var result = repository.GetAll();

        // Assert
        Assert.NotEmpty(result);
        Assert.Single(result);
        Assert.Equal("КП10", result.First().Name);
    }

    [Fact]
    public void GetById_ExistingGroup_ReturnsGroup()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        context.Groups.Add(new Group
        {
            Id = 1,
            Name = "КП10",
            DirectionId = 2,
            CourseId = 1,
            ProjectId = 1
        });
        context.SaveChanges();

        var repository = new GroupRepository(context, _mapper);

        // Act
        var result = repository.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("КП10", result.Name);
        Assert.Equal("Бэкенд", result.Direction.Name);
    }

    [Fact]
    public void GetById_NonExistingGroup_ThrowsEntityNotFoundException()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        var repository = new GroupRepository(context, _mapper);

        // Act & Assert
        Assert.Throws<EntityNotFoundException>(() => repository.GetById(999));
    }

    [Fact]
    public void Create_ValidGroup_ReturnsGroupId()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        var repository = new GroupRepository(context, _mapper);

        var groupDto = new GroupDto
        {
            Name = "КП11",
            Direction = new DirectionDto { Id = 1 },
            Course = new CourseDto { Id = 2 },
            Project = new ProjectDto { Id = 2 }
        };

        // Act
        var id = repository.Create(groupDto);

        // Assert
        Assert.True(id > 0);
        var savedGroup = context.Groups.Find(id);
        Assert.NotNull(savedGroup);
        Assert.Equal("КП11", savedGroup.Name);
    }

    [Fact]
    public void Update_ExistingGroup_UpdatesSuccessfully()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        context.Groups.Add(new Group
        {
            Id = 1,
            Name = "КП10",
            DirectionId = 2,
            CourseId = 1,
            ProjectId = 1
        });
        context.SaveChanges();

        var repository = new GroupRepository(context, _mapper);

        var groupDto = new GroupDto
        {
            Id = 1,
            Name = "КП10-Обновлено",
            Direction = new DirectionDto { Id = 1 },
            Course = new CourseDto { Id = 2 },
            Project = new ProjectDto { Id = 1 }
        };

        // Act
        repository.Update(groupDto);

        // Assert
        var updated = context.Groups.Find(1);
        Assert.NotNull(updated);
        Assert.Equal("КП10-Обновлено", updated.Name);
        Assert.Equal(1, updated.DirectionId);
    }

    [Fact]
    public void Delete_ExistingGroup_DeletesSuccessfully()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        context.Groups.Add(new Group
        {
            Id = 1,
            Name = "КП10",
            DirectionId = 2,
            CourseId = 1,
            ProjectId = 1
        });
        context.SaveChanges();

        var repository = new GroupRepository(context, _mapper);

        // Act
        repository.Delete(1);

        // Assert
        var deleted = context.Groups.Find(1);
        Assert.Null(deleted);
    }

    [Fact]
    public void Delete_NonExistingGroup_ThrowsEntityNotFoundException()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        var repository = new GroupRepository(context, _mapper);

        // Act & Assert
        Assert.Throws<EntityNotFoundException>(() => repository.Delete(999));
    }
}

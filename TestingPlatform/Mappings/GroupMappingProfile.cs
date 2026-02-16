using AutoMapper;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Requests.Group;
using TestingPlatform.Responses.Group;

namespace TestingPlatform.Mappings;

public class GroupMappingProfile : Profile
{
    public GroupMappingProfile()
    {
        CreateMap<GroupDto, GroupResponse>()
            .ForMember(d => d.DirectionName, m => m.MapFrom(s => s.Direction.Name))
            .ForMember(d => d.CourseName, m => m.MapFrom(s => s.Course.Name))
            .ForMember(d => d.ProjectName, m => m.MapFrom(s => s.Project.Name));
        
        CreateMap<CreateGroupRequest, GroupDto>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Direction, o => o.MapFrom(s => new DirectionDto { Id = s.DirectionId }))
            .ForMember(d => d.Course, o => o.MapFrom(s => new CourseDto { Id = s.CourseId }))
            .ForMember(d => d.Project, o => o.MapFrom(s => new ProjectDto { Id = s.ProjectId }));
        
        CreateMap<UpdateGroupRequest, GroupDto>()
            .ForMember(d => d.Direction, o => o.MapFrom(s => new DirectionDto { Id = s.DirectionId }))
            .ForMember(d => d.Course, o => o.MapFrom(s => new CourseDto { Id = s.CourseId }))
            .ForMember(d => d.Project, o => o.MapFrom(s => new ProjectDto { Id = s.ProjectId }));
    }
}
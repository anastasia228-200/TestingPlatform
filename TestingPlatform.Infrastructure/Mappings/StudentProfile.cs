using AutoMapper;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Domain.Models;

namespace TestingPlatform.Infrastructure.Mappings;

public class StudentProfile : Profile
{
    public StudentProfile()
    {
        CreateMap<Student, StudentDto>();
        CreateMap<StudentDto, Student>()
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.Groups, o => o.Ignore())
            .ForMember(d => d.Tests, o => o.Ignore())
            .ForMember(d => d.Attempts, o => o.Ignore())
            .ForMember(d => d.TestResults, o => o.Ignore());
    }
}
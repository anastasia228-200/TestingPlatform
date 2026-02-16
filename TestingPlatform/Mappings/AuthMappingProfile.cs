using AutoMapper;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Requests.Auth;
using TestingPlatform.Responses.Auth;

namespace TestingPlatform.Mappings;

public class AuthMappingProfile : Profile
{
    public AuthMappingProfile()
    {
        CreateMap<AuthRequest, UserLoginDto>();
        CreateMap<UserDto, AuthResponse>()
            .ForMember(d => d.StudentId, o => o.MapFrom(s => s.Student != null ? s.Student.Id : (int?)null));
    }
}
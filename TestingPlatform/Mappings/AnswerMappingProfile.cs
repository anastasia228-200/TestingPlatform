using AutoMapper;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Requests.Answer;
using TestingPlatform.Responses.Answer;

namespace TestingPlatform.Mappings;

public class AnswerMappingProfile : Profile
{
    public AnswerMappingProfile()
    {
        CreateMap<AnswerDto, AnswerResponse>();
        CreateMap<CreateAnswerRequest, AnswerDto>()
            .ForMember(d => d.Id, o => o.Ignore());
        CreateMap<UpdateAnswerRequest, AnswerDto>()
            .ForMember(d => d.QuestionId, o => o.Ignore());
    }
}
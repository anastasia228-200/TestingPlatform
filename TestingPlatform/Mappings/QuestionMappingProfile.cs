using AutoMapper;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Requests.Question;
using TestingPlatform.Responses.Question;

namespace TestingPlatform.Mappings;

public class QuestionMappingProfile : Profile
{
    public QuestionMappingProfile()
    {
        CreateMap<QuestionDto, QuestionResponse>();
        CreateMap<CreateQuestionRequest, QuestionDto>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Answers, o => o.Ignore());
        CreateMap<UpdateQuestionRequest, QuestionDto>()
            .ForMember(d => d.Answers, o => o.Ignore());
    }
}
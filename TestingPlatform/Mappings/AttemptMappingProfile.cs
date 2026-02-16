using AutoMapper;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Requests.Attempt;

namespace TestingPlatform.Mappings;

public class AttemptMappingProfile : Profile
{
    public AttemptMappingProfile()
    {
        CreateMap<CreateAttemptRequest, AttemptDto>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.StudentId, o => o.Ignore())
            .ForMember(d => d.AttemptNumber, o => o.Ignore())
            .ForMember(d => d.StartedAt, o => o.Ignore())
            .ForMember(d => d.FinishedAt, o => o.Ignore())
            .ForMember(d => d.SubmittedAt, o => o.Ignore())
            .ForMember(d => d.IsCompleted, o => o.Ignore());
        
        CreateMap<UpdateAttemptRequest, AttemptDto>()
            .ForMember(d => d.StudentId, o => o.Ignore())
            .ForMember(d => d.TestId, o => o.Ignore())
            .ForMember(d => d.AttemptNumber, o => o.Ignore())
            .ForMember(d => d.StartedAt, o => o.Ignore())
            .ForMember(d => d.IsCompleted, o => o.MapFrom(s => s.SubmittedAt != null));
        
        CreateMap<CreateStudentAnswerRequest, UserAttemptAnswerDto>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.IsCorrect, o => o.Ignore())
            .ForMember(d => d.ScoreAwarded, o => o.Ignore())
            .ForMember(d => d.UserTextAnswers, o => o.MapFrom(s => s.UserTextAnswer));
    }
}
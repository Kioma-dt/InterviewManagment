using InterviewManagment.Models.Entities;
using InterviewManagment.Models.Requstes;

namespace InterviewManagment.Models.Responses
{
    public sealed record SessionResponse( Guid Id,
        Guid InterviewerId, 
        Guid CandidateId, 
        DateTime StartTime,
        DateTime EndTime,
        bool IsActive,
        bool IsCompleted,
        InterviewResultRequest? Result);
}

using InterviewManagment.Models.Entities;

namespace InterviewManagment.Models.Responses
{
    public sealed record SessionResponse(Guid InterviewerId, 
        Guid CandidateId, 
        DateTime StartTime,
        DateTime EndTime,
        bool IsActive,
        bool IsCompleted,
        InterviewResult? Result);
}

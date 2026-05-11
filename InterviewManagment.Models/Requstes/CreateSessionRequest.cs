namespace InterviewManagment.Models.Requstes
{
    public sealed record CreateSessionRequest(Guid InterviewerId, Guid CandidateId);
}

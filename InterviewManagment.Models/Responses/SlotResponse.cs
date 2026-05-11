namespace InterviewManagment.Models.Responses
{
    public sealed record SlotResponse(Guid Id,
        Guid InterviewerId,
        Guid? CandidateId,
        DateTime StartTime,
        DateTime EndTime,
        bool IsBooked);
}

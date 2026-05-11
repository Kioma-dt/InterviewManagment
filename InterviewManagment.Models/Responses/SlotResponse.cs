namespace InterviewManagment.Models.Responses
{
    public sealed record SlotResponse(Guid InterviewerId,
        Guid? CandidateId,
        DateTime StartTime,
        DateTime EndTime,
        bool IsBooked);
}

using InterviewManagment.Models.Entities;

namespace InterviewManagment.Models.Requstes
{
    public sealed record CreateAvailabilitySlotRequest(Guid InterviewerId, DateTime StartTime, DateTime EndTime);
}

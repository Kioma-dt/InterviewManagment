namespace InterviewManagment.Models.Entities
{
    public class AvailabilitySlot : Entity
    {
        public AvailabilitySlot() { }

        public AvailabilitySlot(Guid interviewerId, DateTime satrtTime, DateTime endTime)
        {
            InterviewerId = interviewerId;
            StartTime = satrtTime;
            EndTime = endTime;

            IsBooked = false;
        }

        public Guid InterviewerId { get; private set; }
        public Interviewer? Interviewer { get; private set; }

        public Guid? CandidateId { get; private set; }
        public Candidate? Candidate { get; private set; }

        public DateTime StartTime { get; private set; }
        public DateTime EndTime { get; private set; }
        public bool IsBooked { get; private set; }

        public bool SetStartTime(DateTime startTime) 
        {
            if (startTime >= EndTime)
            {
                return false;
            }

            StartTime = startTime;
            return true;
        }

        public bool SetEndTime(DateTime endTime)
        {
            if (endTime <= StartTime)
            {
                return false;
            }

            EndTime = endTime;
            return true;
        }

        public bool Book(Guid candidateId)
        {
            if (IsBooked)
            {
                return false;
            }

            CandidateId = candidateId;
            IsBooked = true;

            return true;
        }
    }
}

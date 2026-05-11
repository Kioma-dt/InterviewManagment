using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewManagment.Models.Entities
{
    public class Interviewer : User
    {
        List<Session> _sessions = new();
        List<AvailabilitySlot> _availabilitySlots = new();
        public Interviewer()
            :base(null, null, UserRole.Interviewer)
        { }

        public Interviewer(string? name, string? passwordHash)
            :base(name, passwordHash, UserRole.Interviewer)
        { }

        public IReadOnlyCollection<Session> Sessions { get => _sessions.AsReadOnly(); }
        public IReadOnlyCollection<AvailabilitySlot> AvailabilitySlots { get => _availabilitySlots.AsReadOnly(); }
    }
}

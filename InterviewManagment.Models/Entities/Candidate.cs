using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewManagment.Models.Entities
{
    public class Candidate : User
    {
        List<Session> _sessions = new();
        List<AvailabilitySlot> _availabilitySlots = new();

        public Candidate()
            : base(null, null, UserRole.Candidate)
        { }

        public Candidate(string? name, string? passwordHash)
            : base(name, passwordHash, UserRole.Candidate)
        { }

        public IReadOnlyCollection<Session> Sessions { get => _sessions.AsReadOnly(); }
        public IReadOnlyCollection<AvailabilitySlot> AvailabilitySlots { get => _availabilitySlots.AsReadOnly(); }
    }
}

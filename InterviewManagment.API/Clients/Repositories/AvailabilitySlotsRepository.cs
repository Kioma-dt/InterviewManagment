using InterviewManagment.API.Clients.Repositories.Abstractions;

namespace InterviewManagment.API.Clients.Repositories
{
    public class AvailabilitySlotsRepository
        : Repository<AvailabilitySlot>, IAvailibilitySlotsRepository
    {
        public AvailabilitySlotsRepository(InterviewDbContext dbContext)
            : base(dbContext) { }
    }
}

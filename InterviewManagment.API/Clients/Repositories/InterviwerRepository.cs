using InterviewManagment.API.Clients.Repositories.Abstractions;

namespace InterviewManagment.API.Clients.Repositories
{
    public class InterviwerRepository
        : Repository<Interviewer>, IInterviewersRepository
    {
        public InterviwerRepository(InterviewDbContext dbContext)
            : base(dbContext) { }
    }
}

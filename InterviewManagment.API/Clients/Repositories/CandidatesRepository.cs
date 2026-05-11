using InterviewManagment.API.Clients.Repositories.Abstractions;

namespace InterviewManagment.API.Clients.Repositories
{
    public class CandidatesRepository
        : Repository<Candidate>, ICandidatesRepository
    {
        public CandidatesRepository(InterviewDbContext dbContext)
            : base(dbContext) { }
    }
}

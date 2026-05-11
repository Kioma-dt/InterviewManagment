using InterviewManagment.API.Clients.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace InterviewManagment.API.Clients.Repositories
{
    public class SessionsRepository
        : Repository<Session>, ISessionsRepository
    {
        public SessionsRepository(InterviewDbContext dbContext)
            : base(dbContext) { }

        public async Task AddInterviewTask(Guid id, InterviewTask interviewTask)
        {
            var session = await _dbContext
                .Sessions
                .Include(x => x.InterviewTasks)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (session is not null)
            {
                session.AddInterviewTask(interviewTask);

                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Session>> GetActive()
        {
            return await _dbContext
                .Sessions
                .Where(x => x.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<Session>> GetCompleted()
        {
            return await _dbContext
                .Sessions
                .Where(x => x.IsCompleted)
                .ToListAsync();
        }

        public async Task<IEnumerable<InterviewTask>> GetInreviewTasks(Guid id)
        {
            return (await _dbContext
                .Sessions
                .Include(x => x.InterviewTasks)
                .FirstOrDefaultAsync(x => x.Id == id))
                ?.InterviewTasks
                ?? new List<InterviewTask>();
        }

        public async Task<InterviewResult?> GetResults(Guid id)
        {
            return (await _dbContext
                .Sessions
                .FirstOrDefaultAsync(x => x.Id == id))
                ?.InterviewResult;
        }
    }
}

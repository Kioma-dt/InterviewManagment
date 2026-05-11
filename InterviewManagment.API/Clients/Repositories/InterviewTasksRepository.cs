using InterviewManagment.API.Clients.Repositories.Abstractions;
using InterviewManagment.Models.InterviewTaskFilters;
using Microsoft.EntityFrameworkCore;

namespace InterviewManagment.API.Clients.Repositories
{
    public class InterviewTasksRepository 
        : Repository<InterviewTask>, IInterviewTasksRepository
    {
        public InterviewTasksRepository(InterviewDbContext dbContext)
            :base(dbContext) { }

        public async Task<IEnumerable<InterviewTask>> GetWithFilters(IEnumerable<IInterviewTaskFilter> filters)
        {
            var tasks = _dbContext.InterviewersTask.Select(x => x);

            foreach(var filter in filters)
            {
                tasks = tasks.Where(x => filter.Apply(x));
            }

            return await tasks.ToListAsync();
        }
    }
}

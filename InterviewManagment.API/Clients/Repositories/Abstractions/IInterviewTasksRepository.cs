using InterviewManagment.Models.InterviewTaskFilters;

namespace InterviewManagment.API.Clients.Repositories.Abstractions
{
    public interface IInterviewTasksRepository
        : IRepository<InterviewTask>
    {
        Task<IEnumerable<InterviewTask>> GetWithFilters(IEnumerable<IInterviewTaskFilter> filters);
    }
}

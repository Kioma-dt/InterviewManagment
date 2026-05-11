namespace InterviewManagment.API.Clients.Repositories.Abstractions
{
    public interface ISessionsRepository
        : IRepository<Session>
    {
        Task<IEnumerable<Session>> GetActive();
        Task<IEnumerable<Session>> GetCompleted();
        Task<InterviewResult?> GetResults(Guid id);
        Task<IEnumerable<InterviewTask>> GetInreviewTasks(Guid id);
        Task AddInterviewTask(Guid id, InterviewTask interviewTask);
    }
}

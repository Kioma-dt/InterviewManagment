namespace InterviewManagment.API.Clients.Repositories.Abstractions
{
    public interface IUserRepository
        : IRepository<User>
    { 
        Task<User?> GetByName(string name);
    }
}

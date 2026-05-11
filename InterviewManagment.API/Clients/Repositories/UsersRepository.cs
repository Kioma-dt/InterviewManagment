using InterviewManagment.API.Clients.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace InterviewManagment.API.Clients.Repositories
{
    public class UsersRepository
        : Repository<User>, IUserRepository
    {
        public UsersRepository(InterviewDbContext dbContext)
            : base(dbContext) { }

        public async Task<User?> GetByName(string name)
        {
            return await _dbContext
                .Users
                .FirstOrDefaultAsync(x => x.Name == name);
        }
    }
}

using InterviewManagment.DataAccess;
using InterviewManagment.Models.Entities;
using InterviewManagment.API.Clients.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;




namespace InterviewManagment.API.Clients.Repositories
{
    public class Repository<T> : IRepository<T>
        where T : Entity
    {
        protected readonly InterviewDbContext _dbContext;
        protected readonly DbSet<T> _entities;

        public Repository(InterviewDbContext dbContext)
        {
            _dbContext = dbContext;
            _entities = _dbContext.Set<T>();
        }


        public async Task Add(T entity)
        {
            await _entities.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task Delete(Guid id)
        {
            var entity = await _entities.FirstOrDefaultAsync(x => x.Id == id);

            if (entity is not null)
            {
                _entities.Remove(entity);
            }
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await _entities.ToListAsync();
        }

        public async Task<T?> GetById(Guid id)
        {
            return await _entities.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task Update(T entity)
        {
            _dbContext.Entry(entity).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();
        }
    }
}

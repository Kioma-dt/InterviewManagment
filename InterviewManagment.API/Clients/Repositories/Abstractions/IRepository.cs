using InterviewManagment.Models.Entities;

namespace InterviewManagment.API.Clients.Repositories.Abstractions
{
    public interface IRepository<T>
        where T : Entity
    {
        Task<IEnumerable<T>> GetAll();
        Task<T?> GetById(Guid id);
        Task Add(T entity);
        Task Update(T entity);
        Task Delete(Guid id);
    }
}

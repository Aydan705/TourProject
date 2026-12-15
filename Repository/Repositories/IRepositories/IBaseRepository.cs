using Domain.Entities;

namespace Repository.Repositories.IRepositories
{
    public interface IBaseRepository<T> where T: BaseEntity
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        List<T> GetAll(params string[] includes);
        T? GetById(int id, params string[] includes);
    }
}

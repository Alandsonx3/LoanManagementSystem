using LoanManagement.Domain.Entities;

namespace LoanManagement.Infrastructure.Repositories.Interface
{
    public interface IRepository<T> where T : BaseEntity
    {
        public List<T> GetAll();
        public T GetById(long id);
        public T Create(T item);
        public T Update(T item);
        public void Delete(long id);
        public bool Exist(long id);
    }
}

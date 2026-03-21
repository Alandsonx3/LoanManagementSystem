using LoanManagement.Domain.Entities;
using LoanManagement.Infrastructure.Data;
using LoanManagement.Infrastructure.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Infrastructure.Repositories.Implement
{
    public class GenericRepository<T> : IRepository<T> where T : BaseEntity
    {
        private SqlContext _context;
        private DbSet<T> _dataset;

        public GenericRepository(SqlContext context)
        {
            _context = context;
            _dataset = context.Set<T>();
        }

        public List<T> GetAll()
        {
            return _dataset.ToList();
        }

        public T GetById(long id)
        {
            return _dataset.Find(id)!;
        }

        public T Create(T item)
        {
            _context.Add(item);
            _context.SaveChanges();

            return item;
        }

        public T Update(T item)
        {
            var existingItem = _dataset.Find(item.Id);
            if (existingItem == null) return null!;

            _context.Entry(existingItem).CurrentValues.SetValues(item);
            _context.SaveChanges();
            return item;
        }

        public void Delete(long id)
        {
            var existingItem = _dataset.Find(id);
            if (existingItem == null) throw new NullReferenceException("Este valor não foi encontrado");
            _context.Remove(existingItem);
            _context.SaveChanges();
        }

        public bool Exist(long id)
        {
            return _dataset.Any(e => e.Id == id);
        }
    }
}

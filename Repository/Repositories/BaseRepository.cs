using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        public void Create(T entity)
        {
            using AppDbContext context = new AppDbContext();

            context.Set<T>().Add(entity);
            context.SaveChanges();
        }

        public void Update(T entity)
        {
            using AppDbContext context = new AppDbContext();

            T? existing = context.Set<T>().Find(entity.Id);

            if (existing == null)
            {
                return;
            }

            context.Entry(existing).CurrentValues.SetValues(entity);
            context.SaveChanges();
        }

        public void Delete(T entity)
        {
            using AppDbContext context = new AppDbContext();

            T? existing = context.Set<T>().Find(entity.Id);

            if (existing == null)
            {
                return;
            }

            context.Set<T>().Remove(existing);
            context.SaveChanges();
        }

        public virtual T? GetById(int id)
        {
            using AppDbContext context = new AppDbContext();

            return context.Set<T>().FirstOrDefault(e => e.Id == id);
        }

        public virtual List<T> GetAll()
        {
            using AppDbContext context = new AppDbContext();

            return context.Set<T>().ToList();
        }
    }
}

using JobPortal.Data.Contexts;

namespace JobPortal.Data.Repositories
{
    public class EFRepository<T> : IRepository<T> where T : class
    {
        private PortalDbContext _dbContext;
        public EFRepository(PortalDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public void Add(T entity)
        {
            _dbContext.Set<T>().Add(entity);
        }

        public void Delete(T entity)
        {
            _dbContext.Set<T>().Remove(entity);
        }

        public IQueryable<T> Query()
        {
            return _dbContext.Set<T>();
        }

        public T? GetById(long id)
        {
            return _dbContext.Set<T>().Find(id);
        }

        public void SaveChages()
        {
            _dbContext.SaveChanges();
        }

        public void Update(T entity)
        {
            _dbContext.Set<T>().Update(entity);
        }
    }
}

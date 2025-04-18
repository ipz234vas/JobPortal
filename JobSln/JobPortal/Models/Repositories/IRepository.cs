namespace JobPortal.Models.Repositories
{
    public interface IRepository<T>
    {
        IQueryable<T> Query();

        T? GetById(long id);

        void Add(T entity);

        void Update(T entity);

        void Delete(T entity);

        void SaveChages();
    }
}

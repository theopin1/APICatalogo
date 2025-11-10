using System.Linq.Expressions;

namespace APICatalogo.Repositories
{
    public interface Irepository<T>
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetAsync(Expression<Func<T,bool>>predicate);
        T Create(T entity);
        T Update(T entity);
        T Delete(int id);
    }
}

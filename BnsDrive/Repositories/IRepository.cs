using System.Linq.Expressions;

namespace BnsDrive.Repositories;

// Tüm tablolar için ortak temel veritabanı işlemlerini tanımlayan Generic Repository arayüzü.
public interface IRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<bool> ExistsAsync(int id);
}

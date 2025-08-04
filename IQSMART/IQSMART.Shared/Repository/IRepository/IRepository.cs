using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository
{
    public interface IRepository<T> where T : class
    {
        Task<T> GetAsync(int id);
        Task<T?> GetAsync(Expression<Func<T, bool>> predicate);
        Task<IEnumerable<T>> GetAllAsync(bool asNoTracking = false);

        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> predicate);

        // Renamed to avoid method overload conflict
        Task<IEnumerable<T>> GetAllWithIncludeAsync(string? includeProperties = null);

        Task<T> CreateAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<bool> DeleteAsync(int id);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<bool> ExistsByNameAsync(string propertyName, string value, string keyPropertyName = "Id", int? excludeId = null);
        Task<TResult?> GetPropertyByIdAsync<TResult>(Expression<Func<T, bool>> predicate,Expression<Func<T, TResult>> selector);
        Task<IEnumerable<TResult>> GetAllProjectedAsync<TResult>(Expression<Func<T, TResult>> selector);
        Task<IEnumerable<TResult>> FindAllProjectedAsync<TResult>(Expression<Func<T, bool>> predicate,Expression<Func<T, TResult>> selector);

        //Getting Name by passing Id Vender/ item/ Customer or etc.
        Task<string> GetNameByIdAsync<TProperty>(int id, Expression<Func<T, int>> idSelector, Expression<Func<T, TProperty>> nameSelector);
    }
}

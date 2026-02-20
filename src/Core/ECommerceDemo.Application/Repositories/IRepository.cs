using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Domain.Entites.Base;
using ECommerceDemo.Domain.Entites.Base.Abtract;
using ECommerceDemo.Domain.Entites.CartProducts;
using System.Linq.Expressions;
using System.Threading;

namespace ECommerceDemo.Application.Repositories;

public interface IRepository<T> where T : IBaseEntity
{
    Task<TResult?> GetByIdAsync<TResult>(Guid id, CancellationToken cancellationToken = default, Expression<Func<T, TResult>>? selector = null);
    Task<IEnumerable<TResult?>> GetAllAsync<TResult>(CancellationToken cancellationToken = default, Expression<Func<T, TResult>>? selector = null);
    Task<IEnumerable<TResult?>> FindAsync<TResult>(CancellationToken cancellationToken = default, Expression<Func<T, TResult>>? selector = null, Expression<Func<T, bool>>? predicate = null);
    Task<PagedListDto<TResult>> GetPagedList<TResult>(int pageNumber, int pageSize, CancellationToken cancellationToken = default, Expression<Func<T, TResult>>? selector = null, Expression<Func<T, bool>>? predicate = null);
    public Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
    public Task<TResult> FirstOrDefaultAsync<TResult>(Expression<Func<T, TResult>> selector, Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
    public Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(T entity, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default, Expression<Func<T, bool>>? predicate = null);
}

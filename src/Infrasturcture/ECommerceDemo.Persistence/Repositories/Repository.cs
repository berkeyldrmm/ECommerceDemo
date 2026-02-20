using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Repositories;
using ECommerceDemo.Domain.Entites.Base.Abtract;
using ECommerceDemo.Domain.Entites.CartProducts;
using ECommerceDemo.Persistence.Context;
using ECommerceDemo.Persistence.Pagination;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ECommerceDemo.Persistence.Repositories;

public class Repository<T> : IRepository<T> where T : class, IBaseEntity
{
    protected readonly EcommerceDemoDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(EcommerceDemoDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddRangeAsync(entities, cancellationToken);
    }

    public async Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
    {
        _dbSet.Remove(entity);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default, Expression<Func<T, bool>>? predicate = null)
    {
        if (predicate == null)
            return await _dbSet.AnyAsync(e => e.Id == id, cancellationToken);

        return await _dbSet.Where(predicate).AnyAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<TResult>> FindAsync<TResult>(CancellationToken cancellationToken = default, Expression<Func<T, TResult>>? selector = null, Expression<Func<T, bool>>? predicate = null)
    {
        return await _dbSet.Where(predicate).Select(selector).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TResult>> GetAllAsync<TResult>(CancellationToken cancellationToken = default, Expression<Func<T, TResult>>? selector = null)
    {
        return await _dbSet.Select(selector).ToListAsync(cancellationToken);
    }

    public async Task<TResult?> GetByIdAsync<TResult>(Guid id, CancellationToken cancellationToken = default, Expression<Func<T, TResult>>? selector = null)
    {
        return await _dbSet.Where(e => e.Id == id).Select(selector).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        _dbSet.Update(entity);
    }

    public async Task<PagedListDto<TResult>> GetPagedList<TResult>(int pageNumber, int pageSize, CancellationToken cancellationToken = default, Expression<Func<T, TResult>>? selector = null, Expression<Func<T, bool>>? predicate = null)
    {
        var query = _dbSet.AsQueryable();
        if(predicate != null)
            query = query.Where(predicate);
        return await query.Select(selector).PagedListResponse(pageSize, pageNumber, cancellationToken);
    }

    public async Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public async Task<TResult> FirstOrDefaultAsync<TResult>(Expression<Func<T, TResult>> selector, Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(predicate).Select(selector).FirstOrDefaultAsync(cancellationToken);
    }
}

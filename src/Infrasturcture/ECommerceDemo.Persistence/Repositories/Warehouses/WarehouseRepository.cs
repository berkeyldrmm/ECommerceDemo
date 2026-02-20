using ECommerceDemo.Application.Repositories.Warehouses;
using ECommerceDemo.Domain.Entites.Warehouses;
using ECommerceDemo.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ECommerceDemo.Persistence.Repositories.Warehouses;

public class WarehouseRepository : Repository<Warehouse>, IWarehouseRepository
{
    public WarehouseRepository(EcommerceDemoDbContext context) : base(context)
    {
    }

    public async Task<Warehouse> GetWithStock(Expression<Func<Warehouse, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Include(w => w.ProductStocks).FirstOrDefaultAsync(predicate, cancellationToken);
    }
}
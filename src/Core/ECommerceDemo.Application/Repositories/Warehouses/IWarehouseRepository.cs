using ECommerceDemo.Domain.Entites.Warehouses;
using System.Linq.Expressions;

namespace ECommerceDemo.Application.Repositories.Warehouses;

public interface IWarehouseRepository : IRepository<Warehouse>
{
    public Task<Warehouse> GetWithStock(Expression<Func<Warehouse, bool>> predicate, CancellationToken cancellationToken = default);
}

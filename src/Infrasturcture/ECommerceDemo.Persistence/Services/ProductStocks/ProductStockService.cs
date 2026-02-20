using ECommerceDemo.Application.Dtos.ProductStocks;
using ECommerceDemo.Application.Services.ProductStocks;
using ECommerceDemo.Domain.Entites.ProductStocks;
using ECommerceDemo.Application.Repositories.ProductStocks;
using System.Linq.Expressions;
using ECommerceDemo.Application.Dtos;

namespace ECommerceDemo.Persistence.Services.ProductStocks;

public class ProductStockService : IProductStockService
{
    private readonly IProductStockRepository _productStockRepository;

    public ProductStockService(IProductStockRepository productStockRepository)
    {
        _productStockRepository = productStockRepository;
    }

    public Task<Guid> CreateAsync(CreateProductStockDto dto, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<GetAllProductStocksDto>> FindAsync(Expression<Func<ProductStock, bool>> predicate, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<GetAllProductStocksDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<GetProductStockByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<PagedListDto<GetAllProductStocksDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<ProductStock, bool>>? predicate, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Guid id, UpdateProductStockDto dto, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}

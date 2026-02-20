using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.Carts;
using ECommerceDemo.Application.Dtos.Products;
using ECommerceDemo.Application.Dtos.ProductStocks;
using ECommerceDemo.Domain.Entites.Carts;
using ECommerceDemo.Domain.Entites.Categories;
using ECommerceDemo.Domain.Entites.ProductStocks;
using System.Linq.Expressions;

namespace ECommerceDemo.Application.Services.ProductStocks;

public interface IProductStockService
{
    Task<IEnumerable<GetAllProductStocksDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<GetProductStockByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<GetAllProductStocksDto>> FindAsync(Expression<Func<ProductStock, bool>> predicate, CancellationToken cancellationToken = default);
    Task<PagedListDto<GetAllProductStocksDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<ProductStock, bool>>? predicate, CancellationToken cancellationToken = default);
    Task<Guid> CreateAsync(CreateProductStockDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid id, UpdateProductStockDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}

using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.Carts;
using ECommerceDemo.Application.Dtos.OrderItems;
using ECommerceDemo.Application.Dtos.Products;
using ECommerceDemo.Domain.Entites.Carts;
using ECommerceDemo.Domain.Entites.Categories;
using ECommerceDemo.Domain.Entites.Products;
using System.Linq.Expressions;

namespace ECommerceDemo.Application.Services.Products;

public interface IProductService
{
    Task<IEnumerable<GetAllProductsDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<GetProductByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<GetAllProductsDto>> FindAsync(Expression<Func<Product, bool>> predicate, CancellationToken cancellationToken = default);
    public Task<IEnumerable<GetAllProductsDto>> GetProductsByCategory(Guid categoryId, CancellationToken cancellationToken = default);
    Task<PagedListDto<GetAllProductsDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<Product, bool>>? predicate, CancellationToken cancellationToken = default);
    Task<Guid> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid id, UpdateProductDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    public Task<bool> IfProductExistsInDefaultWarehouse(Guid productId, int amount = 1, CancellationToken cancellationToken = default);
    public Task<bool> IfProductInStock(Guid productId, int amount = 1, CancellationToken cancellationToken = default);
    public Task GetProductsInStock(CancellationToken cancellationToken = default);
    public Task GetProductsByWarehouse(Guid warehouseId, CancellationToken cancellationToken = default);
}

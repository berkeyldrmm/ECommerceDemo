using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.Carts;
using ECommerceDemo.Application.Dtos.Products;
using ECommerceDemo.Application.Dtos.Warehouses;
using ECommerceDemo.Domain.Entites.Carts;
using ECommerceDemo.Domain.Entites.Categories;
using ECommerceDemo.Domain.Entites.Warehouses;
using System.Linq.Expressions;

namespace ECommerceDemo.Application.Services.Warehouses;

public interface IWarehouseService
{
    Task<IEnumerable<GetAllWarehousesDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<GetWarehouseByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<GetAllWarehousesDto>> FindAsync(Expression<Func<Warehouse, bool>> predicate, CancellationToken cancellationToken = default);
    Task<PagedListDto<GetAllWarehousesDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<Warehouse, bool>>? predicate, CancellationToken cancellationToken = default);
    Task<Guid> CreateAsync(CreateWarehouseDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid id, UpdateWarehouseDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    public Task<Guid> GetWarehouseIdProductExists(Guid productId, int amount = 1, CancellationToken cancellationToken = default);
    public Task TransferProductsToDefaultWarehouse(TransferProductsDto dto, CancellationToken cancellationToken = default);
    public Task IncreaseStock(Guid warehouseId, Guid productId, int amount, CancellationToken cancellationToken = default);
    public Task DecreaseDefaultWarehouseStock(Guid productId, int amount, CancellationToken cancellationToken = default);
}

using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.Carts;
using ECommerceDemo.Application.Dtos.Categories;
using ECommerceDemo.Application.Dtos.OrderItems;
using ECommerceDemo.Domain.Entites.Carts;
using ECommerceDemo.Domain.Entites.Categories;
using ECommerceDemo.Domain.Entites.OrderItems;
using System.Linq.Expressions;

namespace ECommerceDemo.Application.Services.OrderItems;

public interface IOrderItemService
{
    Task<IEnumerable<GetAllOrderItemsDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<GetOrderItemByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<GetAllOrderItemsDto>> FindAsync(Expression<Func<OrderItem, bool>> predicate, CancellationToken cancellationToken = default);
    Task<PagedListDto<GetAllOrderItemsDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<OrderItem, bool>>? predicate, CancellationToken cancellationToken = default);
    Task<Guid> CreateAsync(CreateOrderItemDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid id, UpdateOrderItemDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}

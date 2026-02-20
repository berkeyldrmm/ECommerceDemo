using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.Carts;
using ECommerceDemo.Application.Dtos.OrderItems;
using ECommerceDemo.Application.Dtos.Orders;
using ECommerceDemo.Domain.Entites.Carts;
using ECommerceDemo.Domain.Entites.Categories;
using ECommerceDemo.Domain.Entites.Orders;
using System.Linq.Expressions;

namespace ECommerceDemo.Application.Services.Orders;

public interface IOrderService
{
    Task<IEnumerable<GetAllOrdersDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<GetOrderByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<GetAllOrdersDto>> FindAsync(Expression<Func<Order, bool>> predicate, CancellationToken cancellationToken = default);
    Task<PagedListDto<GetAllOrdersDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<Order, bool>>? predicate, CancellationToken cancellationToken = default);
    Task<Guid> CreateAsync(CreateOrderDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid id, UpdateOrderDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    public Task UpdateOrderStatus(Guid id, Guid orderStatusId, CancellationToken cancellationToken = default);
}

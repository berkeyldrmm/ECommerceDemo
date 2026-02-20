using ECommerceDemo.Application.Dtos.OrderItems;
using ECommerceDemo.Application.Services.OrderItems;
using ECommerceDemo.Domain.Entites.OrderItems;
using ECommerceDemo.Application.Repositories.OrderItems;
using System.Linq.Expressions;
using ECommerceDemo.Application.Dtos;

namespace ECommerceDemo.Persistence.Services.OrderItems;

public class OrderItemService : IOrderItemService
{
    private readonly IOrderItemRepository _repository;

    public OrderItemService(IOrderItemRepository repository)
    {
        _repository = repository;
    }

    public Task<Guid> CreateAsync(CreateOrderItemDto dto, CancellationToken cancellationToken = default)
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

    public Task<IEnumerable<GetAllOrderItemsDto>> FindAsync(Expression<Func<OrderItem, bool>> predicate, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<GetAllOrderItemsDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<GetOrderItemByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<PagedListDto<GetAllOrderItemsDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<OrderItem, bool>>? predicate, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Guid id, UpdateOrderItemDto dto, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}

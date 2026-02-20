using ECommerceDemo.Application.Dtos.Orders;
using ECommerceDemo.Application.Services.Orders;
using ECommerceDemo.Domain.Entites.Orders;
using ECommerceDemo.Application.Repositories.Orders;
using System.Linq.Expressions;
using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Domain.Entites.OrderItems;
using ECommerceDemo.Application.Dtos.OrderItems;
using ECommerceDemo.Application.Repositories.Products;
using ECommerceDemo.Application.Repositories.OrderStatuses;
using ECommerceDemo.Domain.Constants;

namespace ECommerceDemo.Persistence.Services.Orders;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IOrderStatusRepository _orderStatusRepository;
    public OrderService(IOrderRepository orderRepository, IProductRepository productRepository, IOrderStatusRepository orderStatusRepository)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _orderStatusRepository = orderStatusRepository;
    }

    public async Task<Guid> CreateAsync(CreateOrderDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new Order
        {
            Id = Guid.NewGuid(),
            UserId = dto.UserId,
            OrderItems = dto.OrderItems?.Select(oi => new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductId = oi.ProductId,
                Amount = oi.Amount,
                SubTotal = 0m,
            }).ToList() ?? new List<OrderItem>(),
            Total = 0m
        };

        foreach (var oi in entity.OrderItems)
        {
            oi.SubTotal = await _productRepository.GetByIdAsync<decimal>(oi.ProductId, cancellationToken, p => p.Price) * oi.Amount;
        }

        entity.Total = entity.OrderItems.Sum(oi => oi.SubTotal);

        await _orderRepository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _orderRepository.GetByIdAsync<Order>(id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"Order with id {id} not found.");

        await _orderRepository.DeleteAsync(entity, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _orderRepository.ExistsAsync(id, cancellationToken);
    }

    public async Task<IEnumerable<GetAllOrdersDto>> FindAsync(Expression<Func<Order, bool>> predicate, CancellationToken cancellationToken = default)
    {
        Expression<Func<Order, GetAllOrdersDto>> selector = o => new GetAllOrdersDto
        {
            Id = o.Id,
            UserId = o.UserId,
            CustomerUsername = o.User.UserName,
            Total = o.Total,
            OrderItems = o.OrderItems.Select(oi => new GetAllOrderItemsDto
            {
                Id = oi.Id
            }).ToList()
        };

        return await _orderRepository.FindAsync(cancellationToken, selector, predicate);
    }

    public async Task<IEnumerable<GetAllOrdersDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        Expression<Func<Order, GetAllOrdersDto>> selector = o => new GetAllOrdersDto
        {
            Id = o.Id,
            UserId = o.UserId,
            CustomerUsername = o.User.UserName,
            Total = o.Total,
            OrderItems = o.OrderItems.Select(oi => new GetAllOrderItemsDto
            {
                Id = oi.Id
            }).ToList()
        };

        return await _orderRepository.GetAllAsync(cancellationToken, selector);
    }

    public async Task<GetOrderByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Expression<Func<Order, GetOrderByIdDto>> selector = o => new GetOrderByIdDto
        {
            Id = o.Id,
            UserId = o.UserId,
            CustomerUsername = o.User.UserName,
            Total = o.Total,
            OrderItems = o.OrderItems.Select(oi => new GetAllOrderItemsDto
            {
                Id = oi.Id
            }).ToList()
        };

        return await _orderRepository.GetByIdAsync(id, cancellationToken, selector);
    }

    public async Task<PagedListDto<GetAllOrdersDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<Order, bool>>? predicate, CancellationToken cancellationToken = default)
    {
        Expression<Func<Order, GetAllOrdersDto>> selector = o => new GetAllOrdersDto
        {
            Id = o.Id,
            UserId = o.UserId,
            CustomerUsername = o.User.UserName,
            Total = o.Total,
            OrderItems = o.OrderItems.Select(oi => new GetAllOrderItemsDto
            {
                Id = oi.Id
            }).ToList()
        };

        return await _orderRepository.GetPagedList(pageNumber, pageSize, cancellationToken, selector, predicate);
    }

    public async Task UpdateAsync(Guid id, UpdateOrderDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _orderRepository.GetByIdAsync<Order>(id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"Order with id {id} not found.");

        if(entity.Status.Name != OrderStatusConstant.Pending || entity.Status.Name != OrderStatusConstant.Processing)
            throw new InvalidOperationException("Cannot update this order because of the status.");

        entity.Address = dto.Address;
        entity.BillingAddress = dto.BillingAddress;

        await _orderRepository.UpdateAsync(entity, cancellationToken);
    }

    public async Task UpdateOrderStatus(Guid id, Guid orderStatusId, CancellationToken cancellationToken = default)
    {
        var entity = await _orderRepository.GetByIdAsync<Order>(id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"Order with id {id} not found.");

        if(await _orderStatusRepository.ExistsAsync(orderStatusId, cancellationToken))
            throw new KeyNotFoundException($"Order status with id {orderStatusId} not found.");

        entity.StatusId = orderStatusId;

        await _orderRepository.UpdateAsync(entity, cancellationToken);
    }
}

using ECommerceDemo.Domain.Entites.OrderItems;
using ECommerceDemo.Application.Repositories.OrderItems;
using ECommerceDemo.Persistence.Context;

namespace ECommerceDemo.Persistence.Repositories.OrderItems;

public class OrderItemtRepository : Repository<OrderItem>, IOrderItemRepository
{
    public OrderItemtRepository(EcommerceDemoDbContext context) : base(context)
    {
    }
}

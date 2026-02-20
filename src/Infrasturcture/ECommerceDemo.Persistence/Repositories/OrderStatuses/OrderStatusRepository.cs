using ECommerceDemo.Application.Repositories.OrderStatuses;
using ECommerceDemo.Domain.Entites.OrderStatuses;
using ECommerceDemo.Persistence.Context;

namespace ECommerceDemo.Persistence.Repositories.OrderStatuses;

public class OrderStatusRepository : Repository<OrderStatus>, IOrderStatusRepository
{
    public OrderStatusRepository(EcommerceDemoDbContext context) : base(context)
    { }

}

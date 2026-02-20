using ECommerceDemo.Domain.Entites.Orders;
using ECommerceDemo.Application.Repositories.Orders;
using ECommerceDemo.Persistence.Context;

namespace ECommerceDemo.Persistence.Repositories.Orders;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(EcommerceDemoDbContext context) : base(context)
    {
    }
}

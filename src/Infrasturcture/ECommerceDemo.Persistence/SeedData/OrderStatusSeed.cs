using ECommerceDemo.Domain.Constants;
using ECommerceDemo.Domain.Entites.OrderStatuses;

namespace ECommerceDemo.Persistence.SeedData;

public static class OrderStatusSeed
{
    public static readonly OrderStatus[] OrderStatuses = new[]
    {
        new OrderStatus { Id = Guid.Parse("D146CA51-FE71-4069-91DB-046454428FDB"), Name = OrderStatusConstant.Pending },
        new OrderStatus { Id = Guid.Parse("FF318AA5-6DD4-48CE-9E96-5ABF70CCAE8B"), Name = OrderStatusConstant.Processing },
        new OrderStatus { Id = Guid.Parse("0F1D9355-A87C-47D6-95C8-DC9354F1509E"), Name = OrderStatusConstant.Shipped },
        new OrderStatus { Id = Guid.Parse("7882A73E-BECA-4B07-9492-D535FE0DEDB8"), Name = OrderStatusConstant.Delivered },
        new OrderStatus { Id = Guid.Parse("C4654DB7-0032-43BF-899A-71B526288EE2"), Name = OrderStatusConstant.Cancelled },
    };
}

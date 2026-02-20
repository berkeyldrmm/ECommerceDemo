using ECommerceDemo.Application.Dtos.OrderItems;

namespace ECommerceDemo.Application.Dtos.Orders;

public class UpdateOrderDto
{
    public string Address { get; set; }
    public string BillingAddress { get; set; }
}

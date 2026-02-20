using ECommerceDemo.Application.Dtos.OrderItems;

namespace ECommerceDemo.Application.Dtos.Orders;

public class CreateOrderDto
{
    public Guid UserId { get; set; }
    public List<CreateOrderItemDto> OrderItems { get; set; }
}

namespace ECommerceDemo.Application.Dtos.OrderItems;

public class CreateOrderItemDto
{
    public Guid ProductId { get; set; }
    public int Amount { get; set; }
}

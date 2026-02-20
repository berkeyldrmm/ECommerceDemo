namespace ECommerceDemo.Application.Dtos.OrderItems;

public class UpdateOrderItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public int Amount { get; set; }
}

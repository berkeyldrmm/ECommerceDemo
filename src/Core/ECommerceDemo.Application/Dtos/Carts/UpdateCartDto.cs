namespace ECommerceDemo.Application.Dtos.Carts;

public class UpdateCartDto
{
    public Guid ProductId { get; set; }
    public int Amount { get; set; }
}

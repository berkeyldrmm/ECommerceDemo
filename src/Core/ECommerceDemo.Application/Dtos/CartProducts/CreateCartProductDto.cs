namespace ECommerceDemo.Application.Dtos.CartProducts;

public class CreateCartProductDto
{
    public Guid ProductId { get; set; }
    public int Amount { get; set; }
}

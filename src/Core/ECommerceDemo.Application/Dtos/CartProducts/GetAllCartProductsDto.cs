namespace ECommerceDemo.Application.Dtos.CartProducts;

public class GetAllCartProductsDto
{
    public Guid Id { get; set; }
    public string ProductName { get; set; }
    public int Amount { get; set; }
    public decimal SubTotal { get; set; }
}

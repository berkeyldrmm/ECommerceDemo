using ECommerceDemo.Application.Dtos.CartProducts;

namespace ECommerceDemo.Application.Dtos.Carts;

public class GetAllCartsDto
{
    public Guid Id { get; set; }
    public string CustomerUsername { get; set; }
    public List<GetAllCartProductsDto> CartProducts { get; set; }
    public decimal Total { get; set; }
}

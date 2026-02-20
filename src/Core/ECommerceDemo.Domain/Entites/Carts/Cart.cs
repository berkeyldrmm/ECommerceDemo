using ECommerceDemo.Domain.Entites.Base;
using ECommerceDemo.Domain.Entites.CartProducts;
using ECommerceDemo.Domain.Entites.Products;
using ECommerceDemo.Domain.Entites.Users;

namespace ECommerceDemo.Domain.Entites.Carts;

public class Cart : BaseEntity
{
    public Cart()
    {
        CartProducts = new List<CartProduct>();
    }
    public IEnumerable<CartProduct> CartProducts { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
    public decimal Total { get; set; }
}

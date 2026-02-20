using ECommerceDemo.Domain.Entites.Base;
using ECommerceDemo.Domain.Entites.Carts;
using ECommerceDemo.Domain.Entites.Products;

namespace ECommerceDemo.Domain.Entites.CartProducts;

public class CartProduct : BaseEntity
{
    public Guid CartId { get; set; }
    public Cart Cart { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; }
    public int Amount { get; set; }
    public decimal SubTotal { get; set; }
}

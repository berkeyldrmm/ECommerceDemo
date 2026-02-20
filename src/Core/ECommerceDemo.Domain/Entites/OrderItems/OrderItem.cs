using ECommerceDemo.Domain.Entites.Base;
using ECommerceDemo.Domain.Entites.Orders;
using ECommerceDemo.Domain.Entites.Products;

namespace ECommerceDemo.Domain.Entites.OrderItems;

public class OrderItem : BaseEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; }
    public int Amount { get; set; }
    public decimal SubTotal { get; set; }
    public Guid OrderId { get; set; }
    public Order Order { get; set; }
}

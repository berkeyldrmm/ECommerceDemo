using ECommerceDemo.Domain.Entites.Base;
using ECommerceDemo.Domain.Entites.OrderItems;
using ECommerceDemo.Domain.Entites.OrderStatuses;
using ECommerceDemo.Domain.Entites.Users;

namespace ECommerceDemo.Domain.Entites.Orders;

public class Order : BaseEntity
{
    public Order()
    {
        OrderItems = new List<OrderItem>();
    }
    public Guid UserId { get; set; }
    public User User { get; set; }
    public IEnumerable<OrderItem> OrderItems { get; set; }
    public decimal Total { get; set; }
    public Guid StatusId { get; set; }
    public OrderStatus Status { get; set; }
    public string Address { get; set; }
    public string BillingAddress { get; set; }
}

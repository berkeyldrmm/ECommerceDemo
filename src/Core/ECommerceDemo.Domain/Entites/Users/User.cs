using ECommerceDemo.Domain.Entites.Base.Abtract;
using ECommerceDemo.Domain.Entites.Carts;
using ECommerceDemo.Domain.Entites.Orders;
using ECommerceDemo.Domain.Entites.UserRoles;
using Microsoft.AspNetCore.Identity;

namespace ECommerceDemo.Domain.Entites.Users;

public class User : IdentityUser<Guid>, IBaseEntity
{
    public User()
    {
        Orders = new List<Order>();
        UserRoles = new List<UserRole>();
    }
    public string NameSurname { get; set; } = String.Empty;
    public string? PhoneNumber { get; set; } = String.Empty;
    public Cart Cart { get; set; }
    public IEnumerable<Order> Orders { get; set; }
    public IEnumerable<UserRole> UserRoles { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

using ECommerceDemo.Domain.Entites.Base;
using ECommerceDemo.Domain.Entites.Base.Abtract;
using ECommerceDemo.Domain.Entites.Roles;
using ECommerceDemo.Domain.Entites.Users;
using Microsoft.AspNetCore.Identity;

namespace ECommerceDemo.Domain.Entites.UserRoles;

public class UserRole : IdentityUserRole<Guid>, IBaseEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
    public Guid RoleId { get; set; }
    public Role Role { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

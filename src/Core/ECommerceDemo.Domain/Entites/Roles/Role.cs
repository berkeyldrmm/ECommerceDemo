using ECommerceDemo.Domain.Entites.Base;
using ECommerceDemo.Domain.Entites.Base.Abtract;
using ECommerceDemo.Domain.Entites.UserRoles;
using Microsoft.AspNetCore.Identity;

namespace ECommerceDemo.Domain.Entites.Roles;

public class Role : IdentityRole<Guid>, IBaseEntity
{
    public Role()
    {
        UserRoles = new List<UserRole>();
    }
    public IEnumerable<UserRole> UserRoles { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

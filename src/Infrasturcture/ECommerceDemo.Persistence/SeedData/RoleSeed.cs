using ECommerceDemo.Domain.Constants;
using ECommerceDemo.Domain.Entites.Roles;
using ECommerceDemo.Domain.Entites.UserRoles;

namespace ECommerceDemo.Persistence.SeedData;

public static class RoleSeed
{
    public static List<Role> Roles = new List<Role>()
    {
        new Role() { Id = RoleConstant.AdminRoleId, Name = RoleConstant.Admin, NormalizedName = RoleConstant.AdminNormalizedName, ConcurrencyStamp = RoleConstant.AdminRoleConcurrencyStamp },
        new Role() { Id = RoleConstant.CustomerRoleId, Name = RoleConstant.Customer, NormalizedName = RoleConstant.CustomerNormalizedName, ConcurrencyStamp = RoleConstant.CustomerRoleConcurrencyStamp }
    };
}

public class UserRoleSeed
{
    public static List<UserRole> UserRoles = new List<UserRole>()
    {
        new UserRole() { Id = Guid.Parse("07F793ED-F591-4EE9-9FB3-0FB65A712848"), UserId = AdminConstant.Id, RoleId = RoleConstant.AdminRoleId }
    };
}

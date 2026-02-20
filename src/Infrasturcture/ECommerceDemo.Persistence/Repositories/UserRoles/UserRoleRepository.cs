using ECommerceDemo.Domain.Entites.UserRoles;
using ECommerceDemo.Application.Repositories.UserRoles;
using ECommerceDemo.Persistence.Context;

namespace ECommerceDemo.Persistence.Repositories.UserRoles;

public class UserRoleRepository : Repository<UserRole>, IUserRoleRepository
{
    public UserRoleRepository(EcommerceDemoDbContext context) : base(context)
    {
    }
}

using ECommerceDemo.Domain.Entites.Roles;
using ECommerceDemo.Application.Repositories.Roles;
using ECommerceDemo.Persistence.Context;

namespace ECommerceDemo.Persistence.Repositories.Roles;

public class RoleRepository : Repository<Role>, IRoleRepository
{
    public RoleRepository(EcommerceDemoDbContext context) : base(context)
    {
    }
}

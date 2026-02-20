using ECommerceDemo.Domain.Entites.Users;
using ECommerceDemo.Application.Repositories.Users;
using ECommerceDemo.Persistence.Context;

namespace ECommerceDemo.Persistence.Repositories.Users;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(EcommerceDemoDbContext context) : base(context)
    {
    }
}

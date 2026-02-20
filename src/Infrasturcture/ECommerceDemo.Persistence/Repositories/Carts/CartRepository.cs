using ECommerceDemo.Application.Repositories.Carts;
using ECommerceDemo.Domain.Entites.Carts;
using ECommerceDemo.Domain.Entites.Warehouses;
using ECommerceDemo.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ECommerceDemo.Persistence.Repositories.Carts;

public class CartRepository : Repository<Cart>, ICartRepository
{
    public CartRepository(EcommerceDemoDbContext context) : base(context)
    {
    }

    public async Task<Cart> GetWithProductsByUser(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Include(w => w.CartProducts).FirstOrDefaultAsync(c=>c.UserId == userId, cancellationToken);
    }
}

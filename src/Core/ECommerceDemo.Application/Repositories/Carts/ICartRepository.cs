using ECommerceDemo.Domain.Entites.Carts;

namespace ECommerceDemo.Application.Repositories.Carts;

public interface ICartRepository : IRepository<Cart>
{
    public Task<Cart> GetWithProductsByUser(Guid userId, CancellationToken cancellationToken = default);
}

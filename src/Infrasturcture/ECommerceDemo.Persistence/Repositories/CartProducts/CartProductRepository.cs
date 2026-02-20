using ECommerceDemo.Domain.Entites.CartProducts;
using ECommerceDemo.Application.Repositories.CartProducts;
using ECommerceDemo.Persistence.Context;

namespace ECommerceDemo.Persistence.Repositories.CartProducts;

public class CartProductRepository : Repository<CartProduct>, ICartProductRepository
{
    public CartProductRepository(EcommerceDemoDbContext context) : base(context)
    {
    }
}

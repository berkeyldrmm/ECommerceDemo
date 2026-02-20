using ECommerceDemo.Domain.Entites.Products;
using ECommerceDemo.Application.Repositories.Products;
using ECommerceDemo.Persistence.Context;

namespace ECommerceDemo.Persistence.Repositories.Products;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(EcommerceDemoDbContext context) : base(context)
    {
    }
}

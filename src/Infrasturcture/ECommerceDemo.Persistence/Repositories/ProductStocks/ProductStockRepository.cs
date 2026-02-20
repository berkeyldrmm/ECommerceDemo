using ECommerceDemo.Domain.Entites.ProductStocks;
using ECommerceDemo.Application.Repositories.ProductStocks;
using ECommerceDemo.Persistence.Context;

namespace ECommerceDemo.Persistence.Repositories.ProductStocks;

public class ProductStockRepository : Repository<ProductStock>, IProductStockRepository
{
    public ProductStockRepository(EcommerceDemoDbContext context) : base(context)
    {
    }
}

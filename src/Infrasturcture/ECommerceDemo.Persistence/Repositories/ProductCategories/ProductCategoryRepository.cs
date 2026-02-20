using ECommerceDemo.Domain.Entites.ProductCategories;
using ECommerceDemo.Application.Repositories.ProductCategories;
using ECommerceDemo.Persistence.Context;

namespace ECommerceDemo.Persistence.Repositories.ProductCategories;

public class ProductCategoryRepository : Repository<ProductCategory>, IProductCategoryRepository
{
    public ProductCategoryRepository(EcommerceDemoDbContext context) : base(context)
    {
    }
}

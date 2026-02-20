using ECommerceDemo.Domain.Entites.Categories;
using ECommerceDemo.Application.Repositories.Categories;
using ECommerceDemo.Persistence.Context;

namespace ECommerceDemo.Persistence.Repositories.Categories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(EcommerceDemoDbContext context) : base(context)
    {
    }
}

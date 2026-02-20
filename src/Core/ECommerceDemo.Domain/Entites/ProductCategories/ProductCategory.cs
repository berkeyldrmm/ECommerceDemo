using ECommerceDemo.Domain.Entites.Base;
using ECommerceDemo.Domain.Entites.Categories;
using ECommerceDemo.Domain.Entites.Products;

namespace ECommerceDemo.Domain.Entites.ProductCategories;

public class ProductCategory : BaseEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; }
    public Guid CategoryId { get; set; }
    public Category Category { get; set; }
}

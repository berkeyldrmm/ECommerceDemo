using ECommerceDemo.Domain.Entites.Base;
using ECommerceDemo.Domain.Entites.ProductCategories;
using ECommerceDemo.Domain.Entites.Products;
using System.ComponentModel.DataAnnotations;

namespace ECommerceDemo.Domain.Entites.Categories;

public class Category : BaseEntity
{
    public Category()
    {
        ProductCategories = new List<ProductCategory>();
    }
    public string Name { get; set; } = String.Empty;
    public IEnumerable<ProductCategory> ProductCategories { get; set; }
}

using ECommerceDemo.Domain.Entites.Base;
using ECommerceDemo.Domain.Entites.CartProducts;
using ECommerceDemo.Domain.Entites.ProductCategories;
using ECommerceDemo.Domain.Entites.ProductStocks;

namespace ECommerceDemo.Domain.Entites.Products;

public class Product : BaseEntity
{
    public Product()
    {
        ProductCategories = new List<ProductCategory>();
        ProductStocks = new List<ProductStock>();
        CartProducts = new List<CartProduct>();
    }
    public string Name { get; set; } = String.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = String.Empty;
    public int OrderQuota { get; set; }
    public IEnumerable<ProductCategory> ProductCategories { get; set; }
    public IEnumerable<ProductStock> ProductStocks { get; set; }
    public IEnumerable<CartProduct> CartProducts { get; set; }
}

using ECommerceDemo.Application.Dtos.ProductCategories;
using ECommerceDemo.Application.Dtos.ProductStocks;

namespace ECommerceDemo.Application.Dtos.Products;

public class UpdateProductDto
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; }
    public int OrderQuota { get; set; }
}

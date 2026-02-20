using ECommerceDemo.Application.Dtos.ProductCategories;
using ECommerceDemo.Application.Dtos.ProductStocks;

namespace ECommerceDemo.Application.Dtos.Products;

public class CreateProductDto
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; }
    public int OrderQuota { get; set; }
    public List<CreateProductStockDto> ProductStocks { get; set; }
    public List<Guid> CategoryIds { get; set; }
}

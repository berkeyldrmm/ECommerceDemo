using ECommerceDemo.Domain.Entites.Base;
using ECommerceDemo.Domain.Entites.ProductStocks;

namespace ECommerceDemo.Domain.Entites.Warehouses;

public class Warehouse : BaseEntity
{
    public Warehouse()
    {
        ProductStocks = new List<ProductStock>();
    }
    public string Name { get; set; } = String.Empty;
    public string Location { get; set; } = String.Empty;
    public string MapsUrl { get; set; } = String.Empty;
    public List<ProductStock> ProductStocks { get; set; }
    public bool IsDefault { get; set; }
}

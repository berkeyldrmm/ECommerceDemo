using ECommerceDemo.Domain.Entites.Base;
using ECommerceDemo.Domain.Entites.Products;
using ECommerceDemo.Domain.Entites.Warehouses;

namespace ECommerceDemo.Domain.Entites.ProductStocks;

public class ProductStock : BaseEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; }
    public Guid WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; }
    public int Stock { get; set; }
}

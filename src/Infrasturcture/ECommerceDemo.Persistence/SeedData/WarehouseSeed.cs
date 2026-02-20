using ECommerceDemo.Domain.Constants;
using ECommerceDemo.Domain.Entites.Warehouses;

namespace ECommerceDemo.Persistence.SeedData;

public static class WarehouseSeed
{
    public static List<Warehouse> Warehouses = new List<Warehouse>()
    {
        new Warehouse
        {
            Id = DefaultWarehouseConstant.Id,
            Name = DefaultWarehouseConstant.Name,
            Location = DefaultWarehouseConstant.Location,
            MapsUrl = DefaultWarehouseConstant.MapsUrl,
            IsDefault = DefaultWarehouseConstant.IsDefault
        }
    };
}

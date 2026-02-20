namespace ECommerceDemo.Application.Dtos.ProductStocks;

public class CreateProductStockDto
{
    public Guid WarehouseId { get; set; }
    public int Stock { get; set; }
}

namespace ECommerceDemo.Application.Dtos.ProductStocks;

public class UpdateProductStockDto
{
    public Guid WarehouseId { get; set; }
    public int Stock { get; set; }
}

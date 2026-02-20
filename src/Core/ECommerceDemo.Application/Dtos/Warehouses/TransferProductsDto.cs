namespace ECommerceDemo.Application.Dtos.Warehouses;

public class TransferProductsDto
{
    public Guid FromId { get; set; }
    public Guid ProductId { get; set; }
    public int TransferAmount { get; set; }
}

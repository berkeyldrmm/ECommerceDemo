namespace ECommerceDemo.Application.Dtos.Warehouses;

public class GetWarehouseByIdDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Location { get; set; }
    public string MapsUrl { get; set; }
}

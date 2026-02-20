namespace ECommerceDemo.Application.Dtos.Products;

public class GetAllProductsDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public bool IsInStock { get; set; }
}

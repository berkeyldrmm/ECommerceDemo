using ECommerceDemo.Application.Dtos.OrderItems;

namespace ECommerceDemo.Application.Dtos.Orders
{
    public class GetOrderByIdDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string CustomerUsername { get; set; }
        public List<GetAllOrderItemsDto> OrderItems { get; set; }
        public decimal Total { get; set; }
    }
}

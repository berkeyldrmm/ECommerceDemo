using ECommerceDemo.Application.Abstraction.UnitOfWork;
using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.OrderItems;
using ECommerceDemo.Application.Dtos.Orders;
using ECommerceDemo.Application.Dtos.Warehouses;
using ECommerceDemo.Application.Services.Carts;
using ECommerceDemo.Application.Services.Orders;
using ECommerceDemo.Application.Services.Products;
using ECommerceDemo.Application.Services.Warehouses;
using ECommerceDemo.Application.Wrappers;
using ECommerceDemo.Domain.Constants;
using ECommerceDemo.Domain.Entites.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace ECommerceDemo.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : BaseController
    {
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private readonly IWarehouseService _warehouseService;
        private readonly ICartService _cartService;
        private readonly IUnitOfWork _unitOfWork;
        public OrderController(IOrderService orderService, IProductService productService, IUnitOfWork unitOfWork, IWarehouseService warehouseService, ICartService cartService)
        {
            _orderService = orderService;
            _productService = productService;
            _unitOfWork = unitOfWork;
            _warehouseService = warehouseService;
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var orders = await _orderService.GetAllAsync(cancellationToken);

            DataResponse<IEnumerable<GetAllOrdersDto>> response = new DataResponse<IEnumerable<GetAllOrdersDto>>(StatusCodes.Status200OK, "Orders retrieved successfully", null, orders);
            return Ok(response);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var order = await _orderService.GetByIdAsync(id, cancellationToken);
            if (order == null) return NotFound();

            DataResponse<GetOrderByIdDto> response = new DataResponse<GetOrderByIdDto>(StatusCodes.Status200OK, "Orders retrieved successfully", null, order);
            return Ok(response);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] Guid? userId, [FromQuery] decimal? minTotal, [FromQuery] decimal? maxTotal, CancellationToken cancellationToken = default)
        {
            Expression<Func<Order, bool>> predicate = o =>
                (!userId.HasValue || o.UserId == userId.Value) &&
                (!minTotal.HasValue || o.Total >= minTotal.Value) &&
                (!maxTotal.HasValue || o.Total <= maxTotal.Value);

            var results = await _orderService.FindAsync(predicate, cancellationToken);

            DataResponse<IEnumerable<GetAllOrdersDto>> response = new DataResponse<IEnumerable<GetAllOrdersDto>>(StatusCodes.Status200OK, "Orders retrieved successfully", null, results);
            return Ok(response);
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] Guid? userId = null, CancellationToken cancellationToken = default)
        {
            Expression<Func<Order, bool>>? predicate = null;
            if (userId.HasValue) predicate = o => o.UserId == userId.Value;

            var page = await _orderService.GetPagedList(pageNumber, pageSize, predicate, cancellationToken);
            DataResponse<PagedListDto<GetAllOrdersDto>> response = new DataResponse<PagedListDto<GetAllOrdersDto>>(StatusCodes.Status200OK, "Orders retrieved successfully", null, page);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            var cart = await _cartService.GetByUser(UserId, cancellationToken);
            CreateOrderDto dto = new CreateOrderDto()
            {
                UserId = UserId,
                OrderItems = cart.CartProducts.Select(pc => new CreateOrderItemDto
                {
                    ProductId = pc.Id,
                    Amount = pc.Amount,
                }).ToList()
            };

            foreach (var orderItem in dto.OrderItems)
            {
                if(!await _productService.IfProductInStock(orderItem.ProductId, orderItem.Amount, cancellationToken))
                {
                    MessageResponse badRequestResponse = new MessageResponse(StatusCodes.Status400BadRequest, "One or more products are out of stock", null);
                    return BadRequest(badRequestResponse);
                }

                if (!await _productService.IfProductExistsInDefaultWarehouse(orderItem.ProductId, orderItem.Amount, cancellationToken))
                {
                    var fromId = await _warehouseService.GetWarehouseIdProductExists(orderItem.ProductId, orderItem.Amount, cancellationToken);
                    await _warehouseService.TransferProductsToDefaultWarehouse(new TransferProductsDto
                    {
                        FromId = fromId,
                        ProductId = orderItem.ProductId,
                        TransferAmount = orderItem.Amount
                    }, cancellationToken);
                }

                await _warehouseService.DecreaseDefaultWarehouseStock(orderItem.ProductId, orderItem.Amount, cancellationToken);
            }

            var id = await _orderService.CreateAsync(dto, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            DataResponse<Guid> response = new DataResponse<Guid>(StatusCodes.Status200OK, "Orders retrieved successfully", null, id);
            return Ok(response);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateOrderDto dto, CancellationToken cancellationToken)
        {
            await _orderService.UpdateAsync(id, dto, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            MessageResponse response = new MessageResponse(StatusCodes.Status200OK, "Order updated successfully", null);
            return Ok();
        }

        [HttpPut("{id:guid}/status/{statusId:guid}")]
        [Authorize(Roles = RoleConstant.Admin)]
        public async Task<IActionResult> UpdateStatus(Guid id, Guid statusId, CancellationToken cancellationToken)
        {
            await _orderService.UpdateOrderStatus(id, statusId, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            MessageResponse response = new MessageResponse(StatusCodes.Status200OK, "Order updated successfully", null);
            return Ok();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            await _orderService.DeleteAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            MessageResponse response = new MessageResponse(StatusCodes.Status200OK, "Order updated successfully", null);
            return Ok();
        }
    }
}

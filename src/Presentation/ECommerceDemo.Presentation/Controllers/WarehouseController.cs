using ECommerceDemo.Application.Abstraction.UnitOfWork;
using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.Warehouses;
using ECommerceDemo.Application.Services.Warehouses;
using ECommerceDemo.Application.Wrappers;
using ECommerceDemo.Domain.Constants;
using ECommerceDemo.Domain.Entites.Warehouses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace ECommerceDemo.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    [Authorize(Roles = RoleConstant.Admin)]
    public class WarehouseController : ControllerBase
    {
        private readonly IWarehouseService _warehouseService;
        private readonly IUnitOfWork _unitOfWork;

        public WarehouseController(IWarehouseService warehouseService, IUnitOfWork unitOfWork)
        {
            _warehouseService = warehouseService;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var list = await _warehouseService.GetAllAsync(cancellationToken);
            var response = new DataResponse<IEnumerable<GetAllWarehousesDto>>(StatusCodes.Status200OK, "Warehouses retrieved successfully", null, list);
            return Ok(response);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var item = await _warehouseService.GetByIdAsync(id, cancellationToken);
            if (item == null) return NotFound();
            var response = new DataResponse<GetWarehouseByIdDto>(StatusCodes.Status200OK, "Warehouse retrieved successfully", null, item);
            return Ok(response);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? name, CancellationToken cancellationToken = default)
        {
            Expression<Func<Warehouse, bool>> predicate = w => string.IsNullOrWhiteSpace(name) || w.Name.Contains(name);
            var results = await _warehouseService.FindAsync(predicate, cancellationToken);
            var response = new DataResponse<IEnumerable<GetAllWarehousesDto>>(StatusCodes.Status200OK, "Warehouses retrieved successfully", null, results);
            return Ok(response);
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? q = null, CancellationToken cancellationToken = default)
        {
            Expression<Func<Warehouse, bool>>? predicate = null;
            if (!string.IsNullOrWhiteSpace(q)) predicate = w => w.Name.Contains(q);

            var page = await _warehouseService.GetPagedList(pageNumber, pageSize, predicate, cancellationToken);
            var response = new DataResponse<PagedListDto<GetAllWarehousesDto>>(StatusCodes.Status200OK, "Warehouses retrieved successfully", null, page);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateWarehouseDto dto, CancellationToken cancellationToken)
        {
            var id = await _warehouseService.CreateAsync(dto, cancellationToken);
            await _unitOfWork.SaveChangesAsync();
            
            var response = new DataResponse<Guid>(StatusCodes.Status200OK, "Warehouse created successfully", null, id);
            return Ok(response);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateWarehouseDto dto, CancellationToken cancellationToken)
        {
            await _warehouseService.UpdateAsync(id, dto, cancellationToken);
            await _unitOfWork.SaveChangesAsync();

            var response = new MessageResponse(StatusCodes.Status200OK, "Warehouse updated successfully", null);
            return Ok(response);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            await _warehouseService.DeleteAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync();

            var response = new MessageResponse(StatusCodes.Status200OK, "Warehouse deleted successfully", null);
            return Ok(response);
        }

        [HttpGet("product/{productId:guid}")]
        public async Task<IActionResult> GetWarehouseForProduct(Guid productId, [FromQuery] int amount = 1, CancellationToken cancellationToken = default)
        {
            var warehouseId = await _warehouseService.GetWarehouseIdProductExists(productId, amount, cancellationToken);
            var response = new DataResponse<Guid>(StatusCodes.Status200OK, "Warehouse id retrieved successfully", null, warehouseId);
            return Ok(response);
        }

        [HttpPost("transfer")]
        public async Task<IActionResult> TransferProducts(TransferProductsDto dto, CancellationToken cancellationToken)
        {
            await _warehouseService.TransferProductsToDefaultWarehouse(dto, cancellationToken);
            await _unitOfWork.SaveChangesAsync();

            var response = new MessageResponse(StatusCodes.Status200OK, "Products transferred successfully", null);
            return Ok(response);
        }

        [HttpPost("{warehouseId:guid}/increase/{productId:guid}")]
        public async Task<IActionResult> IncreaseStock(Guid warehouseId, Guid productId, [FromQuery] int amount = 1, CancellationToken cancellationToken = default)
        {
            await _warehouseService.IncreaseStock(warehouseId, productId, amount, cancellationToken);
            await _unitOfWork.SaveChangesAsync();

            var response = new MessageResponse(StatusCodes.Status200OK, "Warehouse stock decreased successfully", null);
            return Ok(response);
        }

        [HttpPost("default/decrease/{productId:guid}")]
        public async Task<IActionResult> DecreaseDefaultWarehouseStock(Guid productId, [FromQuery] int amount = 1, CancellationToken cancellationToken = default)
        {
            await _warehouseService.DecreaseDefaultWarehouseStock(productId, amount, cancellationToken);
            await _unitOfWork.SaveChangesAsync();

            var response = new MessageResponse(StatusCodes.Status200OK, "Default warehouse stock decreased successfully", null);
            return Ok(response);
        }
    }
}

using Azure;
using ECommerceDemo.Application.Abstraction.UnitOfWork;
using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.Products;
using ECommerceDemo.Application.Dtos.ProductStocks;
using ECommerceDemo.Application.Services.Products;
using ECommerceDemo.Application.Wrappers;
using ECommerceDemo.Domain.Constants;
using ECommerceDemo.Domain.Entites.Products;
using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq.Expressions;

namespace ECommerceDemo.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductController : BaseController
    {
        private readonly IProductService _productService;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly IUnitOfWork _unitOfWork;
        public ProductController(IProductService productService, IPublishEndpoint publishEndpoint, IUnitOfWork unitOfWork)
        {
            _productService = productService;
            _publishEndpoint = publishEndpoint;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var products = await _productService.GetAllAsync(cancellationToken);

            DataResponse<IEnumerable<GetAllProductsDto>> response = new DataResponse<IEnumerable<GetAllProductsDto>>(StatusCodes.Status200OK, "Products retrieved successfully", null, products);
            return Ok(response);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var product = await _productService.GetByIdAsync(id, cancellationToken);
            if (product == null) return NotFound();

            DataResponse<GetProductByIdDto> response = new DataResponse<GetProductByIdDto>(StatusCodes.Status200OK, "Product retrieved successfully", null, product);
            return Ok(response);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? name, [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice, CancellationToken cancellationToken = default)
        {
            Expression<Func<Product, bool>> predicate = p =>
                (string.IsNullOrWhiteSpace(name) || p.Name.Contains(name)) &&
                (!minPrice.HasValue || p.Price >= minPrice.Value) &&
                (!maxPrice.HasValue || p.Price <= maxPrice.Value);

            var results = await _productService.FindAsync(predicate, cancellationToken);

            DataResponse<IEnumerable<GetAllProductsDto>> response = new DataResponse<IEnumerable<GetAllProductsDto>>(StatusCodes.Status200OK, "Products retrieved successfully", null, results);
            return Ok(results);
        }

        [HttpGet("category/{categoryId:guid}")]
        public async Task<IActionResult> GetByCategory(Guid categoryId, CancellationToken cancellationToken)
        {
            var results = await _productService.GetProductsByCategory(categoryId, cancellationToken);

            DataResponse<IEnumerable<GetAllProductsDto>> response = new DataResponse<IEnumerable<GetAllProductsDto>>(StatusCodes.Status200OK, "Product created successfully", null, results);
            return Ok(response);
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var page = await _productService.GetPagedList(pageNumber, pageSize, null, cancellationToken);

            DataResponse<PagedListDto<GetAllProductsDto>> response = new DataResponse<PagedListDto<GetAllProductsDto>>(StatusCodes.Status200OK, "Product created successfully", null, page);
            return Ok(response);
        }

        [HttpGet("paged/search")]
        public async Task<IActionResult> GetPagedSearch([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? name = null, [FromQuery] decimal? minPrice = null, [FromQuery] decimal? maxPrice = null, CancellationToken cancellationToken = default)
        {
            Expression<Func<Product, bool>> predicate = p =>
                (string.IsNullOrWhiteSpace(name) || p.Name.Contains(name)) &&
                (!minPrice.HasValue || p.Price >= minPrice.Value) &&
                (!maxPrice.HasValue || p.Price <= maxPrice.Value);

            var results = await _productService.GetPagedList(pageNumber, pageSize, predicate, cancellationToken);

            DataResponse<PagedListDto<GetAllProductsDto>> response = new DataResponse<PagedListDto<GetAllProductsDto>>(StatusCodes.Status200OK, "Products retrieved successfully", null, results);
            return Ok(results);
        }

        [HttpPost]
        [Authorize(Roles = RoleConstant.Admin)]
        public async Task<IActionResult> Create(CreateProductDto dto, CancellationToken cancellationToken)
        {
            var id = await _productService.CreateAsync(dto, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            DataResponse<Guid> response = new DataResponse<Guid>(StatusCodes.Status200OK, "Product created successfully", null, id);
            return Ok(response);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = RoleConstant.Admin)]
        public async Task<IActionResult> Update(Guid id, UpdateProductDto dto, CancellationToken cancellationToken)
        {
            await _productService.UpdateAsync(id, dto, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            MessageResponse response = new MessageResponse(StatusCodes.Status200OK, "Product updated successfully", null);
            return Ok(response);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = RoleConstant.Admin)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            await _productService.DeleteAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            MessageResponse response = new MessageResponse(StatusCodes.Status200OK, "Product deleted successfully", null);
            return Ok(response);
        }
    }
}

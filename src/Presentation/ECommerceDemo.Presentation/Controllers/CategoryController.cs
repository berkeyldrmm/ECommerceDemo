using ECommerceDemo.Application.Dtos.Categories;
using ECommerceDemo.Application.Dtos.ProductCategories;
using ECommerceDemo.Application.Services.Categories;
using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Domain.Entites.Categories;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using ECommerceDemo.Application.Wrappers;
using Microsoft.AspNetCore.Authorization;
using ECommerceDemo.Domain.Constants;

namespace ECommerceDemo.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var list = await _categoryService.GetAllAsync(cancellationToken);
            var response = new DataResponse<IEnumerable<GetAllCategoriesDto>>(StatusCodes.Status200OK, "Categories retrieved successfully", null, list);
            return Ok(response);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var item = await _categoryService.GetByIdAsync(id, cancellationToken);
            if (item == null) return NotFound();
            var response = new DataResponse<GetCategoryByIdDto>(StatusCodes.Status200OK, "Category retrieved successfully", null, item);
            return Ok(response);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? name, CancellationToken cancellationToken = default)
        {
            Expression<Func<Category, bool>> predicate = c => string.IsNullOrWhiteSpace(name) || c.Name.Contains(name);
            var results = await _categoryService.FindAsync(predicate, cancellationToken);
            var response = new DataResponse<IEnumerable<GetAllCategoriesDto>>(StatusCodes.Status200OK, "Categories retrieved successfully", null, results);
            return Ok(response);
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? q = null, CancellationToken cancellationToken = default)
        {
            Expression<Func<Category, bool>>? predicate = null;
            if (!string.IsNullOrWhiteSpace(q)) predicate = c => c.Name.Contains(q);

            var page = await _categoryService.GetPagedList(pageNumber, pageSize, predicate, cancellationToken);
            var response = new DataResponse<PagedListDto<GetAllCategoriesDto>>(StatusCodes.Status200OK, "Categories retrieved successfully", null, page);
            return Ok(response);
        }

        [HttpPost]
        [Authorize(Roles = RoleConstant.Admin)]
        public async Task<IActionResult> Create(CreateCategoryDto dto, CancellationToken cancellationToken)
        {
            var id = await _categoryService.CreateAsync(dto, cancellationToken);
            var response = new DataResponse<Guid>(StatusCodes.Status200OK, "Category created successfully", null, id);
            return Ok(response);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = RoleConstant.Admin)]
        public async Task<IActionResult> Update(Guid id, UpdateCategoryDto dto, CancellationToken cancellationToken)
        {
            await _categoryService.UpdateAsync(id, dto, cancellationToken);
            var response = new MessageResponse(StatusCodes.Status200OK, "Category updated successfully", null);
            return Ok(response);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = RoleConstant.Admin)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            await _categoryService.DeleteAsync(id, cancellationToken);
            var response = new MessageResponse(StatusCodes.Status200OK, "Category deleted successfully", null);
            return Ok(response);
        }

        [HttpGet("product/{productId:guid}")]
        public async Task<IActionResult> GetCategoriesOfProduct(Guid productId, CancellationToken cancellationToken)
        {
            var categories = await _categoryService.GetCategoriesOfProduct(productId, cancellationToken);
            var response = new DataResponse<IEnumerable<GetAllCategoriesDto>>(StatusCodes.Status200OK, "Categories retrieved successfully", null, categories);
            return Ok(response);
        }

        [HttpPost("products")]
        [Authorize(Roles = RoleConstant.Admin)]
        public async Task<IActionResult> AddProductToCategory(CreateProductCategoryDto dto, CancellationToken cancellationToken)
        {
            await _categoryService.AddProductToCategory(dto, cancellationToken);
            var response = new MessageResponse(StatusCodes.Status200OK, "Product added to category successfully", null);
            return Ok(response);
        }

        [HttpDelete("products")]
        [Authorize(Roles = RoleConstant.Admin)]
        public async Task<IActionResult> RemoveProductFromCategory(CreateProductCategoryDto dto, CancellationToken cancellationToken)
        {
            await _categoryService.RemoveProductToCategory(dto, cancellationToken);
            var response = new MessageResponse(StatusCodes.Status200OK, "Product removed from category successfully", null);
            return Ok(response);
        }
    }
}

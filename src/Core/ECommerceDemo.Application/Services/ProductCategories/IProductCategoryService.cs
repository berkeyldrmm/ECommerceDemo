using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.Carts;
using ECommerceDemo.Application.Dtos.OrderItems;
using ECommerceDemo.Application.Dtos.ProductCategories;
using ECommerceDemo.Domain.Entites.Carts;
using ECommerceDemo.Domain.Entites.Categories;
using ECommerceDemo.Domain.Entites.ProductCategories;
using System.Linq.Expressions;

namespace ECommerceDemo.Application.Services.ProductCategories;

public interface IProductCategoryService
{
    Task<IEnumerable<GetAllProductCategoriesDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<GetProductCategoryByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<GetAllProductCategoriesDto>> FindAsync(Expression<Func<ProductCategory, bool>> predicate, CancellationToken cancellationToken = default);
    Task<PagedListDto<GetAllProductCategoriesDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<ProductCategory, bool>>? predicate, CancellationToken cancellationToken = default);
    Task<Guid> CreateAsync(CreateProductCategoryDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid id, UpdateProductCategoryDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}

using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.CartProducts;
using ECommerceDemo.Application.Dtos.Carts;
using ECommerceDemo.Application.Dtos.Categories;
using ECommerceDemo.Application.Dtos.ProductCategories;
using ECommerceDemo.Domain.Entites.CartProducts;
using ECommerceDemo.Domain.Entites.Carts;
using ECommerceDemo.Domain.Entites.Categories;
using System.Linq.Expressions;

namespace ECommerceDemo.Application.Services.Categories;

public interface ICategoryService
{
    Task<IEnumerable<GetAllCategoriesDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<GetCategoryByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<GetAllCategoriesDto>> FindAsync(Expression<Func<Category, bool>> predicate, CancellationToken cancellationToken = default);
    Task<PagedListDto<GetAllCategoriesDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<Category, bool>>? predicate, CancellationToken cancellationToken = default);
    Task<Guid> CreateAsync(CreateCategoryDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid id, UpdateCategoryDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    public Task<IEnumerable<GetAllCategoriesDto>> GetCategoriesOfProduct(Guid productId, CancellationToken cancellationToken);
    public Task AddProductToCategory(CreateProductCategoryDto dto, CancellationToken cancellationToken);
    public Task RemoveProductToCategory(CreateProductCategoryDto dto, CancellationToken cancellationToken);
}

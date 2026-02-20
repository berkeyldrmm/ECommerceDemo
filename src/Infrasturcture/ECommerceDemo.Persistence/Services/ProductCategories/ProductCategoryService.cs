using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.ProductCategories;
using ECommerceDemo.Application.Services.ProductCategories;
using ECommerceDemo.Domain.Entites.ProductCategories;
using System.Linq.Expressions;

namespace ECommerceDemo.Persistence.Services.ProductCategories;

public class ProductCategoryService : IProductCategoryService
{
    private readonly IProductCategoryService _productCategoryService;

    public ProductCategoryService(IProductCategoryService productCategoryService)
    {
        _productCategoryService = productCategoryService;
    }

    public Task<Guid> CreateAsync(CreateProductCategoryDto dto, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public override bool Equals(object? obj)
    {
        return obj is ProductCategoryService service &&
               EqualityComparer<IProductCategoryService?>.Default.Equals(_productCategoryService, service._productCategoryService);
    }

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<GetAllProductCategoriesDto>> FindAsync(Expression<Func<ProductCategory, bool>> predicate, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<GetAllProductCategoriesDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<GetProductCategoryByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<PagedListDto<GetAllProductCategoriesDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<ProductCategory, bool>>? predicate, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Guid id, UpdateProductCategoryDto dto, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}

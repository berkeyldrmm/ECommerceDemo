using ECommerceDemo.Application.Dtos.Categories;
using ECommerceDemo.Application.Services.Categories;
using ECommerceDemo.Domain.Entites.Categories;
using ECommerceDemo.Application.Repositories.Categories;
using System.Linq.Expressions;
using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.ProductCategories;
using ECommerceDemo.Domain.Entites.ProductCategories;

namespace ECommerceDemo.Persistence.Services.Categories;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository repository)
    {
        _categoryRepository = repository;
    }

    public async Task<Guid> CreateAsync(CreateCategoryDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new Category
        {
            Id = Guid.NewGuid(),
            Name = dto.Name
        };

        await _categoryRepository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }

    public async Task UpdateAsync(Guid id, UpdateCategoryDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _categoryRepository.GetByIdAsync(id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"Category with id {id} not found.");

        entity.Name = dto.Name;

        await _categoryRepository.UpdateAsync(entity, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _categoryRepository.GetByIdAsync(id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"Category with id {id} not found.");

        await _categoryRepository.DeleteAsync(entity, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _categoryRepository.ExistsAsync(id, cancellationToken);
    }

    public async Task<IEnumerable<GetAllCategoriesDto>> FindAsync(Expression<Func<Category, bool>> predicate, CancellationToken cancellationToken = default)
    {
        Expression<Func<Category, GetAllCategoriesDto>> selector = c => new GetAllCategoriesDto
        {
            Id = c.Id,
            Name = c.Name
        };

        return await _categoryRepository.FindAsync(cancellationToken, selector, predicate);
    }

    public async Task<IEnumerable<GetAllCategoriesDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        Expression<Func<Category, GetAllCategoriesDto>> selector = c => new GetAllCategoriesDto
        {
            Id = c.Id,
            Name = c.Name
        };

        return await _categoryRepository.GetAllAsync(cancellationToken, selector);
    }

    public async Task<GetCategoryByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Expression<Func<Category, GetCategoryByIdDto>> selector = c => new GetCategoryByIdDto
        {
            Id = c.Id,
            Name = c.Name
        };

        return await _categoryRepository.GetByIdAsync(id, cancellationToken, selector);
    }

    public async Task<PagedListDto<GetAllCategoriesDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<Category, bool>>? predicate, CancellationToken cancellationToken = default)
    {
        Expression<Func<Category, GetAllCategoriesDto>> selector = c => new GetAllCategoriesDto
        {
            Id = c.Id,
            Name = c.Name
        };

        return await _categoryRepository.GetPagedList(pageNumber, pageSize, cancellationToken,selector, predicate);
    }

    public async Task<IEnumerable<GetAllCategoriesDto>> GetCategoriesOfProduct(Guid productId, CancellationToken cancellationToken)
    {
        Expression<Func<Category, GetAllCategoriesDto>> selector = c => new GetAllCategoriesDto
        {
            Id = c.Id,
            Name = c.Name
        };

        Expression<Func<Category, bool>> predicate = c => c.ProductCategories.Any(pc => pc.ProductId == productId);

        return await _categoryRepository.FindAsync(cancellationToken, selector, predicate);
    }

    public async Task AddProductToCategory(CreateProductCategoryDto dto, CancellationToken cancellationToken)
    {
        var entity = await _categoryRepository.GetByIdAsync(dto.CategoryId, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"Category with id {dto.CategoryId} not found.");

        var productCategories = entity.ProductCategories as List<ProductCategory>;
        productCategories.Add(new ProductCategory { Id = Guid.NewGuid(), ProductId = dto.ProductId });

        await _categoryRepository.UpdateAsync(entity, cancellationToken);
    }

    public async Task RemoveProductToCategory(CreateProductCategoryDto dto, CancellationToken cancellationToken)
    {
        var entity = await _categoryRepository.GetByIdAsync(dto.CategoryId, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"Category with id {dto.CategoryId} not found.");

        var productCategories = entity.ProductCategories as List<ProductCategory>;
        productCategories.Add(new ProductCategory { Id = Guid.NewGuid(), ProductId = dto.ProductId });

        await _categoryRepository.UpdateAsync(entity, cancellationToken);
    }
}
using ECommerceDemo.Application.Dtos.Products;
using ECommerceDemo.Application.Services.Products;
using ECommerceDemo.Domain.Entites.Products;
using ECommerceDemo.Application.Repositories.Products;
using System.Linq.Expressions;
using ECommerceDemo.Application.Dtos;
using System.Linq;
using ECommerceDemo.Domain.Entites.ProductStocks;
using ECommerceDemo.Domain.Entites.ProductCategories;
using ECommerceDemo.Application.Repositories.Warehouses;

namespace ECommerceDemo.Persistence.Services.Products;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IWarehouseRepository _warehouseRepository;
    public ProductService(IProductRepository productRepository, IWarehouseRepository warehouseRepository)
    {
        _productRepository = productRepository;
        _warehouseRepository = warehouseRepository;
    }

    public async Task<Guid> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new Product
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Price = dto.Price,
            Description = dto.Description,
            OrderQuota = dto.OrderQuota,
            ProductStocks = dto.ProductStocks.Select(ps => new ProductStock
            {
                Id = Guid.NewGuid(),
                WarehouseId = ps.WarehouseId,
                Stock = ps.Stock
            }).ToList(),
            ProductCategories = dto.CategoryIds.Select(id => new ProductCategory
            {
                Id = Guid.NewGuid(),
                CategoryId = id
            }).ToList()
        };

        await _productRepository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _productRepository.GetByIdAsync<Product>(id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"Product with id {id} not found.");

        await _productRepository.DeleteAsync(entity, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _productRepository.ExistsAsync(id, cancellationToken);
    }

    public async Task<IEnumerable<GetAllProductsDto>> FindAsync(Expression<Func<Product, bool>> predicate, CancellationToken cancellationToken = default)
    {
        Expression<Func<Product, GetAllProductsDto>> selector = p => new GetAllProductsDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            IsInStock = p.ProductStocks.Any(ps => ps.Stock != 0)
        };

        return await _productRepository.FindAsync(cancellationToken, selector, predicate);
    }

    public async Task<IEnumerable<GetAllProductsDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        Expression<Func<Product, GetAllProductsDto>> selector = p => new GetAllProductsDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            IsInStock = p.ProductStocks.Any(ps => ps.Stock != 0)
        };

        return await _productRepository.GetAllAsync(cancellationToken, selector);
    }

    public async Task<GetProductByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Expression<Func<Product, GetProductByIdDto>> selector = p => new GetProductByIdDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Description = p.Description,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            IsInStock = p.ProductStocks.Any(ps => ps.Stock != 0)
        };

        return await _productRepository.GetByIdAsync(id, cancellationToken, selector);
    }

    public Task<PagedListDto<GetAllProductsDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<Product, bool>>? predicate, CancellationToken cancellationToken = default)
    {
        Expression<Func<Product, GetAllProductsDto>> selector = p => new GetAllProductsDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            IsInStock = p.ProductStocks.Any(ps => ps.Stock != 0)
        };

        return _productRepository.GetPagedList(pageNumber, pageSize, cancellationToken, selector, predicate);
    }

    public async Task UpdateAsync(Guid id, UpdateProductDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"Product with id {id} not found.");

        entity.Name = dto.Name;
        entity.Price = dto.Price;
        entity.Description = dto.Description;
        entity.OrderQuota = dto.OrderQuota;

        await _productRepository.UpdateAsync(entity, cancellationToken);
    }

    public async Task<IEnumerable<GetAllProductsDto>> GetProductsByCategory(Guid categoryId, CancellationToken cancellationToken = default)
    {
        Expression<Func<Product, GetAllProductsDto>> selector = p => new GetAllProductsDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            IsInStock = p.ProductStocks.Any(ps => ps.Stock != 0)
        };
        Expression<Func<Product, bool>> predicate = p => p.ProductCategories.Any(pc => pc.CategoryId == categoryId);
        return await _productRepository.FindAsync(cancellationToken, selector, predicate);
    }

    public async Task GetProductsByWarehouse(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        Expression<Func<Product, GetAllProductsDto>> selector = p => new GetAllProductsDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            IsInStock = p.ProductStocks.Any(ps => ps.Stock != 0)
        };
        Expression<Func<Product, bool>> predicate = p => p.ProductStocks.Any(ps => ps.WarehouseId == warehouseId && ps.Stock != 0);
        await _productRepository.FindAsync(cancellationToken, selector, predicate);
    }

    public async Task GetProductsInStock(CancellationToken cancellationToken = default)
    {
        Expression<Func<Product, GetAllProductsDto>> selector = p => new GetAllProductsDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            IsInStock = p.ProductStocks.Any(ps => ps.Stock != 0)
        };
        Expression<Func<Product, bool>> predicate = p => p.ProductStocks.Any(ps => ps.Stock != 0);
        await _productRepository.FindAsync(cancellationToken, selector, predicate);
    }

    public async Task<bool> IfProductExistsInDefaultWarehouse(Guid productId, int amount = 1, CancellationToken cancellationToken = default)
    {
        Expression<Func<Product, bool>> predicate = p => p.ProductStocks.Any(ps => ps.Warehouse.IsDefault && ps.Stock >= 1);
        return await _productRepository.ExistsAsync(productId, cancellationToken, predicate);
    }

    public async Task<bool> IfProductInStock(Guid productId, int amount = 1, CancellationToken cancellationToken = default)
    {
        Expression<Func<Product, bool>> predicate = p => p.ProductStocks.Any(ps => ps.Stock >= amount);
        return await _productRepository.ExistsAsync(productId, cancellationToken, predicate);
    }
}

using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.Warehouses;
using ECommerceDemo.Application.Repositories.ProductStocks;
using ECommerceDemo.Application.Repositories.Warehouses;
using ECommerceDemo.Application.Services.Warehouses;
using ECommerceDemo.Domain.Constants;
using ECommerceDemo.Domain.Entites.ProductStocks;
using ECommerceDemo.Domain.Entites.Warehouses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Linq.Expressions;

namespace ECommerceDemo.Persistence.Services.Warehouses;

public class WarehouseService : IWarehouseService
{
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IProductStockRepository _productStockRepository;

    public WarehouseService(IWarehouseRepository warehouseRepository, IProductStockRepository productStockRepository)
    {
        _warehouseRepository = warehouseRepository;
        _productStockRepository = productStockRepository;
    }

    public async Task<Guid> CreateAsync(CreateWarehouseDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new Warehouse
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Location = dto.Location,
            MapsUrl = dto.MapsUrl
        };

        await _warehouseRepository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _warehouseRepository.GetByIdAsync<Warehouse>(id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"Warehouse with id {id} not found.");

        await _warehouseRepository.DeleteAsync(entity, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _warehouseRepository.ExistsAsync(id, cancellationToken);
    }

    public async Task<IEnumerable<GetAllWarehousesDto>> FindAsync(Expression<Func<Warehouse, bool>> predicate, CancellationToken cancellationToken = default)
    {
        Expression<Func<Warehouse, GetAllWarehousesDto>> selector = w => new GetAllWarehousesDto
        {
            Id = w.Id,
            Name = w.Name,
            Location = w.Location,
            MapsUrl = w.MapsUrl
        };

        return await _warehouseRepository.FindAsync(cancellationToken, selector, predicate);
    }

    public async Task<IEnumerable<GetAllWarehousesDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        Expression<Func<Warehouse, GetAllWarehousesDto>> selector = w => new GetAllWarehousesDto
        {
            Id = w.Id,
            Name = w.Name,
            Location = w.Location,
            MapsUrl = w.MapsUrl
        };

        return await _warehouseRepository.GetAllAsync(cancellationToken, selector);
    }

    public async Task<GetWarehouseByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Expression<Func<Warehouse, GetWarehouseByIdDto>> selector = w => new GetWarehouseByIdDto
        {
            Id = w.Id,
            Location = w.Location,
            MapsUrl = w.MapsUrl,
            Name = w.Name
        };

        return await _warehouseRepository.GetByIdAsync(id, cancellationToken, selector);
    }

    public async Task<PagedListDto<GetAllWarehousesDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<Warehouse, bool>>? predicate, CancellationToken cancellationToken = default)
    {
        Expression<Func<Warehouse, GetAllWarehousesDto>> selector = w => new GetAllWarehousesDto
        {
            Id = w.Id,
            Name = w.Name,
            Location = w.Location,
            MapsUrl = w.MapsUrl
        };

        return await _warehouseRepository.GetPagedList(pageNumber, pageSize, cancellationToken, selector, predicate);
    }

    public async Task UpdateAsync(Guid id, UpdateWarehouseDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _warehouseRepository.GetByIdAsync(id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"Warehouse with id {id} not found.");

        entity.Name = dto.Name;
        entity.Location = dto.Location;
        entity.MapsUrl = dto.MapsUrl;

        await _warehouseRepository.UpdateAsync(entity, cancellationToken);
    }

    public async Task<Guid> GetWarehouseIdProductExists(Guid productId, int amount = 1, CancellationToken cancellationToken = default)
    {
        var warehouse = await _warehouseRepository.FirstOrDefaultAsync(w => w.ProductStocks.Any(ps => ps.ProductId == productId && ps.Stock >= amount), cancellationToken);
        return warehouse.Id;
    }

    public async Task TransferProductsToDefaultWarehouse(TransferProductsDto dto, CancellationToken cancellationToken = default)
    {
        var fromWarehouse = await _warehouseRepository.GetWithStock(w => w.Id == dto.FromId && w.ProductStocks.Any(ps => ps.ProductId == dto.ProductId && ps.Stock >= dto.TransferAmount));
        if (fromWarehouse == null)
            throw new KeyNotFoundException("Depo bulunamadı.");

        var toWarehouse = await _warehouseRepository.GetWithStock(p=>p.Id == DefaultWarehouseConstant.Id);
        if (toWarehouse == null)
            throw new KeyNotFoundException("Depo bulunamadı.");

        fromWarehouse.ProductStocks.SingleOrDefault(ps => ps.ProductId == dto.ProductId)!.Stock -= dto.TransferAmount;
        var productStock = toWarehouse.ProductStocks.FirstOrDefault(ps => ps.ProductId == dto.ProductId);
        if(productStock != null)
        {
            productStock.Stock += dto.TransferAmount;
        }
        else
        {
            toWarehouse.ProductStocks.Append(new ProductStock
            {
                Id = Guid.NewGuid(),
                ProductId = dto.ProductId,
                WarehouseId = toWarehouse.Id,
                Stock = dto.TransferAmount
            });
        }

        await _warehouseRepository.UpdateAsync(fromWarehouse, cancellationToken);
        await _warehouseRepository.UpdateAsync(toWarehouse, cancellationToken);
    }

    public async Task DecreaseDefaultWarehouseStock(Guid productId, int amount, CancellationToken cancellationToken = default)
    {
        var warehouse = await _warehouseRepository.GetWithStock(w => w.IsDefault && w.ProductStocks.Any(ps => ps.ProductId == productId && ps.Stock >= amount), cancellationToken);
        if (warehouse == null)
            throw new BadHttpRequestException("Depoda yeterli ürün yok.");
        warehouse.ProductStocks.SingleOrDefault(ps => ps.ProductId == productId)!.Stock -= amount;
    }

    public async Task IncreaseStock(Guid warehouseId, Guid productId, int amount, CancellationToken cancellationToken = default)
    {
        var warehouse = await _warehouseRepository.GetWithStock(w => w.Id == warehouseId, cancellationToken);
        
        if(warehouse.ProductStocks == null || !warehouse.ProductStocks.Any(ps => ps.ProductId == productId))
        {
            await _productStockRepository.AddAsync(new ProductStock
            {
                Id = Guid.NewGuid(),
                ProductId = productId,
                WarehouseId = warehouseId,
                Stock = amount
            });
        }
        else
        {
            warehouse.ProductStocks.SingleOrDefault(ps => ps.ProductId == productId)!.Stock += amount;
        }
    }
}

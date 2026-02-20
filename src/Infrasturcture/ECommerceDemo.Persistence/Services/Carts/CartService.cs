using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.CartProducts;
using ECommerceDemo.Application.Dtos.Carts;
using ECommerceDemo.Application.Repositories.CartProducts;
using ECommerceDemo.Application.Repositories.Carts;
using ECommerceDemo.Application.Repositories.Products;
using ECommerceDemo.Application.Services.Carts;
using ECommerceDemo.Domain.Entites.CartProducts;
using ECommerceDemo.Domain.Entites.Carts;
using Microsoft.AspNetCore.Http;
using System.Linq.Expressions;

namespace ECommerceDemo.Persistence.Services.Carts;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICartProductRepository _cartProductRepository;

    public CartService(ICartRepository cartRepository, IProductRepository productRepository, ICartProductRepository cartProductRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _cartProductRepository = cartProductRepository;
    }

    public async Task<Guid> CreateAsync(Guid? userId, CancellationToken cancellationToken = default)
    {
        var entity = new Cart
        {
            Id = Guid.NewGuid(),
            UserId = userId ?? Guid.NewGuid(),
            Total = 0m
        };

        await _cartRepository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }

    public async Task UpdateAsync(Guid id, UpdateCartDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _cartRepository.GetByIdAsync<Cart>(id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"Cart with id {id} not found.");

        var cartproduct = entity.CartProducts.SingleOrDefault(cp => cp.ProductId == dto.ProductId);
        cartproduct.Amount = dto.Amount;
        cartproduct.SubTotal = cartproduct.Product.Price * dto.Amount;

        await _cartRepository.UpdateAsync(entity, cancellationToken);
    }

    public async Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var entity = await _cartRepository.FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException("Cart not found.");

        await _cartRepository.DeleteAsync(entity, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _cartRepository.ExistsAsync(id, cancellationToken);
    }

    public async Task<IEnumerable<GetAllCartsDto>> FindAsync(Expression<Func<Cart, bool>> predicate, CancellationToken cancellationToken = default)
    {
        Expression<Func<Cart, GetAllCartsDto>> selector = c => new GetAllCartsDto
        {
            Id = c.Id,
            CustomerUsername = c.User.UserName,
            Total = c.Total,
            CartProducts = c.CartProducts.Select(cp => new GetAllCartProductsDto
            {
                Id = cp.Id,
                ProductName = cp.Product.Name,
                Amount = cp.Amount,
                SubTotal = cp.SubTotal
            }).ToList()
        };

        return await _cartRepository.FindAsync(cancellationToken, selector, predicate);
    }

    public async Task<IEnumerable<GetAllCartsDto?>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        Expression<Func<Cart, GetAllCartsDto>> selector = c => new GetAllCartsDto
        {
            Id = c.Id,
            CustomerUsername = c.User.UserName,
            Total = c.Total,
            CartProducts = c.CartProducts.Select(cp => new GetAllCartProductsDto
            {
                Id = cp.Id,
                ProductName = cp.Product.Name,
                Amount = cp.Amount,
                SubTotal = cp.SubTotal
            }).ToList()
        };

        return await _cartRepository.GetAllAsync(cancellationToken, selector);
    }

    public async Task<GetCartByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Expression<Func<Cart, GetCartByIdDto>> selector = c => new GetCartByIdDto
        {
            Id = c.Id,
            CustomerUsername = c.User.UserName,
            Total = c.Total,
            CartProducts = c.CartProducts.Select(cp => new GetAllCartProductsDto
            {
                Id = cp.Id,
                ProductName = cp.Product.Name,
                Amount = cp.Amount,
                SubTotal = cp.SubTotal
            }).ToList()
        };

        return await _cartRepository.GetByIdAsync(id, cancellationToken, selector);
    }

    public async Task<TResult?> GetByUserAsync<TResult>(Guid userId, CancellationToken cancellationToken = default, Expression<Func<Cart, TResult>>? selector = null)
    {
        var user = await _cartRepository.FindAsync(cancellationToken, selector, u => u.UserId == userId);
        return user.SingleOrDefault();
    }

    public async Task<PagedListDto<GetAllCartsDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<Cart, bool>>? predicate, CancellationToken cancellationToken = default)
    {
        Expression<Func<Cart, GetAllCartsDto>> selector = c => new GetAllCartsDto
        {
            Id = c.Id,
            CustomerUsername = c.User.UserName,
            Total = c.Total,
            CartProducts = c.CartProducts.Select(cp => new GetAllCartProductsDto
            {
                Id = cp.Id,
                ProductName = cp.Product.Name,
                Amount = cp.Amount,
                SubTotal = cp.SubTotal
            }).ToList()
        };

        return await _cartRepository.GetPagedList(pageNumber, pageSize, cancellationToken, selector, predicate);
    }

    public async Task AddProductToCart(Guid userId, CreateCartProductDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _cartRepository.GetWithProductsByUser(userId, cancellationToken);
        if (entity == null)
        {
            var cartId = await CreateAsync(userId, cancellationToken);
        }

        var cartproducts = entity.CartProducts as List<CartProduct>;

        if (cartproducts.Any(cp => cp.ProductId == dto.ProductId))
        {
            var cartproduct = await _cartProductRepository.FirstOrDefaultAsync(cp => cp.ProductId == dto.ProductId);
            cartproduct.Amount += dto.Amount;

            await _cartProductRepository.UpdateAsync(cartproduct, cancellationToken);
        }
        else
        {
            await _cartProductRepository.AddAsync(new CartProduct
            {
                Id = Guid.NewGuid(),
                CartId = entity.Id,
                ProductId = dto.ProductId,
                Amount = dto.Amount,
                SubTotal = (await _productRepository.GetByIdAsync(dto.ProductId, cancellationToken, p => p.Price)) * dto.Amount
            });
        }

        entity.Total = entity.CartProducts.Sum(cp => cp.SubTotal);
        await _cartRepository.UpdateAsync(entity, cancellationToken);
    }

    public async Task RemoveProductFromCart(Guid userId, Guid productId, CancellationToken cancellationToken = default)
    {
        var entity = await _cartRepository.GetWithProductsByUser(userId, cancellationToken);
        if (entity == null)
            throw new BadHttpRequestException($"Cart not found.");

        var cartproducts = entity.CartProducts as List<CartProduct>;
        if(!cartproducts.Any(cp => cp.ProductId == productId))
            throw new BadHttpRequestException($"Bu ürün sepette bulunmamaktadır.");

        var cartproduct = cartproducts.SingleOrDefault(cp => cp.ProductId == productId);
        await _cartProductRepository.DeleteAsync(cartproduct);

        await _cartRepository.UpdateAsync(entity, cancellationToken);
    }

    public async Task UpdateProductAmountInCart(Guid userId, Guid productId, int amount, CancellationToken cancellationToken = default)
    {
        var entity = await _cartRepository.GetWithProductsByUser(userId, cancellationToken);
        if (entity == null)
            throw new BadHttpRequestException($"Cart not found.");

        var cartproducts = entity.CartProducts as List<CartProduct>;
        var cartproduct = cartproducts.SingleOrDefault(cp => cp.ProductId == productId);
        
        if (cartproduct.Amount < cartproduct.Product.OrderQuota) cartproduct.Amount = amount;
        else throw new BadHttpRequestException($"Bu üründen en fazla {cartproduct.Product.OrderQuota} adet sipariş verebilirsiniz.");

        await _cartRepository.UpdateAsync(entity, cancellationToken);
    }

    public async Task<GetCartByIdDto> GetByUser(Guid userId, CancellationToken cancellationToken = default)
    {
        Expression<Func<Cart, GetCartByIdDto>> selector = c => new GetCartByIdDto
        {
            Id = c.Id,
            CustomerUsername = c.User.UserName,
            Total = c.Total,
            CartProducts = c.CartProducts.Select(cp => new GetAllCartProductsDto
            {
                Id = cp.Id,
                ProductName = cp.Product.Name,
                Amount = cp.Amount,
                SubTotal = cp.SubTotal
            }).ToList()
        };

        return await _cartRepository.FirstOrDefaultAsync<GetCartByIdDto>(selector, c => c.UserId == userId);
    }
}

using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.CartProducts;
using ECommerceDemo.Application.Dtos.Carts;
using ECommerceDemo.Domain.Entites.Carts;
using System.Linq.Expressions;

namespace ECommerceDemo.Application.Services.Carts;

public interface ICartService
{
    Task<IEnumerable<GetAllCartsDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<GetCartByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<GetAllCartsDto>> FindAsync(Expression<Func<Cart, bool>> predicate, CancellationToken cancellationToken = default);
    public Task<GetCartByIdDto> GetByUser(Guid userId, CancellationToken cancellationToken = default);
    Task<PagedListDto<GetAllCartsDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<Cart, bool>>? predicate, CancellationToken cancellationToken = default);
    Task<Guid> CreateAsync(Guid? userId, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid id, UpdateCartDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    public Task AddProductToCart(Guid userId, CreateCartProductDto dto, CancellationToken cancellationToken = default);
    public Task RemoveProductFromCart(Guid userId, Guid productId, CancellationToken cancellationToken = default);
    public Task UpdateProductAmountInCart(Guid userId, Guid productId, int amount, CancellationToken cancellationToken = default);
}

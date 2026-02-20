using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.Carts;
using ECommerceDemo.Application.Dtos.User;
using ECommerceDemo.Domain.Entites.Carts;
using ECommerceDemo.Domain.Entites.Users;
using System.Linq.Expressions;

namespace ECommerceDemo.Application.Services.Users;

public interface IUserService
{
    Task<IEnumerable<GetAllUsersDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<GetUserByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<GetAllUsersDto>> FindAsync(Expression<Func<User, bool>> predicate, CancellationToken cancellationToken = default);
    Task<PagedListDto<GetAllUsersDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<User, bool>>? predicate, CancellationToken cancellationToken = default);
    Task<Guid> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid id, UpdateUserDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}

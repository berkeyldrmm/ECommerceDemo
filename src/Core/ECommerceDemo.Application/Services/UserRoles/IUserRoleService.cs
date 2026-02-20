using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.Carts;
using ECommerceDemo.Application.Dtos.Products;
using ECommerceDemo.Application.Dtos.UserRoles;
using ECommerceDemo.Domain.Entites.Carts;
using ECommerceDemo.Domain.Entites.Categories;
using ECommerceDemo.Domain.Entites.UserRoles;
using System.Linq.Expressions;

namespace ECommerceDemo.Application.Services.UserRoles;

public interface IUserRoleService
{
    Task<IEnumerable<GetAllUserRolesDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<GetUserRoleByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<GetAllUserRolesDto>> FindAsync(Expression<Func<UserRole, bool>> predicate, CancellationToken cancellationToken = default);
    Task<PagedListDto<GetAllUserRolesDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<UserRole, bool>>? predicate, CancellationToken cancellationToken = default);
    Task<Guid> CreateAsync(CreateUserRoleDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid id, UpdateUserRoleDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}

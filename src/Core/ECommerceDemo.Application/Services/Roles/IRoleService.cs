using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.Carts;
using ECommerceDemo.Application.Dtos.Products;
using ECommerceDemo.Application.Dtos.Roles;
using ECommerceDemo.Domain.Entites.Carts;
using ECommerceDemo.Domain.Entites.Categories;
using ECommerceDemo.Domain.Entites.Roles;
using System.Linq.Expressions;

namespace ECommerceDemo.Application.Services.Roles;

public interface IRoleService
{
    Task<IEnumerable<GetAllRoleDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<GetRoleByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<GetAllRoleDto>> FindAsync(Expression<Func<Role, bool>> predicate, CancellationToken cancellationToken = default);
    Task<PagedListDto<GetAllRoleDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<Role, bool>>? predicate, CancellationToken cancellationToken = default);
    Task<Guid> CreateAsync(CreateRoleDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid id, UpdateRoleDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}

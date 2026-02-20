using ECommerceDemo.Application.Dtos.UserRoles;
using ECommerceDemo.Application.Services.UserRoles;
using ECommerceDemo.Domain.Entites.UserRoles;
using ECommerceDemo.Application.Repositories.UserRoles;
using System.Linq.Expressions;
using ECommerceDemo.Application.Dtos;

namespace ECommerceDemo.Persistence.Services.UserRoles;

public class UserRoleService : IUserRoleService
{
    private readonly IUserRoleRepository _userRoleRepository;

    public UserRoleService(IUserRoleRepository userRoleRepository)
    {
        _userRoleRepository = userRoleRepository;
    }

    public Task<Guid> CreateAsync(CreateUserRoleDto dto, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<GetAllUserRolesDto>> FindAsync(Expression<Func<UserRole, bool>> predicate, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<GetAllUserRolesDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<GetUserRoleByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<PagedListDto<GetAllUserRolesDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<UserRole, bool>>? predicate, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Guid id, UpdateUserRoleDto dto, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}

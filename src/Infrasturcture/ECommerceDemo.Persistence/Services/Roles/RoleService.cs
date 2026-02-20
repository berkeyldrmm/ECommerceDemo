using ECommerceDemo.Application.Dtos.Roles;
using ECommerceDemo.Application.Services.Roles;
using ECommerceDemo.Domain.Entites.Roles;
using ECommerceDemo.Application.Repositories.Roles;
using System.Linq.Expressions;
using ECommerceDemo.Application.Dtos;

namespace ECommerceDemo.Persistence.Services.Roles;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _roleRepository;

    public RoleService(IRoleRepository repository)
    {
        _roleRepository = repository;
    }

    public async Task<Guid> CreateAsync(CreateRoleDto dto, CancellationToken cancellationToken = default)
    {
        var entity = new Role
        {
            Id = Guid.NewGuid(),
            Name = dto.Name
        };

        await _roleRepository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _roleRepository.GetByIdAsync<Role>(id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"Role with id {id} not found.");

        await _roleRepository.DeleteAsync(entity, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _roleRepository.ExistsAsync(id, cancellationToken);
    }

    public async Task<IEnumerable<GetAllRoleDto>> FindAsync(Expression<Func<Role, bool>> predicate, CancellationToken cancellationToken = default)
    {
        Expression<Func<Role, GetAllRoleDto>> selector = r => new GetAllRoleDto
        {
            Id = r.Id,
            Name = r.Name
        };

        return await _roleRepository.FindAsync<GetAllRoleDto>(cancellationToken, selector, predicate);
    }

    public async Task<IEnumerable<GetAllRoleDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        Expression<Func<Role, GetAllRoleDto>> selector = r => new GetAllRoleDto
        {
            Id = r.Id,
            Name = r.Name
        };

        return await _roleRepository.GetAllAsync(cancellationToken, selector);
    }

    public async Task<GetRoleByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Expression<Func<Role, GetRoleByIdDto>> selector = r => new GetRoleByIdDto
        {
            Id = r.Id,
            Name = r.Name
        };

        return await _roleRepository.GetByIdAsync(id, cancellationToken, selector);
    }

    public async Task<PagedListDto<GetAllRoleDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<Role, bool>>? predicate, CancellationToken cancellationToken = default)
    {
        Expression<Func<Role, GetAllRoleDto>> selector = r => new GetAllRoleDto
        {
            Id = r.Id,
            Name = r.Name
        };

        return await _roleRepository.GetPagedList(pageNumber, pageSize, cancellationToken, selector, predicate);
    }

    public async Task UpdateAsync(Guid id, UpdateRoleDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _roleRepository.GetByIdAsync<Role>(id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"Role with id {id} not found.");

        entity.Name = dto.Name;

        await _roleRepository.UpdateAsync(entity, cancellationToken);
    }

    public async Task GetUserRoles(Guid userId, CancellationToken cancellationToken = default)
    {
        await _roleRepository.FindAsync(cancellationToken, r => new GetAllRoleDto { Id = r.Id, Name = r.Name }, r => r.UserRoles.Any(ur => ur.UserId == userId));
    }
}

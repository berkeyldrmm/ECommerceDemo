using ECommerceDemo.Application.Dtos.User;
using ECommerceDemo.Application.Services.Users;
using ECommerceDemo.Domain.Entites.Users;
using ECommerceDemo.Application.Repositories.Users;
using System.Linq.Expressions;
using ECommerceDemo.Application.Dtos;
using Microsoft.AspNetCore.Identity;
using System.Linq;

namespace ECommerceDemo.Persistence.Services.Users;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Guid> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.Password != dto.PasswordConfirm)
            throw new ArgumentException("Password and confirmation do not match.");

        var entity = new User
        {
            Id = Guid.NewGuid(),
            NameSurname = dto.NameSurname,
            UserName = dto.Username,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber ?? string.Empty
        };

        var hasher = new PasswordHasher<User>();
        entity.PasswordHash = hasher.HashPassword(entity, dto.Password);

        await _userRepository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _userRepository.GetByIdAsync<User>(id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"User with id {id} not found.");

        await _userRepository.DeleteAsync(entity, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _userRepository.ExistsAsync(id, cancellationToken);
    }

    public async Task<IEnumerable<GetAllUsersDto>> FindAsync(Expression<Func<User, bool>> predicate, CancellationToken cancellationToken = default)
    {
        Expression<Func<User, GetAllUsersDto>> selector = u => new GetAllUsersDto
        {
            Id = u.Id,
            NameSurname = u.NameSurname,
            Username = u.UserName,
            PhoneNumber = u.PhoneNumber,
            Email = u.Email
        };

        return await _userRepository.FindAsync(cancellationToken, selector, predicate);
    }

    public async Task<IEnumerable<GetAllUsersDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        Expression<Func<User, GetAllUsersDto>> selector = u => new GetAllUsersDto
        {
            Id = u.Id,
            NameSurname = u.NameSurname,
            Username = u.UserName,
            PhoneNumber = u.PhoneNumber,
            Email = u.Email
        };

        return await _userRepository.GetAllAsync(cancellationToken, selector);
    }

    public async Task<GetUserByIdDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Expression<Func<User, GetUserByIdDto>> selector = u => new GetUserByIdDto
        {
            Id = u.Id,
            NameSurname = u.NameSurname,
            Username = u.UserName,
            PhoneNumber = u.PhoneNumber,
            Email = u.Email
        };

        return await _userRepository.GetByIdAsync(id, cancellationToken, selector);
    }

    public async Task<PagedListDto<GetAllUsersDto>> GetPagedList(int pageNumber, int pageSize, Expression<Func<User, bool>>? predicate, CancellationToken cancellationToken = default)
    {
        Expression<Func<User, GetAllUsersDto>> selector = u => new GetAllUsersDto
        {
            Id = u.Id,
            NameSurname = u.NameSurname,
            Username = u.UserName,
            PhoneNumber = u.PhoneNumber,
            Email = u.Email
        };

        return await _userRepository.GetPagedList(pageNumber, pageSize, cancellationToken, selector, predicate);
    }

    public async Task UpdateAsync(Guid id, UpdateUserDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _userRepository.GetByIdAsync<User>(id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"User with id {id} not found.");

        // Update fields when provided in DTO. DTO currently empty - implement mapping when fields added.

        await _userRepository.UpdateAsync(entity, cancellationToken);
    }
}

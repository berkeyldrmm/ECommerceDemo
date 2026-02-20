using ECommerceDemo.Application.Wrappers;
using ECommerceDemo.Domain.Entites.Users;

namespace ECommerceDemo.Application.Abstraction.Authentication;

public interface IJwtProvider
{
    Task<LoginResponse> CreateToken(User user, IList<string> roles);
}

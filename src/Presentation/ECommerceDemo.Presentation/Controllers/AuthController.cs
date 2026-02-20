using ECommerceDemo.Application.Abstraction.Authentication;
using ECommerceDemo.Application.Dtos.Auth;
using ECommerceDemo.Application.Wrappers;
using ECommerceDemo.Domain.Constants;
using ECommerceDemo.Domain.Entites.Users;
using ECommerceDemo.Domain.Events;
using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDemo.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : BaseController
    {
        private readonly UserManager<User> _userManager;
        private readonly IJwtProvider _jwtProvider;
        private readonly IPublishEndpoint _publishEndpoint;
        public AuthController(UserManager<User> userManager, IJwtProvider jwtProvider, IPublishEndpoint publishEndpoint)
        {
            _userManager = userManager;
            _jwtProvider = jwtProvider;
            _publishEndpoint = publishEndpoint;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto, CancellationToken cancellationToken)
        {
            User? user = await _userManager.Users.Where(u => u.Email == dto.UsernameOrEmail || u.UserName == dto.UsernameOrEmail)
               .FirstOrDefaultAsync();

            if (user == null) throw new BadHttpRequestException("User could not found!");

            bool result = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (result)
            {
                var roles = await _userManager.GetRolesAsync(user);
                return Ok(await _jwtProvider.CreateToken(user, roles));
            }

            throw new BadHttpRequestException("Username or password incorrect!");
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto, CancellationToken cancellationToken)
        {
            if (dto.Password != dto.PasswordConfirm)
                throw new BadHttpRequestException("Password and confirmation do not match.");
            
            var user = new User
            {
                Id = Guid.NewGuid(),
                NameSurname = dto.NameSurname,
                UserName = dto.Username,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber ?? string.Empty
            };
            var result = await _userManager.CreateAsync(user, dto.Password);
            if (result.Succeeded)
            {
                await _publishEndpoint.Publish(new SendRegistrationEmailEvent
                {
                    ReceiverNameSurname = dto.NameSurname,
                    RecieverEmail = dto.Email
                });

                return Ok(new MessageResponse(StatusCodes.Status200OK, "User has been registered successfully.", null));
            }
            throw new Exception(string.Join(Environment.NewLine, result.Errors.Select(e => e.Description)));
        }
    }
}

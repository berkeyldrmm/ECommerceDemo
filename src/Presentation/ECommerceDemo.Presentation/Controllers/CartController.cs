using ECommerceDemo.Application.Abstraction.UnitOfWork;
using ECommerceDemo.Application.Dtos;
using ECommerceDemo.Application.Dtos.CartProducts;
using ECommerceDemo.Application.Dtos.Carts;
using ECommerceDemo.Application.Services.Carts;
using ECommerceDemo.Application.Wrappers;
using ECommerceDemo.Domain.Constants;
using ECommerceDemo.Domain.Entites.Carts;
using ECommerceDemo.Domain.Entites.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace ECommerceDemo.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : BaseController
    {
        private readonly ICartService _cartService;
        private readonly IUnitOfWork _unitOfWork;

        public CartController(ICartService cartService, IUnitOfWork unitOfWork)
        {
            _cartService = cartService;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        [Authorize(Roles = RoleConstant.Admin)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var carts = await _cartService.GetAllAsync(cancellationToken);

            DataResponse<IEnumerable<GetAllCartsDto>> response = new DataResponse<IEnumerable<GetAllCartsDto>>(StatusCodes.Status200OK, "Carts retrieved successfully", null, carts);
            return Ok(response);
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = RoleConstant.Admin)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var cart = await _cartService.GetByIdAsync(id, cancellationToken);
            if (cart == null) return NotFound();
            
            DataResponse<GetCartByIdDto> response = new DataResponse<GetCartByIdDto>(StatusCodes.Status200OK, "Cart retrieved successfully", null, cart);
            return Ok(response);
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetByUser(CancellationToken cancellationToken)
        {
            var cart = await _cartService.GetByUser(UserId, cancellationToken);
            if (cart == null) return NotFound(new MessageResponse(404, "Kullanıcıya ait sepet yok.", "Kullanıcıya ait sepet yok."));

            DataResponse<GetCartByIdDto> response = new DataResponse<GetCartByIdDto>(StatusCodes.Status200OK, "Cart retrieved successfully", null, cart);
            return Ok(response);
        }

        [HttpGet("user/{userId:guid}")]
        [Authorize(Roles = RoleConstant.Admin)]
        public async Task<IActionResult> GetByUser(Guid userId, CancellationToken cancellationToken)
        {
            var cart = await _cartService.GetByUser(userId, cancellationToken);

            DataResponse<GetCartByIdDto> response = new DataResponse<GetCartByIdDto>(StatusCodes.Status200OK, "Cart retrieved successfully", null, cart);
            return Ok(response);
        }

        [HttpGet("paged")]
        [Authorize(Roles = RoleConstant.Admin)]
        public async Task<IActionResult> GetPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] Guid? userId = null, CancellationToken cancellationToken = default)
        {
            Expression<Func<Cart, bool>>? predicate = null;
            if (userId.HasValue) predicate = c => c.UserId == userId.Value;

            var page = await _cartService.GetPagedList(pageNumber, pageSize, predicate, cancellationToken);

            DataResponse<PagedListDto<GetAllCartsDto>> response = new DataResponse<PagedListDto<GetAllCartsDto>>(StatusCodes.Status200OK, "Carts retrieved successfully", null, page);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            var id = await _cartService.CreateAsync(UserId, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            DataResponse<Guid> response = new DataResponse<Guid>(StatusCodes.Status200OK, "Cart created successfully", null, id);
            return Ok(response);
        }

        [HttpPost("product")]
        public async Task<IActionResult> AddProductToCart(CreateCartProductDto dto, CancellationToken cancellationToken)
        {
            await _cartService.AddProductToCart(UserId, dto, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            MessageResponse response = new MessageResponse(StatusCodes.Status200OK, "Product added to cart successfully", null);
            return Ok(response);
        }

        [HttpDelete("product/{productId:guid}")]
        public async Task<IActionResult> RemoveProductFromCart(Guid productId, CancellationToken cancellationToken)
        {
            await _cartService.RemoveProductFromCart(UserId, productId, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            MessageResponse response = new MessageResponse(StatusCodes.Status200OK, "Product removed from cart successfully", null);
            return Ok(response);
        }

        [HttpPost("product/amount/{productId:guid}")]
        public async Task<IActionResult> IncreaseProductAmount(Guid productId, int amount, CancellationToken cancellationToken)
        {
            await _cartService.UpdateProductAmountInCart(UserId, productId, amount, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            MessageResponse response = new MessageResponse(StatusCodes.Status200OK, "Product amount increased successfully", null);
            return Ok(response);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(CancellationToken cancellationToken)
        {
            await _cartService.DeleteAsync(UserId, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            MessageResponse response = new MessageResponse(StatusCodes.Status200OK, "Cart deleted successfully", null);
            return Ok(response);
        }
    }
}

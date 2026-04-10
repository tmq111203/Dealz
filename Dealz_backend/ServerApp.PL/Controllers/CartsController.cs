using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerApp.BLL.Services;
using ServerApp.BLL.Services.InterfaceServices;
using ServerApp.BLL.ViewModels;
using System.Security.Claims;

namespace ServerApp.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartsController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly IUserService _userService;
        public CartsController(ICartService cartService, IUserService userService)
        {
            _cartService = cartService;
            _userService = userService;
        }

        // GET: api/cart/items?userId=1
        [HttpGet("items")]
        public async Task<IActionResult> GetCartItems()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Ok(new
                {
                    success = false,
                    message = "Vui lòng đăng nhập"
                });
            }
            var items = await _cartService.GetCartItemsAsync(int.Parse(userId));
            return Ok(items);
        }

        // PUT: api/cart/update
        [HttpPut("update")]
        public async Task<IActionResult> UpdateCart([FromQuery] int productId, [FromQuery] int quantity)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Ok(new
                {
                    success = false,
                    message = "Vui lòng đăng nhập"
                });
            }
            var user = await _userService.GetByUserIdAsync(int.Parse(userId));
            var cartid = await _cartService.GetCartByUserIdAsync(int.Parse(userId));
            var input = new InputCartItemVm { CartID = cartid.CartID, ProductID = productId, Quantity = quantity };
            var result = await _cartService.UpdateCartAsync(input);
            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        // DELETE: api/cart/remove
        [HttpDelete("remove")]
        public async Task<IActionResult> RemoveFromCart([FromQuery] int productId, [FromQuery] int quantity)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Ok(new
                {
                    success = false,
                    message = "Vui lòng đăng nhập"
                });
            }
            var cartid = await _cartService.GetCartByUserIdAsync(int.Parse(userId));
            var input = new InputCartItemVm { CartID = cartid.CartID, ProductID = productId, Quantity = quantity };
            var result = await _cartService.RemoveFromCartAsync(input);
            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        // GET: api/cart/total?userId=1
        [HttpGet("total")]
        public async Task<IActionResult> GetCartTotal()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Ok(new
                {
                    success = false,
                    message = "Vui lòng đăng nhập"
                });
            }
            var total = await _cartService.GetCartTotalAsync(int.Parse(userId));
            return Ok(total);
        }
    }
}

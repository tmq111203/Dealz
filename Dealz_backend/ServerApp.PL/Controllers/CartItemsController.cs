using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerApp.BLL.Services.InterfaceServices;
using ServerApp.BLL.ViewModels;
using System.Security.Claims;

namespace ServerApp.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartItemsController : ControllerBase
    {
        private readonly ICartItemService _cartItemService;
        private readonly ICartService _cartService;

        public CartItemsController(ICartItemService cartItemService, ICartService cartService)
        {
            _cartItemService = cartItemService;
            _cartService = cartService;
        }

        [HttpGet("by-cart")]
        public async Task<IActionResult> GetByCartId()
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
            var items = await _cartItemService.GetCartItemsByCartIdAsync(cartid.CartID);
            return Ok(items);
        }

        [HttpGet("{cartItemId}")]
        public async Task<IActionResult> GetById(int cartItemId)
        {
            var item = await _cartItemService.GetCartItemByIdAsync(cartItemId);
            if (item == null)
                return NotFound("Cart item not found");

            return Ok(item);
        }

        [HttpPost("add-or-update")]
        public async Task<IActionResult> AddOrUpdate([FromBody] InputCartItemVm input)
        {
            var result = await _cartItemService.AddOrUpdateCartItemAsync(input);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpDelete("{cartItemId}")]
        public async Task<IActionResult> Delete(int cartItemId)
        {
            var result = await _cartItemService.RemoveCartItemAsync(cartItemId);
            if (result.Success)
                return Ok(result);
            return NotFound(result);
        }
    }
}

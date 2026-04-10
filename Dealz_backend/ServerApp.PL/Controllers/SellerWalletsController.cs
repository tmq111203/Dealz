using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerApp.BLL.Services.InterfaceServices;
using ServerApp.BLL.ViewModels;
using System.Security.Claims;

namespace ServerApp.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SellerWalletsController : ControllerBase
    {
        private readonly ISellerWalletService _sellerWalletService;

        public SellerWalletsController(ISellerWalletService sellerWalletService)
        {
            _sellerWalletService = sellerWalletService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _sellerWalletService.GetAllVmAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _sellerWalletService.GetVmByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }
        [HttpGet("get-by-sellerid")]
        public async Task<IActionResult> GetBySellerId()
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

            int sellerId = int.Parse(userId);
            var result = await _sellerWalletService.GetWalletInfoBySellerIdAsync(sellerId);

            if (result == null)
            {
                // Tạo mới SellerWallet nếu chưa có
                var inputVm = new InputSellerWalletVm
                {
                    SellerId = sellerId,
                    Balance = 0,
                    PendingAmount = 0,
                    LastUpdated = DateTime.Now
                };

                var addResult = await _sellerWalletService.AddAsync(inputVm);
                if (addResult <= 0)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Không thể tạo ví mới cho người bán"
                    });
                }

                // Lấy lại thông tin ví sau khi tạo
                result = await _sellerWalletService.GetWalletInfoBySellerIdAsync(sellerId);
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(InputSellerWalletVm input)
        {
            var newId = await _sellerWalletService.AddAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = newId }, input);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, InputSellerWalletVm input)
        {
            var result = await _sellerWalletService.UpdateAsync(id, input);
            if (result == 0) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _sellerWalletService.DeleteVmAsync(id);
            if (result == 0) return NotFound();
            return NoContent();
        }
        [HttpGet("get-by-sellerid-admin/{sellerId}")]
        public async Task<IActionResult> GetBySellerIdAdmin(int sellerId)
        {
            var result = await _sellerWalletService.GetWalletInfoBySellerIdAsync(sellerId);
            return Ok(result);
        }
    }
}

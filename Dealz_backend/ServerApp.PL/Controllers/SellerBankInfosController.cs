using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerApp.BLL.Services.InterfaceServices;
using ServerApp.BLL.ViewModels;
using System.Security.Claims;

namespace ServerApp.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SellerBankInfosController : ControllerBase
    {
        private readonly ISellerBankInfoService _sellerBankInfoService;

        public SellerBankInfosController(ISellerBankInfoService sellerBankInfoService)
        {
            _sellerBankInfoService = sellerBankInfoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _sellerBankInfoService.GetAllVmAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _sellerBankInfoService.GetVmByIdAsync(id);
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
            var result = await _sellerBankInfoService.GetSellerBankInfoBySellerIdAsync(sellerId);

            if (result == null)
            {
                // Tạo mới SellerWallet nếu chưa có
                var inputVm = new InputSellerBankInfoVm()
                {
                    SellerId = sellerId,
                    BankName = "None",
                    AccountNumber = "None",
                    AccountHolder = "None",
                    CreatedAt = DateTime.Now
                };

                var addResult = await _sellerBankInfoService.AddAsync(inputVm);
                if (addResult <= 0)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Không thể tạo ví mới cho người bán"
                    });
                }

                // Lấy lại thông tin ví sau khi tạo
                result = await _sellerBankInfoService.GetSellerBankInfoBySellerIdAsync(sellerId);
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(InputSellerBankInfoVm input)
        {
            var newId = await _sellerBankInfoService.AddAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = newId }, input);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, InputSellerBankInfoVm input)
        {
            var result = await _sellerBankInfoService.UpdateAsync(id, input);
            if (result == 0) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _sellerBankInfoService.DeleteVmAsync(id);
            if (result == 0) return NotFound();
            return NoContent();
        }
        [HttpGet("get-by-sellerid-admin/{sellerId}")]
        public async Task<IActionResult> GetBySellerIdAdmin(int sellerId)
        {
            var result = await _sellerBankInfoService.GetSellerBankInfoBySellerIdAsync(sellerId);
            return Ok(result);
        }
    }
}

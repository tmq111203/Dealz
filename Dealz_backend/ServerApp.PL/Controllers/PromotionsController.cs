using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerApp.BLL.Services.InterfaceServices;
using ServerApp.BLL.ViewModels;

namespace ServerApp.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PromotionsController : ControllerBase
    {
        private readonly IPromotionService _promotionService;
        public PromotionsController(IPromotionService promotionService)
        {
            _promotionService = promotionService;
        }
        [HttpGet("get-all-codes")]
        public async Task<ActionResult<IEnumerable<PromotionVm>>> GetPromotions()
        {
            var result = await _promotionService.GetAllPromotionAsync();
            return Ok(result); // 200 OK nếu có dữ liệu.
        }
        [HttpGet("get-code-by-id/{id}")]
        public async Task<ActionResult<PromotionVm>> GetPromotion(int id)
        {
            var result = await _promotionService.GetByPromotionIdAsync(id);

            if (result == null)
            {
                return NotFound(new { Message = $"Codes with ID {id} not found." }); // 404 Not Found nếu không tìm thấy.
            }

            return Ok(result); // 200 OK nếu tìm thấy.
        }
        [HttpPost("add-new-code")]
        public async Task<ActionResult<PromotionVm>> PostCategory(InputPromotionVm promotionVm)
        {
            var result = await _promotionService.AddPromotionAsync(promotionVm);

            if (result == null)
            {
                return BadRequest(new { Message = "Failed to create new code." }); // 400 Bad Request nếu không tạo được.
            }

            return CreatedAtAction(nameof(GetPromotion), new { id = result.PromoID }, result); // 201 Created nếu tạo thành công.
        }
        [HttpPut("update-code/{id}")]
        public async Task<IActionResult> PutPromotion(int id, InputPromotionVm promotionVm)
        {
            var result = await _promotionService.UpdatePromotionAsync(id, promotionVm);
            if (result == null)
            {
                return NotFound(new { Message = $"Code with ID {id} not found." });
            }

            return Ok(result);
        }
        [HttpDelete("delete-code-by-id/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var result = await _promotionService.DeletePromotionAsync(id);
            if (result == null)
            {
                return NotFound(new { Message = $"Code with ID {id} not found." }); // 404 Not Found nếu không tìm thấy.
            }

            return NoContent(); // 204 No Content nếu xóa thành công.
        }
    }
}

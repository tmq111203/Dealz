using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerApp.BLL.Services.InterfaceServices;
using ServerApp.BLL.ViewModels;

namespace ServerApp.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductReviewsController : ControllerBase
    {
        private readonly IProductReviewService _productReviewService;
        public ProductReviewsController(IProductReviewService productReviewService)
        {
            _productReviewService = productReviewService;
        }
        [HttpGet("get-all-comment")]
        public async Task<ActionResult<IEnumerable<ProductReviewVm>>> GetProductReviews()
        {
            var result = await _productReviewService.GetAllProductReviewAsync();
            return Ok(result); // 200 OK nếu có dữ liệu.
        }
        [HttpGet("get-comment-by-id/{id}")]
        public async Task<ActionResult<ProductReviewVm>> GetProductReview(int id)
        {
            var result = await _productReviewService.GetByProductReviewIdAsync(id);

            if (result == null)
            {
                return NotFound(new { Message = $"Comment with ID {id} not found." }); // 404 Not Found nếu không tìm thấy.
            }

            return Ok(result); // 200 OK nếu tìm thấy.
        }
        [HttpPost("add-new-comment")]
        public async Task<ActionResult<ProductReviewVm>> PostProductReview(InputProductReviewVm productReviewVm)
        {
            var result = await _productReviewService.AddProductReviewAsync(productReviewVm);

            if (result == null)
            {
                return BadRequest(new { Message = "Failed to comment." }); // 400 Bad Request nếu không tạo được.
            }

            return CreatedAtAction(nameof(GetProductReview), new { id = result.ReviewID }, result); // 201 Created nếu tạo thành công.
        }
        [HttpPut("update-comment/{id}")]
        public async Task<IActionResult> PutProductReview(int id, InputProductReviewVm productReviewVm)
        {
            var result = await _productReviewService.UpdateProductReviewAsync(id, productReviewVm);
            if (result == null)
            {
                return NotFound(new { Message = $"Comment with ID {id} not found." });
            }

            return Ok(result);
        }
        [HttpDelete("delete-comment-by-id/{id}")]
        public async Task<IActionResult> DeleteProductReview(int id)
        {
            var result = await _productReviewService.DeleteProductReviewAsync(id);
            if (result == null)
            {
                return NotFound(new { Message = $"Comment with ID {id} not found." }); // 404 Not Found nếu không tìm thấy.
            }

            return NoContent(); // 204 No Content nếu xóa thành công.
        }
        [HttpGet("get-all-comment-by-productid/{ProductId}")]
        public async Task<ActionResult<IEnumerable<ProductReviewVm>>> GetProductReviewsByProductId(int ProductId)
        {
            var result = await _productReviewService.GetProductReviewByProductIdAsync(ProductId);
            return Ok(result); // 200 OK nếu có dữ liệu.
        }
        [HttpGet("get-all-comment-by-userid/{UserId}")]
        public async Task<ActionResult<IEnumerable<ProductReviewVm>>> GetProductReviewsByUserId(int UserId)
        {
            var result = await _productReviewService.GetProductReviewByUserIdAsync(UserId);
            return Ok(result); // 200 OK nếu có dữ liệu.
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerApp.BLL.Services;
using ServerApp.BLL.Services.InterfaceServices;
using ServerApp.BLL.ViewModels;
using System.Security.Claims;

namespace ServerApp.PL.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IRecommendationService _recommendationService;
        public ProductsController(IProductService productService, IRecommendationService recommendationService)
        {
            _productService = productService;
            _recommendationService = recommendationService;
        }
        [HttpGet("get-all-products")]
        public async Task<ActionResult<IEnumerable<ProductVm>>> GetProducts()
        {
            var result = await _productService.GetAllProductAsync();
            return Ok(result); // 200 OK nếu có dữ liệu.
        }
        [HttpGet("get-product-by-id/{id}")]
        public async Task<ActionResult<ProductVm>> GetProduct(int id)
        {
            var result = await _productService.GetByProductIdAsync(id);

            if (result == null)
            {
                return NotFound(new { Message = $"Product with ID {id} not found." }); // 404 Not Found nếu không tìm thấy.
            }

            return Ok(result); // 200 OK nếu tìm thấy.
        }
        [HttpGet("get-newest-product")]
        public async Task<ActionResult<IEnumerable<ProductVm>>> NewestProducts()
        {
            try
            {
                var newestProducts = await _productService.GetNewestProductsAsync();
                return Ok(newestProducts);
            }
            catch (Exception e)
            {
                return StatusCode(500, $"Internal server error: {e.Message}");
            }
        }
        [HttpPost("add-new-product")]
        public async Task<ActionResult<ProductVm>> PostProduct(InputProductVm productVm)
        {
            var result = await _productService.AddProductAsync(productVm);

            if (result == null)
            {
                return BadRequest(new { Message = "Failed to create the product." }); // 400 Bad Request nếu không tạo được.
            }

            return CreatedAtAction(nameof(GetProduct), new { id = result.ProductID }, result); // 201 Created nếu tạo thành công.
        }
        [HttpPut("update-product/{id}")]
        public async Task<IActionResult> PutProduct(int id, InputProductVm productVm)
        {
            var result = await _productService.UpdateProductAsync(id, productVm);
            if (result == null)
            {
                return NotFound(new { Message = $"Product with ID {id} not found." });
            }

            return Ok(result);
        }
        [HttpDelete("delete-product-by-id/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var result = await _productService.DeleteProductAsync(id);
            if (result == null)
            {
                return NotFound(new { Message = $"Product with ID {id} not found." }); // 404 Not Found nếu không tìm thấy.
            }

            return NoContent(); // 204 No Content nếu xóa thành công.
        }
        [HttpPost("filter")]
        public async Task<ActionResult<(IEnumerable<ProductVm> Products, int TotalPages)>> FilterProducts([FromBody] FilterRequest filterRequest)
        {
            try
            {
                // Kiểm tra và thiết lập giá trị mặc định cho PageNumber và PageSize nếu không có
                filterRequest.PageNumber ??= 1;   // Mặc định PageNumber là 1 nếu không có
                filterRequest.PageSize ??= 15;     // Mặc định PageSize là 15 nếu không có
                var (products, totalPages) = await _productService.FilterProductsAsync(filterRequest);
                return Ok(new { Products = products, TotalPages = totalPages });
            }
            catch (Exception e)
            {
                return StatusCode(500, $"Internal server error: {e.Message}");
            }
        }
        [HttpGet("get-all-products-by-userid")]
        public async Task<ActionResult<IEnumerable<ProductReviewVm>>> GetProductReviewsByUserId()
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
            var result = await _productService.GetProductsBySellerAsync(int.Parse(userId));
            return Ok(result); // 200 OK nếu có dữ liệu.
        }
        [HttpGet("recommendations")]
        public async Task<IActionResult> GetRecommendedProducts()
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
            var recommendedIds = await _recommendationService.GetRecommendations(int.Parse(userId));

            var recommendedProducts = new List<ProductVm>();

            foreach (var id in recommendedIds)
            {
                var product = await _productService.GetByProductIdAsync(id);
                if (product != null)
                    recommendedProducts.Add(product);
            }

            return Ok(recommendedProducts);
        }
    }
}

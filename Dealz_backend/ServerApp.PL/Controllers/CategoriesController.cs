using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerApp.BLL.Services.InterfaceServices;
using ServerApp.BLL.ViewModels;

namespace ServerApp.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        [HttpGet("get-all-categories")]
        public async Task<ActionResult<IEnumerable<CategoryVm>>> GetCategories()
        {
            var result = await _categoryService.GetAllCategoryAsync();
            return Ok(result); // 200 OK nếu có dữ liệu.
        }
        [HttpGet("get-category-by-id/{id}")]
        public async Task<ActionResult<CategoryVm>> GetCategory(int id)
        {
            var result = await _categoryService.GetByCategoryIdAsync(id);

            if (result == null)
            {
                return NotFound(new { Message = $"Category with ID {id} not found." }); // 404 Not Found nếu không tìm thấy.
            }

            return Ok(result); // 200 OK nếu tìm thấy.
        }
        [HttpPost("add-new-category")]
        public async Task<ActionResult<CategoryVm>> PostCategory(InputCategoryVm categoryVm)
        {
            var result = await _categoryService.AddCategoryAsync(categoryVm);

            if (result == null)
            {
                return BadRequest(new { Message = "Failed to create the category." }); // 400 Bad Request nếu không tạo được.
            }

            return CreatedAtAction(nameof(GetCategory), new { id = result.CategoryID }, result); // 201 Created nếu tạo thành công.
        }
        [HttpPut("update-category/{id}")]
        public async Task<IActionResult> PutCategory(int id, InputCategoryVm categoryVm)
        {
            var result = await _categoryService.UpdateCategoryAsync(id, categoryVm);
            if (result == null)
            {
                return NotFound(new { Message = $"Category with ID {id} not found." });
            }

            return Ok(result);
        }
        [HttpDelete("delete-category-by-id/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var result = await _categoryService.DeleteCategoryAsync(id);
            if (result == null)
            {
                return NotFound(new { Message = $"Category with ID {id} not found." }); // 404 Not Found nếu không tìm thấy.
            }

            return NoContent(); // 204 No Content nếu xóa thành công.
        }
    }
}

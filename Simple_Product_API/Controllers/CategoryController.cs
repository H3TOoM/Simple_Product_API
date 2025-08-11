using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Simple_Product_API.DTOs;
using Simple_Product_API.Services.Base;

namespace Simple_Product_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAllCategoriesAsync()
        {
            var categories = await _categoryService.GetCategoriesAsync();
            return Ok(categories);
        }

        [HttpGet("with-products")]
        public async Task<IActionResult> GetCategoriesWithProductsAsync()
        {
            var categories = await _categoryService.GetCategoriesWithProductsAsync();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryByIdAsync(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
                return NotFound();
            return Ok(category);
        }


        [HttpPost]
        public async Task<IActionResult> CreateCategoryAsync([FromBody] CategoryDto dto)
        {
            if (dto == null)
                return BadRequest("Category data is null.");
            var category = await _categoryService.CreateCategoryAsync(dto);
            return Ok(category);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategoryAsync(int id, [FromBody] CategoryDto dto)
        {
            if (dto == null)
                return BadRequest("Category data is null.");
            var category = await _categoryService.UpdateCategoryAsync(id, dto);
            if (category == null)
                return NotFound();
            return Ok(category);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategoryAsync(int id)
        {
            try
            {
                await _categoryService.DeleteCategoryAsync(id);
                return Ok("Category Deleted Successfully!");
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Category with ID {id} not found.");
            }
        }
    }
}

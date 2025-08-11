using Simple_Product_API.DTOs;
using Simple_Product_API.Models;

namespace Simple_Product_API.Services.Base
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetCategoriesAsync();
        Task<IEnumerable<Category>> GetCategoriesWithProductsAsync();
        Task<Category> GetCategoryByIdAsync(int id);
        Task<Category> CreateCategoryAsync(CategoryDto dto);

        Task<Category> UpdateCategoryAsync(int id, CategoryDto dto);

        Task DeleteCategoryAsync(int id);
    }
}

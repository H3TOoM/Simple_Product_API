using Simple_Product_API.DTOs;
using Simple_Product_API.Models;
using Simple_Product_API.Repository.Base;
using Simple_Product_API.Services.Base;

namespace Simple_Product_API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<Category> _repository;
        private readonly ICategoryRepoistory _categoryRepository;
        public CategoryService(IUnitOfWork unitOfWork, IRepository<Category> repository, ICategoryRepoistory categoryRepository)
        {
            _unitOfWork = unitOfWork;
            _repository = repository;
            _categoryRepository = categoryRepository;
        }

        public async Task<Category> CreateCategoryAsync(CategoryDto dto)
        {

            Category category = new Category
            {
                Id = dto.Id,
                Name = dto.Name
            };


            await _repository.CreateAsync(category);
            await _unitOfWork.SaveChangesAsync();

            return category;

        }

        public async Task DeleteCategoryAsync(int id)
        {
            await _repository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            var categories = _repository.GetAllAsync();
            return categories;
        }

        public async Task<IEnumerable<Category>> GetCategoriesWithProductsAsync()
        {
            var categories =await _categoryRepository.GetCategoriesWithProductsAsync();
            return categories;
        }

        public Task<Category> GetCategoryByIdAsync(int id)
        {
           var category = _repository.GetByIdAsync(id);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category with ID {id} not found.");
            }
            return category;
        }

        public Task<Category> UpdateCategoryAsync(int id, CategoryDto dto )
        {
            var category = _repository.GetByIdAsync(id);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category with ID {id} not found.");
            }
            category.Result.Name = dto.Name;
            _repository.UpdateAsync(id, category.Result);
            _unitOfWork.SaveChangesAsync();


            return category;

        }
    }
}

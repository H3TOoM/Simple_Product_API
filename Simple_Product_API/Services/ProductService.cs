using Simple_Product_API.DTOs;
using Simple_Product_API.Models;
using Simple_Product_API.Repository.Base;
using Simple_Product_API.Services.Base;

namespace Simple_Product_API.Services
{
    public class ProductService : IProductService
    {
        private readonly IRepository<Product> _repository;
        private readonly IUnitOfWork _unitOfWork;


        public ProductService(IUnitOfWork unitOfWork, IRepository<Product> repository)
        {
            _unitOfWork = unitOfWork;
            _repository = repository;
        }



        public async Task<Product> CreateProductAsync(ProductDto dto)
        {

            Product product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                CategoryId = dto.CategoryId
            };

            await _repository.CreateAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return product;

        }

        public async Task DeleteProductAsync(int id)
        {
            await _repository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            return product;

        }

        public Task<IEnumerable<Product>> GetProductsAsync()
        {
            return _repository.GetAllAsync();
        }

      
        public async Task<Product> UpdateProductAsync(int id, ProductDto dto)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {id} not found.");
            }
            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.CategoryId = dto.CategoryId;
            await _unitOfWork.SaveChangesAsync();
            return product;
        }
    }
}

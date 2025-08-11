using Simple_Product_API.DTOs;
using Simple_Product_API.Models;

namespace Simple_Product_API.Services.Base
{
    public interface IProductService
    {
        public Task<IEnumerable<Product>> GetProductsAsync();
        public Task<Product> GetProductByIdAsync(int id);


        public Task<Product> CreateProductAsync(ProductDto dto);

        public Task<Product> UpdateProductAsync(int id,ProductDto dto);

        public Task DeleteProductAsync(int id);

    }
}

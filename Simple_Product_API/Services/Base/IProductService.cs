using Simple_Product_API.Models;

namespace Simple_Product_API.Services.Base
{
    public interface IProductService
    {
        public Task<IEnumerable<Product>> GetProductsAsync();
        public Task<Product> GetProductByIdAsync(int id);

        public Task<Product> CreateProductAsync(Product product);

        public Task<Product> UpdateProductAsync(int id,Product product);

        public Task DeleteProductAsync(int id);

    }
}

using Simple_Product_API.Models;

namespace Simple_Product_API.Repository.Base
{
    public interface ICategoryRepoistory
    {
        Task<IEnumerable<Category>> GetCategoriesWithProductsAsync();
       
    }
}

using Microsoft.EntityFrameworkCore;
using Simple_Product_API.Data;
using Simple_Product_API.Models;
using Simple_Product_API.Repository.Base;

namespace Simple_Product_API.Repository
{
    public class CategoryRepo : ICategoryRepoistory
    {
        private readonly AppDbContext _context;
        public CategoryRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetCategoriesWithProductsAsync()
        {

            var categories =await _context.Set<Category>()
                .Include(c => c.Products)
                .Select(c => new Category
                {
                    Id = c.Id,
                    Name = c.Name,
                    Products = c.Products.Select(p => new Product
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Description = p.Description,
                        Price = p.Price,
                        CategoryId = p.CategoryId
                    }).ToList()
                }).ToListAsync();




            return categories;
        }
    }
}

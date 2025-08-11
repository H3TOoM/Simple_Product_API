using Microsoft.EntityFrameworkCore;
using Simple_Product_API.Models;

namespace Simple_Product_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
            
        
        DbSet<Product> Products { get; set; }
        DbSet<Category> Categories { get; set; }
    }
}

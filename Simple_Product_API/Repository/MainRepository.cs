using Microsoft.EntityFrameworkCore;
using Simple_Product_API.Data;
using Simple_Product_API.Repository.Base;

namespace Simple_Product_API.Repository
{
    public class MainRepository<T> : IRepository<T> where T : class
    {

        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;
        public MainRepository(AppDbContext context)
        {
            _context = context; 
            _dbSet = _context.Set<T>(); 
        }


        public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();




        public async Task<T> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
        
           
        
        public async Task<T> CreateAsync(T entity)
        {
          await  _dbSet.AddAsync(entity);
            return entity;
        }
        public async Task<T> UpdateAsync(int id, T entity)
        {
            var existing = await _dbSet.FindAsync(id);

            if (existing == null)
                throw new KeyNotFoundException($"{typeof(T).Name} with Id {id} not found.");



            _context.Entry(existing).CurrentValues.SetValues(entity);

            // update values with saving Id value

            _context.Entry(existing).Property("Id").IsModified = false;

            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity == null)
                throw new KeyNotFoundException("Id Is not found!");

            _dbSet.Remove(entity);
        }


    }
}

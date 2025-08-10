using Simple_Product_API.Data;
using Simple_Product_API.Repository.Base;

namespace Simple_Product_API.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        // Store repositories for each entity type to avoid creating them multiple times
        private readonly Dictionary<Type, object> _repositories = new();
        // Inject DbContext
        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }


        public void Dispose()
        {
            _context.Dispose();
        }


        /// <summary>
        /// Get a generic repository for any entity type.
        /// </summary>
        public IRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            var type = typeof(TEntity);

            // If repository for this entity doesn't exist, create and store it
            if (!_repositories.ContainsKey(type))
            {
                var repoInstance = new MainRepository<TEntity>(_context);
                _repositories[type] = repoInstance;
            }

            return (IRepository<TEntity>)_repositories[type];
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}

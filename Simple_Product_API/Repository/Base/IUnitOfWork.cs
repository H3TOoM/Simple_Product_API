namespace Simple_Product_API.Repository.Base
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<TEntity> Repository <TEntity>() where TEntity : class;

        Task<int> SaveChangesAsync();
    }
}

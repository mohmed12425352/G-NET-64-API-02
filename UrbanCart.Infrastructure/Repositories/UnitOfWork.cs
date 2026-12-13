using UrbanCart.Domain.Common;
using UrbanCart.Domain.Contracts;
using UrbanCart.Infrastructure.Data;

namespace UrbanCart.Infrastructure.Repositories
{
    internal class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork
    {
        private readonly Dictionary<Type, object> _repositories = [];

        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var entityType = typeof(TEntity);
            if (_repositories.TryGetValue(entityType, out object? value))
                return (IGenericRepository<TEntity, TKey>)value;

            var repo = new GenericRepository<TEntity, TKey>(dbContext);
            _repositories[entityType] = repo;
            return repo;
        }

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
              => dbContext.SaveChangesAsync(ct);
    }
}

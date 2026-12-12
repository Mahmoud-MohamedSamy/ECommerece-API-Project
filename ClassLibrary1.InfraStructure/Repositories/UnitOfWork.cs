using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Common;
using ECommerce.InfraStructure.DATA;

namespace ECommerce.InfraStructure.Repositories
{
    internal class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork
    {
        private readonly Dictionary<Type, object> repositories = [];

        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>()
            where TEntity : BaseEntity<TKey>
        {
            var entityType = typeof(TEntity);

            if (repositories.TryGetValue(entityType, out object? value))
                return (IGenericRepository<TEntity, TKey>)value;

            var repository = new GenericRepository<TEntity, TKey>(dbContext);
            repositories[entityType] = repository;
            return repository;
        }

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
            => dbContext.SaveChangesAsync(ct);
    }
}

using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Common;
using ECommerce.InfraStructure.DATA;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.InfraStructure.Repositories
{
    internal class GenericRepository<TEntity, TKey>(StoreDbContext dbContext)
        : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task<TEntity?> GetByIdAsync(TKey id)
            => await dbContext.Set<TEntity>().FindAsync(id);

        public async Task<IEnumerable<TEntity>> GetAllAsync()
            => await dbContext.Set<TEntity>().ToListAsync();

        public void Add(TEntity entity) => dbContext.Set<TEntity>().Add(entity);

        public void Update(TEntity entity) => dbContext.Set<TEntity>().Update(entity);

        public void Delete(TEntity entity) => dbContext.Set<TEntity>().Remove(entity);
    }
}

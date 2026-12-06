using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Common;
using ECommerce.InfraStructure.DATA;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.InfraStructure.Repositories
{
    internal class GenericRepository<TEntity, TKey>(StoreDbContext dbContext)
        : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private IEnumerable<string> ReferenceNavigations
            => dbContext.Model.FindEntityType(typeof(TEntity))?
                   .GetNavigations()
                   .Where(navigation => !navigation.IsCollection)
                   .Select(navigation => navigation.Name)
               ?? Array.Empty<string>();

        public async Task<TEntity?> GetByIdAsync(TKey id)
        {
            var entity = await dbContext.Set<TEntity>().FindAsync(id);
            if (entity is null)
                return null;

            foreach (var navigation in ReferenceNavigations)
            {
                await dbContext.Entry(entity).Reference(navigation).LoadAsync();
            }

            return entity;
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            IQueryable<TEntity> query = dbContext.Set<TEntity>();

            foreach (var navigation in ReferenceNavigations)
            {
                query = query.Include(navigation);
            }

            return await query.ToListAsync();
        }

        public void Add(TEntity entity) => dbContext.Set<TEntity>().Add(entity);

        public void Update(TEntity entity) => dbContext.Set<TEntity>().Update(entity);

        public void Delete(TEntity entity) => dbContext.Set<TEntity>().Remove(entity);
    }
}

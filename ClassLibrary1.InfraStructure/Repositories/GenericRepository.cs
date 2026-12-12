using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Common;
using ECommerce.InfraStructure.DATA;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.InfraStructure.Repositories
{
    internal class GenericRepository<TEntity, TKey>(StoreDbContext dbContext)
        : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
            => await dbContext.Set<TEntity>().FindAsync(new object?[] { id }, ct);

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
            => await dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);

        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> specification, CancellationToken ct = default)
            => await SpecificationEvaluator
                .CreateQuery(dbContext.Set<TEntity>().AsNoTracking(), specification)
                .FirstOrDefaultAsync(ct);

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> specification, CancellationToken ct = default)
            => await SpecificationEvaluator
                .CreateQuery(dbContext.Set<TEntity>().AsNoTracking(), specification)
                .ToListAsync(ct);

        public async Task<int> CountAsync(ISpecification<TEntity, TKey> specification, CancellationToken ct = default)
            => await SpecificationEvaluator
                .CreateQuery(dbContext.Set<TEntity>().AsNoTracking(), specification)
                .CountAsync(ct);

        public void Add(TEntity entity) => dbContext.Set<TEntity>().Add(entity);

        public void Update(TEntity entity) => dbContext.Set<TEntity>().Update(entity);

        public void Delete(TEntity entity) => dbContext.Set<TEntity>().Remove(entity);
    }
}

using ECommerce.Domain.Entities.Common;

namespace ECommerce.Domain.Contracts
{
    public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default);
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> specification, CancellationToken ct = default);
        Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> specification, CancellationToken ct = default);
        Task<int> CountAsync(ISpecification<TEntity, TKey> specification, CancellationToken ct = default);
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
    }
}

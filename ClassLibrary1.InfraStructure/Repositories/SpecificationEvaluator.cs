using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.InfraStructure.Repositories
{
    internal static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(
            IQueryable<TEntity> inputQuery,
            ISpecification<TEntity, TKey> specification) where TEntity : BaseEntity<TKey>
        {
            var query = inputQuery;

            if (specification.Criteria is not null)
                query = query.Where(specification.Criteria);

            foreach (var include in specification.Includes)
                query = query.Include(include);

            if (specification.OrderBy is not null)
                query = query.OrderBy(specification.OrderBy).ThenBy(entity => entity.Id);
            else if (specification.OrderByDescending is not null)
                query = query.OrderByDescending(specification.OrderByDescending).ThenBy(entity => entity.Id);

            if (specification.IsPaginated)
                query = query.Skip(specification.Skip).Take(specification.Take);

            return query;
        }
    }
}

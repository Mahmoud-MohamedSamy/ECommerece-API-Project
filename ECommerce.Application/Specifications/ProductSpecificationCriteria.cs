using System.Linq.Expressions;
using ECommerce.Application.DTOs;
using ECommerce.Domain.Entities.Products;

namespace ECommerce.Application.Specifications
{
    internal static class ProductSpecificationCriteria
    {
        public static Expression<Func<Product, bool>> Build(ProductQueryParams queryParams)
        {
            int? brandId = queryParams.BrandId;
            int? typeId = queryParams.TypeId;
            string search = queryParams.Search?.Trim().ToLower() ?? string.Empty;

            return product =>
                (brandId == null || product.BrandId == brandId)
                && (typeId == null || product.TypeId == typeId)
                && (search == "" || product.Name.ToLower().Contains(search));
        }
    }
}

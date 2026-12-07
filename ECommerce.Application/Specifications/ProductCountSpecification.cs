using ECommerce.Application.DTOs;
using ECommerce.Domain.Entities.Products;
using ECommerce.Domain.Specifications;

namespace ECommerce.Application.Specifications
{
    public class ProductCountSpecification(ProductQueryParams queryParams)
        : BaseSpecification<Product, int>(ProductSpecificationCriteria.Build(queryParams))
    {
    }
}

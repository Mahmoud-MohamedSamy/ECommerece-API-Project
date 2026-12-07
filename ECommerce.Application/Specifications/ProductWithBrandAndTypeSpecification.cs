using ECommerce.Application.DTOs;
using ECommerce.Domain.Entities.Products;
using ECommerce.Domain.Specifications;

namespace ECommerce.Application.Specifications
{
    public class ProductWithBrandAndTypeSpecification : BaseSpecification<Product, int>
    {
        public ProductWithBrandAndTypeSpecification(int id) : base(product => product.Id == id)
        {
            AddInclude(product => product.ProductBrand);
            AddInclude(product => product.ProductType);
        }

        public ProductWithBrandAndTypeSpecification(ProductQueryParams queryParams)
            : base(ProductSpecificationCriteria.Build(queryParams))
        {
            AddInclude(product => product.ProductBrand);
            AddInclude(product => product.ProductType);

            switch (queryParams.Sort)
            {
                case ProductSortingOptions.NameDesc:
                    AddOrderByDescending(product => product.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(product => product.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(product => product.Price);
                    break;
                default:
                    AddOrderBy(product => product.Name);
                    break;
            }

            ApplyPagination(queryParams.PageSize, queryParams.PageIndex);
        }
    }
}

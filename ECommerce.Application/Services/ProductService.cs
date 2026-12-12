using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.DTOs;
using ECommerce.Application.Specifications;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Products;

namespace ECommerce.Application.Services
{
    public class ProductService(IUnitOfWork unitOfWork, IMapper mapper) : IProductService
    {
        public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams, CancellationToken ct = default)
        {
            var repository = unitOfWork.GetRepository<Product, int>();

            var products = await repository.GetAllAsync(new ProductWithBrandAndTypeSpecification(queryParams), ct);
            var data = mapper.Map<IEnumerable<ProductDto>>(products);

            var totalCount = await repository.CountAsync(new ProductCountSpecification(queryParams), ct);

            return Result.Success(new PaginatedResult<ProductDto>(queryParams.PageIndex, queryParams.PageSize, totalCount, data));
        }

        public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
        {
            var product = await unitOfWork.GetRepository<Product, int>()
                .GetByIdAsync(new ProductWithBrandAndTypeSpecification(id), ct);

            return product is null
                ? Result.Failure<ProductDto>(ProductErrors.NotFound(id))
                : Result.Success(mapper.Map<ProductDto>(product));
        }

        public async Task<Result<IEnumerable<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(ct);
            return Result.Success(mapper.Map<IEnumerable<BrandDto>>(brands));
        }

        public async Task<Result<IEnumerable<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync(ct);
            return Result.Success(mapper.Map<IEnumerable<TypeDto>>(types));
        }
    }
}

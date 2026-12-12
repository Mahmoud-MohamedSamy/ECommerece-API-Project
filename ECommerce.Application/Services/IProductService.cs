using ECommerce.Application.Common;
using ECommerce.Application.DTOs;

namespace ECommerce.Application.Services
{
    public interface IProductService
    {
        Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams, CancellationToken ct = default);
        Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default);
        Task<Result<IEnumerable<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default);
        Task<Result<IEnumerable<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default);
    }
}

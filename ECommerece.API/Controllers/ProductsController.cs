using ECommerce.Application.DTOs;
using ECommerce.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerece.API.Controllers
{
    [Route("api/[controller]")]
    public class ProductsController(IProductService productService) : ApiControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetAllProducts(
            [FromQuery] ProductQueryParams queryParams, CancellationToken cancellationToken)
            => HandleResult(await productService.GetAllProductsAsync(queryParams, cancellationToken));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id, CancellationToken cancellationToken)
            => HandleResult(await productService.GetProductByIdAsync(id, cancellationToken));

        [HttpGet("brands")]
        public async Task<ActionResult<IEnumerable<BrandDto>>> GetAllBrands(CancellationToken cancellationToken)
            => HandleResult(await productService.GetAllBrandsAsync(cancellationToken));

        [HttpGet("types")]
        public async Task<ActionResult<IEnumerable<TypeDto>>> GetAllTypes(CancellationToken cancellationToken)
            => HandleResult(await productService.GetAllTypesAsync(cancellationToken));
    }
}

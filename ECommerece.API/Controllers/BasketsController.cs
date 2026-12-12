using ECommerce.Application.DTOs;
using ECommerce.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerece.API.Controllers
{
    [Route("api/[controller]")]
    public class BasketsController(IBasketService basketService) : ApiControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<BasketDto>> GetBasket([FromQuery] string id, CancellationToken cancellationToken)
            => HandleResult(await basketService.GetBasketAsync(id, cancellationToken));

        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket(BasketDto basket, CancellationToken cancellationToken)
            => HandleResult(await basketService.CreateOrUpdateBasketAsync(basket, cancellationToken));

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBasket(string id, CancellationToken cancellationToken)
            => HandleResult(await basketService.DeleteBasketAsync(id, cancellationToken));
    }
}

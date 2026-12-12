using ECommerce.Application.Common;
using ECommerce.Application.DTOs;

namespace ECommerce.Application.Services
{
    public interface IBasketService
    {
        Task<Result<BasketDto>> GetBasketAsync(string id, CancellationToken ct = default);
        Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, CancellationToken ct = default);
        Task<Result> DeleteBasketAsync(string id, CancellationToken ct = default);
    }
}

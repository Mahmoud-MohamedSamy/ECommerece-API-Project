using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.DTOs;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Basket;
using ECommerce.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Services
{
    public class BasketService(IBasketRepository basketRepository, IMapper mapper, ILogger<BasketService> logger) : IBasketService
    {
        public async Task<Result<BasketDto>> GetBasketAsync(string id, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(id))
                return Result.Failure<BasketDto>(BasketErrors.InvalidId);

            try
            {
                var basket = await basketRepository.GetBasketAsync(id, ct);
                return basket is null
                    ? Result.Failure<BasketDto>(BasketErrors.NotFound(id))
                    : Result.Success(mapper.Map<BasketDto>(basket));
            }
            catch (BasketStorageUnavailableException ex)
            {
                logger.LogError(ex, "Basket storage is unavailable while reading basket {BasketId}", id);
                return Result.Failure<BasketDto>(BasketErrors.StorageUnavailable);
            }
        }

        public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(basket.Id))
                return Result.Failure<BasketDto>(BasketErrors.InvalidId);

            try
            {
                var saved = await basketRepository.CreateOrUpdateBasketAsync(mapper.Map<CustomerBasket>(basket), null, ct);
                return saved is null
                    ? Result.Failure<BasketDto>(BasketErrors.SaveFailed)
                    : Result.Success(mapper.Map<BasketDto>(saved));
            }
            catch (BasketStorageUnavailableException ex)
            {
                logger.LogError(ex, "Basket storage is unavailable while saving basket {BasketId}", basket.Id);
                return Result.Failure<BasketDto>(BasketErrors.StorageUnavailable);
            }
        }

        public async Task<Result> DeleteBasketAsync(string id, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(id))
                return Result.Failure(BasketErrors.InvalidId);

            try
            {
                var deleted = await basketRepository.DeleteBasketAsync(id, ct);
                return deleted
                    ? Result.Success()
                    : Result.Failure(BasketErrors.NotFound(id));
            }
            catch (BasketStorageUnavailableException ex)
            {
                logger.LogError(ex, "Basket storage is unavailable while deleting basket {BasketId}", id);
                return Result.Failure(BasketErrors.StorageUnavailable);
            }
        }
    }
}

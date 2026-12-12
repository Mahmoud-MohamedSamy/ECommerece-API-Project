using System.Text.Json;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Basket;
using ECommerce.Domain.Exceptions;
using StackExchange.Redis;

namespace ECommerce.InfraStructure.Repositories
{
    internal class BasketRepository(IConnectionMultiplexer connection) : IBasketRepository
    {
        private static readonly TimeSpan DefaultTimeToLive = TimeSpan.FromDays(30);

        private IDatabase Database => connection.GetDatabase();

        public async Task<CustomerBasket?> GetBasketAsync(string id, CancellationToken ct = default)
        {
            try
            {
                var value = await Database.StringGetAsync(id).WaitAsync(ct);
                return value.IsNullOrEmpty
                    ? null
                    : JsonSerializer.Deserialize<CustomerBasket>(value.ToString());
            }
            catch (Exception ex) when (ex is RedisException or RedisTimeoutException)
            {
                throw new BasketStorageUnavailableException("The basket storage could not be reached.", ex);
            }
        }

        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timeToLive = null, CancellationToken ct = default)
        {
            try
            {
                var json = JsonSerializer.Serialize(basket);
                var expiry = timeToLive ?? DefaultTimeToLive;

                var saved = await Database.StringSetAsync(basket.Id, json, expiry).WaitAsync(ct);
                return saved ? await GetBasketAsync(basket.Id, ct) : null;
            }
            catch (Exception ex) when (ex is RedisException or RedisTimeoutException)
            {
                throw new BasketStorageUnavailableException("The basket storage could not be reached.", ex);
            }
        }

        public async Task<bool> DeleteBasketAsync(string id, CancellationToken ct = default)
        {
            try
            {
                return await Database.KeyDeleteAsync(id).WaitAsync(ct);
            }
            catch (Exception ex) when (ex is RedisException or RedisTimeoutException)
            {
                throw new BasketStorageUnavailableException("The basket storage could not be reached.", ex);
            }
        }
    }
}

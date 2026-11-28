using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Common;
using ECommerce.Domain.Entities.Products;
using ECommerce.InfraStructure.DATA;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace ECommerce.InfraStructure.DataSeeding
{
    internal class CatalogDataSeeder(StoreDbContext _dbContext, ILogger<CatalogDataSeeder> _logger) : IDataSeeder
    {
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();
                if (pendingMigrations.Any())
                {
                    await _dbContext.Database.MigrateAsync();
                }

                //Seed initial data if necessary
                var seedRoot = Path.Combine(AppContext.BaseDirectory, "DataSeed");

                await SeedIfEmptyAsync<ProductBrand, int>(seedRoot, "brands.json", ct);
                await SeedIfEmptyAsync<ProductType, int>(seedRoot, "types.json", ct);
                await SeedIfEmptyAsync<Product, int>(seedRoot, "products.json", ct);

                var result = await _dbContext.SaveChangesAsync(ct);

                if(result > 0)
                {
                    _logger.LogInformation($"{result} Rows Added");
                }
                else
                {
                    _logger.LogInformation("Database is Already Seeded");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

            private async Task SeedIfEmptyAsync<T, TKey>(String rootPath, String fileName, CancellationToken ct = default) where T : BaseEntity<TKey>
        {
            if (await _dbContext.Set<T>().AnyAsync(ct))
            {
                _logger.LogInformation("Table Already has Data");
                return; // Data already exists, no need to seed
            }

            var filePath = Path.Combine(rootPath, fileName);
            if (!File.Exists(filePath))
            {
                _logger.LogWarning($"Data file '{fileName}' not found in '{rootPath}'. Skipping seeding for {typeof(T).Name}.");
            }

            using var fileStream = File.OpenRead(filePath);
            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream, new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            }, ct);

            if (items?.Any() ?? false)
            {
                _dbContext.Set<T>().AddRange(items);
            }
        }
    }
}

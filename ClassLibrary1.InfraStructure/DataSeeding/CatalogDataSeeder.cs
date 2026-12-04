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
            await MigrateDatabaseAsync(ct);
            await SeedCatalogAsync(ct);
        }

        private async Task MigrateDatabaseAsync(CancellationToken ct)
        {
            try
            {
                var pendingMigrations = (await _dbContext.Database.GetPendingMigrationsAsync(ct)).ToList();
                if (pendingMigrations.Count > 0)
                {
                    _logger.LogInformation("Applying {Count} pending migration(s)", pendingMigrations.Count);
                    await _dbContext.Database.MigrateAsync(ct);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogCritical(ex, "Database migration failed");
                throw;
            }
        }

        private async Task SeedCatalogAsync(CancellationToken ct)
        {
            try
            {
                //Seed initial data if necessary
                var seedRoot = Path.Combine(AppContext.BaseDirectory, "DataSeed");

                await SeedIfEmptyAsync<ProductBrand, int>(seedRoot, "brands.json", ct);
                await SeedIfEmptyAsync<ProductType, int>(seedRoot, "types.json", ct);
                await SeedIfEmptyAsync<Product, int>(seedRoot, "products.json", ct);

                var result = await _dbContext.SaveChangesAsync(ct);

                if (result > 0)
                {
                    _logger.LogInformation("{Count} rows added", result);
                }
                else
                {
                    _logger.LogInformation("Database is already seeded");
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogCritical(ex, "Data seeding failed");
                throw;
            }
        }

        private async Task SeedIfEmptyAsync<T, TKey>(string rootPath, string fileName, CancellationToken ct = default) where T : BaseEntity<TKey>
        {
            if (await _dbContext.Set<T>().AnyAsync(ct))
            {
                _logger.LogInformation("Table {Entity} already has data", typeof(T).Name);
                return; // Data already exists, no need to seed
            }

            var filePath = Path.Combine(rootPath, fileName);
            if (!File.Exists(filePath))
            {
                _logger.LogWarning("Data file '{FileName}' not found in '{RootPath}'. Skipping seeding for {Entity}.", fileName, rootPath, typeof(T).Name);
                return;
            }

            List<T>? items;
            try
            {
                await using var fileStream = File.OpenRead(filePath);
                items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream, new JsonSerializerOptions()
                {
                    PropertyNameCaseInsensitive = true
                }, ct);
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"Seed file '{fileName}' contains invalid JSON.", ex);
            }

            if (items?.Any() ?? false)
            {
                _dbContext.Set<T>().AddRange(items);
            }
        }
    }
}

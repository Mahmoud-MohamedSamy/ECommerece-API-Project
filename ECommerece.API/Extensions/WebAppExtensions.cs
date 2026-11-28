using ECommerce.Domain.Contracts;

namespace ECommerece.API.Extensions
{
    public static class WebAppExtensions
    {
        public static async Task<WebApplication> SeedAndMigrateDataAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var seeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();
            await seeder.SeedDataAsync();
            return app;
        }
    }
}

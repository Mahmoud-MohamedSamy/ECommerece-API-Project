using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ECommerce.Domain.Contracts;
using ECommerce.InfraStructure.DataSeeding;
using ECommerce.InfraStructure.Repositories;
using StackExchange.Redis;

namespace ECommerce.InfraStructure
{
    public static class InfrastructureServiceRegisteration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<DATA.StoreDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddScoped<IDataSeeder, CatalogDataSeeder>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddSingleton<IConnectionMultiplexer>(_ =>
            {
                var redisConnection = configuration.GetConnectionString("RedisConnection")
                    ?? throw new InvalidOperationException("Connection string 'RedisConnection' was not found.");
                return ConnectionMultiplexer.Connect(redisConnection);
            });
            services.AddScoped<IBasketRepository, BasketRepository>();

            return services;
        }
    }
}

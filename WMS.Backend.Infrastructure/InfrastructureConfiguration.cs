using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WMS.Backend.Application.Abstractions.Cache;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Repositories;
using WMS.Backend.Domain.Models.Catalogs;
using WMS.Backend.Infrastructure.Cache.Redis;
using WMS.Backend.Infrastructure.Data;
using WMS.Backend.Infrastructure.Data.Repositories;
using WMS.Backend.Infrastructure.MessageBus;
using WMS.Backend.Infrastructure.MessageBus.Kafka;
using WMS.Backend.Infrastructure.SignalRHub;

namespace WMS.Backend.Infrastructure
{
    public static class InfrastructureConfiguration
    {
        public static IServiceCollection AddAppInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("AppDbContext")
                ?? throw new InvalidOperationException("Connection string 'AppDbContext' not found.");

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(connectionString);
                options.EnableSensitiveDataLogging();
            });

            var infrastructureSettings = configuration.GetSection(InfrastructureSettings.Section).Get<InfrastructureSettings>()
                ?? throw new InvalidOperationException("Infrastructure Settings Not Found");

            var redisSettings = infrastructureSettings.Cache?.Redis
                ?? throw new InvalidOperationException("Redis Settings Not Found");

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisSettings.Configuration;
                options.InstanceName = "wms_";
            });

            services.AddScoped(typeof(IAppCache<>), typeof(RedisCache<>));


            if (infrastructureSettings.SignalR.IsUse)
            {
                services.AddSignalR();
                services.AddSingleton(typeof(IHubService<>), typeof(HubService<>));
            }

            if (infrastructureSettings.MessageBus.IsUse)
            {
                services.AddSingleton(typeof(IMessageBus<>), typeof(KafkaEventProducer<>));
            }

            // Repositories

            services.AddScoped<ICatalogRepository<Product>, CatalogRepository<Product>>();
            services.AddScoped<ICatalogRepository<StorageLocation>, CatalogRepository<StorageLocation>>();
            services.AddScoped<ICatalogRepository<StorageLocationType>, CatalogRepository<StorageLocationType>>();
            services.AddScoped<ICatalogRepository<Warehouse>, CatalogRepository<Warehouse>>();
            services.AddScoped<ICatalogRepository<Zone>, CatalogRepository<Zone>>();

            services.AddScoped<IOrderInRepository, OrderInRepository>();
            services.AddScoped<IOrderOutRepository, OrderOutRepository>();

            services.AddScoped<IInventoryItemRepository, InventoryItemRepository>();
            services.AddScoped<ILocationLogRepository, LocationLogRepository>();

            return services;
        }

        public static void MapAppHub(this IEndpointRouteBuilder routes, IConfiguration configuration)
        {
            var infrastructureSettings = configuration.GetSection(InfrastructureSettings.Section).Get<InfrastructureSettings>()
                ?? throw new InvalidOperationException("Infrastructure Settings Not Found");

            if (infrastructureSettings.SignalR.IsUse)
                routes.MapHub<AppHub>("/hub");
        }
    }
}

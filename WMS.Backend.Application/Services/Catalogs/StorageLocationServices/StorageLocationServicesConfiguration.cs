using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Application.EventBus.Handlers;
using WMS.Backend.Domain.Models.Catalogs;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.StorageLocationServices
{
    public static class StorageLocationServicesConfiguration
    {
        public static IServiceCollection AddStorageLocationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // StorageLocation
            services.AddSingleton<AppEventBus<StorageLocation>>();
            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<StorageLocation>>());
            services.AddScoped<ICatalogService<StorageLocation>, StorageLocationService>();

            services.AddSingleton<AppEventBus<Dto.StorageLocation>>();
            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<Dto.StorageLocation>>());
            services.AddScoped<ICatalogDtoService<Dto.StorageLocation>, StorageLocationDtoService>();

            services.AddScoped<IAppMapping<StorageLocation, Dto.StorageLocation>, StorageLocationMapping>();

            services.AddScoped<IEventHandler<Dto.StorageLocation>, CacheHandler<Dto.StorageLocation>>();

            if (configuration.GetValue<bool>("Infrastructure:SignalR:IsUse"))
                services.AddScoped<IEventHandler<Dto.StorageLocation>, HubServiceHandler<Dto.StorageLocation>>();

            // StorageLocationType
            services.AddSingleton<AppEventBus<StorageLocationType>>();
            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<StorageLocationType>>());
            services.AddScoped<ICatalogService<StorageLocationType>, StorageLocationTypeService>();

            services.AddSingleton<AppEventBus<Dto.StorageLocationType>>();
            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<Dto.StorageLocationType>>());
            services.AddScoped<ICatalogDtoService<Dto.StorageLocationType>, StorageLocationTypeDtoService>();

            services.AddScoped<IAppMapping<StorageLocationType, Dto.StorageLocationType>, StorageLocationTypeMapping>();

            services.AddScoped<IEventHandler<Dto.StorageLocationType>, CacheHandler<Dto.StorageLocationType>>();

            if (configuration.GetValue<bool>("Infrastructure:SignalR:IsUse"))
                services.AddScoped<IEventHandler<Dto.StorageLocationType>, HubServiceHandler<Dto.StorageLocationType>>();

            return services;
        }
    }
}

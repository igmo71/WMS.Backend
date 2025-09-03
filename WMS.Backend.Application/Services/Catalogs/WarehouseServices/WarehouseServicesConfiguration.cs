using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Application.EventBus.Handlers;
using WMS.Backend.Domain.Models.Catalogs;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.WarehouseServices
{
    public static class WarehouseServicesConfiguration
    {
        public static IServiceCollection AddWarehouseServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<AppEventBus<Warehouse>>();
            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<Warehouse>>());
            services.AddScoped<ICatalogService<Warehouse>, WarehouseService>();

            services.AddSingleton<AppEventBus<Dto.Warehouse>>();
            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<Dto.Warehouse>>());
            services.AddScoped<ICatalogDtoService<Dto.Warehouse>, WarehouseDtoService>();

            services.AddScoped<IAppMapping<Warehouse, Dto.Warehouse>, WarehouseMapping>();

            services.AddScoped<IEventHandler<Dto.Warehouse>, CacheHandler<Dto.Warehouse>>();

            if (configuration.GetValue<bool>("Infrastructure:SignalR:IsUse"))
                services.AddScoped<IEventHandler<Dto.Warehouse>, HubServiceHandler<Dto.Warehouse>>();

            return services;
        }
    }
}

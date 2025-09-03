using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Application.EventBus.Handlers;
using WMS.Backend.Domain.Models.Catalogs;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.ZoneServices
{
    public static class ZoneServicesConfiguration
    {
        public static IServiceCollection AddZoneServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<AppEventBus<Zone>>();
            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<Zone>>());
            services.AddScoped<ICatalogService<Zone>, ZoneService>();

            services.AddSingleton<AppEventBus<Dto.Zone>>();
            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<Dto.Zone>>());
            services.AddScoped<ICatalogDtoService<Dto.Zone>, ZoneDtoService>();

            services.AddScoped<IAppMapping<Zone, Dto.Zone>, ZoneMapping>();

            services.AddScoped<IEventHandler<Dto.Zone>, CacheHandler<Dto.Zone>>();

            if (configuration.GetValue<bool>("Infrastructure:SignalR:IsUse"))
                services.AddScoped<IEventHandler<Dto.Zone>, HubServiceHandler<Dto.Zone>>();

            return services;
        }
    }
}

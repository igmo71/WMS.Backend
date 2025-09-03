using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Storage.LocationLogs;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Application.EventBus.Handlers;
using WMS.Backend.Domain.Models.Storage;
using Dto = WMS.Shared.Models.Storage;

namespace WMS.Backend.Application.Services.Storage.LocationLogServices
{
    public static class LocationLogServicesConfiguration
    {
        public static IServiceCollection AddLocationLogServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<AppEventBus<LocationLog>>();
            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<LocationLog>>());
            services.AddScoped<ILocationLogService, LocationLogService>();

            services.AddSingleton<AppEventBus<Dto.LocationLog>>();
            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<Dto.LocationLog>>());
            services.AddScoped<ILocationLogDtoService, LocationLogDtoService>();

            services.AddScoped<IAppMapping<LocationLog, Dto.LocationLog>, LocationLogMapping>();

            if (configuration.GetValue<bool>("Infrastructure:SignalR:IsUse"))
                services.AddScoped<IEventHandler<Dto.LocationLog>, HubServiceHandler<Dto.LocationLog>>();

            return services;
        }
    }
}

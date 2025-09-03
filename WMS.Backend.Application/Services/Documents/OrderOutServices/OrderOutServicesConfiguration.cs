using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Documents;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Application.EventBus.Handlers;
using WMS.Backend.Domain.Models.Documents;
using Dto = WMS.Shared.Models.Documents;

namespace WMS.Backend.Application.Services.Documents.OrderOutServices
{
    public static class OrderOutServicesConfiguration
    {
        public static IServiceCollection AddOrderOutServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<OrderOut>>());
            services.AddSingleton<AppEventBus<OrderOut>>();
            services.AddScoped<IDocumentService<OrderOut>, OrderOutService>();

            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<Dto.OrderOut>>());
            services.AddSingleton<AppEventBus<Dto.OrderOut>>();
            services.AddScoped<IDocumentDtoService<Dto.OrderOut>, OrderOutDtoService>();

            services.AddScoped<IAppMapping<OrderOut, Dto.OrderOut>, OrderOutMapping>();

            // Event Handlers
            services.AddScoped<IEventHandler<Dto.OrderOut>, CacheHandler<Dto.OrderOut>>();

            if (configuration.GetValue<bool>("Infrastructure:SignalR:IsUse"))
                services.AddScoped<IEventHandler<Dto.OrderOut>, HubServiceHandler<Dto.OrderOut>>();

            if (configuration.GetValue<bool>("Infrastructure:MessageBus:IsUse"))
                services.AddScoped<IEventHandler<Dto.OrderOut>, MessageBusHandler<Dto.OrderOut>>();

            return services;
        }
    }
}

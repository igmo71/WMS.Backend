using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Documents;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Application.EventBus.Handlers;
using WMS.Backend.Domain.Models.Documents;
using Dto = WMS.Shared.Models.Documents;

namespace WMS.Backend.Application.Services.Documents.OrderInServices
{
    public static class OrderInServicesConfiguration
    {
        public static IServiceCollection AddOrderInServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<AppEventBus<OrderIn>>();
            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<OrderIn>>());
            services.AddScoped<IDocumentService<OrderIn>, OrderInService>();

            services.AddSingleton<AppEventBus<Dto.OrderIn>>();
            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<Dto.OrderIn>>());
            services.AddScoped<IDocumentDtoService<Dto.OrderIn>, OrderInDtoService>();

            services.AddScoped<IAppMapping<OrderIn, Dto.OrderIn>, OrderInMapping>();

            // Event Handlers
            services.AddScoped<IEventHandler<Dto.OrderIn>, CacheHandler<Dto.OrderIn>>();

            if (configuration.GetValue<bool>("Infrastructure:SignalR:IsUse"))
                services.AddScoped<IEventHandler<Dto.OrderIn>, HubServiceHandler<Dto.OrderIn>>();

            if (configuration.GetValue<bool>("Infrastructure:MessageBus:IsUse"))
                services.AddScoped<IEventHandler<Dto.OrderIn>, MessageBusHandler<Dto.OrderIn>>();

            return services;
        }
    }
}

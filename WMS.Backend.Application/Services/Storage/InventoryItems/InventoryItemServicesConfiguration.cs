using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Storage.InventoryItems;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Application.EventBus.Handlers;
using WMS.Backend.Domain.Models.Storage;
using Dto = WMS.Shared.Models.Storage;

namespace WMS.Backend.Application.Services.Storage.InventoryItems
{
    public static class InventoryItemServicesConfiguration
    {
        public static IServiceCollection AddInventoryItemServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<AppEventBus<InventoryItem>>();
            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<InventoryItem>>());
            services.AddScoped<IInventoryItemService, InventoryItemService>();

            services.AddSingleton<AppEventBus<Dto.InventoryItem>>();
            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<Dto.InventoryItem>>());
            services.AddScoped<IInventoryItemDtoService, InventoryItemDtoService>();

            services.AddScoped<IAppMapping<InventoryItem, Dto.InventoryItem>, InventoryItemMapping>();

            if (configuration.GetValue<bool>("Infrastructure:SignalR:IsUse"))
                services.AddScoped<IEventHandler<Dto.InventoryItem>, HubServiceHandler<Dto.InventoryItem>>();

            return services;
        }
    }
}

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Application.EventBus.Handlers;
using WMS.Backend.Domain.Models.Catalogs;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.ProductServices
{
    public static class ProductServicesConfiguration
    {
        public static IServiceCollection AddProductServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<AppEventBus<Product>>();
            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<Product>>());
            services.AddScoped<ICatalogService<Product>, ProductService>();

            services.AddSingleton<AppEventBus<Dto.Product>>();
            services.AddHostedService(sp => sp.GetRequiredService<AppEventBus<Dto.Product>>());
            services.AddScoped<ICatalogDtoService<Dto.Product>, ProductDtoService>();

            services.AddScoped<IAppMapping<Product, Dto.Product>, ProductMapping>();

            services.AddScoped<IEventHandler<Dto.Product>, CacheHandler<Dto.Product>>();

            if (configuration.GetValue<bool>("Infrastructure:SignalR:IsUse"))
                services.AddScoped<IEventHandler<Dto.Product>, HubServiceHandler<Dto.Product>>();

            return services;
        }
    }
}

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WMS.Backend.Application.Services.Catalogs.ProductServices;
using WMS.Backend.Application.Services.Catalogs.StorageLocationServices;
using WMS.Backend.Application.Services.Catalogs.WarehouseServices;
using WMS.Backend.Application.Services.Catalogs.ZoneServices;
using WMS.Backend.Application.Services.Documents.OrderInServices;
using WMS.Backend.Application.Services.Documents.OrderOutServices;
using WMS.Backend.Application.Services.Storage.InventoryItems;
using WMS.Backend.Application.Services.Storage.LocationLogServices;


namespace WMS.Backend.Application
{
    public static class ServicesConfiguration
    {
        public static IServiceCollection AddAppServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Catalogs
            services.AddProductServices(configuration);
            services.AddStorageLocationServices(configuration);
            services.AddWarehouseServices(configuration);
            services.AddZoneServices(configuration);

            // Documents
            services.AddOrderInServices(configuration);
            services.AddOrderOutServices(configuration);

            // Storage
            services.AddInventoryItemServices(configuration);
            services.AddLocationLogServices(configuration);

            return services;
        }
    }
}

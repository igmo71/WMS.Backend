using WMS.Backend.Application.Abstractions.Cache;
using WMS.Backend.Application.Abstractions.Integration;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Catalogs;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.WarehouseServices
{
    internal class WarehouseDtoService(
        ICatalogService<Warehouse> service,
        IAppCache<Dto.Warehouse> cache,
        IAppMapping<Warehouse, Dto.Warehouse> mapping,
        IIntegrationService<Dto.Warehouse> integrationService,
        AppEventBus<Dto.Warehouse> eventBus)
        : CatalogDtoService<Warehouse, Dto.Warehouse>(service, cache, mapping, integrationService, eventBus)
    { }
}

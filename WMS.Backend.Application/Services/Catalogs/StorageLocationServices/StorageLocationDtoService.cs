using WMS.Backend.Application.Abstractions.Cache;
using WMS.Backend.Application.Abstractions.Integration;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Catalogs;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.StorageLocationServices
{
    internal class StorageLocationDtoService(
        ICatalogService<StorageLocation> service,
        IAppCache<Dto.StorageLocation> cache,
        IAppMapping<StorageLocation, Dto.StorageLocation> mapping,
        IIntegrationService<Dto.StorageLocation> integrationService,
        AppEventBus<Dto.StorageLocation> eventBus)
        : CatalogDtoService<StorageLocation, Dto.StorageLocation>(service, cache, mapping, integrationService, eventBus)
    { }
}

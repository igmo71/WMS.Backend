using WMS.Backend.Application.Abstractions.Cache;
using WMS.Backend.Application.Abstractions.Integration;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Catalogs;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.StorageLocationServices
{
    internal class StorageLocationTypeDtoService(
        ICatalogService<StorageLocationType> service,
        IAppCache<Dto.StorageLocationType> cache,
        IAppMapping<StorageLocationType, Dto.StorageLocationType> mapping,
        IIntegrationService<Dto.StorageLocationType> integrationService,
        AppEventBus<Dto.StorageLocationType> eventBus)
        : CatalogDtoService<StorageLocationType, Dto.StorageLocationType>(service, cache, mapping, integrationService, eventBus)
    { }
}

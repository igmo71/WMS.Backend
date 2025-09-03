using WMS.Backend.Application.Abstractions.Cache;
using WMS.Backend.Application.Abstractions.Integration;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Catalogs;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.ZoneServices
{
    internal class ZoneDtoService(
        ICatalogService<Zone> service,
        IAppCache<Dto.Zone> cache,
        IAppMapping<Zone, Dto.Zone> mapping,
        IIntegrationService<Dto.Zone> integrationService,
        AppEventBus<Dto.Zone> eventBus)
        : CatalogDtoService<Zone, Dto.Zone>(service, cache, mapping, integrationService, eventBus)
    { }
}

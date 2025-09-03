using WMS.Backend.Application.Abstractions.Repositories;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.ZoneServices
{
    internal class ZoneService(
        ICatalogRepository<Zone> repository,
        AppEventBus<Zone> eventBus)
        : CatalogService<Zone>(repository, eventBus)
    { }
}

using WMS.Backend.Application.Abstractions.Repositories;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.WarehouseServices
{
    internal class WarehouseService(
        ICatalogRepository<Warehouse> repository,
        AppEventBus<Warehouse> eventBus)
        : CatalogService<Warehouse>(repository, eventBus)
    { }
}

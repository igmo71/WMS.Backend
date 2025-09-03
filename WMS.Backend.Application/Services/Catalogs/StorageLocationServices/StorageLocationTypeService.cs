using WMS.Backend.Application.Abstractions.Repositories;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.StorageLocationServices
{
    internal class StorageLocationTypeService(
        ICatalogRepository<StorageLocationType> repository,
        AppEventBus<StorageLocationType> eventBus)
        : CatalogService<StorageLocationType>(repository, eventBus)
    { }
}

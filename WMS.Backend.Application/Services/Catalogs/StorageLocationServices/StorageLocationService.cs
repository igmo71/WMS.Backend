using WMS.Backend.Application.Abstractions.Repositories;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.StorageLocationServices
{
    internal class StorageLocationService(
        ICatalogRepository<StorageLocation> repository,
        AppEventBus<StorageLocation> eventBus)
        : CatalogService<StorageLocation>(repository, eventBus)
    { }
}

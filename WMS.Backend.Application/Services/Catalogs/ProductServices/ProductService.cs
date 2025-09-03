using WMS.Backend.Application.Abstractions.Repositories;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.ProductServices
{
    internal class ProductService(
        ICatalogRepository<Product> repository,
        AppEventBus<Product> eventBus)
        : CatalogService<Product>(repository, eventBus)
    { }
}

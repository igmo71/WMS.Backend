using WMS.Backend.Application.Abstractions.Cache;
using WMS.Backend.Application.Abstractions.Integration;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Catalogs;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.ProductServices
{
    internal class ProductDtoService(
        ICatalogService<Product> service,
        IAppCache<Dto.Product> cache,
        IAppMapping<Product, Dto.Product> mapping,
        IIntegrationService<Dto.Product> integrationService,
        AppEventBus<Dto.Product> eventBus)
        : CatalogDtoService<Product, Dto.Product>(service, cache, mapping, integrationService, eventBus)
    { }
}

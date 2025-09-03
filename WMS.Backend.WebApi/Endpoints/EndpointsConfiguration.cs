using WMS.Backend.WebApi.Endpoints.Catalogs;
using WMS.Backend.WebApi.Endpoints.Documents;
using WMS.Backend.WebApi.Endpoints.Storage;

namespace WMS.Backend.WebApi.Endpoints
{
    public static class EndpointsConfiguration
    {
        public static void MapAppEndpoints(this IEndpointRouteBuilder routes)
        {
            // Catalogs
            routes.MapProductEndpoints();
            routes.MapStorageLocationEndpoints();
            routes.MapStorageLocationTypeEndpoints();
            routes.MapWarehouseEndpoints();
            routes.MapZoneEndpoints();

            // Documents
            routes.MapOrderInEndpoints();
            routes.MapOrderOutEndpoints();

            // Storage
            routes.MapInventoryItemEndpoints();
            routes.MapLocationLogEndpoints();
        }
    }
}

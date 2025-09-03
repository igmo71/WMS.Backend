using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Domain.Models.Catalogs;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.WarehouseServices
{
    internal class WarehouseMapping(IAppMapping<Zone, Dto.Zone> zoneMapping) : IAppMapping<Warehouse, Dto.Warehouse>
    {
        public Warehouse FromDto(Dto.Warehouse dto)
        {
            return new Warehouse
            {
                Id = dto.Id,
                DataVersion = dto.DataVersion,
                Name = dto.Name,
                Address = dto.Address,
                Zones = dto.Zones?.Select(e => zoneMapping.FromDto(e)).ToList()
            };
        }

        public Dto.Warehouse ToDto(Warehouse entity)
        {
            return new Dto.Warehouse
            {
                Id = entity.Id,
                DataVersion = entity.DataVersion,
                Name = entity.Name,
                Address = entity.Address,
                Zones = entity.Zones?.Select(e => zoneMapping.ToDto(e)).ToList()
            };
        }
    }
}

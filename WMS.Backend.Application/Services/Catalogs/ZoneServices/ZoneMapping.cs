using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Domain.Models.Catalogs;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.ZoneServices
{
    internal class ZoneMapping : IAppMapping<Zone, Dto.Zone>
    {
        public Zone FromDto(Dto.Zone dto)
        {
            return new Zone
            {
                Id = dto.Id,
                DataVersion = dto.DataVersion,
                Name = dto.Name,
                Code = dto.Code,
                WarehouseId = dto.WarehouseId
            };
        }

        public Dto.Zone ToDto(Zone entity)
        {
            return new Dto.Zone
            {
                Id = entity.Id,
                DataVersion = entity.DataVersion,
                Name = entity.Name,
                Code = entity.Code,
                WarehouseId = entity.WarehouseId
            };
        }
    }
}

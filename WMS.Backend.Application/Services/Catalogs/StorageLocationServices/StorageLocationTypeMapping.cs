using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Domain.Models.Catalogs;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.StorageLocationServices
{
    internal class StorageLocationTypeMapping : IAppMapping<StorageLocationType, Dto.StorageLocationType>
    {
        public StorageLocationType FromDto(Dto.StorageLocationType dto)
        {
            return new StorageLocationType
            {
                Id = dto.Id,
                DataVersion = dto.DataVersion,
                Name = dto.Name,
                Description = dto.Description,
            };
        }

        public Dto.StorageLocationType ToDto(StorageLocationType entity)
        {
            return new Dto.StorageLocationType
            {
                Id = entity.Id,
                DataVersion = entity.DataVersion,
                Name = entity.Name,
                Description = entity.Description,
            };
        }
    }
}

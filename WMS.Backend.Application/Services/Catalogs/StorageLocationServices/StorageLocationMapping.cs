using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Domain.Models.Catalogs;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.StorageLocationServices
{
    internal class StorageLocationMapping : IAppMapping<StorageLocation, Dto.StorageLocation>
    {
        public StorageLocation FromDto(Dto.StorageLocation dto)
        {
            return new StorageLocation
            {
                Id = dto.Id,
                DataVersion = dto.DataVersion,
                Name = dto.Name,
                Code = dto.Code,
                TypeId = dto.TypeId,
                ZoneId = dto.ZoneId,
                Status = (StorageLocationStatus)dto.Status,
                IsPickable = dto.IsPickable,
                LastInventoryDate = dto.LastInventoryDate,
                Coordinates = new LocationCoordinates(dto.Coordinates.X, dto.Coordinates.Y),
                Dimension = new LocationDimension(dto.Dimension.Height, dto.Dimension.Width, dto.Dimension.Depth, dto.Dimension.MaxWeight)
            };
        }

        public Dto.StorageLocation ToDto(StorageLocation entity)
        {
            return new Dto.StorageLocation
            {
                Id = entity.Id,
                DataVersion = entity.DataVersion,
                Name = entity.Name,
                Code = entity.Code,
                TypeId = entity.TypeId,
                ZoneId = entity.ZoneId,
                Status = (Dto.StorageLocationStatus)entity.Status,
                IsPickable = entity.IsPickable,
                LastInventoryDate = entity.LastInventoryDate,
                Coordinates = new Dto.LocationCoordinates(entity.Coordinates.X, entity.Coordinates.Y),
                Dimension = new Dto.LocationDimension(entity.Dimension.Height, entity.Dimension.Width, entity.Dimension.Depth, entity.Dimension.MaxWeight)
            };
        }
    }
}

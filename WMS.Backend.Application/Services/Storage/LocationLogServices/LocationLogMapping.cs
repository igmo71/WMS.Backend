using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Domain.Models.Storage;
using Dto = WMS.Shared.Models.Storage;

namespace WMS.Backend.Application.Services.Storage.LocationLogServices
{
    internal class LocationLogMapping : IAppMapping<LocationLog, Dto.LocationLog>
    {
        public LocationLog FromDto(Dto.LocationLog dto)
        {
            return new LocationLog
            {
                Id = dto.Id,
                DataVersion = dto.DataVersion,
                LocationId = dto.LocationId,
                ProductId = dto.ProductId,
                Operation = (LocationOperation)dto.Operation,
                Quantity = dto.Quantity,
                UserId = dto.UserId,
                DateTime = dto.DateTime
            };
        }

        public Dto.LocationLog ToDto(LocationLog entity)
        {
            return new Dto.LocationLog
            {

                Id = entity.Id,
                DataVersion = entity.DataVersion,
                LocationId = entity.LocationId,
                ProductId = entity.ProductId,
                Operation = (Dto.LocationOperation)entity.Operation,
                Quantity = entity.Quantity,
                UserId = entity.UserId,
                DateTime = entity.DateTime
            };
        }
    }
}

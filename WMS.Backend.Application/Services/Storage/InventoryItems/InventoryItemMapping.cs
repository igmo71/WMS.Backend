using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Domain.Models.Storage;
using Dto = WMS.Shared.Models.Storage;

namespace WMS.Backend.Application.Services.Storage.InventoryItems
{
    internal class InventoryItemMapping : IAppMapping<InventoryItem, Dto.InventoryItem>
    {
        public InventoryItem FromDto(Dto.InventoryItem dto)
        {
            return new InventoryItem
            {
                Id = dto.Id,
                DataVersion = dto.DataVersion,
                LocationId = dto.LocationId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                Batch = dto.Batch,
                ExpiryDate = dto.ExpiryDate,
                Status = (InventoryItemStatus)dto.Status
            };
        }

        public Dto.InventoryItem ToDto(InventoryItem entity)
        {
            return new Dto.InventoryItem
            {
                Id = entity.Id,
                DataVersion = entity.DataVersion,
                LocationId = entity.LocationId,
                ProductId = entity.ProductId,
                Quantity = entity.Quantity,
                Batch = entity.Batch,
                ExpiryDate = entity.ExpiryDate,
                Status = (Dto.InventoryItemStatus)entity.Status
            };
        }
    }
}

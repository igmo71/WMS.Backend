using Dto = WMS.Shared.Models.Storage;

namespace WMS.Backend.Application.Abstractions.Services.Storage.InventoryItems
{
    public interface IInventoryItemDtoService : ICommandDtoService<Dto.InventoryItem>, IQueryDtoService<Dto.InventoryItem, InventoryItemQuery>
    { }
}

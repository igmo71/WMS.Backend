using WMS.Backend.Domain.Models.Storage;

namespace WMS.Backend.Application.Abstractions.Services.Storage.InventoryItems
{
    public interface IInventoryItemService : ICommandService<InventoryItem>, IQueryService<InventoryItem, InventoryItemQuery>
    { }
}

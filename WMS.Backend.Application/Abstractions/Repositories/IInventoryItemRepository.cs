using WMS.Backend.Application.Abstractions.Services.Storage.InventoryItems;
using WMS.Backend.Domain.Models.Storage;

namespace WMS.Backend.Application.Abstractions.Repositories
{
    public interface IInventoryItemRepository : ICommandRepository<InventoryItem>, IQueryRepository<InventoryItem, InventoryItemQuery>
    { }
}

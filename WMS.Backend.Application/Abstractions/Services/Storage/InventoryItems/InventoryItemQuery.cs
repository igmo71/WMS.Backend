using Dto = WMS.Shared.Models.Storage;

namespace WMS.Backend.Application.Abstractions.Services.Storage.InventoryItems
{
    public record InventoryItemQuery(
        Guid? LocationId,
        Guid? ProductId,
        string? Batch,
        Dto.InventoryItemStatus? Status,
        DateTime? ExpiryDateBegin,
        DateTime? ExpiryDateEnd,
        string? OrderBy,
        int? Skip,
        int? Take);
}

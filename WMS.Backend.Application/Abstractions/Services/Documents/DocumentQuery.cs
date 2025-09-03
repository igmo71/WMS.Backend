using Dto = WMS.Shared.Models.Documents;

namespace WMS.Backend.Application.Abstractions.Services.Documents
{
    public record DocumentQuery(
        string? SearchTerm,
        DateTime? DateBegin,
        DateTime? DateEnd,
        Dto.DocumentStatus? Status,
        Guid? WarehouseId,
        string? OrderBy,
        int? Skip,
        int? Take);
}

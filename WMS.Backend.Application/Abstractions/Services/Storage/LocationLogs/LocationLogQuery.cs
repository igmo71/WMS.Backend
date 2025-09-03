using Dto = WMS.Shared.Models.Storage;

namespace WMS.Backend.Application.Abstractions.Services.Storage.LocationLogs
{
    public record LocationLogQuery(
        Guid? LocationId,
        Guid? ProductId,
        Dto.LocationOperation? Operation,
        string? UserId,
        DateTime? DateBegin,
        DateTime? DateEnd,
        string? OrderBy,
        int? Skip,
        int? Take);
}

using WMS.Backend.Domain.Models.Storage;

namespace WMS.Backend.Application.Abstractions.Services.Storage.LocationLogs
{
    public interface ILocationLogService : ICommandService<LocationLog>, IQueryService<LocationLog, LocationLogQuery>
    { }
}

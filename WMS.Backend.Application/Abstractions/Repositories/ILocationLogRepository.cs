using WMS.Backend.Application.Abstractions.Services.Storage.LocationLogs;
using WMS.Backend.Domain.Models.Storage;

namespace WMS.Backend.Application.Abstractions.Repositories
{
    public interface ILocationLogRepository : ICommandRepository<LocationLog>, IQueryRepository<LocationLog, LocationLogQuery>
    { }
}

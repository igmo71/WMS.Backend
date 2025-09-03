using Dto = WMS.Shared.Models.Storage;

namespace WMS.Backend.Application.Abstractions.Services.Storage.LocationLogs
{
    public interface ILocationLogDtoService : ICommandDtoService<Dto.LocationLog>, IQueryDtoService<Dto.LocationLog, LocationLogQuery>
    { }
}

using Microsoft.AspNetCore.Http;
using Serilog;
using Serilog.Events;
using SerilogTracing;
using System.Security.Claims;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Storage.LocationLogs;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Storage;
using Dto = WMS.Shared.Models.Storage;

namespace WMS.Backend.Application.Services.Storage.LocationLogServices
{
    internal class LocationLogDtoService(
        ILocationLogService service,
        IAppMapping<LocationLog, Dto.LocationLog> mapping,
        IHttpContextAccessor httpContextAccessor,
        AppEventBus<Dto.LocationLog> eventBus) 
        : ILocationLogDtoService
    {
        private readonly ILogger _log = Log.ForContext<LocationLogDtoService>();
        private readonly string _serviceName = nameof(LocationLogDtoService);

        public async Task<Dto.LocationLog> CreateAsync(Dto.LocationLog dto)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source}", $"{_serviceName} {nameof(CreateAsync)}");

            var entity = mapping.FromDto(dto);

            entity.UserId = httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            var createdEntity = await service.CreateAsync(entity);

            var createdDto = mapping.ToDto(createdEntity);

            await eventBus.PublishAsync(new AppEvent.Created<Dto.LocationLog>(createdDto));

            activity.AddProperty("@CreatedDto", createdDto, destructureObjects: true);

            return createdDto;
        }

        public async Task<Dto.LocationLog> UpdateAsync(Dto.LocationLog dto)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source}", $"{_serviceName} {nameof(UpdateAsync)}");

            var entity = mapping.FromDto(dto);

            entity.UserId = httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            var updatedEntity = await service.UpdateAsync(entity);

            var updatedDto = mapping.ToDto(updatedEntity);

            await eventBus.PublishAsync(new AppEvent.Updated<Dto.LocationLog>(updatedDto));

            activity.AddProperty("UpdatedDto", updatedDto, destructureObjects: true);

            return updatedDto;
        }

        public async Task DeleteAsync(Guid id)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source}", $"{_serviceName} {nameof(DeleteAsync)}");

            var deletedEntity = await service.DeleteAsync(id);

            var deletedDto = mapping.ToDto(deletedEntity);

            await eventBus.PublishAsync(new AppEvent.Deleted<Dto.LocationLog>(deletedDto));

            activity.AddProperty("DeletedId", id, destructureObjects: true);
        }

        public async Task<Dto.LocationLog?> GetAsync(Guid id)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source} {DtoId}", $"{_serviceName} {nameof(GetAsync)}", id);

            var entity = await service.GetAsync(id);

            var dto = entity is null ? null : mapping.ToDto(entity);

            activity.AddProperty("Dto", dto, destructureObjects: true);

            return dto;
        }

        public async Task<DtoList<Dto.LocationLog>?> GetListAsync(LocationLogQuery query)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source} {@Query}", $"{_serviceName} {nameof(GetListAsync)}", query);

            var collection = await service.GetListAsync(query);

            var dtoList = new DtoList<Dto.LocationLog>
            {
                Collection = collection?.Select(e => mapping.ToDto(e)).ToList(),
                Total = await service.GetTotalAsync(query)
            };

            activity.AddProperty("DtoList", dtoList, destructureObjects: true);

            return dtoList;
        }
    }
}

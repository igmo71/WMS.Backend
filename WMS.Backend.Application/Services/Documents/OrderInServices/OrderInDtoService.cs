using Serilog;
using Serilog.Events;
using SerilogTracing;
using WMS.Backend.Application.Abstractions.Cache;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Integration;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Documents;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Documents;
using Dto = WMS.Shared.Models.Documents;

namespace WMS.Backend.Application.Services.Documents.OrderInServices
{
    internal class OrderInDtoService(
        IDocumentService<OrderIn> service,
        IAppCache<Dto.OrderIn> cache,
        IAppMapping<OrderIn, Dto.OrderIn> mapping,
        IIntegrationService<Dto.OrderIn> integrationService,
        AppEventBus<Dto.OrderIn> eventBus)
        : IDocumentDtoService<Dto.OrderIn>
    {
        private readonly ILogger _log = Log.ForContext<OrderInDtoService>();
        private readonly string _serviceName = nameof(OrderInDtoService);

        public async Task<Dto.OrderIn> CreateAsync(Dto.OrderIn dto)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source}", $"{_serviceName} {nameof(CreateAsync)}");

            dto = await integrationService.SendCreateIfRequiredAsync(dto);

            var entity = mapping.FromDto(dto);

            var createdEntity = await service.CreateAsync(entity);

            var createdDto = mapping.ToDto(createdEntity);

            await eventBus.PublishAsync(new AppEvent.Created<Dto.OrderIn>(createdDto));

            activity.AddProperty("@CreatedDto", createdDto, destructureObjects: true);

            return createdDto;
        }

        public async Task<Dto.OrderIn> UpdateAsync(Dto.OrderIn dto)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source}", $"{_serviceName} {nameof(UpdateAsync)}");

            dto = await integrationService.SendUpdateIfRequiredAsync(dto);

            var entity = mapping.FromDto(dto);

            var updatedEntity = await service.UpdateAsync(entity);

            var updatedDto = mapping.ToDto(updatedEntity);

            await eventBus.PublishAsync(new AppEvent.Updated<Dto.OrderIn>(updatedDto));

            activity.AddProperty("UpdatedDto", updatedDto, destructureObjects: true);

            return updatedDto;
        }

        public async Task DeleteAsync(Guid id)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source}", $"{_serviceName} {nameof(DeleteAsync)}");

            id = await integrationService.SendDeleteIfRequiredAsync(id);

            var deletedEntity = await service.DeleteAsync(id);

            var deletedDto = mapping.ToDto(deletedEntity);

            await eventBus.PublishAsync(new AppEvent.Deleted<Dto.OrderIn>(deletedDto));

            activity.AddProperty("DeletedId", id, destructureObjects: true);
        }

        public async Task<Dto.OrderIn?> GetAsync(Guid id)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source} {DtoId}", $"{_serviceName} {nameof(GetAsync)}", id);

            var dto = await cache.GetOrSetAsync(id, async () =>
            {
                var entity = await service.GetAsync(id);
                return entity is null ? null : mapping.ToDto(entity);
            });

            activity.AddProperty("Dto", dto, destructureObjects: true);

            return dto;
        }

        public async Task<DtoList<Dto.OrderIn>?> GetListAsync(DocumentQuery query)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source} {@Query}", $"{_serviceName} {nameof(GetListAsync)}", query);

            var collection = await service.GetListAsync(query);

            var dtoList = new DtoList<Dto.OrderIn>
            {
                Collection = collection?.Select(e => mapping.ToDto(e)).ToList(),
                Total = await service.GetTotalAsync(query)
            };

            activity.AddProperty("DtoList", dtoList, destructureObjects: true);

            return dtoList;
        }
    }
}

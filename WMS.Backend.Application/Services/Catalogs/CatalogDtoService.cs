using Serilog;
using Serilog.Events;
using SerilogTracing;
using WMS.Backend.Application.Abstractions.Cache;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Integration;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Catalogs;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs
{
    internal abstract class CatalogDtoService<TEntity, TDto>(
        ICatalogService<TEntity> service,
        IAppCache<TDto> cache,
        IAppMapping<TEntity, TDto> mapping,
        IIntegrationService<TDto> integrationService,
        AppEventBus<TDto> eventBus)
        : ICatalogDtoService<TDto>
            where TEntity : Catalog
            where TDto : Dto.Catalog
    {
        private readonly ILogger _log = Log.ForContext<CatalogDtoService<TEntity, TDto>>();
        private readonly string _serviceName = nameof(CatalogDtoService<TEntity, TDto>);

        public async Task<TDto> CreateAsync(TDto dto)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source}", $"{_serviceName} {nameof(CreateAsync)}");

            dto = await integrationService.SendCreateIfRequiredAsync(dto);

            var entity = mapping.FromDto(dto);

            var createdEntity = await service.CreateAsync(entity);

            var createdDto = mapping.ToDto(createdEntity);

            await eventBus.PublishAsync(new AppEvent.Created<TDto>(createdDto));

            activity.AddProperty("@CreatedDto", createdDto, destructureObjects: true);

            return createdDto;
        }

        public async Task<TDto> UpdateAsync(TDto dto)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source}", $"{_serviceName} {nameof(UpdateAsync)}");

            dto = await integrationService.SendUpdateIfRequiredAsync(dto);

            var entity = mapping.FromDto(dto);

            var updatedEntity = await service.UpdateAsync(entity);

            var updatedDto = mapping.ToDto(updatedEntity);

            await eventBus.PublishAsync(new AppEvent.Updated<TDto>(updatedDto));

            activity.AddProperty("UpdatedDto", updatedDto, destructureObjects: true);

            return updatedDto;
        }

        public async Task DeleteAsync(Guid id)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source}", $"{_serviceName} {nameof(DeleteAsync)}");

            id = await integrationService.SendDeleteIfRequiredAsync(id);

            var deletedEntity = await service.DeleteAsync(id);

            var deletedDto = mapping.ToDto(deletedEntity);

            await eventBus.PublishAsync(new AppEvent.Deleted<TDto>(deletedDto));

            activity.AddProperty("DeletedId", id, destructureObjects: true);
        }

        public async Task<TDto?> GetAsync(Guid id)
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

        public async Task<DtoList<TDto>?> GetListAsync(CatalogQuery query)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source} {@Query}", $"{_serviceName} {nameof(GetListAsync)}", query);

            var collection = await service.GetListAsync(query);

            var dtoList = new DtoList<TDto>
            {
                Collection = collection?.Select(e => mapping.ToDto(e)).ToList(),
                Total = await service.GetTotalAsync(query)
            };

            activity.AddProperty("DtoList", dtoList, destructureObjects: true);

            return dtoList;
        }
    }
}

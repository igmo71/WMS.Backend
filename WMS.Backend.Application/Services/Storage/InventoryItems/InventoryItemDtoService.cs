using Serilog;
using Serilog.Events;
using SerilogTracing;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Application.Abstractions.Services.Storage.InventoryItems;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Storage;
using Dto = WMS.Shared.Models.Storage;

namespace WMS.Backend.Application.Services.Storage.InventoryItems
{
    internal class InventoryItemDtoService(
        IInventoryItemService service,
        IAppMapping<InventoryItem, Dto.InventoryItem> mapping,
        AppEventBus<Dto.InventoryItem> eventBus)
        : IInventoryItemDtoService
    {
        private readonly ILogger _log = Log.ForContext<InventoryItemDtoService>();
        private readonly string _serviceName = nameof(InventoryItemDtoService);

        public async Task<Dto.InventoryItem> CreateAsync(Dto.InventoryItem dto)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source}", $"{_serviceName} {nameof(CreateAsync)}");

            var entity = mapping.FromDto(dto);

            var createdEntity = await service.CreateAsync(entity);

            var createdDto = mapping.ToDto(createdEntity);

            await eventBus.PublishAsync(new AppEvent.Created<Dto.InventoryItem>(createdDto));

            activity.AddProperty("@CreatedDto", createdDto, destructureObjects: true);

            return createdDto;
        }

        public async Task<Dto.InventoryItem> UpdateAsync(Dto.InventoryItem dto)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source}", $"{_serviceName} {nameof(UpdateAsync)}");

            var entity = mapping.FromDto(dto);

            var updatedEntity = await service.UpdateAsync(entity);

            var updatedDto = mapping.ToDto(updatedEntity);

            await eventBus.PublishAsync(new AppEvent.Updated<Dto.InventoryItem>(updatedDto));

            activity.AddProperty("UpdatedDto", updatedDto, destructureObjects: true);

            return updatedDto;
        }

        public async Task DeleteAsync(Guid id)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source}", $"{_serviceName} {nameof(DeleteAsync)}");

            var deletedEntity = await service.DeleteAsync(id);

            var deletedDto = mapping.ToDto(deletedEntity);

            await eventBus.PublishAsync(new AppEvent.Deleted<Dto.InventoryItem>(deletedDto));

            activity.AddProperty("DeletedId", id, destructureObjects: true);
        }

        public async Task<Dto.InventoryItem?> GetAsync(Guid id)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source} {DtoId}", $"{_serviceName} {nameof(GetAsync)}", id);

            var entity = await service.GetAsync(id);

            var dto = entity is null ? null : mapping.ToDto(entity);

            activity.AddProperty("Dto", dto, destructureObjects: true);

            return dto;
        }

        public async Task<DtoList<Dto.InventoryItem>?> GetListAsync(InventoryItemQuery query)
        {
            using var activity = _log.StartActivity(LogEventLevel.Debug, "{Source} {@Query}", $"{_serviceName} {nameof(GetListAsync)}", query);

            var collection = await service.GetListAsync(query);

            var dtoList = new DtoList<Dto.InventoryItem>
            {
                Collection = collection?.Select(e => mapping.ToDto(e)).ToList(),
                Total = await service.GetTotalAsync(query)
            };

            activity.AddProperty("DtoList", dtoList, destructureObjects: true);

            return dtoList;
        }
    }
}

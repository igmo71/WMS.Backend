using Serilog;
using Serilog.Events;
using SerilogTracing;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Repositories;
using WMS.Backend.Application.Abstractions.Services.Storage.LocationLogs;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Application.Services.Storage.InventoryItems;
using WMS.Backend.Domain.Models.Storage;

namespace WMS.Backend.Application.Services.Storage.LocationLogServices
{
    internal class LocationLogService(
        ILocationLogRepository repository,
        AppEventBus<LocationLog> eventBus) 
        : ILocationLogService
    {
        private readonly ILogger _log = Log.ForContext<LocationLogService>();
        private readonly string _serviceName = nameof(LocationLogService);

        public async Task<LocationLog> CreateAsync(LocationLog entity)
        {
            var createdEntity = await repository.CreateAsync(entity);

            await eventBus.PublishAsync(new AppEvent.Created<LocationLog>(createdEntity));

            _log.Debug("{Source} {@CreatedEntity}", $"{_serviceName} {nameof(CreateAsync)}", createdEntity);

            return createdEntity;
        }

        public async Task<LocationLog> UpdateAsync(LocationLog entity)
        {
            var updatedEntity = await repository.UpdateAsync(entity);

            await eventBus.PublishAsync(new AppEvent.Updated<LocationLog>(updatedEntity));

            _log.Debug("{Source} {@UpdatedEntity}", $"{_serviceName} {nameof(UpdateAsync)}", updatedEntity);

            return updatedEntity;
        }

        public async Task<LocationLog> DeleteAsync(Guid id)
        {
            var deletedEntity = await repository.DeleteAsync(id);

            await eventBus.PublishAsync(new AppEvent.Deleted<LocationLog>(deletedEntity));

            _log.Debug("{Source} {@DeletedEntity}", $"{_serviceName} {nameof(DeleteAsync)}", deletedEntity);

            return deletedEntity;
        }

        public async Task<LocationLog?> GetAsync(Guid id)
        {
            var entity = await repository.GetAsync(id);

            _log.Debug("{Source} {EntityId} {@Entity}", $"{_serviceName} {nameof(GetAsync)}", id, entity);

            return entity;
        }

        public async Task<List<LocationLog>?> GetListAsync(LocationLogQuery query)
        {
            var entities = await repository.GetListAsync(query);

            _log.Debug("{Source} {@Query} {@Entities}", $"{_serviceName} {nameof(GetAsync)}", query, entities);

            return entities;
        }

        public async Task<int> GetTotalAsync(LocationLogQuery query)
        {
            var total = await repository.GetTotalAsync(query);

            _log.Debug("{Source} {@Query} {Total}", $"{_serviceName} {nameof(GetTotalAsync)}", query, total);

            return total;
        }
    }
}

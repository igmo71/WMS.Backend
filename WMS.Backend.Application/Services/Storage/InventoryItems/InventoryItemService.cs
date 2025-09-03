using Serilog;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Repositories;
using WMS.Backend.Application.Abstractions.Services.Storage.InventoryItems;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Catalogs;
using WMS.Backend.Domain.Models.Storage;

namespace WMS.Backend.Application.Services.Storage.InventoryItems
{
    internal class InventoryItemService(
        IInventoryItemRepository repository,
        AppEventBus<InventoryItem> eventBus,
        ICatalogRepository<Product> productRepository)
        : IInventoryItemService
    {
        private readonly ILogger _log = Log.ForContext<InventoryItemService>();
        private readonly string _serviceName = nameof(InventoryItemService);

        public async Task<InventoryItem> CreateAsync(InventoryItem entity)
        {
            var createdEntity = await repository.CreateAsync(entity);

            await eventBus.PublishAsync(new AppEvent.Created<InventoryItem>(createdEntity));

            _log.Debug("{Source} {@CreatedEntity}", $"{_serviceName} {nameof(CreateAsync)}", createdEntity);

            return createdEntity;
        }

        public async Task<InventoryItem> UpdateAsync(InventoryItem entity)
        {
            var updatedEntity = await repository.UpdateAsync(entity);

            await eventBus.PublishAsync(new AppEvent.Updated<InventoryItem>(updatedEntity));

            _log.Debug("{Source} {@UpdatedEntity}", $"{_serviceName} {nameof(UpdateAsync)}", updatedEntity);

            return updatedEntity;
        }

        public async Task<InventoryItem> DeleteAsync(Guid id)
        {
            var deletedEntity = await repository.DeleteAsync(id);

            await eventBus.PublishAsync(new AppEvent.Deleted<InventoryItem>(deletedEntity));

            _log.Debug("{Source} {@DeletedEntity}", $"{_serviceName} {nameof(DeleteAsync)}", deletedEntity);

            return deletedEntity;
        }

        public async Task<InventoryItem?> GetAsync(Guid id)
        {
            var entity = await repository.GetAsync(id);

            _log.Debug("{Source} {EntityId} {@Entity}", $"{_serviceName} {nameof(GetAsync)}", id, entity);

            return entity;
        }

        public async Task<List<InventoryItem>?> GetListAsync(InventoryItemQuery query)
        {
            var entities = await repository.GetListAsync(query);

            _log.Debug("{Source} {@Query} {@Entities}", $"{_serviceName} {nameof(GetAsync)}", query, entities);

            return entities;
        }

        public async Task<int> GetTotalAsync(InventoryItemQuery query)
        {
            var total = await repository.GetTotalAsync(query);

            _log.Debug("{Source} {@Query} {Total}", $"{_serviceName} {nameof(GetTotalAsync)}", query, total);

            return total;
        }
    }
}

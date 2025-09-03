using Serilog;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Repositories;
using WMS.Backend.Application.Abstractions.Services.Documents;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Documents;

namespace WMS.Backend.Application.Services.Documents.OrderOutServices
{
    internal class OrderOutService(
        IOrderOutRepository repository,
        AppEventBus<OrderOut> eventBus)
        : IDocumentService<OrderOut>
    {
        private readonly ILogger _log = Log.ForContext<OrderOutService>();
        private readonly string _serviceName = nameof(OrderOutService);

        public async Task<OrderOut> CreateAsync(OrderOut entity)
        {
            var createdEntity = await repository.CreateAsync(entity);

            await eventBus.PublishAsync(new AppEvent.Created<OrderOut>(createdEntity));

            _log.Debug("{Source} {@CreatedEntity}", $"{_serviceName} {nameof(CreateAsync)}", createdEntity);

            return createdEntity;
        }

        public async Task<OrderOut> UpdateAsync(OrderOut entity)
        {
            var updatedEntity = await repository.UpdateAsync(entity);

            await eventBus.PublishAsync(new AppEvent.Updated<OrderOut>(updatedEntity));

            _log.Debug("{Source} {@UpdatedEntity}", $"{_serviceName} {nameof(UpdateAsync)}", updatedEntity);

            return updatedEntity;
        }

        public async Task<OrderOut> DeleteAsync(Guid id)
        {
            var deletedEntity = await repository.DeleteAsync(id);

            await eventBus.PublishAsync(new AppEvent.Deleted<OrderOut>(deletedEntity));

            _log.Debug("{Source} {@DeletedEntity}", $"{_serviceName} {nameof(DeleteAsync)}", deletedEntity);

            return deletedEntity;
        }

        public async Task<OrderOut?> GetAsync(Guid id)
        {
            var entity = await repository.GetAsync(id);

            _log.Debug("{Source} {EntityId} {@Entity}", $"{_serviceName} {nameof(GetAsync)}", id, entity);

            return entity;
        }

        public async Task<List<OrderOut>?> GetListAsync(DocumentQuery query)
        {
            var entities = await repository.GetListAsync(query);

            _log.Debug("{Source} {@Query} {@Entities}", $"{_serviceName} {nameof(GetAsync)}", query, entities);

            return entities;
        }

        public async Task<int> GetTotalAsync(DocumentQuery query)
        {
            var total = await repository.GetTotalAsync(query);

            _log.Debug("{Source} {@Query} {Total}", $"{_serviceName} {nameof(GetTotalAsync)}", query, total);

            return total;
        }
    }
}

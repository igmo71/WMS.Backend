using Serilog;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Repositories;
using WMS.Backend.Application.Abstractions.Services.Documents;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Documents;

namespace WMS.Backend.Application.Services.Documents.OrderInServices
{
    internal class OrderInService(
        IOrderInRepository repository,
        AppEventBus<OrderIn> eventBus)
        : IDocumentService<OrderIn>
    {
        private readonly ILogger _log = Log.ForContext<OrderInService>();
        private readonly string _serviceName = nameof(OrderInService);

        public async Task<OrderIn> CreateAsync(OrderIn entity)
        {
            var createdEntity = await repository.CreateAsync(entity);

            await eventBus.PublishAsync(new AppEvent.Created<OrderIn>(createdEntity));

            _log.Debug("{Source} {@CreatedEntity}", $"{_serviceName} {nameof(CreateAsync)}", createdEntity);

            return createdEntity;
        }

        public async Task<OrderIn> UpdateAsync(OrderIn entity)
        {
            var updatedEntity = await repository.UpdateAsync(entity);

            await eventBus.PublishAsync(new AppEvent.Updated<OrderIn>(updatedEntity));

            _log.Debug("{Source} {@UpdatedEntity}", $"{_serviceName} {nameof(UpdateAsync)}", updatedEntity);

            return updatedEntity;
        }

        public async Task<OrderIn> DeleteAsync(Guid id)
        {
            var deletedEntity = await repository.DeleteAsync(id);

            await eventBus.PublishAsync(new AppEvent.Deleted<OrderIn>(deletedEntity));

            _log.Debug("{Source} {@DeletedEntity}", $"{_serviceName} {nameof(DeleteAsync)}", deletedEntity);

            return deletedEntity;
        }

        public async Task<OrderIn?> GetAsync(Guid id)
        {
            var entity = await repository.GetAsync(id);

            _log.Debug("{Source} {EntityId} {@Entity}", $"{_serviceName} {nameof(GetAsync)}", id, entity);

            return entity;
        }

        public async Task<List<OrderIn>?> GetListAsync(DocumentQuery query)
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

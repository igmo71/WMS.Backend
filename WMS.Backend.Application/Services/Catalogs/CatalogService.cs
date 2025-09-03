using Serilog;
using WMS.Backend.Application.Abstractions.EventBus;
using WMS.Backend.Application.Abstractions.Repositories;
using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Application.EventBus;
using WMS.Backend.Domain.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs
{
    internal abstract class CatalogService<TEntity>(
        ICatalogRepository<TEntity> repository,
        AppEventBus<TEntity> eventBus)
        : ICatalogService<TEntity> where TEntity : Catalog
    {
        private readonly ILogger _log = Log.ForContext<TEntity>();
        private readonly string _serviceName = nameof(CatalogService<TEntity>);

        public async Task<TEntity> CreateAsync(TEntity entity)
        {
            var createdEntity = await repository.CreateAsync(entity);

            await eventBus.PublishAsync(new AppEvent.Created<TEntity>(createdEntity));

            _log.Debug("{Source} {@CreatedEntity}", $"{_serviceName} {nameof(CreateAsync)}", createdEntity);

            return createdEntity;
        }

        public async Task<TEntity> UpdateAsync(TEntity entity)
        {
            var updatedEntity = await repository.UpdateAsync(entity);

            await eventBus.PublishAsync(new AppEvent.Updated<TEntity>(updatedEntity));

            _log.Debug("{Source} {@UpdatedEntity}", $"{_serviceName} {nameof(UpdateAsync)}", updatedEntity);

            return updatedEntity;
        }

        public async Task<TEntity> DeleteAsync(Guid id)
        {
            var deletedEntity = await repository.DeleteAsync(id);

            await eventBus.PublishAsync(new AppEvent.Deleted<TEntity>(deletedEntity));

            _log.Debug("{Source} {@DeletedEntity}", $"{_serviceName} {nameof(DeleteAsync)}", deletedEntity);

            return deletedEntity;
        }

        public async Task<TEntity?> GetAsync(Guid id)
        {
            var entity = await repository.GetAsync(id);

            _log.Debug("{Source} {EntityId} {@Entity}", $"{_serviceName} {nameof(GetAsync)}", id, entity);

            return entity;
        }

        public async Task<List<TEntity>?> GetListAsync(CatalogQuery query)
        {
            var entities = await repository.GetListAsync(query);

            _log.Debug("{Source} {@Query} {@Entities}", $"{_serviceName} {nameof(GetAsync)}", query, entities);

            return entities;
        }

        public async Task<int> GetTotalAsync(CatalogQuery query)
        {
            var total = await repository.GetTotalAsync(query);

            _log.Debug("{Source} {@Query} {Total}", $"{_serviceName} {nameof(GetTotalAsync)}", query, total);

            return total;
        }
    }
}

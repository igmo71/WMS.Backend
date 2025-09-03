using Serilog;
using WMS.Backend.Application.Abstractions.Cache;
using WMS.Backend.Application.Abstractions.EventBus;
using Dto = WMS.Shared.Models;

namespace WMS.Backend.Application.EventBus.Handlers
{
    internal class CacheHandler<TDto>(IAppCache<TDto> cache) : IEventHandler<TDto> where TDto : Dto.EntityBase
    {
        private readonly ILogger _log = Log.ForContext<CacheHandler<TDto>>();
        private readonly string _handlerName = nameof(CacheHandler<TDto>);

        public async Task HandleAsync<TEvent>(TEvent appEvent) where TEvent : IAppEvent<TDto>
        {
            switch (appEvent)
            {
                case AppEvent.Created<TDto> createdEvent:
                    await cache.SetAsync(createdEvent.Value);
                    _log.Debug("{Source} {@AppEvent}", $"{_handlerName} {nameof(AppEvent.Created<TDto>)}", createdEvent);
                    break;
                case AppEvent.Updated<TDto> updatedEvent:
                    await cache.ReSetAsync(updatedEvent.Value);
                    _log.Debug("{Source} {@AppEvent}", $"{_handlerName} {nameof(AppEvent.Updated<TDto>)}", updatedEvent);
                    break;
                case AppEvent.Deleted<TDto> deletedEvent:
                    await cache.RemoveAsync(deletedEvent.Value.Id);
                    _log.Debug("{Source} {@AppEvent}", $"{_handlerName} {nameof(AppEvent.Deleted<TDto>)}", deletedEvent);
                    break;
                default:
                    _log.Error("{Handler} Event type is not supported {@AppEvent}", _handlerName, appEvent);
                    throw new NotSupportedException($"{_handlerName} Event type is not supported");
            }
        }
    }
}

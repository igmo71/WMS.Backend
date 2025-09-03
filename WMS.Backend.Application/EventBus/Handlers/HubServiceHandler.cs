using Serilog;
using WMS.Backend.Application.Abstractions.EventBus;

namespace WMS.Backend.Application.EventBus.Handlers
{
    internal class HubServiceHandler<T>(IHubService<T> hubService) : IEventHandler<T>
    {
        private readonly ILogger _log = Log.ForContext<HubServiceHandler<T>>();
        private readonly string _handlerName = nameof(HubServiceHandler<T>);

        public async Task HandleAsync<TEvent>(TEvent appEvent) where TEvent : IAppEvent<T>
        {
            await hubService.PublishAsync(appEvent);

            _log.Debug("{Source} {@AppEvent}", $"{_handlerName} {appEvent.GetType().Name}", appEvent);
        }
    }
}
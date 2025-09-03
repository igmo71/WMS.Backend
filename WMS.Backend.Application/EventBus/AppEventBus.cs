using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using System.Threading.Channels;
using WMS.Backend.Application.Abstractions.EventBus;

namespace WMS.Backend.Application.EventBus
{
    internal class AppEventBus<T>(IServiceScopeFactory scopeFactory) : BackgroundService, IEventPublisher<T>
    {
        private readonly ILogger _log = Log.ForContext<AppEventBus<T>>();
        private readonly Channel<IAppEvent<T>> _channel = Channel.CreateUnbounded<IAppEvent<T>>();
        private readonly IServiceScopeFactory _scopeFactory = scopeFactory;

        public async Task PublishAsync<TEvent>(TEvent appEvent) where TEvent : IAppEvent<T>
        {
            await _channel.Writer.WriteAsync(appEvent);
            _log.Debug("{Source} {EventType} {@AppEvent}", $"{nameof(AppEventBus<T>)} {nameof(PublishAsync)}", appEvent.GetType().Name, appEvent);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _log.Information("{EventBus} {EntityType} Started", nameof(AppEventBus<T>), typeof(T).Name);
            await foreach (IAppEvent<T> appEvent in _channel.Reader.ReadAllAsync(stoppingToken))
            {
                _log.Debug("{Source} {EventType} {@Event}", $"{nameof(AppEventBus<T>)} Received", appEvent.GetType().Name, appEvent);

                using var scope = _scopeFactory.CreateScope();

                var eventHandlers = scope.ServiceProvider.GetServices<IEventHandler<T>>();

                await Task.WhenAll(eventHandlers.Select(h => h.HandleAsync(appEvent)));
                
                _log.Debug("{Source} {EventType} {@Event}", $"{nameof(AppEventBus<T>)} Processed", appEvent.GetType().Name, appEvent);
            }
        }
    }
}

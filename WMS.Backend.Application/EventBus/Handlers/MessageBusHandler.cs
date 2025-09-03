using Serilog;
using WMS.Backend.Application.Abstractions.EventBus;
namespace WMS.Backend.Application.EventBus.Handlers
{
    internal class MessageBusHandler<T>(IMessageBus<T> messageBus) : IEventHandler<T>
    {
        private readonly ILogger _log = Log.ForContext<MessageBusHandler<T>>();
        private readonly string _handlerName = nameof(MessageBusHandler<T>);

        public async Task HandleAsync<TEvent>(TEvent appEvent) where TEvent : IAppEvent<T>
        {
            await messageBus.PublishAsync(appEvent);

            _log.Debug("{Source} {@AppEvent}", $"{_handlerName} {appEvent.GetType().Name}", appEvent);
        }
    }
}

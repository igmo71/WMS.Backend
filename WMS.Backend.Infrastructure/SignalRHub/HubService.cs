using Microsoft.AspNetCore.SignalR;
using Serilog;
using WMS.Backend.Application.Abstractions.EventBus;
using Dto = WMS.Shared.Models;

namespace WMS.Backend.Infrastructure.SignalRHub
{
    internal class HubService<T>(IHubContext<AppHub> hubContext) : IHubService<T> where T : Dto.EntityBase
    {
        private readonly ILogger _log = Log.ForContext<HubService<T>>();
        private readonly IHubContext<AppHub> _hubContext = hubContext;

        public async Task PublishAsync<TEvent>(TEvent appEvent) where TEvent : IAppEvent<T>
        {
            var method = string.Empty;
            switch (appEvent)
            {
                case AppEvent.Created<T> created:
                    method = typeof(T).Name + AppEvent.EventType.Created;
                    await _hubContext.Clients.All.SendAsync(method, created.Value);
                    _log.Debug("{Source} {@Value}", $"{nameof(HubService<T>)} {method}", created.Value);
                    break;
                case AppEvent.Updated<T> updated:
                    method = typeof(T).Name + AppEvent.EventType.Updated;
                    await _hubContext.Clients.All.SendAsync(method, updated.Value);
                    _log.Debug("{Source} {@Value}", $"{nameof(HubService<T>)} {method}", updated.Value);
                    break;
                case AppEvent.Deleted<T> deleted:
                    method = typeof(T).Name + AppEvent.EventType.Deleted;
                    await _hubContext.Clients.All.SendAsync(method, deleted.Value.Id);
                    _log.Debug("{Source} {@ValueId}", $"{nameof(HubService<T>)} {method}", deleted.Value.Id);
                    break;
                default:
                    _log.Error("{Service} Event type is not supported {@AppEvent}", nameof(HubService<T>), appEvent);
                    throw new NotSupportedException($"{nameof(HubService<T>)} Event type is not supported");
            }
        }
    }
}

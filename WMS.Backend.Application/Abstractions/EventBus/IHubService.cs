namespace WMS.Backend.Application.Abstractions.EventBus
{
    public interface IHubService<T> : IEventPublisher<T>
    { }
}

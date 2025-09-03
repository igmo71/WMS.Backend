namespace WMS.Backend.Application.Abstractions.EventBus
{
    public interface IEventPublisher<T>
    {
        Task PublishAsync<TEvent>(TEvent appEvent) where TEvent : IAppEvent<T>;
    }
}

namespace WMS.Backend.Application.Abstractions.EventBus
{
    public interface IMessageBus<T> : IEventPublisher<T>
    { }
}

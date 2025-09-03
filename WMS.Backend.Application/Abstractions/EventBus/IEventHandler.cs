namespace WMS.Backend.Application.Abstractions.EventBus
{
    internal interface IEventHandler<T>
    {
        Task HandleAsync<TEvent>(TEvent appEvent) where TEvent : IAppEvent<T>;
    }
}

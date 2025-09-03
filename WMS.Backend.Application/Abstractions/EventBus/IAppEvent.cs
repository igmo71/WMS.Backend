namespace WMS.Backend.Application.Abstractions.EventBus
{
    public interface IAppEvent<T>
    { 
        T Value { get; }
    }
}

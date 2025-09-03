using WMS.Backend.Application.Abstractions.Services;

namespace WMS.Backend.Application.Abstractions.Integration
{
    public interface IIntegrationService<T> : IService where T : class
    {
        Task<T> SendCreateIfRequiredAsync(T entity);
        Task<T> SendUpdateIfRequiredAsync(T entity);
        Task<Guid> SendDeleteIfRequiredAsync(Guid id);
    }
}

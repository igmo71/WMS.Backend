namespace WMS.Backend.Application.Abstractions.Cache
{
    public interface IAppCache<T>
    {
        Task<T?> GetAsync(Guid id);
        Task SetAsync(T entity);
        Task RemoveAsync(Guid id);
        Task<T?> GetOrSetAsync(Guid id, Func<Task<T?>> getFromDbAsync);
        Task ReSetAsync(T entity);
    }
}

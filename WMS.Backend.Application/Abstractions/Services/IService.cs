namespace WMS.Backend.Application.Abstractions.Services
{
    public interface IService { }

    public interface ICommandService<TEntity> : IService where TEntity : class
    {
        Task<TEntity> CreateAsync(TEntity entity);
        Task<TEntity> UpdateAsync(TEntity entity);
        Task<TEntity> DeleteAsync(Guid id);
    }

    public interface IQueryService<TEntity, TQuery> : IService
        where TEntity : class
        where TQuery : class
    {
        Task<TEntity?> GetAsync(Guid id);
        Task<List<TEntity>?> GetListAsync(TQuery query);
        Task<int> GetTotalAsync(TQuery query);
    }
}

namespace WMS.Backend.Application.Abstractions.Repositories
{
    public interface IRepository { }

    public interface ICommandRepository<TEntity> : IRepository where TEntity : class
    {
        Task<TEntity> CreateAsync(TEntity entity);
        Task<TEntity> UpdateAsync(TEntity entity);
        Task <TEntity> DeleteAsync(Guid id);
    }

    public interface IQueryRepository<TEntity, TQuery> : IRepository
        where TEntity : class
        where TQuery : class
    {
        Task<TEntity?> GetAsync(Guid id);
        Task<List<TEntity>?> GetListAsync(TQuery query);
        Task<int> GetTotalAsync(TQuery query);
    }
}

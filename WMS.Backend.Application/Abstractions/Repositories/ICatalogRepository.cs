using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Domain.Models.Catalogs;

namespace WMS.Backend.Application.Abstractions.Repositories
{
    public interface ICatalogRepository<TEntity> : ICommandRepository<TEntity>, IQueryRepository<TEntity, CatalogQuery> where TEntity : Catalog
    { }
}

using WMS.Backend.Domain.Models.Catalogs;

namespace WMS.Backend.Application.Abstractions.Services.Catalogs
{
    public interface ICatalogService<TEntity> : ICommandService<TEntity>, IQueryService<TEntity, CatalogQuery> where TEntity : Catalog
    { }
}

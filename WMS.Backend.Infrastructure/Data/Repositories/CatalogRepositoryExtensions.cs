using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Common;
using WMS.Backend.Domain.Models.Catalogs;

namespace WMS.Backend.Infrastructure.Data.Repositories
{
    internal static class CatalogRepositoryExtensions
    {
        public static IQueryable<TEntity> HandleFilterQuery<TEntity>(this IQueryable<TEntity> query, CatalogQuery searchQuery)
            where TEntity : Catalog
        {
            if (!string.IsNullOrEmpty(searchQuery.SearchTerm))
            {
                query = query.Where(e => e.Name != null && e.Name.ToLower().Contains(searchQuery.SearchTerm.ToLower()));
            }

            return query;
        }


        public static IQueryable<TEntity> HandleQuery<TEntity>(this IQueryable<TEntity> query, CatalogQuery searchQuery)
            where TEntity : Catalog
        {
            query = query.HandleFilterQuery(searchQuery);

            query = searchQuery.OrderBy is null
                ? query.OrderBy(e => e.Name)
                : query.OrderBy(RepoUtils.GetOrderByExpression<TEntity>(searchQuery.OrderBy));

            query = query
                .Skip(searchQuery.Skip ?? AppSettings.DEFAULT_SKIP)
                .Take(searchQuery.Take ?? AppSettings.DEFAULT_TAKE);

            return query;
        }
    }
}

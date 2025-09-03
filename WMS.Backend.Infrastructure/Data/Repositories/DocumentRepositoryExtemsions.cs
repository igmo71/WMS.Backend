using WMS.Backend.Application.Abstractions.Services.Documents;
using WMS.Backend.Common;
using WMS.Backend.Domain.Models.Documents;

namespace WMS.Backend.Infrastructure.Data.Repositories
{
    internal static class OrderInRepositoryExtensions
    {
        public static IQueryable<TEntity> HandleFilterQuery<TEntity>(this IQueryable<TEntity> query, DocumentQuery searchQuery)
            where TEntity : Document
        {
            if (!string.IsNullOrEmpty(searchQuery.SearchTerm))
                query = query.Where(e => e.Number != null && e.Number.ToLower().Contains(searchQuery.SearchTerm.ToLower()));

            if (searchQuery.DateBegin is not null)
                query = query.Where(e => e.DateTime >= searchQuery.DateBegin);

            if (searchQuery.DateEnd is not null)
                query = query.Where(e => e.DateTime < searchQuery.DateEnd);

            if (searchQuery.Status is not null)
                query = query.Where(e => e.Status == (DocumentStatus)searchQuery.Status);

            if (searchQuery.WarehouseId is not null)
                query = query.Where(e => e.WarehouseId == searchQuery.WarehouseId);

            return query;
        }

        public static IQueryable<TEntity> HandleQuery<TEntity>(this IQueryable<TEntity> query, DocumentQuery searchQuery)
            where TEntity : Document
        {
            query = query.HandleFilterQuery(searchQuery);

            query = searchQuery.OrderBy is null
                ? query.OrderBy(e => e.DateTime)
                : query.OrderBy(RepoUtils.GetOrderByExpression<TEntity>(searchQuery.OrderBy));

            query = query
                .Skip(searchQuery.Skip ?? AppSettings.DEFAULT_SKIP)
                .Take(searchQuery.Take ?? AppSettings.DEFAULT_TAKE);

            return query;
        }
    }
}

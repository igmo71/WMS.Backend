using WMS.Backend.Application.Abstractions.Services.Storage.LocationLogs;
using WMS.Backend.Common;
using WMS.Backend.Domain.Models.Storage;

namespace WMS.Backend.Infrastructure.Data.Repositories
{
    internal static class LocationLogRepositoryExtensions
    {
        public static IQueryable<LocationLog> HandleFilterQuery(this IQueryable<LocationLog> query, LocationLogQuery searchQuery)
        {
            if (searchQuery.LocationId is not null)
                query = query.Where(e => e.LocationId == searchQuery.LocationId);

            if (searchQuery.ProductId is not null)
                query = query.Where(e => e.ProductId == searchQuery.ProductId);

            if (searchQuery.Operation is not null)
                query = query.Where(e => e.Operation == (LocationOperation)searchQuery.Operation);

            if (searchQuery.UserId is not null)
                query = query.Where(e => e.UserId == searchQuery.UserId);

            if (searchQuery.DateBegin is not null)
                query = query.Where(e => e.DateTime >= searchQuery.DateBegin);

            if (searchQuery.DateEnd is not null)
                query = query.Where(e => e.DateTime < searchQuery.DateEnd);

            return query;
        }

        public static IQueryable<LocationLog> HandleQuery(this IQueryable<LocationLog> query, LocationLogQuery searchQuery)
        {
            query = query.HandleFilterQuery(searchQuery);

            query = searchQuery.OrderBy is null
                ? query.OrderBy(e => e.DateTime)
                : query.OrderBy(RepoUtils.GetOrderByExpression<LocationLog>(searchQuery.OrderBy));

            query = query
                .Skip(searchQuery.Skip ?? AppSettings.DEFAULT_SKIP)
                .Take(searchQuery.Take ?? AppSettings.DEFAULT_TAKE);

            return query;
        }
    }
}

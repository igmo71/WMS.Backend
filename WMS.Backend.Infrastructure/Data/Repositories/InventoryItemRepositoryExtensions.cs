using WMS.Backend.Application.Abstractions.Services.Storage.InventoryItems;
using WMS.Backend.Common;
using WMS.Backend.Domain.Models.Storage;

namespace WMS.Backend.Infrastructure.Data.Repositories
{
    internal static class InventoryItemRepositoryExtensions
    {
        public static IQueryable<InventoryItem> HandleFilterQuery(this IQueryable<InventoryItem> query, InventoryItemQuery searchQuery)
        {
            if (searchQuery.LocationId is not null)
                query = query.Where(e => e.LocationId == searchQuery.LocationId);

            if (searchQuery.ProductId is not null)
                query = query.Where(e => e.ProductId == searchQuery.ProductId);

            if (searchQuery.Batch is not null)
                query = query.Where(e => e.Batch == searchQuery.Batch);

            if (searchQuery.Status is not null)
                query = query.Where(e => e.Status == (InventoryItemStatus)searchQuery.Status);

            if (searchQuery.ExpiryDateBegin is not null)
                query = query.Where(e => e.ExpiryDate >= searchQuery.ExpiryDateBegin);

            if (searchQuery.ExpiryDateEnd is not null)
                query = query.Where(e => e.ExpiryDate < searchQuery.ExpiryDateEnd);

            return query;
        }

        public static IQueryable<InventoryItem> HandleQuery(this IQueryable<InventoryItem> query, InventoryItemQuery searchQuery)
        {
            query = query.HandleFilterQuery(searchQuery);

            query = searchQuery.OrderBy is null
                ? query.OrderBy(e => e.Batch)
                : query.OrderBy(RepoUtils.GetOrderByExpression<InventoryItem>(searchQuery.OrderBy));

            query = query
                .Skip(searchQuery.Skip ?? AppSettings.DEFAULT_SKIP)
                .Take(searchQuery.Take ?? AppSettings.DEFAULT_TAKE);

            return query;
        }
    }
}

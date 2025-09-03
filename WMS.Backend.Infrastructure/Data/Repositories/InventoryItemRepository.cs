using Microsoft.EntityFrameworkCore;
using WMS.Backend.Application.Abstractions.Repositories;
using WMS.Backend.Application.Abstractions.Services.Storage.InventoryItems;
using WMS.Backend.Common;
using WMS.Backend.Domain.Models.Storage;

namespace WMS.Backend.Infrastructure.Data.Repositories
{
    internal class InventoryItemRepository(AppDbContext dbContext) : IInventoryItemRepository
    {
        private readonly AppDbContext _dbContext = dbContext;

        public async Task<InventoryItem> CreateAsync(InventoryItem entity)
        {
            entity.DataVersion = DateTime.UtcNow.Ticks;

            var result = _dbContext.Add(entity).Entity;

            await _dbContext.SaveChangesAsync();

            return result;
        }

        public async Task<InventoryItem> UpdateAsync(InventoryItem entity)
        {
            var existingEntity = await _dbContext
                .FindAsync<InventoryItem>(entity.Id)
                ?? throw new NotFoundException(typeof(InventoryItem).Name, entity.Id);

            _dbContext.Entry(existingEntity).CurrentValues.SetValues(entity);

            existingEntity.DataVersion = DateTime.UtcNow.Ticks;

            _ = await _dbContext.SaveChangesAsync();

            return existingEntity;
        }

        public async Task<InventoryItem> DeleteAsync(Guid id)
        {
            var existingEntity = await _dbContext
                .FindAsync<InventoryItem>(id)
                ?? throw new NotFoundException(typeof(InventoryItem).Name, id);

            _dbContext.Remove(existingEntity);

            _ = await _dbContext.SaveChangesAsync();

            return existingEntity;
        }

        public async Task<InventoryItem?> GetAsync(Guid id)
        {
            var result = await _dbContext
                .Set<InventoryItem>()
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            return result;
        }

        public async Task<List<InventoryItem>?> GetListAsync(InventoryItemQuery query)
        {
            var result = await _dbContext
                .Set<InventoryItem>()
                .AsNoTracking()
                .HandleQuery(query)
                .ToListAsync();

            return result;
        }

        public async Task<int> GetTotalAsync(InventoryItemQuery query)
        {
            var result = await _dbContext
                .Set<InventoryItem>()
                .AsNoTracking()
                .HandleFilterQuery(query)
                .CountAsync();

            return result;
        }
    }
}

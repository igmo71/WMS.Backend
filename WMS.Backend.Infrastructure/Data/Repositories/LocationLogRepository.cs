using Microsoft.EntityFrameworkCore;
using WMS.Backend.Application.Abstractions.Repositories;
using WMS.Backend.Application.Abstractions.Services.Storage.LocationLogs;
using WMS.Backend.Common;
using WMS.Backend.Domain.Models.Storage;

namespace WMS.Backend.Infrastructure.Data.Repositories
{
    internal class LocationLogRepository(AppDbContext dbContext) : ILocationLogRepository
    {
        private readonly AppDbContext _dbContext = dbContext;

        public async Task<LocationLog> CreateAsync(LocationLog entity)
        {
            entity.DataVersion = DateTime.UtcNow.Ticks;

            entity.DateTime = DateTime.Now;

            var result = _dbContext.Add(entity).Entity;

            _ = await _dbContext.SaveChangesAsync();

            return result;
        }

        public async Task<LocationLog> UpdateAsync(LocationLog entity)
        {
            var existingEntity = await _dbContext
                .FindAsync<LocationLog>(entity.Id)
                ?? throw new NotFoundException(typeof(LocationLog).Name, entity.Id);

            _dbContext.Entry(existingEntity).CurrentValues.SetValues(entity);

            existingEntity.DataVersion = DateTime.UtcNow.Ticks;

            entity.DateTime = DateTime.Now;

            _ = await _dbContext.SaveChangesAsync();

            return existingEntity;
        }

        public async Task<LocationLog> DeleteAsync(Guid id)
        {
            var existingEntity = await _dbContext
                .FindAsync<LocationLog>(id)
                ?? throw new NotFoundException(typeof(LocationLog).Name, id);

            _dbContext.Remove(existingEntity);

            _ = await _dbContext.SaveChangesAsync();

            return existingEntity;
        }

        public async Task<LocationLog?> GetAsync(Guid id)
        {
            var result = await _dbContext
                .Set<LocationLog>()
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            return result;
        }

        public async Task<List<LocationLog>?> GetListAsync(LocationLogQuery query)
        {
            var result = await _dbContext
                .Set<LocationLog>()
                .AsNoTracking()
                .HandleQuery(query)
                .ToListAsync();

            return result;
        }

        public async Task<int> GetTotalAsync(LocationLogQuery query)
        {
            var result = await _dbContext
                .Set<LocationLog>()
                .AsNoTracking()
                .HandleFilterQuery(query)
                .CountAsync();

            return result;
        }
    }
}

using Microsoft.EntityFrameworkCore;
using WMS.Backend.Application.Abstractions.Repositories;
using WMS.Backend.Application.Abstractions.Services.Catalogs;
using WMS.Backend.Common;
using WMS.Backend.Domain.Models.Catalogs;

namespace WMS.Backend.Infrastructure.Data.Repositories
{
    internal class CatalogRepository<TEntity>(AppDbContext dbContext) : ICatalogRepository<TEntity>
        where TEntity : Catalog, new()
    {
        private readonly AppDbContext _dbContext = dbContext;

        public async Task<TEntity> CreateAsync(TEntity entity)
        {
            entity.DataVersion = DateTime.UtcNow.Ticks;

            var result = _dbContext.Add(entity).Entity;

            await _dbContext.SaveChangesAsync();

            return result;
        }

        public async Task<TEntity> UpdateAsync(TEntity entity)
        {
            var existingEntity = await _dbContext
                .FindAsync<TEntity>(entity.Id)
                ?? throw new NotFoundException(typeof(TEntity).Name, entity.Id);

            _dbContext.Entry(existingEntity).CurrentValues.SetValues(entity);

            existingEntity.DataVersion = DateTime.UtcNow.Ticks;

            _ = await _dbContext.SaveChangesAsync();

            return existingEntity;
        }

        public async Task<TEntity> DeleteAsync(Guid id)
        {
            var existingEntity = await _dbContext
                .FindAsync<TEntity>(id)
                ?? throw new NotFoundException(typeof(TEntity).Name, id);

            _dbContext.Remove(existingEntity);

            _ = await _dbContext.SaveChangesAsync();

            return existingEntity;
        }

        public async Task<TEntity?> GetAsync(Guid id)
        {
            var result = await _dbContext
                .Set<TEntity>()
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            return result;
        }

        public async Task<List<TEntity>?> GetListAsync(CatalogQuery query)
        {
            var result = await _dbContext
                .Set<TEntity>()
                .AsNoTracking()
                .HandleQuery(query)
                .ToListAsync();

            return result;
        }

        public async Task<int> GetTotalAsync(CatalogQuery query)
        {
            var result = await _dbContext
                .Set<TEntity>()
                .AsNoTracking()
                .HandleFilterQuery(query)
                .CountAsync();

            return result;
        }
    }
}

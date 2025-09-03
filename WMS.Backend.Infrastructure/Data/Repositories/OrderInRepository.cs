using Microsoft.EntityFrameworkCore;
using WMS.Backend.Application.Abstractions.Repositories;
using WMS.Backend.Application.Abstractions.Services.Documents;
using WMS.Backend.Common;
using WMS.Backend.Domain.Models;
using WMS.Backend.Domain.Models.Documents;

namespace WMS.Backend.Infrastructure.Data.Repositories
{
    internal class OrderInRepository(AppDbContext dbContext) : IOrderInRepository
    {
        private readonly AppDbContext _dbContext = dbContext;

        public async Task<OrderIn> CreateAsync(OrderIn entity)
        {
            entity.DataVersion = DateTime.Now.Ticks;

            var result = _dbContext.OrdersIn.Add(entity).Entity;

            await _dbContext.SaveChangesAsync();

            return result;
        }

        public async Task<OrderIn> UpdateAsync(OrderIn entity)
        {
            var existingEntity = await _dbContext.OrdersIn
                .Include(e => e.Products)
                .FirstOrDefaultAsync(e => e.Id == entity.Id)
                    ?? throw new NotFoundException(nameof(OrderIn), entity.Id);

            await _dbContext.OrdersInArchive.AddAsync(
                new OrderInArchive(existingEntity, EntityArchiveOperation.Update));

            _dbContext.Entry(existingEntity).CurrentValues.SetValues(entity);

            existingEntity.DataVersion = DateTime.Now.Ticks;

            if (existingEntity.Products is not null)
                _dbContext.OrderInProducts.RemoveRange(existingEntity.Products);

            if (entity.Products is not null)
                _dbContext.OrderInProducts.AddRange(entity.Products);

            _ = await _dbContext.SaveChangesAsync();

            return existingEntity;
        }

        public async Task<OrderIn> DeleteAsync(Guid id)
        {
            var existingEntity = await _dbContext.OrdersIn
                .Include(e => e.Products)
                .FirstOrDefaultAsync(e => e.Id == id)
                    ?? throw new NotFoundException(nameof(OrderIn), id);

            await _dbContext.OrdersInArchive.AddAsync(
                new OrderInArchive(existingEntity, EntityArchiveOperation.Delete));

            _dbContext.Remove(existingEntity);

            _ = await _dbContext.SaveChangesAsync();
            
            return existingEntity;
        }

        public async Task<OrderIn?> GetAsync(Guid id)
        {
            var result = await _dbContext.OrdersIn
                .AsNoTracking()
                .Include(e => e.Products)
                .FirstOrDefaultAsync(e => e.Id == id);

            return result;
        }

        public async Task<List<OrderIn>?> GetListAsync(DocumentQuery query)
        {
            var result = await _dbContext.OrdersIn
                .AsNoTracking()
                .HandleQuery(query)
                .ToListAsync();

            return result;
        }

        public async Task<int> GetTotalAsync(DocumentQuery query)
        {
            var result = await _dbContext.OrdersIn
                .AsNoTracking()
                .HandleFilterQuery(query)
                .CountAsync();

            return result;
        }
    }
}

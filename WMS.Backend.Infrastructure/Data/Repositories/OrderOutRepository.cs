using Microsoft.EntityFrameworkCore;
using WMS.Backend.Application.Abstractions.Repositories;
using WMS.Backend.Application.Abstractions.Services.Documents;
using WMS.Backend.Common;
using WMS.Backend.Domain.Models;
using WMS.Backend.Domain.Models.Documents;

namespace WMS.Backend.Infrastructure.Data.Repositories
{
    internal class OrderOutRepository(AppDbContext dbContext) : IOrderOutRepository
    {
        private readonly AppDbContext _dbContext = dbContext;

        public async Task<OrderOut> CreateAsync(OrderOut entity)
        {
            entity.DataVersion = DateTime.Now.Ticks;

            var result = _dbContext.OrdersOut.Add(entity).Entity;

            await _dbContext.SaveChangesAsync();

            return result;
        }

        public async Task<OrderOut> UpdateAsync(OrderOut entity)
        {
            var existingEntity = await _dbContext.OrdersOut
                .Include(e => e.Products)
                .FirstOrDefaultAsync(e => e.Id == entity.Id)
                    ?? throw new NotFoundException(nameof(OrderOut), entity.Id);

            await _dbContext.OrdersOutArchive.AddAsync(
                new OrderOutArchive(existingEntity, EntityArchiveOperation.Update));

            _dbContext.Entry(existingEntity).CurrentValues.SetValues(entity);

            existingEntity.DataVersion = DateTime.Now.Ticks;

            if (existingEntity.Products is not null)
                _dbContext.OrderOutProducts.RemoveRange(existingEntity.Products);

            if (entity.Products is not null)
                _dbContext.OrderOutProducts.AddRange(entity.Products);

            _ = await _dbContext.SaveChangesAsync();

            return existingEntity;
        }

        public async Task<OrderOut> DeleteAsync(Guid id)
        {
            var existingEntity = await _dbContext.OrdersOut
                .Include(e => e.Products)
                .FirstOrDefaultAsync(e => e.Id == id)
                    ?? throw new NotFoundException(nameof(OrderOut), id);

            await _dbContext.OrdersOutArchive.AddAsync(
                new OrderOutArchive(existingEntity, EntityArchiveOperation.Delete));

            _dbContext.Remove(existingEntity);

            _ = await _dbContext.SaveChangesAsync();

            return existingEntity;
        }

        public async Task<OrderOut?> GetAsync(Guid id)
        {
            var result = await _dbContext.OrdersOut
                .AsNoTracking()
                .Include(e => e.Products)
                .FirstOrDefaultAsync(e => e.Id == id);

            return result;
        }

        public async Task<List<OrderOut>?> GetListAsync(DocumentQuery query)
        {
            var result = await _dbContext.OrdersOut
                .AsNoTracking()
                .HandleQuery(query)
                .ToListAsync();

            return result;
        }

        public async Task<int> GetTotalAsync(DocumentQuery query)
        {
            var result = await _dbContext.OrdersOut
                .AsNoTracking()
                .HandleFilterQuery(query)
                .CountAsync();

            return result;
        }
    }
}

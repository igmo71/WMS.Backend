using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Configuration;
using Serilog;
using System.Text.Json;
using WMS.Backend.Application.Abstractions.Cache;
using Dto = WMS.Shared.Models;

namespace WMS.Backend.Infrastructure.Cache.Redis
{
    internal class RedisCache<T> : IAppCache<T> where T : Dto.EntityBase
    {
        private readonly ILogger _log = Log.ForContext<RedisCache<T>>();
        private readonly IDistributedCache _cache;
        private readonly DistributedCacheEntryOptions _cacheEntryOptions;

        public RedisCache(IDistributedCache cache, IConfiguration configuration)
        {
            _cache = cache;

            var redisSettings = configuration.GetSection(InfrastructureSettings.Section).Get<InfrastructureSettings>()?.Cache?.Redis
                ?? throw new InvalidOperationException("Redis Settings Not Found");

            _cacheEntryOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(redisSettings.AbsoluteExpirationRelativeToNow),
                SlidingExpiration = TimeSpan.FromMinutes(redisSettings.SlidingExpiration)
            };
        }

        public async Task<T?> GetAsync(Guid id)
        {
            var cachedBytes = await _cache.GetAsync(id.ToString());

            if (cachedBytes is null)
                return null;

            var entity = JsonSerializer.Deserialize<T>(cachedBytes);

            _log.Debug("{Source} {Id} {@Entity}", $"{nameof(RedisCache)} {nameof(GetAsync)}", id, entity);

            return entity;
        }

        public async Task SetAsync(T entity)
        {
            var cachedBytes = JsonSerializer.SerializeToUtf8Bytes(entity);

            await _cache.SetAsync(entity.Id.ToString(), cachedBytes, _cacheEntryOptions);

            _log.Debug("{Source} {Id} {@Entity}", $"{nameof(RedisCache)} {nameof(SetAsync)}", entity.Id, entity);
        }

        public async Task RemoveAsync(Guid id)
        {
            await _cache.RemoveAsync(id.ToString());

            _log.Debug("{Source} {Id}", $"{nameof(RedisCache)} {nameof(RemoveAsync)}", id);
        }

        public async Task<T?> GetOrSetAsync(Guid id, Func<Task<T?>> getFromDbAsync)
        {
            T? entity = await GetAsync(id);

            if (entity is not null)
            {
                _log.Debug("{Source} From Cache {Id}", $"{nameof(RedisCache)} {nameof(GetOrSetAsync)}", id);
                return entity;
            }

            entity = await getFromDbAsync();

            if (entity is not null)
                await SetAsync(entity);

            _log.Debug("{Source} From DB {Id}", $"{nameof(RedisCache)} {nameof(GetOrSetAsync)}", id);

            return entity;
        }

        public async Task ReSetAsync(T entity)
        {
            await RemoveAsync(entity.Id);

            await SetAsync(entity);
        }
    }
}

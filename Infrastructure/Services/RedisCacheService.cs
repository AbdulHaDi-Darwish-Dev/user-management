using System.Text.Json;
using StackExchange.Redis;
using Application.Common.Interfaces;

namespace Infrastructure.Services
{
    public sealed class RedisCacheService : ICacheService
    {
        private readonly IConnectionMultiplexer _redis;

        public RedisCacheService(IConnectionMultiplexer redis) => _redis = redis;

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            var db = _redis.GetDatabase();

            var json = JsonSerializer.Serialize(value);

            if (expiry.HasValue)
                await db.StringSetAsync(key, json, expiry.Value);

            else
                await db.StringSetAsync(key, json);
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            var db = _redis.GetDatabase();

            var value = await db.StringGetAsync(key);

            return value.HasValue ? JsonSerializer.Deserialize<T>(value) : default;
        }

        public async Task RemoveAsync(string key)
        {
            var db = _redis.GetDatabase();

            await db.KeyDeleteAsync(key);
        }
    }
}
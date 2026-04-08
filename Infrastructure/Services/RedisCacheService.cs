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

        public async Task<bool> ExistsAsync(string key)
        {
            var db = _redis.GetDatabase();

            return await db.KeyExistsAsync(key);
        }

        // --- Role Versioning ---
        public async Task<long> IncrementRoleVersionAsync(string roleId)
        {
            var db = _redis.GetDatabase();

            return await db.StringIncrementAsync($"Role:{roleId}:version");
        }

        public async Task<long> GetRoleVersionAsync(string roleId)
        {
            var db = _redis.GetDatabase();

            var value = await db.StringGetAsync($"Role:{roleId}:version");

            return value.HasValue ? (long)value : 1; // default version 1
        }

        // --- Build dynamic user permissions key ---
        public async Task<string> BuildUserPermissionsKeyAsync(string userId, IEnumerable<string> roleIds)
        {
            var db = _redis.GetDatabase();

            // 1️⃣ ترتيب ثابت
            var orderedRoleIds = roleIds.OrderBy(r => r).ToList();

            // 2️⃣ بناء keys مرة وحدة
            var keys = orderedRoleIds
                .Select(r => (RedisKey)$"Role:{r}:version")
                .ToArray();

            // 3️⃣ Multi-get 🚀
            var values = await db.StringGetAsync(keys);

            // 4️⃣ بناء النسخ
            var versions = values
                .Select(v => v.HasValue ? v.ToString() : "1")
                .ToList();

            var versionPart = string.Join("_", versions);

            return $"UserPermissions:{userId}:v{versionPart}";
        }
    }
}
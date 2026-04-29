using StackExchange.Redis;
using Application.Common.Interfaces;

namespace Infrastructure.Services
{
    public class SlidingRateLimitService : ISlidingRateLimitService
    {
        private readonly IDatabase _db;

        public SlidingRateLimitService(IConnectionMultiplexer redis)
        {
            _db = redis.GetDatabase();
        }

        public async Task<bool> IsAllowedAsync(string key, int limit, TimeSpan window)
        {
            var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var windowMs = window.TotalMilliseconds;

            await _db.SortedSetRemoveRangeByScoreAsync(key, 0, now - windowMs);

            var count = await _db.SortedSetLengthAsync(key);

            if (count >= limit)
                return false;

            await _db.SortedSetAddAsync(key, now.ToString(), now);

            await _db.KeyExpireAsync(key, window.Add(TimeSpan.FromMinutes(1)));

            return true;
        }
    }
}
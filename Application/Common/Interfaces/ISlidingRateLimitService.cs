namespace Application.Common.Interfaces
{
    public interface ISlidingRateLimitService
    {
        Task<bool> IsAllowedAsync(string key, int limit, TimeSpan window);
    }
}
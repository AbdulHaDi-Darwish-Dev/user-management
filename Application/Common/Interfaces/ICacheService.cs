namespace Application.Common.Interfaces
{
    public interface ICacheService
    {
        Task SetAsync<T>(string key, T value, TimeSpan? expiry = null);
        Task<T?> GetAsync<T>(string key);
        Task RemoveAsync(string key);
        Task<bool> ExistsAsync(string key);

        // Versioning
        Task<long> IncrementRoleVersionAsync(string roleId);
        Task<long> GetRoleVersionAsync(string roleId);
        Task<string> BuildUserPermissionsKeyAsync(string userId, IEnumerable<string> roleIds);
    }
}
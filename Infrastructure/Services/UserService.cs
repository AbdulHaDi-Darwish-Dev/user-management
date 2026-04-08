using Domain.ValueObjects;
using Application.Services;
using Application.Repositories;
using Application.Common.Interfaces;

namespace Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly ICacheService _cache;
        private readonly IUnitOfWork _unitOfWork;

        public UserService(ICacheService cache, IUnitOfWork unitOfWork)
        {
            _cache = cache;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<string>> GetUserRoleIdsAsync(string userId)
        {
            var cacheKey = $"UserRoles:{userId}";

            var cachedRoleIds = await _cache.GetAsync<List<string>>(cacheKey);
            if (cachedRoleIds != null && cachedRoleIds.Count > 0)
                return cachedRoleIds;

            var userIdObj = ID.From(userId);

            var roleIdsResult = await _unitOfWork.Users.GetUserRoleIdsAsync(userIdObj);

            if (!roleIdsResult.Success || roleIdsResult.Result.Count == 0)
                return new List<string>();

            var roleIds = roleIdsResult.Result.Select(id => id.ToString()).ToList();

            await _cache.SetAsync(cacheKey, roleIds, TimeSpan.FromMinutes(10));

            return roleIds;
        }
    }
}
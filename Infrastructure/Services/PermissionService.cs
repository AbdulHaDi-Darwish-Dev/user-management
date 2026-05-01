using BuildingBlocks.Shared.Core;
using Application.DTOs;
using Domain.ValueObjects;
using Application.Services;
using Application.Repositories;
using Application.Common.Interfaces;

namespace Infrastructure.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly ICacheService _cache;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userService;

        public PermissionService(ICacheService cache, IUnitOfWork unitOfWork, IUserService userService)
        {
            _cache = cache;
            _unitOfWork = unitOfWork;
            _userService = userService;
        }

        public async Task<IReadOnlyCollection<string>> GetPermissionsAsync(string userId)
        {
            var userIdObj = ID.From(userId);

            var roleIds = await _userService.GetUserRoleIdsAsync(userId);

            var cacheKey = await _cache.BuildUserPermissionsKeyAsync(userId, roleIds);

            // 3️⃣ محاولة جلب الكاش
            var cached = await _cache.GetAsync<PermissionsCacheDto>(cacheKey);

            if (cached != null)
                return cached.Permissions;

            // 4️⃣ fallback للـ DB
            var permissionsResult = await _unitOfWork.Users.GetUserPermissionsAsync(userIdObj);

            if (!permissionsResult.Success)
                throw new InfrastructureException("Error fetching permissions", ErrorCodes.PermissionNotFound);

            var permissions = permissionsResult.Result.ToList();

            // 5️⃣ تخزين في الكاش
            await _cache.SetAsync(cacheKey, new
            {
                Permissions = permissions
            }, TimeSpan.FromHours(1));

            return permissions;
        }
    }
}
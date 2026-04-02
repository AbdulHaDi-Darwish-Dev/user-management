using System.Text.Json;
using Domain.ValueObjects;
using Application.Repositories;
using Application.Common.Interfaces;

namespace Infrastructure.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly ICacheService _cache;
        private readonly IUnitOfWork _unitOfWork;

        public PermissionService(ICacheService cache, IUnitOfWork unitOfWork)
        {
            _cache = cache;
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyCollection<string>> GetPermissionsAsync(string userId)
        {
            var cacheKey = $"UserPermissions:{userId}";

            // جلب البيانات من Cache
            var cached = await _cache.GetAsync<JsonElement?>(cacheKey);

            if (cached.HasValue && cached.Value.ValueKind != JsonValueKind.Null && cached.Value.TryGetProperty("Permissions", out var permsElement))
            {
                // تحويل JsonElement إلى List<string>
                var cachedPermissions = permsElement
                    .EnumerateArray()
                    .Select(x => x.GetString()!)
                    .ToList();

                if (cachedPermissions.Count > 0)
                    return cachedPermissions;
            }

            // 🔥 fallback للـ DB
            var userIdObj = ID.From(userId);
            var userResult = await _unitOfWork.Users.GetAsync(u => u.Id == userIdObj);

            if (userResult.Result == null)
                return new List<string>(); // المستخدم غير موجود → رجع قائمة فارغة

            var permissions = userResult.Result.UserRoles
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission.PermissionName.Value)
                .Distinct()
                .ToList();

            var roleLevel = userResult.Result.UserRoles
                .Select(ur => ur.Role.RoleLevel.Value)
                .DefaultIfEmpty(0)
                .Max();

            // حفظ البيانات في Cache لمدة ساعة
            await _cache.SetAsync(cacheKey, new
            {
                Permissions = permissions,
                RoleLevel = roleLevel
            }, TimeSpan.FromHours(1));

            return permissions;
        }
    }
}
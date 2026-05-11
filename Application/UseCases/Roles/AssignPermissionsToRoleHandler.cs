using MediatR;
using Domain.ValueObjects;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Roles
{
    public sealed class AssignPermissionsToRoleHandler
       : BaseHandler<AssignPermissionsToRoleCommand, bool>,
         IRequestHandler<AssignPermissionsToRoleCommand, OutputResult<bool>>
    {
        private readonly ICacheService _cache;

        private readonly IUnitOfWork _unitOfWork;

        private readonly ICurrentUser _currentUser;

        private readonly IPermissionService _permissionService;

        private readonly ILogger<AssignPermissionsToRoleHandler> _logger;

        public AssignPermissionsToRoleHandler(
            ICacheService cache,
            IUnitOfWork unitOfWork,
            ICurrentUser currentUser,
            IPermissionService permissionService,
            ILogger<AssignPermissionsToRoleHandler> logger) : base(logger)
        {
            _cache = cache;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _permissionService = permissionService;
        }

        public async Task<OutputResult<bool>> Handle(AssignPermissionsToRoleCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(AssignPermissionsToRoleHandler), async c =>
            {
                var roleId = ID.From(c.RoleId);
                var currentUserRoleLevel = new RoleLevel(_currentUser.RoleLevel);

                // 1️⃣ Role
                var roleResult = await _unitOfWork.Roles.GetForUpdateAsync(r => r.Id == roleId);
                if (!roleResult.Success)
                {
                    _logger.LogWarning("Role not found for permission assignment: {RoleId}", c.RoleId);
                    return OutputResult<bool>.Fail("Role not found", ErrorCodes.NotFound);
                }

                var role = roleResult.Result;

                // 2️⃣ Authorization
                if (currentUserRoleLevel < role.RoleLevel)
                {
                    _logger.LogWarning("Insufficient role level to assign permissions: RoleId={RoleId}, TargetLevel={TargetLevel}", 
                        c.RoleId, role.RoleLevel.Value);
                    return OutputResult<bool>.Fail(
                        "You cannot assign permission to role with equal or higher your level",
                        ErrorCodes.Forbidden);
                }

                // 3️⃣ صلاحيات المستخدم الحالية (Names)
                var currentUserPermissions = await _permissionService.GetPermissionsAsync(_currentUser.UserId);
                var currentUserPermissionsSet = currentUserPermissions.ToHashSet();

                // 4️⃣ تحويل IDs المطلوبة
                var permissionIds = c.PermissionIds.Select(ID.From).ToList();

                // 5️⃣ جلب كل Permissions من DB مرة واحدة
                var permissionsResult = await _unitOfWork.Permissions
                    .GetAllAsync(p => permissionIds.Contains(p.Id));

                var permissionsInDb = permissionsResult.Result;

                // 🔥 Map: ID → Name
                var permissionMap = permissionsInDb
                    .ToDictionary(p => p.Id, p => p.PermissionName.Value);

                // 6️⃣ Validation
                var validPermissions = new List<ID>();

                foreach (var permId in permissionIds)
                {
                    // ❌ غير موجود في DB
                    if (!permissionMap.ContainsKey(permId))
                    {
                        _logger.LogWarning("Permission not found: {PermissionId}", permId.Value);
                        return OutputResult<bool>.Fail(
                            $"Permission {permId.Value} not found",
                            ErrorCodes.PermissionNotFound);
                    }

                    var permissionName = permissionMap[permId];

                    //// ❌ المستخدم لا يمتلكها
                    //if (!currentUserPermissionsSet.Contains(permissionName))
                    //{
                    //    _logger.LogWarning("User does not own permission to assign: {PermissionName}, UserId={UserId}", 
                    //        permissionName, _currentUser.UserId);
                    //    return OutputResult<bool>.Fail(
                    //        $"You cannot assign permission {permissionName} that you don't own",
                    //        ErrorCodes.Forbidden);
                    //}

                    validPermissions.Add(permId);
                }

                // 7️⃣ منع duplicates بسرعة
                var rolePermSet = role.RolePermissions
                    .Select(rp => rp.PermissionId)
                    .ToHashSet();

                var anyAdded = false;

                foreach (var pid in validPermissions)
                {
                    if (!rolePermSet.Contains(pid))
                    {
                        role.AddPermission(pid);
                        anyAdded = true;
                    }
                }

                if (!anyAdded)
                {
                    _logger.LogDebug("No new permissions to assign to role: {RoleId}", c.RoleId);
                    return OutputResult<bool>.Ok(true);
                }

                // 8️⃣ Save
                await _unitOfWork.CommitAsync();
                _logger.LogDebug("Permissions assigned to role: {RoleId}, PermissionCount={Count}", c.RoleId, validPermissions.Count);

                // 9️⃣ Cache Version
                await _cache.IncrementRoleVersionAsync(roleId.Value);

                _logger.LogInformation("Permissions successfully assigned to role: {RoleId}", c.RoleId);
                return OutputResult<bool>.Ok(true);
            });
        }
    }
}
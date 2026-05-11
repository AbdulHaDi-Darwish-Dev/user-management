using MediatR;
using Domain.ValueObjects;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using Application.Common.Interfaces;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Roles
{
    public sealed class RemovePermissionsFromRoleHandler
        : BaseHandler<RemovePermissionsFromRoleCommand, bool>,
          IRequestHandler<RemovePermissionsFromRoleCommand, OutputResult<bool>>
    {
        private readonly ICacheService _cache;

        private readonly IUnitOfWork _unitOfWork;

        private readonly ICurrentUser _currentUser;

        private readonly ILogger<RemovePermissionsFromRoleHandler> _logger;

        public RemovePermissionsFromRoleHandler(
            ICacheService cache,
            IUnitOfWork unitOfWork,
            ICurrentUser currentUser,
            ILogger<RemovePermissionsFromRoleHandler> logger) : base(logger)
        {
            _cache = cache;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<OutputResult<bool>> Handle(RemovePermissionsFromRoleCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(RemovePermissionsFromRoleHandler), async _ =>
            {
                var roleId = ID.From(request.RoleId);
                var currentUserRoleLevel = new RoleLevel(_currentUser.RoleLevel);

                // 1️⃣ جلب الـ Role مع RolePermissions
                var roleResult = await _unitOfWork.Roles.GetForRemovePermissionAsync(r => r.Id == roleId);
                if (!roleResult.Success)
                {
                    _logger.LogWarning("Role not found for permission removal: {RoleId}", request.RoleId);
                    return OutputResult<bool>.Fail(
                        "Role not found",
                        ErrorCodes.NotFound);
                }

                var role = roleResult.Result;

                // 2️⃣ Authorization
                if (currentUserRoleLevel <= role.RoleLevel)
                {
                    _logger.LogWarning("Insufficient role level to remove permissions: RoleId={RoleId}, TargetLevel={TargetLevel}", 
                        request.RoleId, role.RoleLevel.Value);
                    return OutputResult<bool>.Fail(
                        "You cannot remove permission from role with equal or higher your level",
                        ErrorCodes.Forbidden);
                }

                // 3️⃣ حذف الـ permissions من الـ Role
                var anyRemoved = false;
                foreach (var pid in request.PermissionIds)
                {
                    var permId = ID.From(pid);

                    var rolePermission = role.RolePermissions.FirstOrDefault(rp => rp.PermissionId == permId);
                    if (rolePermission == null)
                    {
                        _logger.LogWarning("Permission not assigned to role: PermissionId={PermissionId}, RoleId={RoleId}", 
                            pid, request.RoleId);
                        return OutputResult<bool>.Fail(
                            $"Permission {pid} not assigned to role",
                            ErrorCodes.NotFound);
                    }

                    role.RemovePermission(permId);
                    anyRemoved = true;
                }

                if (!anyRemoved)
                {
                    _logger.LogDebug("No permissions were removed from role: {RoleId}", request.RoleId);
                    return OutputResult<bool>.Ok(true);
                }

                // 4️⃣ Commit مرة واحدة
                await _unitOfWork.CommitAsync();
                _logger.LogDebug("Permissions removed from role: {RoleId}, RemovedCount={Count}", 
                    request.RoleId, request.PermissionIds.Count);

                // 5️⃣ تحديث الـ Role version في الكاش
                await _cache.IncrementRoleVersionAsync(roleId.Value);

                _logger.LogInformation("Permissions successfully removed from role: {RoleId}", request.RoleId);
                return OutputResult<bool>.Ok(true);
            });
        }
    }
}
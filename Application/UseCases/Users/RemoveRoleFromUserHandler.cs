using MediatR;
using System.Data;
using Domain.ValueObjects;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Users
{
    public sealed class RemoveRoleFromUserHandler
        : BaseHandler<RemoveRoleFromUserCommand, bool>,
          IRequestHandler<RemoveRoleFromUserCommand, OutputResult<bool>>
    {
        private readonly ICacheService _cache;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;

        private readonly ILogger<RemoveRoleFromUserHandler> _logger;

        public RemoveRoleFromUserHandler(
            ICacheService cache,
            IUnitOfWork unitOfWork,
            ICurrentUser currentUser,
            ILogger<RemoveRoleFromUserHandler> logger) : base(logger)
        {
            _cache = cache;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<OutputResult<bool>> Handle(RemoveRoleFromUserCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(RemoveRoleFromUserHandler), async _ =>
            {
                var userId = ID.From(request.UserId);
                var roleIds = request.RoleIds.Select(ID.From).ToHashSet();
                var currentUserRoleLevel = new RoleLevel(_currentUser.RoleLevel);

                // 1️⃣ Get user with roles
                var userResult = await _unitOfWork.Users
                    .GetUserWithRolesForRemoveAsync(userId);

                if (!userResult.Success || userResult.Result == null)
                {
                    _logger.LogWarning("User not found for role removal: {UserId}", request.UserId);
                    return OutputResult<bool>.Fail("User not found", ErrorCodes.NotFound);
                }

                var user = userResult.Result;

                // 2️⃣ roles المطلوب حذفها
                var rolesToRemove = user.UserRoles
                    .Where(ur => roleIds.Contains(ur.Role.Id))
                    .ToList();

                if (rolesToRemove.Count != roleIds.Count)
                {
                    _logger.LogWarning("User does not have all specified roles for removal: {UserId}", request.UserId);
                    return OutputResult<bool>.Fail(
                        "User does not have one of the roles",
                        ErrorCodes.NotFound);
                }

                // 3️⃣ check level (🔥 FIX)
                var maxTargetLevel = rolesToRemove
                    .Select(r => r.Role.RoleLevel)
                    .Max();

                if (currentUserRoleLevel <= maxTargetLevel)
                {
                    _logger.LogWarning("Insufficient role level to remove roles: AdminLevel={AdminLevel}, TargetLevel={TargetLevel}",
                        currentUserRoleLevel.Value, maxTargetLevel.Value);
                    return OutputResult<bool>.Fail(
                        "You cannot remove role with equal or higher level",
                        ErrorCodes.Forbidden);
                }

                // 4️⃣ remove
                foreach (var role in rolesToRemove)
                {
                    user.RemoveRole(role.Role.Id);
                }

                // 5️⃣ save
                await _unitOfWork.CommitAsync();

                // 4️⃣ تنظيف الكاش (🔥 مهم)
                await _cache.RemoveAsync($"UserRoles:{request.UserId}");

                _logger.LogInformation("Roles successfully removed from user: {UserId}, RolesRemoved={RoleCount}",
                    request.UserId, roleIds.Count);

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}
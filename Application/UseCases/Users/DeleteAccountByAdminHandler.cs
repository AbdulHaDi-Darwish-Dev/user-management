using MediatR;
using Domain.ValueObjects;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Users
{
    public sealed class DeleteAccountByAdminHandler
        : BaseHandler<DeleteAccountByAdminCommand, bool>,
          IRequestHandler<DeleteAccountByAdminCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly ICurrentUser _currentUser;

        private readonly ILogger<DeleteAccountByAdminHandler> _logger;

        public DeleteAccountByAdminHandler(
            IUnitOfWork unitOfWork,
            ICurrentUser currentUser,
            ILogger<DeleteAccountByAdminHandler> logger) : base(logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<OutputResult<bool>> Handle(DeleteAccountByAdminCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(DeleteAccountByAdminHandler), async _ =>
            {
                var currentUserId = ID.From(_currentUser.UserId);
                var targetUserId = ID.From(request.UserId);

                _logger.LogInformation("Admin account deletion initiated by {AdminUserId} for target user {TargetUserId}", 
                    currentUserId.Value, targetUserId.Value);

                var targetUserResult = await _unitOfWork.Users.GetUserWithRolesForRemoveAsync(targetUserId);

                if (!targetUserResult.Success || targetUserResult.Result is null)
                {
                    _logger.LogWarning("Target user not found for deletion: {TargetUserId}", targetUserId.Value);
                    return OutputResult<bool>.Fail("User not found", ErrorCodes.NotFound);
                }

                var targetUser = targetUserResult.Result;

                if (targetUser.IsDeleted)
                {
                    _logger.LogInformation("Target user already deleted: {TargetUserId}", targetUserId.Value);
                    return OutputResult<bool>.Ok(true);
                }

                var targetUserRoleLevelValue = targetUser.UserRoles
                    .Select(ur => ur.Role.RoleLevel.Value)
                    .DefaultIfEmpty(0)
                    .Max();

                if (targetUserId == currentUserId)
                {
                    _logger.LogWarning("Admin {AdminUserId} attempted to delete their own account", currentUserId.Value);
                    return OutputResult<bool>.Fail(
                        "Cannot delete yourself",
                        ErrorCodes.Forbidden);
                }

                if (_currentUser.RoleLevel <= targetUserRoleLevelValue)
                {
                    _logger.LogWarning("Insufficient permissions: Admin {AdminUserId} (RoleLevel: {AdminRoleLevel}) tried to delete user {TargetUserId} (RoleLevel: {TargetRoleLevel})",
                        currentUserId.Value, _currentUser.RoleLevel, targetUserId.Value, targetUserRoleLevelValue);
                    return OutputResult<bool>.Fail(
                        "You do not have permission to delete this user",
                        ErrorCodes.Forbidden);
                }

                targetUser.Delete();
                _logger.LogDebug("User marked as deleted: {TargetUserId}", targetUserId.Value);

                await _unitOfWork.CommitAsync();

                _logger.LogInformation("User account successfully deleted by admin: TargetUserId={TargetUserId}, AdminUserId={AdminUserId}", 
                    targetUserId.Value, currentUserId.Value);
                return OutputResult<bool>.Ok(true);
            });
        }
    }
}
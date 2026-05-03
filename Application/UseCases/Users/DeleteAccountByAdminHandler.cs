using MediatR;
using Domain.ValueObjects;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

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


                var targetUserResult = await _unitOfWork.Users.GetUserWithRolesForRemoveAsync(targetUserId);

                if (!targetUserResult.Success || targetUserResult.Result is null)
                    return OutputResult<bool>.Fail("User not found", ErrorCodes.NotFound);

                var targetUser = targetUserResult.Result;

                if (targetUser.IsDeleted)
                    return OutputResult<bool>.Ok(true); // Account already deleted, consider it a success

                var targetUserRoleLevelValue = targetUser.UserRoles
                .Select(ur => ur.Role.RoleLevel.Value)
                .DefaultIfEmpty(0)
                .Max();

                if (targetUserId == currentUserId)
                    return OutputResult<bool>.Fail(
                        "Cannot delete yourself",
                        ErrorCodes.Forbidden);


                if (_currentUser.RoleLevel <= targetUserRoleLevelValue)
                    return OutputResult<bool>.Fail(
                        "You do not have permission to delete this user",
                        ErrorCodes.Forbidden);


                targetUser.Delete();

                await _unitOfWork.CommitAsync();

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}
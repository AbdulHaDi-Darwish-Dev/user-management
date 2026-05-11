using MediatR;
using Domain.ValueObjects;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using Application.Common.Interfaces;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Users
{
    public sealed class AssignRoleToUserHandler
        : BaseHandler<AssignRoleToUserCommand, bool>,
          IRequestHandler<AssignRoleToUserCommand, OutputResult<bool>>
    {
        private readonly ICacheService _cache;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;

        private readonly ILogger<AssignRoleToUserHandler> _logger;

        public AssignRoleToUserHandler(
            ICacheService cache,
            IUnitOfWork unitOfWork,
            ICurrentUser currentUser,
            ILogger<AssignRoleToUserHandler> logger) : base(logger)
        {
            _cache = cache;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<OutputResult<bool>> Handle(AssignRoleToUserCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(AssignRoleToUserHandler), async c =>
            {
                var userId = ID.From(request.UserId);
                var roleIds = request.RoleIds.Select(ID.From).ToHashSet();

                var currentUserRoleLevel = _currentUser.RoleLevel;

                // 1. Get User with Roles
                var userResult = await _unitOfWork.Users.GetTrackingUserWithUserRolesAsync(userId);
                if (!userResult.Success)
                {
                    _logger.LogWarning(
                        "AssignRoleToUser failed - User not found | UserId: {UserId}",
                        request.UserId);

                    return OutputResult<bool>.Fail("User not found", ErrorCodes.NotFound);
                }

                var user = userResult.Result;

                // 2. Get Roles
                var roleResult = await _unitOfWork.Roles.GetAllAsync(r => roleIds.Contains(r.Id));
                if (!roleResult.Success)
                {
                    _logger.LogWarning(
                        "AssignRoleToUser failed - Roles not found | RoleIds: {@RoleIds}",
                        request.RoleIds);

                    return OutputResult<bool>.Fail("Roles not found", ErrorCodes.NotFound);
                }

                var roles = roleResult.Result;

                // 🚨 Missing roles check
                if (roles.Count != roleIds.Count)
                {
                    _logger.LogWarning(
                        "AssignRoleToUser failed - Some roles missing | Requested: {Requested} | Found: {Found}",
                        roleIds.Count,
                        roles.Count);

                    return OutputResult<bool>.Fail("Some roles not found", ErrorCodes.NotFound);
                }

                // 🚨 Duplicate check
                var existingRoleIds = user.UserRoles.Select(x => x.RoleId).ToHashSet();

                if (roleIds.Any(id => existingRoleIds.Contains(id)))
                {
                    _logger.LogWarning(
                        "AssignRoleToUser failed - Duplicate roles | UserId: {UserId}",
                        request.UserId);

                    return OutputResult<bool>.Fail(
                        "User already has one of these roles",
                        ErrorCodes.Conflict);
                }

                // 3. Assign
                foreach (var role in roles)
                {
                    if (currentUserRoleLevel <= role.RoleLevel.Value)
                    {
                        _logger.LogWarning(
                            "AssignRoleToUser blocked - insufficient role level | UserId: {UserId} | CurrentLevel: {Current} | Required: {Required}",
                            request.UserId,
                            currentUserRoleLevel,
                            role.RoleLevel.Value);

                        return OutputResult<bool>.Fail(
                            "You cannot assign a higher role than yours",
                            ErrorCodes.Forbidden);
                    }

                    user.AddRole(role.Id);
                }

                // 4. Save
                await _unitOfWork.CommitAsync();

                // 5. Remove Cache
                await _cache.RemoveAsync($"UserRoles:{request.UserId}");

                _logger.LogInformation(
                    "AssignRoleToUser succeeded | UserId: {UserId} | RolesAssigned: {Count}",
                    request.UserId,
                    roleIds.Count);

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}
using MediatR;
using Application.DTOs;
using Domain.ValueObjects;
using Application.Repositories;
using Application.Authorization;
using BuildingBlocks.Shared.Core;
using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Users
{
    public sealed class GetUserHandler
        : BaseHandler<GetUserQuery, UserDto>,
          IRequestHandler<GetUserQuery, OutputResult<UserDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly IPermissionService _permissionService;

        private readonly ILogger<GetUserHandler> _logger;

        public GetUserHandler(
            IUnitOfWork unitOfWork,
            ICurrentUser currentUser,
            IPermissionService permissionService,
            ILogger<GetUserHandler> logger) : base(logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _permissionService = permissionService;
        }

        public async Task<OutputResult<UserDto>> Handle(
            GetUserQuery request,
            CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(GetUserHandler), async q =>
            {
                var targetUserId = ID.From(q.Id);
                var currentUserId = ID.From(_currentUser.UserId);

                var permissions = await _permissionService.GetPermissionsAsync(_currentUser.UserId);


                var canReadAll = permissions.Contains(Permissions.Users_Read_All);
                var canReadOwn = permissions.Contains(Permissions.Users_Read_Own);

                // ليس عنده أي صلاحية قراءة
                if (!canReadAll && !canReadOwn)
                {
                    _logger.LogWarning("Access denied to read user data for user: {UserId}", currentUserId.Value);
                    return OutputResult<UserDto>.Fail("Forbidden", ErrorCodes.Forbidden);
                }

                // عنده read.own فقط، ويحاول يقرأ شخص آخر
                if (!canReadAll && canReadOwn && targetUserId != currentUserId)
                {
                    _logger.LogWarning("User {UserId} attempted to read other user data: {TargetUserId}", currentUserId.Value, targetUserId.Value);
                    return OutputResult<UserDto>.Fail("Forbidden", ErrorCodes.Forbidden);
                }


                var usersResult = await _unitOfWork.Users.GetAsync(u => u.Id == targetUserId);
                if (!usersResult.Success)
                {
                    _logger.LogWarning("User not found: {TargetUserId}", targetUserId.Value);
                    return OutputResult<UserDto>.Fail("User not found", ErrorCodes.NotFound);
                }

                var user = usersResult.Result;

                var userDto = new UserDto
                {
                    Id = user.Id.Value,

                    Username = user.Username.Value,

                    RoleName = user.UserRoles
                        .Select(ur => ur.Role.RoleName.Value)
                        .ToArray(),

                    Permissions = user.UserRoles
                        .SelectMany(ur => ur.Role.RolePermissions)
                        .Select(rp => rp.Permission.PermissionName.Value)
                        .Distinct()
                        .ToArray(),

                    CreatedAt = user.CreatedAt
                };

                return OutputResult<UserDto>.Ok(userDto);
            });
        }
    }
}
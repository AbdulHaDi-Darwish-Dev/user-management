using MediatR;
using Domain.Entities;
using Domain.ValueObjects;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using Application.Common.Interfaces;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Roles
{
    public sealed class CreateRoleHandler
        : BaseHandler<CreateRoleCommand, bool>,
          IRequestHandler<CreateRoleCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;

        private readonly ILogger<CreateRoleHandler> _logger;

        public CreateRoleHandler(
            IUnitOfWork unitOfWork,
            ICurrentUser currentUser,
            ILogger<CreateRoleHandler> logger) : base(logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }


        public async Task<OutputResult<bool>> Handle(CreateRoleCommand request, CancellationToken ct)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(CreateRoleHandler), async c =>
            {
                var roleName = new RoleName(c.Name);
                var roleLevel = new RoleLevel(c.Level);
                var currentUserRoleLevel = new RoleLevel(_currentUser.RoleLevel);

                // 1️⃣ Check duplicate name
                var exists = await _unitOfWork.Roles.ExistsAsync(r => r.RoleName == roleName);
                if (exists.Success && exists.Result)
                {
                    _logger.LogWarning("Role creation failed - role name already exists: {RoleName}", c.Name);
                    return OutputResult<bool>.Fail("Role name already exists", ErrorCodes.Conflict);
                }

                // 2️⃣ Check level
                if (currentUserRoleLevel <= roleLevel)
                {
                    _logger.LogWarning("Role creation blocked - insufficient role level: Current={CurrentLevel}, Requested={RequestedLevel}",
                        currentUserRoleLevel.Value, roleLevel.Value);
                    return OutputResult<bool>.Fail("You cannot create role with equal or higher level", ErrorCodes.Forbidden);
                }

                // 3️⃣ Create role
                var role = new Role(ID.New(), roleName, roleLevel);
                _logger.LogDebug("New role entity created: {RoleName} (Level: {Level})", c.Name, c.Level);

                // 4️⃣ Save
                await _unitOfWork.Roles.AddAsync(role);
                await _unitOfWork.CommitAsync();

                _logger.LogInformation("Role successfully created: {RoleName} (RoleId: {RoleId})", c.Name, role.Id.Value);

                // 5️⃣ Return
                return OutputResult<bool>.Ok(true, StatusCode.Created);
            });
        }
    }
}
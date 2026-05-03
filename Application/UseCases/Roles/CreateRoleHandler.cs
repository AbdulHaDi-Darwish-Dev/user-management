using Application.Common.Interfaces;
using Application.Repositories;
using Application.UseCases.Users;
using BuildingBlocks.Shared.Core;
using Domain.Entities;
using Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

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
                    return OutputResult<bool>.Fail("Role name already exists", ErrorCodes.Conflict);

                // 2️⃣ Check level
                if (currentUserRoleLevel <= roleLevel)
                    return OutputResult<bool>.Fail("You cannot create role with equal or higher level", ErrorCodes.Forbidden);

                // 3️⃣ Create role
                var role = new Role(ID.New(), roleName, roleLevel);

                // 4️⃣ Save
                await _unitOfWork.Roles.AddAsync(role);
                await _unitOfWork.CommitAsync();

                // 5️⃣ Return
                return OutputResult<bool>.Ok(true, StatusCode.Created);
            });
        }
    }
}
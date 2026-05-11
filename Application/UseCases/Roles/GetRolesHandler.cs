using MediatR;
using Application.DTOs;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Roles
{
    public sealed class GetRolesHandler
        : BaseHandler<GetPermissionsQuery, ICollection<RoleDto>>,
          IRequestHandler<GetPermissionsQuery, OutputResult<ICollection<RoleDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly ILogger<GetRolesHandler> _logger;

        public GetRolesHandler(
            IUnitOfWork unitOfWork,
            ILogger<GetRolesHandler> logger) : base(logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<OutputResult<ICollection<RoleDto>>> Handle(GetPermissionsQuery request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(GetRolesHandler), async q =>
            {
                var rolesResult = await _unitOfWork.Roles.GetAllAsync();

                if (!rolesResult.Success)
                {
                    _logger.LogWarning("Failed to fetch all roles");
                    return OutputResult<ICollection<RoleDto>>.Fail("Could not fetch roles");
                }

                var rolesDto = rolesResult.Result
                    .Select(r =>
                        new RoleDto
                        {
                            Id = r.Id.Value,
                            RoleName = r.RoleName.Value,
                            Permissions = r.RolePermissions.Select(rp => rp.Permission.PermissionName.Value).ToArray(),
                        })
                    .ToList();

                _logger.LogDebug("Retrieved {RoleCount} roles", rolesDto.Count);
                return OutputResult<ICollection<RoleDto>>.Ok(rolesDto);
            });
        }
    }
}
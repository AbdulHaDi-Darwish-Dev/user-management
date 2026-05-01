using BuildingBlocks.Shared.Core;
using MediatR;
using Application.DTOs;
using Application.Repositories;

namespace Application.UseCases.Roles
{
    public sealed class GetRolesHandler
        : BaseHandler<GetPermissionsQuery, ICollection<RoleDto>>,
          IRequestHandler<GetPermissionsQuery, OutputResult<ICollection<RoleDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetRolesHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OutputResult<ICollection<RoleDto>>> Handle(GetPermissionsQuery request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, async q =>
            {
                var rolesResult = await _unitOfWork.Roles.GetAllAsync();

                if (!rolesResult.Success)
                    return OutputResult<ICollection<RoleDto>>.Fail("Could not fetch roles");

                var rolesDto = rolesResult.Result
                    .Select(r =>
                        new RoleDto
                        {
                            Id = r.Id.Value,
                            RoleName = r.RoleName.Value,
                            Permissions = r.RolePermissions.Select(rp => rp.Permission.PermissionName.Value).ToArray(),
                        })
                    .ToList();

                return OutputResult<ICollection<RoleDto>>.Ok(rolesDto);
            });
        }
    }
}
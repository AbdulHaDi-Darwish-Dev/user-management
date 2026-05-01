using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Roles
{
    public sealed class AssignPermissionsToRoleCommand : IRequest<OutputResult<bool>>
    {
        public string RoleId { get; set; }
        public List<string> PermissionIds { get; set; } = new();

        // Constructor لدعم إضافة واحدة أو أكثر

        public AssignPermissionsToRoleCommand(string roleId, string permissionId)
        {
            RoleId = roleId;
            PermissionIds.Add(permissionId);
        }

        public AssignPermissionsToRoleCommand(string roleId, List<string> permissionIds)
        {
            RoleId = roleId;
            PermissionIds = permissionIds ?? new List<string>();
        }
    }
}
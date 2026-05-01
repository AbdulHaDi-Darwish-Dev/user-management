using BuildingBlocks.Shared.Core;
using MediatR;

namespace Application.UseCases.Roles
{
    public sealed class RemovePermissionsFromRoleCommand : IRequest<OutputResult<bool>>
    {
        public string RoleId { get; set; }
        public List<string> PermissionIds { get; set; } = new();

        // Constructor لدعم حذف واحدة أو أكثر

        public RemovePermissionsFromRoleCommand(string roleId, string permissionId)
        {
            RoleId = roleId;
            PermissionIds.Add(permissionId);
        }

        public RemovePermissionsFromRoleCommand(string roleId, List<string> permissionIds)
        {
            RoleId = roleId;
            PermissionIds = permissionIds ?? new List<string>();
        }
    }
}
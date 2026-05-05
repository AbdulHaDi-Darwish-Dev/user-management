using Domain.ValueObjects;
using BuildingBlocks.Auditing.Abstractions;

namespace Domain.Entities
{
    public sealed class Permission : IAuditableEntity
    {
        public ID Id { get; private set; }
        public PermissionName PermissionName { get; private set; }

        public ICollection<RolePermission> RolePermissions { get; private set; }

        private Permission(ID id, PermissionName permissionName)
        {
            Id = id;
            PermissionName = permissionName;
        }

        public static Permission Create(ID id, PermissionName permissionName)
        {
            return new Permission(id, permissionName);
        }
    }
}
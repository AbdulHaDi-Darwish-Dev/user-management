using Domain.ValueObjects;

namespace Domain.Entities
{
    public sealed class Permission
    {
        public ID Id { get; private set; }
        public PermissionName PermissionName { get; private set; }

        public ICollection<RolePermission> RolePermissions { get; private set; }

        public Permission(ID id, PermissionName permissionName)
        {
            Id = id;
            PermissionName = permissionName;
        }
    }
}
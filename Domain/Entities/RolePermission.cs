using Domain.ValueObjects;

namespace Domain.Entities
{
    public sealed class RolePermission
    {
        public ID Id { get; private set; }

        public ID RoleId { get; private set; }
        public Role Role { get; private set; }

        public ID PermissionId { get; private set; }
        public Permission Permission { get; private set; }

        public RolePermission(ID id, ID roleId, ID permissionId)
        {
            Id = id;
            RoleId = roleId;
            PermissionId = permissionId;
        }
    }
}
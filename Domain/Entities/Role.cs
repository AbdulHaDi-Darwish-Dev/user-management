using Domain.ValueObjects;

namespace Domain.Entities
{
    public sealed class Role
    {
        public ID Id { get; private set; }
        public RoleName RoleName { get; private set; }
        public RoleLevel RoleLevel { get; private set; }

        public ICollection<UserRole> UserRoles { get; private set; }
        public ICollection<RolePermission> RolePermissions { get; private set; } = new List<RolePermission>();

        public Role(ID id, RoleName roleName, RoleLevel roleLevel)
        {
            Id = id;
            RoleName = roleName;
            RoleLevel = roleLevel;
        }

        public void AddPermission(ID permissionId)
        {
            if (RolePermissions.Any(p => p.PermissionId == permissionId))
                return;

            var rp = new RolePermission(ID.New(), this.Id, permissionId);

            rp.SetRole(this);

            RolePermissions.Add(rp);
        }

        public void RemovePermission(ID permissionId)
        {
            var rolePermission = RolePermissions
                .FirstOrDefault(p => p.PermissionId == permissionId);

            if (rolePermission != null)
                RolePermissions.Remove(rolePermission);
        }
    }
}
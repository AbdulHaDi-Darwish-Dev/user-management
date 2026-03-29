using Domain.ValueObjects;

namespace Domain.Entities
{
    public sealed class Role
    {
        public ID Id { get; private set; }
        public RoleName RoleName { get; private set; }

        public ICollection<UserRole> UserRoles { get; private set; }
        public ICollection<RolePermission> RolePermissions { get; private set; }

        public Role(ID id, RoleName roleName)
        {
            Id = id;
            RoleName = roleName;
        }
    }
}
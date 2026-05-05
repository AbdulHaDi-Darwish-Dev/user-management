using Domain.ValueObjects;
using BuildingBlocks.Auditing.Abstractions;

namespace Domain.Entities
{
    public sealed class RolePermission : IAuditableEntity
    {
        public ID Id { get; private set; }

        public ID RoleId { get; private set; }
        public Role Role { get; private set; }

        public ID PermissionId { get; private set; }
        public Permission Permission { get; private set; }

        // ✅ constructor لـ EF
        private RolePermission() { }


        // ✅ constructor للدومين
        public RolePermission(ID id, ID roleId, ID permissionId)
        {
            Id = id;
            RoleId = roleId;
            PermissionId = permissionId;
        }

        // ✅ helper لربط navigation
        public void SetRole(Role role)
        {
            Role = role;
            RoleId = role.Id;
        }
    }
}
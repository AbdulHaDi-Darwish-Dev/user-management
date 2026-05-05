using Domain.ValueObjects;
using BuildingBlocks.Auditing.Abstractions;

namespace Domain.Entities
{
    public sealed class UserRole : IAuditableEntity
    {
        public ID Id { get; private set; }

        public ID UserId { get; private set; }
        public User User { get; private set; }

        public ID RoleId { get; private set; }
        public Role Role { get; private set; }

        private UserRole() { } // EF

        public UserRole(ID id, ID userId, ID roleId)
        {
            Id = id;
            UserId = userId;
            RoleId = roleId;
        }
    }
}
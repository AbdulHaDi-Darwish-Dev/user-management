using Domain.ValueObjects;

namespace Domain.Entities
{
    public sealed class UserRole
    {
        public ID Id { get; private set; }

        public ID UserId { get; private set; }
        public User User { get; private set; }

        public ID RoleId { get; private set; }
        public Role Role { get; private set; }

        private UserRole() { } // EF

        public UserRole(ID userId, ID roleId)
        {
            UserId = userId;
            RoleId = roleId;
        }
    }
}
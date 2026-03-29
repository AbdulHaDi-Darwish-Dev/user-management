using Domain.ValueObjects;

namespace Domain.Entities
{
    public sealed class User
    {
        public ID Id { get; private set; }
        public Username Username { get; private set; }
        public PasswordHash PasswordHash { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public UserSecurityProfile SecurityProfile { get; private set; }

        public ICollection<UserRole> UserRoles { get; private set; }
        public ICollection<RefreshToken> RefreshTokens { get; private set; }

        private User(ID id, Username username, PasswordHash passwordHash, DateTime createdAt)
        {
            Id = id;
            Username = username;
            PasswordHash = passwordHash;
            CreatedAt = createdAt;

            SecurityProfile = new UserSecurityProfile(Id);
        }

        public static User Create(ID id, Username username, PasswordHash passwordHash, DateTime createdAt)
            => new User(id, username, passwordHash, createdAt);

        public bool IsOwnedBy(ID userId) => Id == userId;

        // 🔥 Assign Role (Many-to-Many)
        public void AssignRole(Role role)
        {
            if (role is null)
                throw new DomainException("Role cannot be null.");

            if (UserRoles.Any(x => x.RoleId == role.Id))
                return; // already assigned

            UserRoles.Add(new UserRole(Id, role.Id));
        }

        public void RemoveRole(ID roleId)
        {
            var userRole = UserRoles.FirstOrDefault(x => x.RoleId == roleId);

            if (userRole is not null)
                UserRoles.Remove(userRole);
        }

        public void RegisterSuccessfulLogin() => SecurityProfile.RegisterSuccessfulLogin();
        public void RegisterFailedLogin() => SecurityProfile.RegisterFailedLogin();
        public bool IsLocked() => SecurityProfile.IsLocked();
    }
}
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

        public ID RoleId { get; private set; }
        public Role Role { get; private set; }

        public ICollection<RefreshToken> RefreshTokens { get; private set; }

        private User(ID id, Username username, PasswordHash passwordHash, DateTime createdAt, ID roleId)
        {
            Id = id;
            Username = username;
            PasswordHash = passwordHash;
            CreatedAt = createdAt;
            RoleId = roleId;

            SecurityProfile = new UserSecurityProfile(Id);
        }

        public static User Create(ID id, Username username, PasswordHash passwordHash, DateTime createdAt, ID roleId)
            => new User(id, username, passwordHash, createdAt, roleId);


        public bool IsOwnedBy(ID userId) => Id == userId;


        // 🔥 Assign Role
        public void AssignRole(ID roleId)
        {
            if (roleId is null)
                throw new DomainException("Role cannot be null.");

            RoleId = roleId;
        }

        // ✅ تسجيل محاولة ناجحة
        public void RegisterSuccessfulLogin() => SecurityProfile.RegisterSuccessfulLogin();

        // 🔐 تسجيل محاولة فاشلة
        public void RegisterFailedLogin() => SecurityProfile.RegisterFailedLogin();

        public bool IsLocked() => SecurityProfile.IsLocked();
    }
}
using Domain.ValueObjects;
using BuildingBlocks.Shared.Core;
using BuildingBlocks.Auditing.Abstractions;
using BuildingBlocks.Auditing.Attributes;

namespace Domain.Entities
{
    public sealed class User : IAuditableEntity
    {
        public ID Id { get; private set; }

        public Username Username { get; private set; }

        [SensitiveData]
        public PasswordHash PasswordHash { get; private set; }

        public Email Email { get; private set; }

        public bool IsEmailVerified { get; private set; }
        
        public DateTime CreatedAt { get; private set; }
        
        public bool IsDeleted { get; private set; }
        
        public DateTime? DeletedAt { get; private set; }


        public UserSecurityProfile SecurityProfile { get; private set; }

        public ICollection<UserRole> UserRoles { get; private set; } = new List<UserRole>();
        public ICollection<RefreshToken> RefreshTokens { get; private set; } = new List<RefreshToken>();

        private User(ID id, Username username, PasswordHash passwordHash, Email email, bool isEmailVerified, DateTime createdAt)
        {
            Id = id;
            Username = username;
            PasswordHash = passwordHash;
            Email = email;
            IsEmailVerified = isEmailVerified;
            CreatedAt = createdAt;

            SecurityProfile = new UserSecurityProfile(Id);
        }

        public static User Create(ID id, Username username, PasswordHash passwordHash, Email email, bool isEmailVerified, DateTime createdAt)
            => new User(id, username, passwordHash, email, isEmailVerified, createdAt);

        public void Delete()
        {
            if (IsDeleted) return;

            IsDeleted = true;
            DeletedAt = DateTime.UtcNow;
        }

        public void ChangeUsername(Username newUsername)
        {
            Username = newUsername;
        }

        public void VerifyEmail()
        {
            IsEmailVerified = true;
        }

        public void ChangeEmail(Email newEmail)
        {
            Email = newEmail;
        }

        public bool IsOwnedBy(ID userId) => Id == userId;

        // 🔥 Assign Role (Many-to-Many)
        public void AssignRole(Role role, RoleLevel currentUserRoleLevel)
        {
            if (role is null)
                throw new DomainException("Role cannot be null.", ErrorCodes.InvalidInput);

            if (role.RoleLevel > currentUserRoleLevel)
                throw new DomainException("Cannot assign role higher than your own.", ErrorCodes.Forbidden);

            if (UserRoles.Any(x => x.RoleId == role.Id))
                return; // already assigned

            UserRoles.Add(
                new UserRole(
                    ID.New(),
                    Id,
                    role.Id
                    )
                );
        }

        public void ChangePassword(PasswordHash newPassword)
        {
            PasswordHash = newPassword;
        }

        public void RefreshTokensRevokeAll()
        {
            foreach (var token in RefreshTokens)
                token.Revoke();
        }

        public void RemoveRole(ID roleId)
        {
            var userRole = UserRoles.FirstOrDefault(x => x.RoleId == roleId);

            if (userRole == null)
                throw new DomainException("Role not found", ErrorCodes.NotFound);

            if (UserRoles.Count == 1)
                throw new DomainException("User must have at least one role", ErrorCodes.ValidationError);

            UserRoles.Remove(userRole);
        }

        public void AddRole(ID roleId)
        {
            if (UserRoles.Any(x => x.RoleId == roleId))
                throw new DomainException("User already has this role", ErrorCodes.Conflict);

            var userRole = new UserRole(ID.New(), this.Id, roleId);

            UserRoles.Add(userRole);
        }

        public void RegisterSuccessfulLogin() => SecurityProfile.RegisterSuccessfulLogin();
        public void RegisterFailedLogin() => SecurityProfile.RegisterFailedLogin();
        public bool IsLocked() => SecurityProfile.IsLocked();
    }
}
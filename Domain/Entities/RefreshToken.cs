using Domain.ValueObjects;
using BuildingBlocks.Auditing.Attributes;
using BuildingBlocks.Auditing.Abstractions;

namespace Domain.Entities
{
    public sealed class RefreshToken : IAuditableEntity
    {
        public ID Id { get; private set; }
        
        public ID UserId { get; private set; }

        [SensitiveData]
        public Token Token { get; private set; }
        
        public DateTime CreatedAt { get; private set; }
        
        public bool IsRevoked { get; private set; }
        
        public DateTime ExpiresAt { get; private set; }

        public User User { get; private set; }

        private RefreshToken(ID id, ID userId, Token token, DateTime createdAt, bool isRevoked, DateTime expiresAt)
        {
            Id = id;
            UserId = userId;
            Token = token;
            CreatedAt = createdAt;
            IsRevoked = isRevoked;
            ExpiresAt = expiresAt;
        }

        public static RefreshToken Create(ID id, ID userId, Token token, DateTime createdAt, bool isRevoked, DateTime expiresAt)
        {
            return new RefreshToken(id, userId, token, createdAt, isRevoked, expiresAt);
        }

        public void Revoke() => IsRevoked = true;
    }
}
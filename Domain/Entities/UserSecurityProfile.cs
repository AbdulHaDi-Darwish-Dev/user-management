using Domain.ValueObjects;
using BuildingBlocks.Auditing.Abstractions;

namespace Domain.Entities
{
    public sealed class UserSecurityProfile : IAuditableEntity
    {
        public ID UserId { get; private set; }
        public int FailedAttempts { get; private set; }
        public DateTime? LastFailedAtUtc { get; private set; }
        public DateTime? LockUntilUtc { get; private set; }


        public User User { get; private set; }


        private const int MaxFailedAttempts = 5;
        private static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(15);

        internal UserSecurityProfile(ID userId)
        {
            UserId = userId;
            FailedAttempts = 0;
            LastFailedAtUtc = null;
            LockUntilUtc = null;
        }

        internal bool IsLocked()
        {
            return LockUntilUtc.HasValue && LockUntilUtc > DateTime.UtcNow;
        }

        internal void RegisterFailedLogin()
        {
            if (IsLocked())
                return;

            FailedAttempts++;
            LastFailedAtUtc = DateTime.UtcNow;

            if (FailedAttempts >= MaxFailedAttempts)
            {
                LockUntilUtc = DateTime.UtcNow.Add(LockDuration);
            }
        }

        internal void RegisterSuccessfulLogin()
        {
            FailedAttempts = 0;
            LastFailedAtUtc = null;
            LockUntilUtc = null;
        }

        internal TimeSpan? RemainingLockTime()
        {
            if (!LockUntilUtc.HasValue)
                return null;

            var remaining = LockUntilUtc.Value - DateTime.UtcNow;

            return remaining > TimeSpan.Zero ? remaining : null;
        }
    }
}
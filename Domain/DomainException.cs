using BuildingBlocks.Shared.Core;

namespace Domain
{
    public sealed class DomainException : AppException
    {
        public DomainException(string message, string? errorCode = null)
            : base(message, errorCode, "Domain")
        {
        }
    }
}
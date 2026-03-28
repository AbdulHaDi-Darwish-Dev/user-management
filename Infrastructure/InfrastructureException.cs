using Shared;

namespace Infrastructure
{
    public sealed class InfrastructureException : AppException
    {
        public InfrastructureException(string message, string? errorCode = null)
            : base(message, errorCode, "Infrastructure")
        {
        }
    }
}
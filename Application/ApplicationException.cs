using Shared;

namespace Application
{
    public sealed class ApplicationException : AppException
    {
        public ApplicationException(string message, string? errorCode = null)
            : base(message, errorCode, "Application")
        {
        }
    }
}
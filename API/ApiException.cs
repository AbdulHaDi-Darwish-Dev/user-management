using Shared;

namespace API
{
    public class ApiException : AppException
    {
        public ApiException(string message, string? errorCode = null)
            : base(message, errorCode, "Api")
        {
        }
    }
}
using BuildingBlocks.Shared.Core;

namespace Persistence
{
    public sealed class PersistenceException : AppException
    {
        public PersistenceException(string message, string? errorCode = null)
            : base(message, errorCode, "Persistence")
        {
        }
    }
}
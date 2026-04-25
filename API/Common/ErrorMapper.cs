using Shared;

namespace API.Common
{
    public static class ErrorMapper
    {
        public static int MapToStatusCode(string? errorCode)
        {
            return errorCode switch
            {
                // Common & Shared
                ErrorCodes.Conflict => StatusCodes.Status409Conflict,
                ErrorCodes.NotFound => StatusCodes.Status404NotFound,
                ErrorCodes.TooManyRequests => StatusCodes.Status429TooManyRequests,

                // 🔐 Authentication & Email Verification
                ErrorCodes.InvalidTokenVerification => StatusCodes.Status400BadRequest,
                ErrorCodes.InvalidCredentials => StatusCodes.Status401Unauthorized,
                ErrorCodes.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorCodes.AccessTokenExpired => StatusCodes.Status401Unauthorized,

                // 🔁 Tokens
                ErrorCodes.InvalidToken => StatusCodes.Status401Unauthorized,
                ErrorCodes.RefreshTokenExpired => StatusCodes.Status401Unauthorized,
                ErrorCodes.RefreshTokenRevoked => StatusCodes.Status401Unauthorized,
                ErrorCodes.RefreshTokenNotFound => StatusCodes.Status404NotFound,

                // 👤 User
                ErrorCodes.UserNotFound => StatusCodes.Status404NotFound,
                ErrorCodes.UsernameAlreadyExists => StatusCodes.Status409Conflict,
                ErrorCodes.EmailAlreadyExists => StatusCodes.Status409Conflict,
                ErrorCodes.UserInactive => StatusCodes.Status403Forbidden,
                ErrorCodes.InvalidPassword => StatusCodes.Status400BadRequest,

                // 🔑 Roles
                ErrorCodes.RoleNotFound => StatusCodes.Status404NotFound,
                ErrorCodes.RoleAlreadyExists => StatusCodes.Status409Conflict,

                // 🛡 Permissions
                ErrorCodes.PermissionDenied => StatusCodes.Status403Forbidden,
                ErrorCodes.PermissionNotFound => StatusCodes.Status404NotFound,
                ErrorCodes.Forbidden => StatusCodes.Status403Forbidden,

                // 📦 Validation
                ErrorCodes.ValidationError => StatusCodes.Status400BadRequest,
                ErrorCodes.InvalidInput => StatusCodes.Status400BadRequest,

                // 💾 Database
                ErrorCodes.DatabaseError => StatusCodes.Status500InternalServerError,
                ErrorCodes.ConcurrencyError => StatusCodes.Status409Conflict,

                // ⚠️ General
                ErrorCodes.UnexpectedError => StatusCodes.Status500InternalServerError,

                _ => StatusCodes.Status500InternalServerError
            };
        }
    }
}
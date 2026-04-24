namespace Shared
{
    public static class ErrorCodes
    {
        // Common & Shared
        public const string Conflict = "CONFLICT";
        public const string NotFound = "NOT_FOUND";
        public const string TooManyRequests = "TOO_MANY_REQUESTS";

        // 🔐 Authentication & Email Verification
        public const string InvalidTokenVerification = "TOKEN_VERIFICATION_INVALID";
        public const string InvalidCredentials = "AUTH_INVALID_CREDENTIALS";
        public const string Unauthorized = "AUTH_UNAUTHORIZED";
        public const string AccessTokenExpired = "AUTH_ACCESS_TOKEN_EXPIRED";
        public const string Forbidden = "FORBIDDEN";

        // 🔁 Refresh Token
        public const string InvalidToken = "TOKEN_INVALID";
        public const string RefreshTokenExpired = "TOKEN_REFRESH_EXPIRED";
        public const string RefreshTokenRevoked = "TOKEN_REFRESH_REVOKED";
        public const string RefreshTokenNotFound = "TOKEN_REFRESH_NOT_FOUND";

        // 👤 User
        public const string UserNotFound = "USER_NOT_FOUND";
        public const string UsernameAlreadyExists = "USER_USERNAME_EXISTS";
        public const string EmailAlreadyExists = "USER_EMAIL_EXISTS";
        public const string UserInactive = "USER_INACTIVE";
        public const string InvalidPassword = "PASSWORD_INVALID";

        // 🔑 Roles
        public const string RoleNotFound = "ROLE_NOT_FOUND";
        public const string RoleAlreadyExists = "ROLE_ALREADY_EXISTS";

        // 🛡 Permissions (للمستقبل)
        public const string PermissionDenied = "PERMISSION_DENIED";
        public const string PermissionNotFound = "PERMISSION_NOT_FOUND";

        // 📦 Validation
        public const string ValidationError = "VALIDATION_ERROR";
        public const string InvalidInput = "INVALID_INPUT";

        // 💾 Persistence / DB
        public const string DatabaseError = "DB_ERROR";
        public const string ConcurrencyError = "DB_CONCURRENCY_ERROR";

        // ⚠️ General
        public const string UnexpectedError = "UNEXPECTED_ERROR";
    }
}
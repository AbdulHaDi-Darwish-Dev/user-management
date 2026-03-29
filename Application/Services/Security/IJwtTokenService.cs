namespace Application.Services.Security
{
    public interface IJwtTokenService
    {
        string GenerateAccessToken(string userId, string[] permissions);
        string GenerateRefreshToken();
    }
}
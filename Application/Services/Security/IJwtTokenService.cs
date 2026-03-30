using Application.DTOs;

namespace Application.Services.Security
{
    public interface IJwtTokenService
    {
        string GenerateAccessToken(TokenRequest tokenRequest);
        string GenerateRefreshToken();
    }
}
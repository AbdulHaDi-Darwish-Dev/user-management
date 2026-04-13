namespace Application.DTOs
{
    public sealed record RefreshTokenDto(string AccessToken, string NewRefreshTokenValue);
}